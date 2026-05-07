using MiddleLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;

namespace Salon_Portal
{
    public partial class CallLogsDashboard : Page
    {
        private readonly CallLogsBL callLogsBl = new CallLogsBL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string today = DateTime.Now.ToString("yyyy-MM-dd");
                txtFromDate.Text = today;
                txtToDate.Text = today;
                BindMasterDropDown();
                BindPersonExtensionDropDown();
                BindStatusDropDown();
                BindDashboard();
            }
        }

        protected void btnApplyFilter_Click(object sender, EventArgs e)
        {
            BindDashboard();
        }

        protected async void btnSendDashboardPdf_Click(object sender, EventArgs e)
        {
            lblPdfSendStatus.Text = string.Empty;
            lblPdfSendStatus.CssClass = string.Empty;

            DateTime fromDate = DateTime.Parse(txtFromDate.Text + " 00:00:00");
            DateTime toDate = DateTime.Parse(txtToDate.Text + " 23:59:59");

            string directionFilter = ddlDirection.SelectedValue;
            string status = ddlStatus.SelectedValue;
            string selectedExtension = (ddlPersonExtension.SelectedValue ?? string.Empty).Trim();
            bool filterByExtension = !string.IsNullOrWhiteSpace(selectedExtension);
            string master = ddlMaster.SelectedValue;

            int incomingTotalCalls = 0;
            int incomingAnsweredCalls = 0;
            int incomingMissedCalls = 0;
            string incomingDurationMinutes = "0";
            int outgoingTotalCalls = 0;
            int outgoingConnectedCalls = 0;
            int outgoingHangupCalls = 0;
            int outgoingBusyCalls = 0;
            int outgoingNotAttendedCalls = 0;
            string outgoingDurationMinutes = "0";

            DataTable summary = callLogsBl.GetSummary(fromDate, toDate, directionFilter, status, string.Empty, master);
            if (summary.Rows.Count > 0)
            {
                DataRow row = summary.Rows[0];
                incomingTotalCalls = SafeInt(row["IncomingTotalCalls"]);
                incomingAnsweredCalls = SafeInt(row["IncomingAnsweredCalls"]);
                incomingMissedCalls = SafeInt(row["IncomingMissedCalls"]);

                outgoingTotalCalls = SafeInt(row["OutgoingTotalCalls"]);
                outgoingConnectedCalls = SafeInt(row["OutgoingConnectedCalls"]);
                outgoingHangupCalls = SafeInt(row["OutgoingAgentHangupCalls"]);
                outgoingBusyCalls = SafeInt(row["OutgoingUserBusyCalls"]);
                outgoingNotAttendedCalls = SafeInt(row["OutgoingUserNotAttendedCalls"]);
            }

            string incomingDirection = directionFilter == "Outgoing" ? "Incoming-None" : "Incoming";
            string outgoingDirection = directionFilter == "Incoming" ? "Outgoing-None" : "Outgoing";

            DataTable incomingMetricsPdf = incomingDirection == "Incoming-None"
                ? CreateIncomingSummaryTable()
                : callLogsBl.GetAgentMetrics(fromDate, toDate, "Incoming", status, string.Empty, master);
            DataTable outgoingMetricsPdf = outgoingDirection == "Outgoing-None"
                ? CreateOutgoingSummaryTable()
                : callLogsBl.GetAgentMetrics(fromDate, toDate, "Outgoing", status, string.Empty, master);

            DataTable incomingDetailPdf = string.Equals(directionFilter, "Outgoing", StringComparison.OrdinalIgnoreCase)
                ? new DataTable()
                : callLogsBl.GetIncomingDetail(fromDate, toDate, status, string.Empty, master);
            DataTable outgoingDetailPdf = string.Equals(directionFilter, "Incoming", StringComparison.OrdinalIgnoreCase)
                ? new DataTable()
                : callLogsBl.GetOutgoingDetail(fromDate, toDate, status, string.Empty, master);

            if (filterByExtension)
            {
                incomingMetricsPdf = ApplyExtensionFilter(incomingMetricsPdf, selectedExtension);
                outgoingMetricsPdf = ApplyExtensionFilter(outgoingMetricsPdf, selectedExtension);
                incomingDetailPdf = ApplyExtensionFilter(incomingDetailPdf, selectedExtension);
                outgoingDetailPdf = ApplyExtensionFilter(outgoingDetailPdf, selectedExtension);
                ApplyExtensionFilterToKpis(
                    incomingMetricsPdf,
                    outgoingMetricsPdf,
                    incomingDetailPdf,
                    outgoingDetailPdf,
                    ref incomingTotalCalls,
                    ref incomingAnsweredCalls,
                    ref incomingMissedCalls,
                    ref incomingDurationMinutes,
                    ref outgoingTotalCalls,
                    ref outgoingConnectedCalls,
                    ref outgoingHangupCalls,
                    ref outgoingBusyCalls,
                    ref outgoingNotAttendedCalls,
                    ref outgoingDurationMinutes);
            }
            else if (summary.Rows.Count > 0)
            {
                DataRow row = summary.Rows[0];
                long incomingSec = ResolveTotalDurationFromSummaryAndDetail(row, incomingDetailPdf, isIncoming: true);
                long outgoingSec = ResolveTotalDurationFromSummaryAndDetail(row, outgoingDetailPdf, isIncoming: false);
                incomingDurationMinutes = SecondsToMinutes(incomingSec);
                outgoingDurationMinutes = SecondsToMinutes(outgoingSec);
            }

            // KPI section (same as UI top KPIs)
            string kpiAnswerRate = incomingTotalCalls > 0
                ? Math.Round((incomingAnsweredCalls * 100m) / incomingTotalCalls, 0).ToString() + "%"
                : "0%";

            DataTable summaryKpi = new DataTable();
            summaryKpi.Columns.Add("FromDate");
            summaryKpi.Columns.Add("ToDate");
            summaryKpi.Columns.Add("KpiTotalCalls");
            summaryKpi.Columns.Add("KpiAnsweredCalls");
            summaryKpi.Columns.Add("KpiMissedCalls");
            summaryKpi.Columns.Add("KpiAnswerRate");
            summaryKpi.Columns.Add("IncomingTotalCalls");
            summaryKpi.Columns.Add("IncomingAnsweredCalls");
            summaryKpi.Columns.Add("IncomingMissedCalls");
            summaryKpi.Columns.Add("IncomingDurationMinutes");
            summaryKpi.Columns.Add("OutgoingTotalCalls");
            summaryKpi.Columns.Add("OutgoingConnectedCalls");
            summaryKpi.Columns.Add("OutgoingHangupCalls");
            summaryKpi.Columns.Add("OutgoingBusyCalls");
            summaryKpi.Columns.Add("OutgoingNotAttendedCalls");
            summaryKpi.Columns.Add("OutgoingDurationMinutes");
            summaryKpi.Rows.Add(
                fromDate.ToString("dd-MMM-yyyy"),
                toDate.ToString("dd-MMM-yyyy"),
                incomingTotalCalls.ToString(),
                incomingAnsweredCalls.ToString(),
                incomingMissedCalls.ToString(),
                kpiAnswerRate,
                incomingTotalCalls.ToString(),
                incomingAnsweredCalls.ToString(),
                incomingMissedCalls.ToString(),
                incomingDurationMinutes,
                outgoingTotalCalls.ToString(),
                outgoingConnectedCalls.ToString(),
                outgoingHangupCalls.ToString(),
                outgoingBusyCalls.ToString(),
                outgoingNotAttendedCalls.ToString(),
                outgoingDurationMinutes);

            DataTable incomingSummaryView = StripHtmlFromSummary(BuildIncomingSummaryView(incomingMetricsPdf, incomingTotalCalls, incomingAnsweredCalls, incomingMissedCalls, incomingDurationMinutes));
            DataTable outgoingSummaryView = StripHtmlFromSummary(BuildOutgoingSummaryView(outgoingMetricsPdf, outgoingTotalCalls, outgoingConnectedCalls, outgoingHangupCalls, outgoingBusyCalls, outgoingNotAttendedCalls, outgoingDurationMinutes));

            DataTable incomingDetailView = BuildIncomingDetailView(incomingDetailPdf);
            DataTable outgoingDetailView = BuildOutgoingDetailView(outgoingDetailPdf);

            SalonMaster masterPage = this.Master as SalonMaster;
            if (masterPage == null)
            {
                lblPdfSendStatus.Text = "PDF send is unavailable (master page not found).";
                lblPdfSendStatus.CssClass = "text-danger";
                return;
            }

            try
            {
                string result = await masterPage.SendCallLogsDashboardPdfAsync(
                    summaryKpi,
                    incomingSummaryView,
                    outgoingSummaryView,
                    incomingDetailView,
                    outgoingDetailView,
                    fromDate,
                    toDate);
                lblPdfSendStatus.Text = result;
                lblPdfSendStatus.CssClass = GetPdfSendStatusCssClass(result);
            }
            catch (Exception ex)
            {
                lblPdfSendStatus.Text = "PDF send failed: " + ex.Message;
                lblPdfSendStatus.CssClass = "text-danger";
            }
        }

        private static string GetPdfSendStatusCssClass(string result)
        {
            if (string.IsNullOrWhiteSpace(result))
            {
                return string.Empty;
            }
            string r = result.Trim();
            if (r.StartsWith("PDF send Failed", StringComparison.OrdinalIgnoreCase)
                || r.StartsWith("PDF could not", StringComparison.OrdinalIgnoreCase))
            {
                return "text-danger";
            }
            if (r.StartsWith("PDF sent", StringComparison.OrdinalIgnoreCase))
            {
                return "text-success";
            }
            if (r.IndexOf("timed out", StringComparison.OrdinalIgnoreCase) >= 0
                || r.IndexOf("timeout", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "text-warning";
            }
            if (r.IndexOf("Some deliveries failed", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                return "text-warning";
            }
            return "text-success";
        }

        private DataTable StripHtmlFromSummary(DataTable source)
        {
            if (source == null)
            {
                return source;
            }

            DataTable dt = source.Copy();
            foreach (DataRow row in dt.Rows)
            {
                // Make the header row look like the UI card: "AD  Adil  3708...." on left, "7 calls" on right.
                string rowType = dt.Columns.Contains("RowType") ? Convert.ToString(row["RowType"]) : string.Empty;
                if (dt.Columns.Contains("Label"))
                {
                    string label = StripHtml(Convert.ToString(row["Label"]));
                    if (string.Equals(rowType, "Header", StringComparison.OrdinalIgnoreCase))
                    {
                        label = NormalizeCardHeaderLabel(label);
                    }
                    row["Label"] = label;
                }
                if (dt.Columns.Contains("Value"))
                {
                    row["Value"] = StripHtml(Convert.ToString(row["Value"]));
                }
            }
            return dt;
        }

        private string NormalizeCardHeaderLabel(string label)
        {
            // After stripping HTML, header label typically looks like: "ADAdil3708733228"
            // Convert to PDF-friendly: "Adil  3708733228" (no avatar/initials)
            if (string.IsNullOrWhiteSpace(label))
            {
                return label;
            }

            string s = label.Trim();
            if (s.Length <= 4)
            {
                return s;
            }

            // Find first digit index (start of extension)
            int digitIdx = -1;
            for (int i = 0; i < s.Length; i++)
            {
                if (char.IsDigit(s[i]))
                {
                    digitIdx = i;
                    break;
                }
            }

            if (digitIdx <= 0)
            {
                return s;
            }

            string ext = s.Substring(digitIdx).Trim();
            string left = s.Substring(0, digitIdx).Trim();

            string initials = left.Length >= 2 ? left.Substring(0, 2).Trim() : left;
            string name = left.Length > 2 ? left.Substring(2).Trim() : string.Empty;

            // Remove avatar initials in PDF. Keep name + extension only.
            if (string.IsNullOrWhiteSpace(name))
            {
                // If we can't reliably split, fall back to the entire left chunk (minus initials guess) or just extension.
                if (!string.IsNullOrWhiteSpace(initials) && left.Length > initials.Length)
                {
                    name = left.Substring(initials.Length).Trim();
                }
            }

            if (string.IsNullOrWhiteSpace(name))
            {
                return ext;
            }

            return (name + "  " + ext).Trim();
        }

        private string StripHtml(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return input;
            }

            // Preserve intended separators from the GridView HTML (e.g., "<br/>") so PDF text doesn't concatenate.
            string normalized = input
                .Replace("<br/>", " ")
                .Replace("<br />", " ")
                .Replace("<br>", " ")
                .Replace("</br>", " ")
                .Replace("&nbsp;", " ");

            return System.Text.RegularExpressions.Regex.Replace(normalized, "<.*?>", string.Empty)
                .Replace("&nbsp;", " ")
                .Replace("&amp;", "&")
                .Replace("&lt;", "<")
                .Replace("&gt;", ">");
        }

        private void BindMasterDropDown()
        {
            DataTable dt = callLogsBl.GetMasterNumbers();
            DataRow dr = dt.NewRow();
            dr["Id"] = 0;
            dr["MasterNumber"] = "All";
            dt.Rows.InsertAt(dr, 0);
            ddlMaster.DataSource = dt;
            ddlMaster.DataTextField = "MasterNumber";
            ddlMaster.DataValueField = "MasterNumber";
            ddlMaster.DataBind();
            ddlMaster.Items[0].Value = string.Empty;
            ddlMaster.SelectedIndex = 0;
        }

        /// <summary>
        /// Single filter: registered person name plus extension number (same source as CallExtensionMap).
        /// Value is ExtensionNo; filtering uses Pakistan phone normalization so it matches CallLogFact rows.
        /// </summary>
        private void BindPersonExtensionDropDown()
        {
            DataTable dt = callLogsBl.GetActiveExtensions();
            if (!dt.Columns.Contains("PersonExtensionDisplay"))
            {
                dt.Columns.Add("PersonExtensionDisplay", typeof(string));
            }

            foreach (DataRow row in dt.Rows)
            {
                string person = Convert.ToString(row["PersonName"]).Trim();
                string ext = Convert.ToString(row["ExtensionNo"]).Trim();
                row["PersonExtensionDisplay"] = string.IsNullOrWhiteSpace(ext)
                    ? person
                    : (string.IsNullOrWhiteSpace(person) ? ext : person + " — " + ext);
            }

            DataRow dr = dt.NewRow();
            dr["ExtensionNo"] = string.Empty;
            dr["PersonName"] = "All";
            dr["PersonExtensionDisplay"] = "All";
            dt.Rows.InsertAt(dr, 0);

            ddlPersonExtension.DataSource = dt;
            ddlPersonExtension.DataTextField = "PersonExtensionDisplay";
            ddlPersonExtension.DataValueField = "ExtensionNo";
            ddlPersonExtension.DataBind();
        }

        private void BindStatusDropDown()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Status");
            dt.Rows.Add("");
            dt.Rows.Add("Answered");
            dt.Rows.Add("Missed");
            dt.Rows.Add("Busy");
            dt.Rows.Add("Cancelled");
            dt.Rows.Add("Connected");
            dt.Rows.Add("Agent Hang-up");
            dt.Rows.Add("User Busy");
            dt.Rows.Add("User Not Attended");
            dt.Rows.Add("Unknown");

            ddlStatus.DataSource = dt;
            ddlStatus.DataTextField = "Status";
            ddlStatus.DataValueField = "Status";
            ddlStatus.DataBind();
            ddlStatus.Items[0].Text = "All";
        }

        private void BindDashboard()
        {
            DateTime fromDate = DateTime.Parse(txtFromDate.Text + " 00:00:00");
            DateTime toDate = DateTime.Parse(txtToDate.Text + " 23:59:59");
            string directionFilter = ddlDirection.SelectedValue;
            string status = ddlStatus.SelectedValue;
            string selectedExtension = (ddlPersonExtension.SelectedValue ?? string.Empty).Trim();
            bool filterByExtension = !string.IsNullOrWhiteSpace(selectedExtension);
            string master = ddlMaster.SelectedValue;
            int incomingTotalCalls = 0;
            int incomingAnsweredCalls = 0;
            int incomingMissedCalls = 0;
            string incomingDurationMinutes = "0";
            int outgoingTotalCalls = 0;
            int outgoingConnectedCalls = 0;
            int outgoingHangupCalls = 0;
            int outgoingBusyCalls = 0;
            int outgoingNotAttendedCalls = 0;
            string outgoingDurationMinutes = "0";

            DataTable summary = callLogsBl.GetSummary(fromDate, toDate, directionFilter, status, string.Empty, master);
            if (summary.Rows.Count > 0)
            {
                DataRow row = summary.Rows[0];
                incomingTotalCalls = SafeInt(row["IncomingTotalCalls"]);
                incomingAnsweredCalls = SafeInt(row["IncomingAnsweredCalls"]);
                incomingMissedCalls = SafeInt(row["IncomingMissedCalls"]);
                lblIncomingTotal.Text = "Total Calls: " + incomingTotalCalls;
                lblIncomingAnswered.Text = "Ans Calls: " + incomingAnsweredCalls;
                lblIncomingMissed.Text = "Missed Calls: " + incomingMissedCalls;

                outgoingTotalCalls = SafeInt(row["OutgoingTotalCalls"]);
                outgoingConnectedCalls = SafeInt(row["OutgoingConnectedCalls"]);
                outgoingHangupCalls = SafeInt(row["OutgoingAgentHangupCalls"]);
                outgoingBusyCalls = SafeInt(row["OutgoingUserBusyCalls"]);
                outgoingNotAttendedCalls = SafeInt(row["OutgoingUserNotAttendedCalls"]);

                lblOutgoingTotal.Text = "Total Calls: " + outgoingTotalCalls;
                lblOutgoingConnected.Text = "Connected: " + outgoingConnectedCalls;
                lblOutgoingHangup.Text = "Agent Hang-up: " + outgoingHangupCalls;
                lblOutgoingBusy.Text = "User Busy: " + outgoingBusyCalls;
                lblOutgoingNotAttended.Text = "Not Attended: " + outgoingNotAttendedCalls;
            }

            lblKpiTotalCalls.Text = incomingTotalCalls.ToString();
            lblKpiAnsweredCalls.Text = incomingAnsweredCalls.ToString();
            lblKpiMissedCalls.Text = incomingMissedCalls.ToString();
            lblKpiAnswerRate.Text = incomingTotalCalls > 0
                ? Math.Round((incomingAnsweredCalls * 100m) / incomingTotalCalls, 0).ToString() + "%"
                : "0%";

            string incomingDirection = directionFilter == "Outgoing" ? "Incoming-None" : "Incoming";
            string outgoingDirection = directionFilter == "Incoming" ? "Outgoing-None" : "Outgoing";

            DataTable incomingMetrics = incomingDirection == "Incoming-None"
                ? CreateIncomingSummaryTable()
                : callLogsBl.GetAgentMetrics(fromDate, toDate, "Incoming", status, string.Empty, master);
            DataTable outgoingMetrics = outgoingDirection == "Outgoing-None"
                ? CreateOutgoingSummaryTable()
                : callLogsBl.GetAgentMetrics(fromDate, toDate, "Outgoing", status, string.Empty, master);

            // Detail APIs are per-direction; only load the grid that matches the Direction filter (same as summary cards).
            DataTable incomingDetail = string.Equals(directionFilter, "Outgoing", StringComparison.OrdinalIgnoreCase)
                ? new DataTable()
                : callLogsBl.GetIncomingDetail(fromDate, toDate, status, string.Empty, master);
            DataTable outgoingDetail = string.Equals(directionFilter, "Incoming", StringComparison.OrdinalIgnoreCase)
                ? new DataTable()
                : callLogsBl.GetOutgoingDetail(fromDate, toDate, status, string.Empty, master);

            if (filterByExtension)
            {
                incomingMetrics = ApplyExtensionFilter(incomingMetrics, selectedExtension);
                outgoingMetrics = ApplyExtensionFilter(outgoingMetrics, selectedExtension);
                incomingDetail = ApplyExtensionFilter(incomingDetail, selectedExtension);
                outgoingDetail = ApplyExtensionFilter(outgoingDetail, selectedExtension);
                ApplyExtensionFilterToKpis(
                    incomingMetrics,
                    outgoingMetrics,
                    incomingDetail,
                    outgoingDetail,
                    ref incomingTotalCalls,
                    ref incomingAnsweredCalls,
                    ref incomingMissedCalls,
                    ref incomingDurationMinutes,
                    ref outgoingTotalCalls,
                    ref outgoingConnectedCalls,
                    ref outgoingHangupCalls,
                    ref outgoingBusyCalls,
                    ref outgoingNotAttendedCalls,
                    ref outgoingDurationMinutes);
                lblIncomingTotal.Text = "Total Calls: " + incomingTotalCalls;
                lblIncomingAnswered.Text = "Ans Calls: " + incomingAnsweredCalls;
                lblIncomingMissed.Text = "Missed Calls: " + incomingMissedCalls;
                lblIncomingDuration.Text = "Total Call Duration: " + incomingDurationMinutes;
                lblOutgoingTotal.Text = "Total Calls: " + outgoingTotalCalls;
                lblOutgoingConnected.Text = "Connected: " + outgoingConnectedCalls;
                lblOutgoingHangup.Text = "Agent Hang-up: " + outgoingHangupCalls;
                lblOutgoingBusy.Text = "User Busy: " + outgoingBusyCalls;
                lblOutgoingNotAttended.Text = "Not Attended: " + outgoingNotAttendedCalls;
                lblOutgoingDuration.Text = "Total Call Duration: " + outgoingDurationMinutes;
                lblKpiTotalCalls.Text = incomingTotalCalls.ToString();
                lblKpiAnsweredCalls.Text = incomingAnsweredCalls.ToString();
                lblKpiMissedCalls.Text = incomingMissedCalls.ToString();
                lblKpiAnswerRate.Text = incomingTotalCalls > 0
                    ? Math.Round((incomingAnsweredCalls * 100m) / incomingTotalCalls, 0).ToString() + "%"
                    : "0%";
            }
            else if (summary.Rows.Count > 0)
            {
                DataRow row = summary.Rows[0];
                long incomingSec = ResolveTotalDurationFromSummaryAndDetail(row, incomingDetail, isIncoming: true);
                long outgoingSec = ResolveTotalDurationFromSummaryAndDetail(row, outgoingDetail, isIncoming: false);
                incomingDurationMinutes = SecondsToMinutes(incomingSec);
                outgoingDurationMinutes = SecondsToMinutes(outgoingSec);
                lblIncomingDuration.Text = "Total Call Duration: " + incomingDurationMinutes;
                lblOutgoingDuration.Text = "Total Call Duration: " + outgoingDurationMinutes;
            }

            grdIncomingSummary.DataSource = BuildIncomingSummaryView(incomingMetrics, incomingTotalCalls, incomingAnsweredCalls, incomingMissedCalls, incomingDurationMinutes);
            grdIncomingSummary.DataBind();
            grdOutgoingSummary.DataSource = BuildOutgoingSummaryView(
                outgoingMetrics,
                outgoingTotalCalls,
                outgoingConnectedCalls,
                outgoingHangupCalls,
                outgoingBusyCalls,
                outgoingNotAttendedCalls,
                outgoingDurationMinutes);
            grdOutgoingSummary.DataBind();

            grdIncomingDetail.DataSource = BuildIncomingDetailView(incomingDetail);
            grdIncomingDetail.DataBind();

            grdOutgoingDetail.DataSource = BuildOutgoingDetailView(outgoingDetail);
            grdOutgoingDetail.DataBind();
        }

        private int SafeInt(object value)
        {
            if (value == DBNull.Value || value == null)
            {
                return 0;
            }
            int parsed;
            if (int.TryParse(value.ToString(), out parsed))
            {
                return parsed;
            }
            return 0;
        }

        private string SecondsToMinutes(object value)
        {
            long sec = 0;
            if (value != DBNull.Value && value != null)
            {
                long.TryParse(value.ToString(), out sec);
            }
            return Math.Round(sec / 60m, 2).ToString();
        }

        private long GetNumericByColumns(DataRow row, params string[] columnNames)
        {
            foreach (string column in columnNames)
            {
                if (row.Table.Columns.Contains(column))
                {
                    object value = row[column];
                    if (value != DBNull.Value && value != null)
                    {
                        long parsed;
                        if (long.TryParse(value.ToString(), out parsed))
                        {
                            return parsed;
                        }
                    }
                }
            }

            return 0;
        }

        /// <summary>
        /// Prefer totals from sp_CallLogDashboardSummary when present. If the procedure returns 0 (e.g. legacy
        /// talk-only aggregates, or missing columns), sum TotalDurationSec from the detail DataTable (same as the grids)
        /// so ring/handle time for unanswered outgoing calls is included.
        /// </summary>
        private long ResolveTotalDurationFromSummaryAndDetail(DataRow summaryRow, DataTable detail, bool isIncoming)
        {
            long fromSp = GetDurationSecondsFromSummaryRow(summaryRow, isIncoming);
            long fromDetail = SumLongColumn(detail, "TotalDurationSec");
            if (fromSp > 0)
            {
                return fromSp;
            }

            return fromDetail;
        }

        private long GetDurationSecondsFromSummaryRow(DataRow row, bool isIncoming)
        {
            if (isIncoming)
            {
                long incomingDurSec = GetNumericByColumns(row, "IncomingTotalDurationSec");
                if (incomingDurSec == 0)
                {
                    long incomingTalkDuration = GetNumericByColumns(row, "IncomingTalkDurationSec");
                    long totalTalkDuration = GetNumericByColumns(row, "TotalTalkDurationSec");
                    long outgoingTalkDuration = GetNumericByColumns(row, "OutgoingTalkDurationSec");
                    if (incomingTalkDuration == 0 && totalTalkDuration > 0 && outgoingTalkDuration == 0)
                    {
                        incomingTalkDuration = totalTalkDuration;
                    }

                    incomingDurSec = incomingTalkDuration;
                }

                return incomingDurSec;
            }

            long outgoingDurSec = GetNumericByColumns(row, "OutgoingTotalDurationSec");
            if (outgoingDurSec == 0)
            {
                outgoingDurSec = GetNumericByColumns(row, "OutgoingTalkDurationSec");
            }

            return outgoingDurSec;
        }

        private DataTable BuildIncomingSummaryView(DataTable source, int totalCalls, int answeredCalls, int missedCalls, string totalDurationMinutes)
        {
            DataTable dt = CreateIncomingSummaryTable();
            int unassignedMissedCalls = 0;
            foreach (DataRow row in source.Rows)
            {
                string extensionNo = Convert.ToString(row["ExtensionNo"]);
                string person = Convert.ToString(row["ResponsiblePerson"]);
                int perTotal = SafeInt(row["TotalCalls"]);

                // Incoming missed calls can legitimately have no extension/destination.
                // Don't force them into an "Unknown / -" agent card; instead show a dedicated "Unassigned" row.
                string extTrim = (extensionNo ?? string.Empty).Trim();
                string personTrim = (person ?? string.Empty).Trim();
                if ((string.IsNullOrWhiteSpace(extTrim) || extTrim == "-")
                    && (string.IsNullOrWhiteSpace(personTrim) || personTrim.Equals("Unknown", StringComparison.OrdinalIgnoreCase)))
                {
                    unassignedMissedCalls += SafeInt(row["MissedCalls"]);
                    continue;
                }

                dt.Rows.Add("Header", BuildSummaryPersonHtml(person, extensionNo), BuildCallsHtml(perTotal));
                dt.Rows.Add("Metric", "Answer", SafeInt(row["AnsweredCalls"]).ToString());
                dt.Rows.Add("Spacer", string.Empty, string.Empty);
            }

            if (unassignedMissedCalls > 0)
            {
                dt.Rows.Add("Header", BuildSummaryPersonHtml("Unassigned", string.Empty), BuildCallsHtml(unassignedMissedCalls));
                dt.Rows.Add("Metric", "Missed", unassignedMissedCalls.ToString());
                dt.Rows.Add("Spacer", string.Empty, string.Empty);
            }

            // Remove any standalone/stray "Missed = 0" metric rows from the Incoming Calls section
            // (Incoming missed is tracked in totals and in the "Unassigned" bucket when applicable).
            for (int i = dt.Rows.Count - 1; i >= 0; i--)
            {
                DataRow r = dt.Rows[i];
                string rowType = Convert.ToString(r["RowType"]);
                string label = Convert.ToString(r["Label"]);
                string value = Convert.ToString(r["Value"]);
                if (string.Equals(rowType, "Metric", StringComparison.OrdinalIgnoreCase)
                    && string.Equals((label ?? string.Empty).Trim(), "Missed", StringComparison.OrdinalIgnoreCase)
                    && string.Equals((value ?? string.Empty).Trim(), "0", StringComparison.OrdinalIgnoreCase))
                {
                    dt.Rows.RemoveAt(i);
                }
            }

            dt.Rows.Add("Total", "Total Calls", totalCalls.ToString());
            dt.Rows.Add("Total", "Ans Calls", answeredCalls.ToString());
            dt.Rows.Add("Total", "Missed Calls", missedCalls.ToString());
            dt.Rows.Add("Total", "Total Call Duration", totalDurationMinutes);
            return dt;
        }

        private DataTable BuildOutgoingSummaryView(
            DataTable source,
            int totalCalls,
            int connectedCalls,
            int hangupCalls,
            int busyCalls,
            int notAttendedCalls,
            string totalDurationMinutes)
        {
            DataTable dt = CreateOutgoingSummaryTable();
            foreach (DataRow row in source.Rows)
            {
                string extensionNo = Convert.ToString(row["ExtensionNo"]);
                string person = Convert.ToString(row["ResponsiblePerson"]);
                int perTotal = SafeInt(row["TotalCalls"]);
                dt.Rows.Add("Header", BuildSummaryPersonHtml(person, extensionNo), BuildCallsHtml(perTotal));
                dt.Rows.Add("Metric", "Agent Hang up", SafeInt(row["AgentHangupCalls"]).ToString());
                dt.Rows.Add("Metric", "Connected", SafeInt(row["ConnectedCalls"]).ToString());
                dt.Rows.Add("Metric", "User Busy", SafeInt(row["UserBusyCalls"]).ToString());
                dt.Rows.Add("Metric", "User Not Attended", SafeInt(row["UserNotAttendedCalls"]).ToString());
                dt.Rows.Add("Spacer", string.Empty, string.Empty);
            }

            dt.Rows.Add("Total", "Total Calls", totalCalls.ToString());
            dt.Rows.Add("Total", "Connected", connectedCalls.ToString());
            dt.Rows.Add("Total", "Agent Hang up", hangupCalls.ToString());
            dt.Rows.Add("Total", "User Busy", busyCalls.ToString());
            dt.Rows.Add("Total", "User Not Attended", notAttendedCalls.ToString());
            dt.Rows.Add("Total", "Total Call Duration", totalDurationMinutes);
            return dt;
        }

        private DataTable BuildIncomingDetailView(DataTable source)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Date");
            dt.Columns.Add("Time");
            dt.Columns.Add("Customer No");
            dt.Columns.Add("Customer Name");
            dt.Columns.Add("Extension No");
            dt.Columns.Add("Receiver Name");
            dt.Columns.Add("Status");
            dt.Columns.Add("Call Duration in Min");

            foreach (DataRow row in source.Rows)
            {
                DataRow dr = dt.NewRow();
                DateTime eventTime;
                if (DateTime.TryParse(Convert.ToString(row["EventTimeLocal"]), out eventTime))
                {
                    dr["Date"] = eventTime.ToString("dd/MM/yyyy");
                    dr["Time"] = eventTime.ToString("dd MMMM, yyyy hh:mm:ss tt");
                }
                dr["Customer No"] = Convert.ToString(row["CustomerNumber"]);
                dr["Customer Name"] = Convert.ToString(row["CustomerName"]);
                dr["Extension No"] = Convert.ToString(row["ExtensionNo"]);
                dr["Receiver Name"] = Convert.ToString(row["ResponsiblePerson"]);
                dr["Status"] = Convert.ToString(row["NormalizedStatus"]);
                dr["Call Duration in Min"] = SecondsToMinutes(row["TotalDurationSec"]);
                dt.Rows.Add(dr);
            }

            return dt;
        }

        private DataTable BuildOutgoingDetailView(DataTable source)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Date");
            dt.Columns.Add("Time");
            dt.Columns.Add("Customer No");
            dt.Columns.Add("Customer Name");
            dt.Columns.Add("Extension No");
            dt.Columns.Add("Caller Name");
            dt.Columns.Add("Status");
            dt.Columns.Add("Call Duration in Min");

            foreach (DataRow row in source.Rows)
            {
                DataRow dr = dt.NewRow();
                DateTime eventTime;
                if (DateTime.TryParse(Convert.ToString(row["EventTimeLocal"]), out eventTime))
                {
                    dr["Date"] = eventTime.ToString("dd/MM/yyyy");
                    dr["Time"] = eventTime.ToString("dd MMMM, yyyy hh:mm:ss tt");
                }
                dr["Customer No"] = Convert.ToString(row["CustomerNumber"]);
                dr["Customer Name"] = Convert.ToString(row["CustomerName"]);
                dr["Extension No"] = Convert.ToString(row["ExtensionNo"]);
                dr["Caller Name"] = Convert.ToString(row["ResponsiblePerson"]);
                dr["Status"] = Convert.ToString(row["NormalizedStatus"]);
                dr["Call Duration in Min"] = SecondsToMinutes(row["TotalDurationSec"]);
                dt.Rows.Add(dr);
            }

            return dt;
        }

        private DataTable CreateIncomingSummaryTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("RowType");
            dt.Columns.Add("Label");
            dt.Columns.Add("Value");
            return dt;
        }

        private DataTable CreateOutgoingSummaryTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("RowType");
            dt.Columns.Add("Label");
            dt.Columns.Add("Value");
            return dt;
        }

        protected void grdIncomingSummary_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            if (e.Row.RowType != System.Web.UI.WebControls.DataControlRowType.DataRow)
            {
                return;
            }

            string rowType = DataBinder.Eval(e.Row.DataItem, "RowType") as string ?? string.Empty;
            ApplySummaryRowStyle(e.Row, rowType);
        }

        protected void grdOutgoingSummary_RowDataBound(object sender, System.Web.UI.WebControls.GridViewRowEventArgs e)
        {
            if (e.Row.RowType != System.Web.UI.WebControls.DataControlRowType.DataRow)
            {
                return;
            }

            string rowType = DataBinder.Eval(e.Row.DataItem, "RowType") as string ?? string.Empty;
            ApplySummaryRowStyle(e.Row, rowType);
        }

        private void ApplySummaryRowStyle(System.Web.UI.WebControls.GridViewRow row, string rowType)
        {
            if (string.Equals(rowType, "Header", StringComparison.OrdinalIgnoreCase))
            {
                row.CssClass = "summary-card-head";
                return;
            }

            if (string.Equals(rowType, "Metric", StringComparison.OrdinalIgnoreCase))
            {
                row.CssClass = "summary-card-metric";
                return;
            }

            if (string.Equals(rowType, "Spacer", StringComparison.OrdinalIgnoreCase))
            {
                row.CssClass = "summary-row-spacer";
                return;
            }

            if (string.Equals(rowType, "Total", StringComparison.OrdinalIgnoreCase))
            {
                row.CssClass = "summary-total-row";
            }
        }

        private string BuildSummaryPersonHtml(string person, string extensionNo)
        {
            string personText = string.IsNullOrWhiteSpace(person) ? "Unknown" : person.Trim();
            string extensionText = string.IsNullOrWhiteSpace(extensionNo) ? "-" : extensionNo.Trim();
            string initials = GetInitials(personText);

            string personHtml = HttpUtility.HtmlEncode(personText);
            string extensionHtml = HttpUtility.HtmlEncode(extensionText);
            string initialsHtml = HttpUtility.HtmlEncode(initials);

            string extensionHtmlBlock = extensionText == "-"
                ? string.Empty
                : string.Format("<span class='summary-ext'>{0}</span>", extensionHtml);

            return string.Format(
                "<span class='summary-person-chip'><span class='summary-avatar'>{0}</span>{1}{2}</span>",
                initialsHtml,
                personHtml,
                extensionHtmlBlock);
        }

        private string BuildCallsHtml(int totalCalls)
        {
            return string.Format("<span class='summary-calls'>{0} calls</span>", totalCalls);
        }

        private string GetInitials(string person)
        {
            if (string.IsNullOrWhiteSpace(person))
            {
                return "UN";
            }

            string[] parts = person.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 1)
            {
                return parts[0].Length >= 2 ? parts[0].Substring(0, 2).ToUpperInvariant() : parts[0].ToUpperInvariant();
            }

            return (parts[0][0].ToString() + parts[1][0].ToString()).ToUpperInvariant();
        }

        private DataTable ApplyExtensionFilter(DataTable source, string selectedExtension)
        {
            if (source == null || source.Rows.Count == 0 || string.IsNullOrWhiteSpace(selectedExtension))
            {
                return source;
            }

            if (!source.Columns.Contains("ExtensionNo"))
            {
                return source;
            }

            DataTable result = source.Clone();
            foreach (DataRow row in source.Rows)
            {
                if (ExtensionNumbersMatch(Convert.ToString(row["ExtensionNo"]), selectedExtension))
                {
                    result.ImportRow(row);
                }
            }

            return result;
        }

        private static bool ExtensionNumbersMatch(string storedExtension, string selectedExtension)
        {
            if (string.IsNullOrWhiteSpace(selectedExtension))
            {
                return true;
            }

            HashSet<string> a = new HashSet<string>(GetDashboardPhoneLookupKeys(storedExtension), StringComparer.OrdinalIgnoreCase);
            HashSet<string> b = new HashSet<string>(GetDashboardPhoneLookupKeys(selectedExtension), StringComparer.OrdinalIgnoreCase);
            a.RemoveWhere(string.IsNullOrWhiteSpace);
            b.RemoveWhere(string.IsNullOrWhiteSpace);
            return a.Any(x => b.Contains(x));
        }

        /// <summary>Same normalization rules as Call Log upload (Pakistan MSISDN variants).</summary>
        private static IEnumerable<string> GetDashboardPhoneLookupKeys(string value)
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

            if (digits.Length == 11 && digits[0] == '0' && digits[1] == '3')
            {
                string national10 = digits.Substring(1);
                yield return national10;
                yield return "+92" + national10;
                yield return "92" + national10;
            }
            else if (digits.Length == 10 && digits[0] == '3')
            {
                yield return "+92" + digits;
                yield return "92" + digits;
                yield return "0" + digits;
            }
            else if (digits.Length == 12 && digits.StartsWith("92", StringComparison.Ordinal) && digits[2] == '3')
            {
                string national10 = digits.Substring(2);
                yield return national10;
                yield return "+92" + national10;
                yield return "0" + national10;
            }
        }

        private void ApplyExtensionFilterToKpis(
            DataTable incomingMetrics,
            DataTable outgoingMetrics,
            DataTable incomingDetail,
            DataTable outgoingDetail,
            ref int incomingTotalCalls,
            ref int incomingAnsweredCalls,
            ref int incomingMissedCalls,
            ref string incomingDurationMinutes,
            ref int outgoingTotalCalls,
            ref int outgoingConnectedCalls,
            ref int outgoingHangupCalls,
            ref int outgoingBusyCalls,
            ref int outgoingNotAttendedCalls,
            ref string outgoingDurationMinutes)
        {
            incomingTotalCalls = 0;
            incomingAnsweredCalls = 0;
            incomingMissedCalls = 0;
            outgoingTotalCalls = 0;
            outgoingConnectedCalls = 0;
            outgoingHangupCalls = 0;
            outgoingBusyCalls = 0;
            outgoingNotAttendedCalls = 0;

            if (incomingMetrics != null)
            {
                foreach (DataRow r in incomingMetrics.Rows)
                {
                    incomingTotalCalls += SafeInt(r["TotalCalls"]);
                    incomingAnsweredCalls += SafeInt(r["AnsweredCalls"]);
                    incomingMissedCalls += SafeInt(r["MissedCalls"]);
                }
            }

            if (outgoingMetrics != null)
            {
                foreach (DataRow r in outgoingMetrics.Rows)
                {
                    outgoingTotalCalls += SafeInt(r["TotalCalls"]);
                    outgoingConnectedCalls += SafeInt(r["ConnectedCalls"]);
                    outgoingHangupCalls += SafeInt(r["AgentHangupCalls"]);
                    outgoingBusyCalls += SafeInt(r["UserBusyCalls"]);
                    outgoingNotAttendedCalls += SafeInt(r["UserNotAttendedCalls"]);
                }
            }

            long incomingDurSec = SumLongColumn(incomingDetail, "TotalDurationSec");
            long outgoingDurSec = SumLongColumn(outgoingDetail, "TotalDurationSec");
            incomingDurationMinutes = SecondsToMinutes(incomingDurSec);
            outgoingDurationMinutes = SecondsToMinutes(outgoingDurSec);
        }

        private static long SumLongColumn(DataTable dt, string columnName)
        {
            if (dt == null || !dt.Columns.Contains(columnName))
            {
                return 0;
            }

            long sum = 0;
            foreach (DataRow r in dt.Rows)
            {
                object v = r[columnName];
                if (v != null && v != DBNull.Value)
                {
                    long n;
                    if (long.TryParse(v.ToString(), out n))
                    {
                        sum += n;
                    }
                }
            }

            return sum;
        }
    }
}
