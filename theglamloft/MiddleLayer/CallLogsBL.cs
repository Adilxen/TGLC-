using System;
using System.Data;
using DataAccessLayer;

namespace MiddleLayer
{
    public class CallLogsBL
    {
        private readonly CallLogsDAL dal = new CallLogsDAL();

        public DataTable GetCallMasterNumber() => dal.GetCallMasterNumber();
        public void CreateCallMasterNumber(string masterNumber, int userId) => dal.CreateCallMasterNumber(masterNumber, userId);
        public void UpdateCallMasterNumber(int id, string masterNumber, int userId) => dal.UpdateCallMasterNumber(id, masterNumber, userId);
        public void DeleteCallMasterNumber(int id, int userId) => dal.DeleteCallMasterNumber(id, userId);

        // Backward compatible wrappers for existing callers.
        public DataTable GetMasterNumbers() => dal.GetMasterNumbers();
        public void SaveMasterNumber(int id, string masterNumber, bool active, int userId) => dal.SaveMasterNumber(id, masterNumber, active, userId);

        public DataTable GetCallExtensionMap() => dal.GetCallExtensionMap();
        public DataTable GetExtensionResponsiblePersons() => dal.GetExtensionResponsiblePersons();
        public void CreateCallExtensionMap(string extensionNo, string personName, int masterNumberId, int userId) =>
            dal.CreateCallExtensionMap(extensionNo, personName, masterNumberId, userId);
        public void UpdateCallExtensionMap(int id, string extensionNo, string personName, int masterNumberId, int userId) =>
            dal.UpdateCallExtensionMap(id, extensionNo, personName, masterNumberId, userId);
        public void DeleteCallExtensionMap(int id, int userId) => dal.DeleteCallExtensionMap(id, userId);
        public DataTable GetExtensions() => dal.GetExtensions();
        public DataTable GetActiveExtensions() => dal.GetActiveExtensions();
        public void SaveExtension(int id, string extensionNo, string personName, int masterNumberId, bool active, int userId) =>
            dal.SaveExtension(id, extensionNo, personName, masterNumberId, active, userId);

        public DataTable GetCallStakeholder() => dal.GetCallStakeholder();
        public void CreateCallStakeholder(string personName, string phoneNumber, int userId) =>
            dal.CreateCallStakeholder(personName, phoneNumber, userId);
        public void UpdateCallStakeholder(int id, string personName, string phoneNumber, int userId) =>
            dal.UpdateCallStakeholder(id, personName, phoneNumber, userId);
        public void DeleteCallStakeholder(int id, int userId) => dal.DeleteCallStakeholder(id, userId);
        public DataTable GetStakeholders() => dal.GetStakeholders();
        public void SaveStakeholder(int id, string personName, string phoneNumber, bool active, int userId) =>
            dal.SaveStakeholder(id, personName, phoneNumber, active, userId);

        public DataTable GetHeaderAliases(string direction) => dal.GetHeaderAliases(direction);
        public DataTable GetStatusMappings(string direction) => dal.GetStatusMappings(direction);

        public int CreateUploadBatch(string direction, string fileName, int userId) => dal.CreateUploadBatch(direction, fileName, userId);
        public void CompleteUploadBatch(int batchId, int totalRows, int acceptedRows, int rejectedRows) =>
            dal.CompleteUploadBatch(batchId, totalRows, acceptedRows, rejectedRows);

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
            return dal.InsertCallLogFact(
                batchId, direction, eventTimeUtc, eventTimeLocal, callerNumber, customerNumber, customerName, masterNumber,
                extensionNo, responsiblePerson, prefix, rawStatus, normalizedStatus, agentDurationSec, totalDurationSec,
                talkDurationSec, recordingUrl, isUnmappedExtension, isUnknownMaster, dedupeHash);
        }

        public void InsertReject(int batchId, string direction, int rowNumber, string rawData, string reason) =>
            dal.InsertReject(batchId, direction, rowNumber, rawData, reason);

        public DataTable GetSummary(DateTime fromDate, DateTime toDate, string direction, string status, string extensionNo, string masterNumber) =>
            dal.GetSummary(fromDate, toDate, direction, status, extensionNo, masterNumber);

        public DataTable GetAgentMetrics(DateTime fromDate, DateTime toDate, string direction, string status, string extensionNo, string masterNumber) =>
            dal.GetAgentMetrics(fromDate, toDate, direction, status, extensionNo, masterNumber);

        public DataTable GetIncomingDetail(DateTime fromDate, DateTime toDate, string status, string extensionNo, string masterNumber) =>
            dal.GetIncomingDetail(fromDate, toDate, status, extensionNo, masterNumber);

        public DataTable GetOutgoingDetail(DateTime fromDate, DateTime toDate, string status, string extensionNo, string masterNumber) =>
            dal.GetOutgoingDetail(fromDate, toDate, status, extensionNo, masterNumber);

        public DataTable GetDailySummary(DateTime summaryDate) => dal.GetDailySummary(summaryDate);
        public bool ShouldRunDailyAutomation(string processName, DateTime runDate) => dal.ShouldRunDailyAutomation(processName, runDate);
        public void InsertWhatsAppDispatchLog(DateTime summaryDate, string recipientName, string phoneNumber, string messageBody, bool isSuccess, string responseText) =>
            dal.InsertWhatsAppDispatchLog(summaryDate, recipientName, phoneNumber, messageBody, isSuccess, responseText);
    }
}
