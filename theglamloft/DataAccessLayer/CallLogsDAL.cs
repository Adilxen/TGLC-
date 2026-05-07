using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class CallLogsDAL
    {
        private readonly string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        private int GetCallLogsCommandTimeoutSeconds()
        {
            int seconds;
            if (int.TryParse(ConfigurationManager.AppSettings["CallLogsSqlCommandTimeoutSeconds"], out seconds) && seconds > 0)
            {
                return seconds;
            }
            return 180;
        }

        public DataTable GetCallMasterNumber()
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("getCallMasterNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
        }

        public void CreateCallMasterNumber(string masterNumber, int userId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("CreateCallMasterNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@MasterNumber", masterNumber);
                cmd.Parameters.AddWithValue("@UserId", userId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateCallMasterNumber(int id, string masterNumber, int userId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("updateCallMasterNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@MasterNumber", masterNumber);
                cmd.Parameters.AddWithValue("@UserId", userId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteCallMasterNumber(int id, int userId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("deleteCallMasterNumber", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@UserId", userId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Backward compatible wrappers for existing callers.
        public DataTable GetMasterNumbers() => GetCallMasterNumber();

        public void SaveMasterNumber(int id, string masterNumber, bool active, int userId)
        {
            if (id <= 0)
            {
                CreateCallMasterNumber(masterNumber, userId);
                return;
            }

            UpdateCallMasterNumber(id, masterNumber, userId);
        }

        public DataTable GetCallExtensionMap()
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("getCallExtensionMap", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
        }

        public DataTable GetExtensionResponsiblePersons()
        {
            const string query = @"SELECT DISTINCT U.User_Name
                                   FROM Users U
                                   INNER JOIN UserRoles UR ON UR.User_Id = U.User_Id
                                   WHERE UR.Role_Id = 1012
                                     AND U.Active = 1
                                     AND UR.Active = 1
                                     AND ISNULL(LTRIM(RTRIM(U.User_Name)), '') <> ''
                                   ORDER BY U.User_Name";
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
        }

        public DataTable GetActiveExtensions()
        {
            const string query = @"SELECT ExtensionNo, PersonName FROM dbo.CallExtensionMap WHERE Active = 1";
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
        }

        public void CreateCallExtensionMap(string extensionNo, string personName, int masterNumberId, int userId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("CreateCallExtensionMap", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ExtensionNo", extensionNo);
                cmd.Parameters.AddWithValue("@PersonName", personName);
                cmd.Parameters.AddWithValue("@MasterNumberId", masterNumberId);
                cmd.Parameters.AddWithValue("@UserId", userId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateCallExtensionMap(int id, string extensionNo, string personName, int masterNumberId, int userId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("updateCallExtensionMap", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@ExtensionNo", extensionNo);
                cmd.Parameters.AddWithValue("@PersonName", personName);
                cmd.Parameters.AddWithValue("@MasterNumberId", masterNumberId);
                cmd.Parameters.AddWithValue("@UserId", userId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteCallExtensionMap(int id, int userId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("deleteCallExtensionMap", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@UserId", userId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Backward compatible wrappers for existing callers.
        public DataTable GetExtensions() => GetCallExtensionMap();

        public void SaveExtension(int id, string extensionNo, string personName, int masterNumberId, bool active, int userId)
        {
            if (id <= 0)
            {
                CreateCallExtensionMap(extensionNo, personName, masterNumberId, userId);
                return;
            }

            UpdateCallExtensionMap(id, extensionNo, personName, masterNumberId, userId);
        }

        public DataTable GetCallStakeholder()
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("getCallStakeholder", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
        }

        public void CreateCallStakeholder(string personName, string phoneNumber, int userId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("CreateCallStakeholder", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@PersonName", personName);
                cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                cmd.Parameters.AddWithValue("@UserId", userId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateCallStakeholder(int id, string personName, string phoneNumber, int userId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("updateCallStakeholder", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@PersonName", personName);
                cmd.Parameters.AddWithValue("@PhoneNumber", phoneNumber);
                cmd.Parameters.AddWithValue("@UserId", userId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteCallStakeholder(int id, int userId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("deleteCallStakeholder", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@UserId", userId);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Backward compatible wrappers for existing callers.
        public DataTable GetStakeholders() => GetCallStakeholder();

        public void SaveStakeholder(int id, string personName, string phoneNumber, bool active, int userId)
        {
            if (id <= 0)
            {
                CreateCallStakeholder(personName, phoneNumber, userId);
                return;
            }

            UpdateCallStakeholder(id, personName, phoneNumber, userId);
        }

        public DataTable GetHeaderAliases(string direction)
        {
            const string query = @"SELECT Direction, LogicalField, AliasName, IsRequired
                                   FROM dbo.CallHeaderAlias
                                   WHERE Active = 1
                                     AND (Direction = 'Both' OR Direction = @Direction)
                                   ORDER BY LogicalField, AliasName";
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Direction", direction);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
        }

        public DataTable GetStatusMappings(string direction)
        {
            const string query = @"SELECT Direction, RawStatus, NormalizedStatus
                                   FROM dbo.CallStatusMapping
                                   WHERE Active = 1 AND Direction = @Direction";
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@Direction", direction);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
        }

        public int CreateUploadBatch(string direction, string fileName, int userId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("sp_CallUploadBatch_Create", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Direction", direction);
                cmd.Parameters.AddWithValue("@FileName", fileName);
                cmd.Parameters.AddWithValue("@UserId", userId);
                con.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        public void CompleteUploadBatch(int batchId, int totalRows, int acceptedRows, int rejectedRows)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("sp_CallUploadBatch_Complete", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BatchId", batchId);
                cmd.Parameters.AddWithValue("@TotalRows", totalRows);
                cmd.Parameters.AddWithValue("@AcceptedRows", acceptedRows);
                cmd.Parameters.AddWithValue("@RejectedRows", rejectedRows);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public string InsertCallLogFact(
            int batchId,
            string direction,
            DateTime eventTimeUtc,
            DateTime eventTimeLocal,
            string callerNumber,
            string customerNumber,
            string customerName,
            string masterNumber,
            string extensionNo,
            string responsiblePerson,
            string prefix,
            string rawStatus,
            string normalizedStatus,
            int agentDurationSec,
            int totalDurationSec,
            int talkDurationSec,
            string recordingUrl,
            bool isUnmappedExtension,
            bool isUnknownMaster,
            string dedupeHash)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("sp_CallLogFact_Insert", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UploadBatchId", batchId);
                cmd.Parameters.AddWithValue("@Direction", direction);
                cmd.Parameters.AddWithValue("@EventTimeUtc", eventTimeUtc);
                cmd.Parameters.AddWithValue("@EventTimeLocal", eventTimeLocal);
                cmd.Parameters.AddWithValue("@CallerNumber", callerNumber);
                cmd.Parameters.AddWithValue("@CustomerNumber", (object)customerNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CustomerName", (object)customerName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MasterNumber", (object)masterNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ExtensionNo", (object)extensionNo ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@ResponsiblePerson", (object)responsiblePerson ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PrefixValue", (object)prefix ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RawStatus", rawStatus);
                cmd.Parameters.AddWithValue("@NormalizedStatus", normalizedStatus);
                cmd.Parameters.AddWithValue("@AgentDurationSec", agentDurationSec);
                cmd.Parameters.AddWithValue("@TotalDurationSec", totalDurationSec);
                cmd.Parameters.AddWithValue("@TalkDurationSec", talkDurationSec);
                cmd.Parameters.AddWithValue("@RecordingUrl", (object)recordingUrl ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsUnmappedExtension", isUnmappedExtension);
                cmd.Parameters.AddWithValue("@IsUnknownMaster", isUnknownMaster);
                cmd.Parameters.AddWithValue("@DedupeHash", dedupeHash);
                con.Open();
                return Convert.ToString(cmd.ExecuteScalar());
            }
        }

        public void InsertReject(int batchId, string direction, int rowNumber, string rawData, string reason)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("sp_CallLogReject_Insert", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@UploadBatchId", batchId);
                cmd.Parameters.AddWithValue("@Direction", direction);
                cmd.Parameters.AddWithValue("@RowNumber", rowNumber);
                cmd.Parameters.AddWithValue("@RawData", (object)rawData ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@RejectReason", reason);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetSummary(DateTime fromDate, DateTime toDate, string direction, string status, string extensionNo, string masterNumber)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("sp_CallLogDashboardSummary", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = GetCallLogsCommandTimeoutSeconds();
                cmd.Parameters.AddWithValue("@StartDate", fromDate);
                cmd.Parameters.AddWithValue("@EndDate", toDate);
                cmd.Parameters.AddWithValue("@Direction", direction);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@ExtensionNo", extensionNo);
                cmd.Parameters.AddWithValue("@MasterNumber", masterNumber);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
        }

        public DataTable GetAgentMetrics(DateTime fromDate, DateTime toDate, string direction, string status, string extensionNo, string masterNumber)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("sp_CallLogDashboardAgentMetrics", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = GetCallLogsCommandTimeoutSeconds();
                cmd.Parameters.AddWithValue("@StartDate", fromDate);
                cmd.Parameters.AddWithValue("@EndDate", toDate);
                cmd.Parameters.AddWithValue("@Direction", direction);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@ExtensionNo", extensionNo);
                cmd.Parameters.AddWithValue("@MasterNumber", masterNumber);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
        }

        public DataTable GetIncomingDetail(DateTime fromDate, DateTime toDate, string status, string extensionNo, string masterNumber)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("sp_CallLogDashboardIncomingDetail", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = GetCallLogsCommandTimeoutSeconds();
                cmd.Parameters.AddWithValue("@StartDate", fromDate);
                cmd.Parameters.AddWithValue("@EndDate", toDate);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@ExtensionNo", extensionNo);
                cmd.Parameters.AddWithValue("@MasterNumber", masterNumber);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
        }

        public DataTable GetOutgoingDetail(DateTime fromDate, DateTime toDate, string status, string extensionNo, string masterNumber)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("sp_CallLogDashboardOutgoingDetail", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = GetCallLogsCommandTimeoutSeconds();
                cmd.Parameters.AddWithValue("@StartDate", fromDate);
                cmd.Parameters.AddWithValue("@EndDate", toDate);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@ExtensionNo", extensionNo);
                cmd.Parameters.AddWithValue("@MasterNumber", masterNumber);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
        }

        public DataTable GetDailySummary(DateTime summaryDate)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("sp_CallLogDailySummary", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = GetCallLogsCommandTimeoutSeconds();
                cmd.Parameters.AddWithValue("@SummaryDate", summaryDate.Date);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
        }

        public bool ShouldRunDailyAutomation(string processName, DateTime runDate)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("sp_CallAutomation_ShouldRunDaily", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProcessName", processName);
                cmd.Parameters.AddWithValue("@RunDate", runDate.Date);
                con.Open();
                object result = cmd.ExecuteScalar();
                return result != null && result != DBNull.Value && Convert.ToBoolean(result);
            }
        }

        public void InsertWhatsAppDispatchLog(DateTime summaryDate, string recipientName, string phoneNumber, string messageBody, bool isSuccess, string responseText)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("sp_CallWhatsAppDispatchLog_Insert", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SummaryDate", summaryDate.Date);
                cmd.Parameters.AddWithValue("@RecipientName", (object)recipientName ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PhoneNumber", (object)phoneNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MessageBody", (object)messageBody ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsSuccess", isSuccess);
                cmd.Parameters.AddWithValue("@ResponseText", (object)responseText ?? DBNull.Value);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
