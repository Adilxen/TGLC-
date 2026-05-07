using MiddleLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class CallLogUpload : Page
    {
        private readonly CallLogsBL callLogsBl = new CallLogsBL();

        /// <summary>
        /// Built-in header aliases used when DB <see cref="CallHeaderAlias"/> is incomplete or out of date (live-safe fallback).
        /// Order matters: first match wins per logical field.
        /// </summary>
        private static readonly BuiltInAlias[] BuiltInHeaderAliases =
        {
            new BuiltInAlias("Both", "CallerNumber", "Caller", true),
            new BuiltInAlias("Both", "CallerNumber", "Customer_Number", true),
            new BuiltInAlias("Both", "CallerNumber", "CLI", true),
            new BuiltInAlias("Both", "CallerNumber", "MSISDN", true),
            new BuiltInAlias("Both", "CallerNumber", "CallerNumber", true),
            new BuiltInAlias("Both", "Timestamp", "Time", true),
            new BuiltInAlias("Both", "Timestamp", "Call_Response Time", true),
            new BuiltInAlias("Both", "Timestamp", "Timestamp", true),
            new BuiltInAlias("Both", "Status", "Status", true),
            new BuiltInAlias("Both", "Status", "Call_Response", true),
            new BuiltInAlias("Both", "ExtensionNo", "Destination", false),
            new BuiltInAlias("Both", "ExtensionNo", "Extension", false),
            new BuiltInAlias("Both", "ExtensionNo", "Transfer Destination", false),
            new BuiltInAlias("Both", "AgentDuration", "Agent Duration", false),
            new BuiltInAlias("Both", "AgentDuration", "Duration", false),
            new BuiltInAlias("Both", "TotalDuration", "Total Duration", false),
            new BuiltInAlias("Both", "RecordingUrl", "Recording", false),
            new BuiltInAlias("Both", "CustomerNumber", "Customer_Number", false),
            new BuiltInAlias("Both", "CustomerNumber", "Customer No", false),
            new BuiltInAlias("Both", "MasterNumber", "Master_No", false),
            new BuiltInAlias("Both", "MasterNumber", "Master Number", false),
            new BuiltInAlias("Outgoing", "Prefix", "Prefix", false),
        };

        private struct BuiltInAlias
        {
            public BuiltInAlias(string appliesDirection, string logicalField, string aliasName, bool isRequired)
            {
                AppliesDirection = appliesDirection;
                LogicalField = logicalField;
                AliasName = aliasName;
                IsRequired = isRequired;
            }

            public string AppliesDirection { get; }
            public string LogicalField { get; }
            public string AliasName { get; }
            public bool IsRequired { get; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnUploadIncoming_Click(object sender, EventArgs e)
        {
            ProcessUpload("Incoming", fuIncoming);
        }

        protected void btnUploadOutgoing_Click(object sender, EventArgs e)
        {
            ProcessUpload("Outgoing", fuOutgoing);
        }

        private int GetUserId()
        {
            if (Session["User_Id"] == null)
            {
                return 1;
            }

            return Convert.ToInt32(Session["User_Id"]);
        }

        private void ProcessUpload(string direction, System.Web.UI.WebControls.FileUpload fileUpload)
        {
            SetStatusMessage(string.Empty);
            grdRejects.DataSource = null;
            grdRejects.DataBind();

            if (!fileUpload.HasFile)
            {
                SetStatusMessage("Please select a CSV file.");
                return;
            }

            if (!Path.GetExtension(fileUpload.FileName).Equals(".csv", StringComparison.OrdinalIgnoreCase))
            {
                SetStatusMessage("Only .csv files are allowed.");
                return;
            }

            DataTable rejectTable = BuildRejectTable();
            int totalRows = 0;
            int acceptedRows = 0;
            int rejectedRows = 0;
            int warningRows = 0;
            int batchId = 0;

            try
            {
                using (MemoryStream buffer = new MemoryStream())
                {
                    fileUpload.FileContent.CopyTo(buffer);
                    buffer.Position = 0;

                    // Excel .xlsx is a ZIP file; sometimes it is saved with a .csv extension. Parsing as text fails with misleading header errors.
                    if (LooksLikeOpenXmlZipWorkbook(buffer))
                    {
                        SetStatusMessage("This file is an Excel workbook, not a plain CSV (wrong extension). Open it in Excel and use Save As -> CSV (Comma delimited), then upload that file.");
                        return;
                    }

                    string inferenceReason;
                    string inferredDirection = InferFileDirection(buffer, out inferenceReason);
                    if (!string.IsNullOrWhiteSpace(inferredDirection)
                        && !string.Equals(inferredDirection, direction, StringComparison.OrdinalIgnoreCase))
                    {
                        SetStatusMessage("Selected upload type is '" + direction + "' but this file looks like '" + inferredDirection
                            + "'. " + (string.IsNullOrWhiteSpace(inferenceReason) ? string.Empty : ("Reason: " + inferenceReason + ". "))
                            + "Please upload it in the correct section.");
                        return;
                    }

                    batchId = callLogsBl.CreateUploadBatch(direction, fileUpload.FileName, GetUserId());

                    Dictionary<string, string> extensionPersonMap = BuildExtensionMap();
                    HashSet<string> masterSet = BuildMasterSet();
                    Dictionary<string, string> statusMap = BuildStatusMap(direction);

                    buffer.Position = 0;
                    using (StreamReader reader = CreateCsvReader(buffer))
                    {
                        if (reader.EndOfStream)
                        {
                            SetStatusMessage("CSV file is empty.");
                            callLogsBl.CompleteUploadBatch(batchId, 0, 0, 0);
                            return;
                        }

                        string headerLine = reader.ReadLine();
                        char delimiter = DetectDelimiter(headerLine);
                        string[] headers = ParseCsvLine(headerLine, delimiter);
                        SanitizeHeaderRow(headers);
                        Dictionary<string, int> headerIndex = BuildHeaderIndex(headers);
                        HeaderResolution resolution = ResolveHeaders(direction, headerIndex, headers);

                        if (!resolution.IsValid)
                        {
                            SetStatusMessage(resolution.ErrorMessage);
                            AddReject(batchId, direction, 1, string.Join(",", headers), resolution.ErrorMessage, rejectTable);
                            callLogsBl.CompleteUploadBatch(batchId, 0, 0, 0);
                            BindResult(direction, batchId, 0, 0, 1, rejectTable);
                            return;
                        }

                        int rowNumber = 1;
                        while (!reader.EndOfStream)
                        {
                            rowNumber++;
                            string line = reader.ReadLine();
                            if (string.IsNullOrWhiteSpace(line))
                            {
                                continue;
                            }

                            string[] fields = ParseCsvLine(line, delimiter);
                            totalRows++;

                            string rawData = string.Join(",", fields);

                            try
                            {
                                string callerNumber = NormalizeIdentifier(GetFieldValue(fields, resolution, "CallerNumber"));
                                string timestampText = GetFieldValue(fields, resolution, "Timestamp");
                                string rawStatus = GetFieldValue(fields, resolution, "Status");

                                string extensionNo = NormalizeIdentifier(GetFieldValue(fields, resolution, "ExtensionNo"));
                                if (string.IsNullOrWhiteSpace(extensionNo))
                                {
                                    // Some missed/forwarded rows keep extension in "Transfer Destination" while "Destination" is blank.
                                    // Since both headers can exist in the same file, do a per-row fallback instead of rejecting the row.
                                    extensionNo = NormalizeIdentifier(GetFieldValueByHeader(headers, fields, headerIndex, "Transfer Destination"));
                                }
                                string masterNumber = NormalizeIdentifier(GetFieldValue(fields, resolution, "MasterNumber"));
                                string customerNumber = NormalizeIdentifier(GetFieldValue(fields, resolution, "CustomerNumber"));
                                string customerName = GetFieldValue(fields, resolution, "CustomerName");
                                string prefix = NormalizeIdentifier(GetFieldValue(fields, resolution, "Prefix"));
                                string recordingUrl = GetFieldValue(fields, resolution, "RecordingUrl");

                                int agentDurationSec = ParseDurationToSeconds(GetFieldValue(fields, resolution, "AgentDuration"));
                                int totalDurationSec = ParseDurationToSeconds(GetFieldValue(fields, resolution, "TotalDuration"));
                                string requiredFieldError;
                                if (!ValidateRequiredRowFields(direction, callerNumber, timestampText, rawStatus, extensionNo, agentDurationSec, totalDurationSec, prefix, out requiredFieldError))
                                {
                                    rejectedRows++;
                                    AddReject(batchId, direction, rowNumber, rawData, requiredFieldError, rejectTable);
                                    continue;
                                }

                                DateTime eventLocal;
                                if (!TryParseCallDate(timestampText, out eventLocal))
                                {
                                    rejectedRows++;
                                    AddReject(batchId, direction, rowNumber, rawData, "Invalid datetime format.", rejectTable);
                                    continue;
                                }

                                DateTime eventUtc = ConvertPktToUtc(eventLocal);

                                string normalizedStatus = GetNormalizedStatus(direction, rawStatus, agentDurationSec, statusMap);
                                if (string.IsNullOrWhiteSpace(normalizedStatus))
                                {
                                    rejectedRows++;
                                    AddReject(batchId, direction, rowNumber, rawData, "Invalid status value for " + direction + ".", rejectTable);
                                    continue;
                                }
                                int talkDurationSec = CalculateTalkDuration(normalizedStatus, agentDurationSec);

                                // Missing recording is normal for many outbound/inbound rows; warn only on non-empty but invalid URLs.
                                if (!string.IsNullOrWhiteSpace(recordingUrl) && !IsValidRecordingUrl(recordingUrl))
                                {
                                    warningRows++;
                                }

                                bool isUnmappedExtension = false;
                                string responsiblePerson = "Unknown";
                                if (!TryGetResponsiblePerson(extensionPersonMap, extensionNo, out responsiblePerson))
                                {
                                    isUnmappedExtension = true;
                                }

                                bool isUnknownMaster = false;
                                if (!string.IsNullOrWhiteSpace(masterNumber) && !masterSet.Contains(masterNumber))
                                {
                                    isUnknownMaster = true;
                                }

                                string dedupeHash = BuildDedupeHash(direction, eventLocal, callerNumber, extensionNo, normalizedStatus);
                                string result = callLogsBl.InsertCallLogFact(
                                    batchId, direction, eventUtc, eventLocal, callerNumber, customerNumber, customerName,
                                    masterNumber, extensionNo, responsiblePerson, prefix, rawStatus, normalizedStatus,
                                    agentDurationSec, totalDurationSec, talkDurationSec, recordingUrl, isUnmappedExtension,
                                    isUnknownMaster, dedupeHash);

                                if (result == "DUPLICATE")
                                {
                                    rejectedRows++;
                                    AddReject(batchId, direction, rowNumber, rawData, "Duplicate row detected.", rejectTable);
                                }
                                else
                                {
                                    acceptedRows++;
                                }
                            }
                            catch (Exception ex)
                            {
                                rejectedRows++;
                                AddReject(batchId, direction, rowNumber, rawData, "Row error: " + ex.Message, rejectTable);
                            }
                        }
                    }
                }

                callLogsBl.CompleteUploadBatch(batchId, totalRows, acceptedRows, rejectedRows);
                BindResult(direction, batchId, totalRows, acceptedRows, rejectedRows, rejectTable);
                SetStatusMessage(BuildUploadCompletionMessage(acceptedRows, rejectedRows, warningRows));
            }
            catch (Exception ex)
            {
                if (batchId > 0)
                {
                    callLogsBl.CompleteUploadBatch(batchId, totalRows, acceptedRows, rejectedRows);
                }
                SetStatusMessage("Upload failed: " + ex.Message);
            }
        }

        private string InferFileDirection(Stream csvStream, out string reason)
        {
            reason = null;
            if (csvStream == null || !csvStream.CanRead)
            {
                return null;
            }

            long originalPos = 0;
            if (csvStream.CanSeek)
            {
                originalPos = csvStream.Position;
                csvStream.Position = 0;
            }

            try
            {
                using (StreamReader reader = CreateCsvReader(csvStream))
                {
                    if (reader.EndOfStream)
                    {
                        return null;
                    }

                    string headerLine = reader.ReadLine();
                    if (string.IsNullOrWhiteSpace(headerLine))
                    {
                        return null;
                    }

                    char delimiter = DetectDelimiter(headerLine);
                    string[] headers = ParseCsvLine(headerLine, delimiter);
                    SanitizeHeaderRow(headers);
                    Dictionary<string, int> headerIndex = BuildHeaderIndex(headers);

                    HeaderResolution outgoingResolution = ResolveHeaders("Outgoing", headerIndex, headers);
                    HeaderResolution incomingResolution = ResolveHeaders("Incoming", headerIndex, headers);

                    bool hasOutgoingPrefix = outgoingResolution.IsValid && outgoingResolution.MappedIndexes.ContainsKey("Prefix");
                    bool hasIncomingPrefix = incomingResolution.IsValid && incomingResolution.MappedIndexes.ContainsKey("Prefix");

                    Dictionary<string, string> incomingStatusMap = BuildStatusMap("Incoming");
                    Dictionary<string, string> outgoingStatusMap = BuildStatusMap("Outgoing");

                    int statusIndex = -1;
                    if (outgoingResolution.MappedIndexes.ContainsKey("Status"))
                    {
                        statusIndex = outgoingResolution.MappedIndexes["Status"];
                    }
                    else if (incomingResolution.MappedIndexes.ContainsKey("Status"))
                    {
                        statusIndex = incomingResolution.MappedIndexes["Status"];
                    }

                    int incomingHits = 0;
                    int outgoingHits = 0;
                    int samples = 0;

                    int maxLines = 50;
                    while (!reader.EndOfStream && samples < maxLines)
                    {
                        string line = reader.ReadLine();
                        if (string.IsNullOrWhiteSpace(line))
                        {
                            continue;
                        }

                        string[] fields = ParseCsvLine(line, delimiter);
                        string rawStatus = string.Empty;
                        if (statusIndex >= 0 && statusIndex < fields.Length)
                        {
                            rawStatus = fields[statusIndex];
                        }

                        string key = NormalizeText(rawStatus);
                        if (!string.IsNullOrWhiteSpace(key))
                        {
                            if (incomingStatusMap.ContainsKey(key))
                            {
                                incomingHits++;
                            }
                            if (outgoingStatusMap.ContainsKey(key))
                            {
                                outgoingHits++;
                            }
                        }

                        samples++;
                    }

                    if (hasOutgoingPrefix && !hasIncomingPrefix)
                    {
                        reason = "Prefix column detected (required for Outgoing)";
                        return "Outgoing";
                    }

                    if (!hasOutgoingPrefix && hasIncomingPrefix)
                    {
                        reason = "No Prefix column detected (Outgoing requires Prefix)";
                        return "Incoming";
                    }

                    if (outgoingHits >= incomingHits + 3)
                    {
                        reason = "Status sample matches Outgoing mappings (" + outgoingHits + " vs " + incomingHits + ")";
                        return "Outgoing";
                    }

                    if (incomingHits >= outgoingHits + 3)
                    {
                        reason = "Status sample matches Incoming mappings (" + incomingHits + " vs " + outgoingHits + ")";
                        return "Incoming";
                    }

                    return null;
                }
            }
            catch
            {
                return null;
            }
            finally
            {
                if (csvStream.CanSeek)
                {
                    csvStream.Position = originalPos;
                }
            }
        }

        private Dictionary<string, int> BuildHeaderIndex(string[] headers)
        {
            Dictionary<string, int> map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < headers.Length; i++)
            {
                string key = NormalizeText(headers[i]);
                if (!map.ContainsKey(key))
                {
                    map.Add(key, i);
                }
            }
            return map;
        }

        private HeaderResolution ResolveHeaders(string direction, Dictionary<string, int> headerIndex, string[] rawHeaders)
        {
            DataTable aliases = callLogsBl.GetHeaderAliases(direction);
            Dictionary<string, int> logicalIndex = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            Dictionary<string, string> logicalHeaderMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            HashSet<string> requiredLogicalFields = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (DataRow row in aliases.Rows)
            {
                string logicalField = Convert.ToString(row["LogicalField"]);
                string alias = NormalizeText(Convert.ToString(row["AliasName"]));
                bool isRequired = Convert.ToBoolean(row["IsRequired"]);

                if (isRequired)
                {
                    requiredLogicalFields.Add(logicalField);
                }

                if (!logicalIndex.ContainsKey(logicalField) && headerIndex.ContainsKey(alias))
                {
                    int idx = headerIndex[alias];
                    logicalIndex.Add(logicalField, idx);
                    logicalHeaderMap.Add(logicalField, (idx >= 0 && idx < rawHeaders.Length) ? rawHeaders[idx] : alias);
                }
            }

            MergeBuiltInHeaderMappings(direction, headerIndex, rawHeaders, logicalIndex, logicalHeaderMap, requiredLogicalFields);

            foreach (string requiredField in requiredLogicalFields)
            {
                if (!logicalIndex.ContainsKey(requiredField))
                {
                    return new HeaderResolution
                    {
                        IsValid = false,
                        ErrorMessage = BuildHeaderMappingError(requiredField, rawHeaders)
                    };
                }
            }

            foreach (string requiredField in GetDirectionRequiredFields(direction))
            {
                if (!logicalIndex.ContainsKey(requiredField))
                {
                    return new HeaderResolution
                    {
                        IsValid = false,
                        ErrorMessage = BuildHeaderMappingError(requiredField, rawHeaders)
                    };
                }
            }

            return new HeaderResolution
            {
                IsValid = true,
                MappedIndexes = logicalIndex,
                MappedHeaders = logicalHeaderMap
            };
        }

        private string GetFieldValue(string[] fields, HeaderResolution resolution, string logicalField)
        {
            if (!resolution.MappedIndexes.ContainsKey(logicalField))
            {
                return string.Empty;
            }

            int index = resolution.MappedIndexes[logicalField];
            if (index < 0 || index >= fields.Length)
            {
                return string.Empty;
            }

            return (fields[index] ?? string.Empty).Trim();
        }

        private static string NormalizeText(string text)
        {
            string value = (text ?? string.Empty).Trim().ToUpperInvariant();
            value = value.Replace("_", string.Empty).Replace(" ", string.Empty).Replace("-", string.Empty);
            return value;
        }

        private static void SanitizeHeaderRow(string[] headers)
        {
            if (headers == null)
            {
                return;
            }

            for (int i = 0; i < headers.Length; i++)
            {
                headers[i] = SanitizeCsvHeaderCell(headers[i]);
            }
        }

        /// <summary>
        /// Removes UTF-8 BOM, zero-width, and non-breaking spaces often introduced by Excel/CSV exports.
        /// </summary>
        private static string SanitizeCsvHeaderCell(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }

            string t = text.Trim();
            if (t.Length > 0 && t[0] == '\uFEFF')
            {
                t = t.Substring(1).Trim();
            }

            t = Regex.Replace(t, @"[\u200B-\u200D\uFEFF]", string.Empty);
            t = t.Replace('\u00A0', ' ').Trim();
            return t;
        }

        private void MergeBuiltInHeaderMappings(
            string direction,
            Dictionary<string, int> headerIndex,
            string[] rawHeaders,
            Dictionary<string, int> logicalIndex,
            Dictionary<string, string> logicalHeaderMap,
            HashSet<string> requiredLogicalFields)
        {
            foreach (BuiltInAlias def in BuiltInHeaderAliases)
            {
                if (!string.Equals(def.AppliesDirection, "Both", StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(def.AppliesDirection, direction, StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                if (def.IsRequired)
                {
                    requiredLogicalFields.Add(def.LogicalField);
                }

                string aliasKey = NormalizeText(def.AliasName);
                if (logicalIndex.ContainsKey(def.LogicalField) || !headerIndex.ContainsKey(aliasKey))
                {
                    continue;
                }

                int idx = headerIndex[aliasKey];
                logicalIndex.Add(def.LogicalField, idx);
                logicalHeaderMap.Add(def.LogicalField, (idx >= 0 && idx < rawHeaders.Length) ? rawHeaders[idx] : def.AliasName);
            }
        }

        private static string BuildHeaderMappingError(string missingLogicalField, string[] rawHeaders)
        {
            string baseMsg = "Required logical field mapping missing: " + missingLogicalField + ".";
            if (rawHeaders == null || rawHeaders.Length == 0)
            {
                return baseMsg + " No column headers were detected; check delimiter (comma, semicolon, or tab) and file encoding (UTF-8 recommended).";
            }

            if (rawHeaders.Length == 1 && !string.IsNullOrWhiteSpace(rawHeaders[0]) && rawHeaders[0].IndexOf(';') >= 0)
            {
                return baseMsg + " The header row looks semicolon-separated; save the file as CSV using comma or tab delimiters, or re-export from Excel with standard CSV settings.";
            }

            const int maxCols = 20;
            IEnumerable<string> shown = rawHeaders.Take(maxCols).Select(h => string.IsNullOrWhiteSpace(h) ? "(empty)" : h.Trim());
            string list = string.Join(", ", shown);
            if (rawHeaders.Length > maxCols)
            {
                list += ", ...";
            }

            return baseMsg + " Found columns: " + list + ".";
        }

        /// <summary>
        /// Detects ZIP local file header (PK\x03\x04). Excel .xlsx/.xlsm are Open XML packages; if mislabeled as .csv, text parsing fails.
        /// Leaves <paramref name="buffer"/> position at 0.
        /// </summary>
        private static bool LooksLikeOpenXmlZipWorkbook(MemoryStream buffer)
        {
            if (buffer == null || !buffer.CanSeek || buffer.Length < 4)
            {
                return false;
            }

            buffer.Position = 0;
            int b0 = buffer.ReadByte();
            int b1 = buffer.ReadByte();
            int b2 = buffer.ReadByte();
            int b3 = buffer.ReadByte();
            buffer.Position = 0;
            return b0 == 0x50 && b1 == 0x4B && b2 == 0x03 && b3 == 0x04;
        }

        private static StreamReader CreateCsvReader(Stream stream)
        {
            if (stream == null)
            {
                throw new ArgumentNullException("stream");
            }

            if (stream.CanSeek)
            {
                stream.Position = 0;
            }

            bool useAnsiFallback = false;
            using (StreamReader probe = new StreamReader(stream, new UTF8Encoding(false, true), true, 1024, true))
            {
                try
                {
                    string sample = probe.ReadLine() ?? string.Empty;
                    if (sample.IndexOf('\uFFFD') >= 0)
                    {
                        useAnsiFallback = true;
                    }
                }
                catch (DecoderFallbackException)
                {
                    useAnsiFallback = true;
                }
            }

            if (stream.CanSeek)
            {
                stream.Position = 0;
            }

            Encoding encoding = useAnsiFallback ? Encoding.GetEncoding(1252) : Encoding.UTF8;
            return new StreamReader(stream, encoding, true, 1024, true);
        }

        /// <summary>
        /// Picks the delimiter that yields the most parsed columns on the header line (comma, semicolon, tab, pipe).
        /// </summary>
        private static char DetectDelimiter(string line)
        {
            if (string.IsNullOrEmpty(line))
            {
                return ',';
            }

            char best = ',';
            int bestCount = 0;
            foreach (char d in new[] { ',', ';', '\t', '|' })
            {
                string[] cols = ParseCsvLine(line, d);
                if (cols.Length > bestCount)
                {
                    bestCount = cols.Length;
                    best = d;
                }
            }

            return bestCount > 0 ? best : ',';
        }

        private Dictionary<string, string> BuildStatusMap(string direction)
        {
            DataTable dt = callLogsBl.GetStatusMappings(direction);
            Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (DataRow row in dt.Rows)
            {
                string raw = NormalizeText(Convert.ToString(row["RawStatus"]));
                string normalized = Convert.ToString(row["NormalizedStatus"]);
                if (!map.ContainsKey(raw))
                {
                    map.Add(raw, normalized);
                }
            }

            return map;
        }

        private Dictionary<string, string> BuildExtensionMap()
        {
            DataTable dt = callLogsBl.GetActiveExtensions();
            Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow row in dt.Rows)
            {
                string extension = Convert.ToString(row["ExtensionNo"]);
                string person = Convert.ToString(row["PersonName"]);
                foreach (string key in GetPakistanPhoneLookupKeys(extension))
                {
                    if (!map.ContainsKey(key))
                    {
                        map.Add(key, person);
                    }
                }
            }
            return map;
        }

        private bool TryGetResponsiblePerson(Dictionary<string, string> extensionPersonMap, string extensionNo, out string person)
        {
            person = "Unknown";
            foreach (string key in GetPakistanPhoneLookupKeys(extensionNo))
            {
                if (extensionPersonMap.ContainsKey(key))
                {
                    person = extensionPersonMap[key];
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Generates comparable keys for Pakistan MSISDNs so CSV values like 03708733221 / 03191111911 match DB values like +923708733221 / +923191111911.
        /// </summary>
        private static IEnumerable<string> GetPakistanPhoneLookupKeys(string value)
        {
            string raw = (value ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(raw))
            {
                yield break;
            }

            yield return raw;

            string digits = Regex.Replace(raw, @"\D", string.Empty);
            if (string.IsNullOrWhiteSpace(digits))
            {
                yield break;
            }

            yield return digits;

            // 03XXXXXXXXX (11) — local mobile with leading 0
            if (digits.Length == 11 && digits[0] == '0' && digits[1] == '3')
            {
                string national10 = digits.Substring(1);
                yield return national10;
                yield return "+92" + national10;
                yield return "92" + national10;
            }
            // 3XXXXXXXXX (10) — national mobile
            else if (digits.Length == 10 && digits[0] == '3')
            {
                yield return "+92" + digits;
                yield return "92" + digits;
                yield return "0" + digits;
            }
            // 92 + 10-digit mobile (12 digits total), e.g. 923708733221
            else if (digits.Length == 12 && digits.StartsWith("92", StringComparison.Ordinal) && digits[2] == '3')
            {
                string national10 = digits.Substring(2);
                yield return national10;
                yield return "+92" + national10;
                yield return "0" + national10;
            }
        }

        private HashSet<string> BuildMasterSet()
        {
            DataTable dt = callLogsBl.GetMasterNumbers();
            HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow row in dt.Rows)
            {
                string master = Convert.ToString(row["MasterNumber"]);
                if (string.IsNullOrWhiteSpace(master))
                {
                    continue;
                }

                foreach (string key in GetPakistanPhoneLookupKeys(master.Trim()))
                {
                    if (!string.IsNullOrWhiteSpace(key))
                    {
                        set.Add(key);
                    }
                }
            }

            return set;
        }

        private bool TryParseCallDate(string input, out DateTime value)
        {
            string[] formats =
            {
                "dd MMM, yyyy HH:mm:ss",
                "dd MMM, yyyy hh:mm:ss tt",
                "dd MMMM, yyyy HH:mm:ss",
                "dd MMMM, yyyy hh:mm:ss tt",
                "dd MMM, yyyy hh:mm:ss tt",
                "dd MMMM, yyyy hh:mm:ss tt",
                "yyyy-MM-dd HH:mm:ss",
                "yyyy-MM-ddTHH:mm:ss"
            };

            return DateTime.TryParseExact(input, formats, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out value)
                   || DateTime.TryParse(input, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out value);
        }

        private DateTime ConvertPktToUtc(DateTime localDateTime)
        {
            TimeZoneInfo pkt = TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time");
            DateTime unspecified = DateTime.SpecifyKind(localDateTime, DateTimeKind.Unspecified);
            return TimeZoneInfo.ConvertTimeToUtc(unspecified, pkt);
        }

        private int ParseDurationToSeconds(string durationText)
        {
            if (string.IsNullOrWhiteSpace(durationText))
            {
                return 0;
            }

            durationText = durationText.Trim();
            if (durationText.Contains("h") || durationText.Contains("m") || durationText.Contains("s"))
            {
                int h = 0;
                int m = 0;
                int s = 0;

                string[] parts = durationText.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < parts.Length - 1; i++)
                {
                    int val;
                    if (!int.TryParse(parts[i], out val))
                    {
                        continue;
                    }

                    string unit = parts[i + 1].ToLowerInvariant();
                    if (unit.StartsWith("h"))
                    {
                        h = val;
                    }
                    else if (unit.StartsWith("m"))
                    {
                        m = val;
                    }
                    else if (unit.StartsWith("s"))
                    {
                        s = val;
                    }
                }

                return (h * 3600) + (m * 60) + s;
            }

            int seconds;
            if (int.TryParse(durationText, out seconds))
            {
                return seconds;
            }

            TimeSpan ts;
            if (TimeSpan.TryParse(durationText, out ts))
            {
                return (int)ts.TotalSeconds;
            }

            return 0;
        }

        private int CalculateTalkDuration(string normalizedStatus, int agentDurationSec)
        {
            string normalized = (normalizedStatus ?? string.Empty).Trim();
            if (normalized.Equals("Connected", StringComparison.OrdinalIgnoreCase)
                || normalized.Equals("Answered", StringComparison.OrdinalIgnoreCase))
            {
                return agentDurationSec;
            }
            return 0;
        }

        private string BuildDedupeHash(string direction, DateTime eventLocal, string callerNumber, string extensionNo, string normalizedStatus)
        {
            string payload = string.Format(
                "{0}|{1}|{2}|{3}|{4}",
                direction.Trim().ToUpperInvariant(),
                eventLocal.ToString("yyyy-MM-dd HH:mm:ss"),
                (callerNumber ?? string.Empty).Trim().ToUpperInvariant(),
                (extensionNo ?? string.Empty).Trim().ToUpperInvariant(),
                (normalizedStatus ?? string.Empty).Trim().ToUpperInvariant());

            using (SHA1 sha = SHA1.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(payload));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hash)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        private string NormalizeIdentifier(string rawValue)
        {
            string value = (rawValue ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            if (value.IndexOf("E+", StringComparison.OrdinalIgnoreCase) >= 0
                || value.IndexOf("E-", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                decimal parsed;
                if (decimal.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out parsed))
                {
                    return decimal.Truncate(parsed).ToString("0", CultureInfo.InvariantCulture);
                }
            }

            return value;
        }

        private static string[] ParseCsvLine(string line, char delimiter)
        {
            List<string> fields = new List<string>();
            if (line == null)
            {
                return fields.ToArray();
            }

            StringBuilder current = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == delimiter && !inQuotes)
                {
                    fields.Add(current.ToString().Trim());
                    current.Clear();
                }
                else
                {
                    current.Append(c);
                }
            }

            fields.Add(current.ToString().Trim());
            return fields.ToArray();
        }

        private IEnumerable<string> GetDirectionRequiredFields(string direction)
        {
            // Direction-specific hard requirements from business rules.
            yield return "CallerNumber";
            yield return "Timestamp";
            yield return "ExtensionNo";
            yield return "AgentDuration";
            yield return "TotalDuration";
            yield return "Status";
            if (string.Equals(direction, "Outgoing", StringComparison.OrdinalIgnoreCase))
            {
                yield return "Prefix";
            }
        }

        private bool ValidateRequiredRowFields(
            string direction,
            string callerNumber,
            string timestampText,
            string rawStatus,
            string extensionNo,
            int agentDurationSec,
            int totalDurationSec,
            string prefix,
            out string error)
        {
            error = string.Empty;

            if (string.IsNullOrWhiteSpace(callerNumber))
            {
                error = "Required field value missing: CallerNumber.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(timestampText))
            {
                error = "Required field value missing: Timestamp.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(rawStatus))
            {
                error = "Required field value missing: Status.";
                return false;
            }
            // Destination/Extension can legitimately be blank in some vendor exports (often for missed calls).
            // We accept it and treat it as unmapped extension so it still appears in dashboard totals.
            if (agentDurationSec < 0)
            {
                error = "Invalid Agent Duration.";
                return false;
            }
            if (totalDurationSec < 0)
            {
                error = "Invalid Total Duration.";
                return false;
            }

            if (string.Equals(direction, "Outgoing", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(prefix))
            {
                error = "Required field value missing: Prefix.";
                return false;
            }

            return true;
        }

        private static string GetFieldValueByHeader(
            string[] rawHeaders,
            string[] fields,
            Dictionary<string, int> headerIndex,
            string headerName)
        {
            if (rawHeaders == null || fields == null || headerIndex == null || string.IsNullOrWhiteSpace(headerName))
            {
                return string.Empty;
            }

            string key = NormalizeText(headerName);
            int idx;
            if (!headerIndex.TryGetValue(key, out idx))
            {
                return string.Empty;
            }

            if (idx < 0 || idx >= fields.Length)
            {
                return string.Empty;
            }

            return (fields[idx] ?? string.Empty).Trim();
        }

        private string GetNormalizedStatus(string direction, string rawStatus, int agentDurationSec, Dictionary<string, string> statusMap)
        {
            if (string.Equals(direction, "Incoming", StringComparison.OrdinalIgnoreCase))
            {
                return agentDurationSec > 0 ? "Answered" : "Missed";
            }

            string statusKey = NormalizeText(rawStatus);
            if (statusMap.ContainsKey(statusKey))
            {
                return statusMap[statusKey];
            }

            // Some exports already contain normalized labels (e.g., "User Busy") instead of vendor raw codes ("BUSY").
            // Accept them so uploads remain resilient across file formats.
            if (statusKey == "USERBUSY")
            {
                return "User Busy";
            }
            if (statusKey == "USERNOTATTENDED")
            {
                return "User Not Attended";
            }
            if (statusKey == "AGENTHANGUP")
            {
                return "Agent Hang-up";
            }

            if (statusKey == "CONNECTED")
            {
                return "Connected";
            }
            if (statusKey == "NOANSWER")
            {
                return "User Not Attended";
            }
            if (statusKey == "BUSY")
            {
                return "User Busy";
            }
            if (statusKey == "CANCELLED")
            {
                return "Agent Hang-up";
            }

            return null;
        }

        private bool IsValidRecordingUrl(string recordingUrl)
        {
            if (string.IsNullOrWhiteSpace(recordingUrl))
            {
                return false;
            }

            Uri uri;
            if (!Uri.TryCreate(recordingUrl.Trim(), UriKind.Absolute, out uri))
            {
                return false;
            }

            return uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps;
        }

        private DataTable BuildRejectTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("RowNumber", typeof(int));
            dt.Columns.Add("Reason", typeof(string));
            dt.Columns.Add("RawData", typeof(string));
            return dt;
        }

        private void AddReject(int batchId, string direction, int rowNumber, string rawData, string reason, DataTable rejectTable)
        {
            string sanitizedReason = SanitizeDisplayText(reason);
            callLogsBl.InsertReject(batchId, direction, rowNumber, rawData, sanitizedReason);
            DataRow dr = rejectTable.NewRow();
            dr["RowNumber"] = rowNumber;
            dr["Reason"] = sanitizedReason;
            dr["RawData"] = rawData;
            rejectTable.Rows.Add(dr);
        }

        private static string BuildUploadCompletionMessage(int acceptedRows, int rejectedRows, int warningRows)
        {
            if (acceptedRows == 0 && rejectedRows == 0)
            {
                return "Upload finished with no data rows processed.";
            }

            var parts = new List<string> { "Upload completed." };

            if (acceptedRows > 0)
            {
                parts.Add(acceptedRows + " row(s) saved.");
            }

            if (rejectedRows > 0)
            {
                parts.Add(rejectedRows + " row(s) rejected - see the table below. Re-uploading the same rows usually means \"Duplicate row detected\".");
            }

            if (warningRows > 0)
            {
                parts.Add(warningRows + " row(s) have a recording value that is not a valid http(s) URL (rows were still saved).");
            }

            return string.Join(" ", parts);
        }

        private void SetStatusMessage(string message)
        {
            lblMessage.Text = SanitizeDisplayText(message);
        }

        private static string SanitizeDisplayText(string input)
        {
            if (string.IsNullOrEmpty(input))
            {
                return string.Empty;
            }

            string sanitized = input
                .Replace('\uFFFD', ' ')
                .Replace('\u2013', '-')
                .Replace('\u2014', '-')
                .Replace('\u00A0', ' ')
                .Replace('\uFEFF', ' ')
                .Replace("\u2026", "...")
                .Replace("\u2192", "->");

            sanitized = Regex.Replace(sanitized, @"[\u200B-\u200D]", string.Empty);

            StringBuilder builder = new StringBuilder(sanitized.Length);
            foreach (char ch in sanitized)
            {
                if (char.IsControl(ch) && ch != '\r' && ch != '\n' && ch != '\t')
                {
                    continue;
                }

                builder.Append(ch);
            }

            return builder.ToString().Trim();
        }

        private void BindResult(string direction, int batchId, int totalRows, int acceptedRows, int rejectedRows, DataTable rejectTable)
        {
            lblDirection.Text = direction;
            lblBatchId.Text = batchId.ToString();
            lblTotalRows.Text = totalRows.ToString();
            lblAcceptedRows.Text = acceptedRows.ToString();
            lblRejectedRows.Text = rejectedRows.ToString();
            grdRejects.DataSource = rejectTable;
            grdRejects.DataBind();
        }

        private class HeaderResolution
        {
            public bool IsValid { get; set; }
            public string ErrorMessage { get; set; }
            public Dictionary<string, int> MappedIndexes { get; set; } = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            public Dictionary<string, string> MappedHeaders { get; set; } = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        }
    }
}
