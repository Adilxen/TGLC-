using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;

namespace DataAccessLayer
{
    public class ExecutiveCustomerDAL
    {
        private readonly string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        /// <summary>
        /// ExecutiveQrMaster.GeneratedAt / batch GeneratedAt are stored as UTC.
        /// Report filters use Pakistan calendar dates from the UI; map those to UTC bounds for SQL.
        /// </summary>
        private static void MapPakistanDateFilterToUtc(
            DateTime? generatedFromDate,
            DateTime? generatedToDate,
            out object fromUtcArg,
            out object toExclUtcArg)
        {
            fromUtcArg = DBNull.Value;
            toExclUtcArg = DBNull.Value;
            if (!generatedFromDate.HasValue && !generatedToDate.HasValue)
                return;

            TimeZoneInfo pkt = TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time");
            if (generatedFromDate.HasValue)
            {
                DateTime d = DateTime.SpecifyKind(generatedFromDate.Value.Date, DateTimeKind.Unspecified);
                fromUtcArg = TimeZoneInfo.ConvertTimeToUtc(d, pkt);
            }
            if (generatedToDate.HasValue)
            {
                DateTime endExclusive = DateTime.SpecifyKind(generatedToDate.Value.Date.AddDays(1), DateTimeKind.Unspecified);
                toExclUtcArg = TimeZoneInfo.ConvertTimeToUtc(endExclusive, pkt);
            }
        }

        public DataTable GetCustomerCategory()
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("SELECT CustomerCategoryId, CategoryName FROM dbo.CustomerCategory WHERE IsActive = 1 ORDER BY CategoryName", con))
            {
                cmd.CommandType = CommandType.Text;
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        /// <summary>
        /// Unused QRs from the pool available to <paramref name="branchId"/> (batch BranchId matches, or legacy batch with NULL BranchId).
        /// Pass 0 or negative to include all branches (e.g. super-admin).
        /// </summary>
        public DataTable GetUnusedExecutiveQrs(int branchId, int topN = 500)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP (@topN)
    q.QrId,
    q.QrCode
FROM dbo.ExecutiveQrMaster q
INNER JOIN dbo.ExecutiveQrGenerationBatch b ON b.BatchId = q.GeneratedBatchId
WHERE q.QrStatus = 'Unused'
  AND q.IsActive = 1
  AND (@BranchId IS NULL OR @BranchId <= 0 OR b.BranchId IS NULL OR b.BranchId = @BranchId)
ORDER BY q.QrId ASC;", con))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@topN", topN);
                cmd.Parameters.AddWithValue("@BranchId", branchId);
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public DataTable AssignQrToCustomer(int customerId, long qrId, int changedBy)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("dbo.Executive_AssignQrToCustomer", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@QrId", qrId);
                cmd.Parameters.AddWithValue("@ChangedBy", changedBy);
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public DataTable GetExecutiveByQr(string qrCode, int branchId, DateTime asOfDate)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("dbo.Executive_GetExecutiveByQr", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@QrCode", qrCode);
                cmd.Parameters.AddWithValue("@BranchId", branchId);
                cmd.Parameters.AddWithValue("@AsOfDate", asOfDate);
                Debug.WriteLine(
                    $"[Executive_GetExecutiveByQr] params => QrCode='{qrCode}', BranchId={branchId}, AsOfDate={asOfDate:yyyy-MM-dd HH:mm:ss}");
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                Debug.WriteLine($"[Executive_GetExecutiveByQr] result rows => {dt.Rows.Count}");
                if (dt.Rows.Count > 0 && dt.Columns.Contains("IsMonthlyEligible"))
                {
                    Debug.WriteLine($"[Executive_GetExecutiveByQr] IsMonthlyEligible => {Convert.ToString(dt.Rows[0]["IsMonthlyEligible"])}");
                }
                return dt;
            }
        }

        public DataTable GetExecutiveHistory12Months(int customerId, int branchId, DateTime asOfDate)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("dbo.Executive_GetInvoiceHistory12Months", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@BranchId", branchId);
                cmd.Parameters.AddWithValue("@AsOfDate", asOfDate);
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public DataTable GetInvoiceDetail(int serviceSaleId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("dbo.Executive_GetInvoiceDetail", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ServiceSaleId", serviceSaleId);
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        /// <summary>Header row for executive invoice modal (master + branch name).</summary>
        public DataTable GetInvoiceMasterSnapshot(int serviceSaleId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP (1)
    m.Service_No,
    m.Sale_Date,
    m.Total_Amount,
    m.Receive_Amount,
    Branch_Name = br.Branch_Name
FROM dbo.ServiceSale_Master m WITH (NOLOCK)
LEFT JOIN dbo.Branch br WITH (NOLOCK) ON br.Id = m.Branch
WHERE m.Service_Id = @id
  AND (m.Active = 1 OR m.Active IS NULL);", con))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@id", serviceSaleId);
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public DataTable GenerateQrBatch(int quantity, int branchId, int generatedBy)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("dbo.Executive_GenerateQrBatch", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 120;
                cmd.Parameters.AddWithValue("@Quantity", quantity);
                cmd.Parameters.AddWithValue("@BranchId", branchId);
                cmd.Parameters.AddWithValue("@GeneratedBy", generatedBy);
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public DataTable GetQrBatchQrs(long batchId, string qrStatus)
        {
            object statusArg = DBNull.Value;
            if (!string.IsNullOrWhiteSpace(qrStatus))
            {
                string s = qrStatus.Trim();
                switch (s)
                {
                    case "Unused":
                    case "Assigned":
                    case "Blocked":
                    case "Lost":
                    case "Expired":
                        statusArg = s;
                        break;
                }
            }

            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("dbo.Executive_GetQrBatchQrs", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BatchId", batchId);
                cmd.Parameters.AddWithValue("@QrStatus", statusArg);
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public DataTable GetExecutiveQrsByGeneratedDateRange(DateTime generatedFrom, DateTime generatedTo, string qrStatus, int branchId = 0)
        {
            return GetExecutiveQrsForReport(null, generatedFrom.Date, generatedTo.Date, qrStatus, 10000, branchId);
        }

        public DataTable GetQrStatusSummary(long? batchId, DateTime? generatedFromDate, DateTime? generatedToDate, int branchId = 0)
        {
            object batchArg = batchId.HasValue && batchId.Value > 0 ? (object)batchId.Value : DBNull.Value;
            MapPakistanDateFilterToUtc(generatedFromDate, generatedToDate, out object fromArg, out object toExclArg);

            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT q.QrStatus, COUNT(*) AS StatusCount
FROM dbo.ExecutiveQrMaster q
INNER JOIN dbo.ExecutiveQrGenerationBatch b ON b.BatchId = q.GeneratedBatchId
WHERE (@BatchId IS NULL OR q.GeneratedBatchId = @BatchId)
  AND (@From IS NULL OR q.GeneratedAt >= @From)
  AND (@ToExcl IS NULL OR q.GeneratedAt < @ToExcl)
  AND (@BranchId IS NULL OR @BranchId <= 0 OR b.BranchId IS NULL OR b.BranchId = @BranchId)
GROUP BY q.QrStatus
ORDER BY q.QrStatus;", con))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.Add("@BatchId", SqlDbType.BigInt).Value = batchArg;
                cmd.Parameters.Add("@From", SqlDbType.DateTime2).Value = fromArg;
                cmd.Parameters.Add("@ToExcl", SqlDbType.DateTime2).Value = toExclArg;
                cmd.Parameters.Add("@BranchId", SqlDbType.Int).Value = branchId;
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public DataTable GetExecutiveQrsForReport(long? batchId, DateTime? generatedFromDate, DateTime? generatedToDate, string qrStatus = null, int maxRows = 10000, int branchId = 0)
        {
            if (maxRows < 1) maxRows = 10000;
            if (maxRows > 50000) maxRows = 50000;

            object statusArg = DBNull.Value;
            if (!string.IsNullOrWhiteSpace(qrStatus))
            {
                string s = qrStatus.Trim();
                switch (s)
                {
                    case "Unused":
                    case "Assigned":
                    case "Blocked":
                    case "Lost":
                    case "Expired":
                        statusArg = s;
                        break;
                }
            }

            object batchArg = batchId.HasValue && batchId.Value > 0 ? (object)batchId.Value : DBNull.Value;
            MapPakistanDateFilterToUtc(generatedFromDate, generatedToDate, out object fromArg, out object toExclArg);

            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP (@MaxRows)
    q.QrId,
    q.QrCode,
    q.QrStatus,
    b.BatchNo,
    q.GeneratedAt AS GeneratedAt,
    c.Customer_Name AS AssignedCustomerName,
    c.Mobile_No AS AssignedMobile
FROM dbo.ExecutiveQrMaster q
INNER JOIN dbo.ExecutiveQrGenerationBatch b ON b.BatchId = q.GeneratedBatchId
LEFT JOIN dbo.ExecutiveCustomerProfile p ON p.QrId = q.QrId AND p.IsCurrent = 1
LEFT JOIN dbo.Customers c ON c.Customer_Id = p.CustomerId
WHERE (@BatchId IS NULL OR q.GeneratedBatchId = @BatchId)
  AND (@From IS NULL OR q.GeneratedAt >= @From)
  AND (@ToExcl IS NULL OR q.GeneratedAt < @ToExcl)
  AND (@QrStatus IS NULL OR q.QrStatus = @QrStatus)
  AND (@BranchId IS NULL OR @BranchId <= 0 OR b.BranchId IS NULL OR b.BranchId = @BranchId)
ORDER BY q.QrId ASC;", con))
            {
                cmd.CommandType = CommandType.Text;
                cmd.CommandTimeout = 60;
                cmd.Parameters.Add("@MaxRows", SqlDbType.Int).Value = maxRows;
                cmd.Parameters.Add("@BatchId", SqlDbType.BigInt).Value = batchArg;
                cmd.Parameters.Add("@From", SqlDbType.DateTime2).Value = fromArg;
                cmd.Parameters.Add("@ToExcl", SqlDbType.DateTime2).Value = toExclArg;
                cmd.Parameters.Add("@QrStatus", SqlDbType.VarChar, 20).Value = statusArg;
                cmd.Parameters.Add("@BranchId", SqlDbType.Int).Value = branchId;
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public DataTable ListExecutiveQrBatches(int topN = 200, int branchId = 0)
        {
            if (topN < 1) topN = 200;
            if (topN > 2000) topN = 2000;

            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP (@TopN)
    b.BatchId,
    b.BatchNo,
    b.GeneratedAt,
    b.Quantity,
    b.BranchId
FROM dbo.ExecutiveQrGenerationBatch b
WHERE (@BranchId IS NULL OR @BranchId <= 0 OR b.BranchId = @BranchId OR b.BranchId IS NULL)
ORDER BY b.GeneratedAt DESC;", con))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@TopN", topN);
                cmd.Parameters.AddWithValue("@BranchId", branchId);
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public DataTable ListExecutiveQrBatchesFiltered(string batchSearch, DateTime? generatedFrom, DateTime? generatedTo, int topN = 500, int branchId = 0)
        {
            if (topN < 1) topN = 500;
            if (topN > 5000) topN = 5000;

            string s = string.IsNullOrWhiteSpace(batchSearch) ? null : batchSearch.Trim();
            MapPakistanDateFilterToUtc(generatedFrom, generatedTo, out object fromUtcArg, out object toExclUtcArg);

            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP (@TopN)
    b.BatchId,
    b.BatchNo,
    b.GeneratedAt,
    b.Quantity,
    b.BranchId
FROM dbo.ExecutiveQrGenerationBatch b
WHERE (@Search IS NULL OR b.BatchNo LIKE '%' + @Search + '%')
  AND (@From IS NULL OR b.GeneratedAt >= @From)
  AND (@ToExcl IS NULL OR b.GeneratedAt < @ToExcl)
  AND (@BranchId IS NULL OR @BranchId <= 0 OR b.BranchId = @BranchId OR b.BranchId IS NULL)
ORDER BY b.GeneratedAt DESC;", con))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@TopN", topN);
                cmd.Parameters.AddWithValue("@Search", (object)s ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@From", fromUtcArg);
                cmd.Parameters.AddWithValue("@ToExcl", toExclUtcArg);
                cmd.Parameters.AddWithValue("@BranchId", branchId);
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public DataTable GetExecutiveQrsByStatus(string qrStatus, int topN)
        {
            if (string.IsNullOrWhiteSpace(qrStatus)) return new DataTable();
            string s = qrStatus.Trim();
            switch (s)
            {
                case "Unused":
                case "Assigned":
                case "Blocked":
                case "Lost":
                case "Expired":
                    break;
                default:
                    return new DataTable();
            }

            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP (@topN)
    QrId,
    QrCode
FROM dbo.ExecutiveQrMaster
WHERE IsActive = 1 AND QrStatus = @status
ORDER BY QrId ASC;", con))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@topN", topN);
                cmd.Parameters.AddWithValue("@status", s);
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public DataTable GetDiscountGroups(bool activeOnly, int branchId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("dbo.Executive_GetDiscountGroups", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BranchId", branchId);
                cmd.Parameters.AddWithValue("@ActiveOnly", activeOnly);
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public DataTable UpsertDiscountGroup(long discountGroupId, string groupName, decimal monthlyPercent, decimal regularPercent, string notes, bool isActive, int branchId, int changedBy)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("dbo.Executive_UpsertDiscountGroup", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DiscountGroupId", discountGroupId == 0 ? (object)DBNull.Value : discountGroupId);
                cmd.Parameters.AddWithValue("@BranchId", branchId);
                cmd.Parameters.AddWithValue("@GroupName", groupName);
                cmd.Parameters.AddWithValue("@MonthlyDiscountPercent", monthlyPercent);
                cmd.Parameters.AddWithValue("@RegularDiscountPercent", regularPercent);
                cmd.Parameters.AddWithValue("@Notes", string.IsNullOrWhiteSpace(notes) ? (object)DBNull.Value : notes.Trim());
                cmd.Parameters.AddWithValue("@IsActive", isActive);
                cmd.Parameters.AddWithValue("@ChangedBy", changedBy);
                DataTable dt = new DataTable();
                try
                {
                    new SqlDataAdapter(cmd).Fill(dt);
                    return dt;
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 50000)
                        throw new ApplicationException(ex.Message, ex);
                    throw;
                }
            }
        }

        public void DeleteDiscountGroup(long discountGroupId, int branchId, int changedBy)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("dbo.Executive_DeleteDiscountGroup", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@DiscountGroupId", discountGroupId);
                cmd.Parameters.AddWithValue("@BranchId", branchId);
                cmd.Parameters.AddWithValue("@ChangedBy", changedBy);
                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 50000)
                        throw new ApplicationException(ex.Message, ex);
                    throw;
                }
            }
        }

        public DataTable SearchExecutiveCustomers(int branchId, string searchText)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("dbo.Executive_SearchExecutiveCustomers", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BranchId", branchId);
                cmd.Parameters.AddWithValue("@SearchText", string.IsNullOrWhiteSpace(searchText) ? (object)DBNull.Value : searchText);
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public void SetCustomerDiscount(int customerId, long discountGroupId, decimal? monthlyPercent, decimal? regularPercent, int changedBy)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("dbo.Executive_SetCustomerDiscount", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@DiscountGroupId", discountGroupId == 0 ? (object)DBNull.Value : discountGroupId);
                cmd.Parameters.AddWithValue("@MonthlyDiscountPercent", monthlyPercent.HasValue ? (object)monthlyPercent.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@RegularDiscountPercent", regularPercent.HasValue ? (object)regularPercent.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@ChangedBy", changedBy);
                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 50000)
                        throw new ApplicationException(ex.Message, ex);
                    throw;
                }
            }
        }

        public void MassAssignDiscountGroup(string customerIdsCsv, long discountGroupId, int branchId, int changedBy, string remarks)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("dbo.Executive_MassAssignDiscountGroup", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerIdsCsv", customerIdsCsv);
                cmd.Parameters.AddWithValue("@DiscountGroupId", discountGroupId);
                cmd.Parameters.AddWithValue("@BranchId", branchId);
                cmd.Parameters.AddWithValue("@ChangedBy", changedBy);
                cmd.Parameters.AddWithValue("@Remarks", string.IsNullOrWhiteSpace(remarks) ? (object)DBNull.Value : remarks);
                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 50000)
                        throw new ApplicationException(ex.Message, ex);
                    throw;
                }
            }
        }

        public void ReplaceCard(int customerId, long oldQrId, long newQrId, string reason, int replacedBy, string oldNewStatus)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("dbo.Executive_ReplaceCard", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@OldQrId", oldQrId);
                cmd.Parameters.AddWithValue("@NewQrId", newQrId);
                cmd.Parameters.AddWithValue("@Reason", string.IsNullOrWhiteSpace(reason) ? (object)DBNull.Value : reason);
                cmd.Parameters.AddWithValue("@ReplacedBy", replacedBy);
                cmd.Parameters.AddWithValue("@OldNewStatus", string.IsNullOrWhiteSpace(oldNewStatus) ? (object)DBNull.Value : oldNewStatus);
                try
                {
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 50000)
                        throw new ApplicationException(ex.Message, ex);
                    throw;
                }
            }
        }

        public DataTable UnassignCustomer(int customerId, int changedBy)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("dbo.Executive_UnassignCustomer", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@ChangedBy", changedBy);
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public DataTable GetExecutiveProfileByCustomerId(int customerId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand(@"
SELECT TOP (1)
    p.ExecutiveCustomerId,
    p.CustomerId,
    p.QrId,
    q.QrCode,
    p.ExecutiveStatus,
    p.MonthlyDiscountPercent,
    p.RegularDiscountPercent,
    p.DiscountGroupId,
    g.GroupName,
    p.EnrollmentDate,
    p.CardIssueDate,
    p.CardExpiryDate,
    p.IsCurrent,
    p.EnrollmentBranchId,
    EnrollmentBranch_Name = br.Branch_Name
FROM dbo.ExecutiveCustomerProfile p
INNER JOIN dbo.Customers c ON c.Customer_Id = p.CustomerId
INNER JOIN dbo.ExecutiveQrMaster q ON q.QrId = p.QrId
LEFT JOIN dbo.ExecutiveDiscountGroup g ON g.DiscountGroupId = p.DiscountGroupId AND g.BranchId = c.Branch_Id
LEFT JOIN dbo.Branch br ON br.Id = p.EnrollmentBranchId
WHERE p.CustomerId = @CustomerId AND p.IsCurrent = 1
ORDER BY p.ExecutiveCustomerId DESC;", con))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                DataTable dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        public void ApplyDiscountUsage(int serviceSaleId, int customerId, int branchId, long? qrId, string discountType, decimal discountPercent, decimal discountAmount, DateTime saleDate, int usedBy)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("dbo.Executive_ApplyDiscountUsage", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ServiceSaleId", serviceSaleId);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@BranchId", branchId);
                cmd.Parameters.AddWithValue("@QrId", (object)qrId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DiscountType", discountType);
                cmd.Parameters.AddWithValue("@DiscountPercent", discountPercent);
                cmd.Parameters.AddWithValue("@DiscountAmount", discountAmount);
                cmd.Parameters.AddWithValue("@SaleDate", saleDate);
                cmd.Parameters.AddWithValue("@UsedBy", usedBy);
                Debug.WriteLine(
                    "[Executive_ApplyDiscountUsage] params => "
                    + $"ServiceSaleId={serviceSaleId}, CustomerId={customerId}, BranchId={branchId}, QrId={(qrId.HasValue ? qrId.Value.ToString() : "NULL")}, "
                    + $"DiscountType='{discountType}', DiscountPercent={discountPercent}, DiscountAmount={discountAmount}, SaleDate={saleDate:yyyy-MM-dd HH:mm:ss}, UsedBy={usedBy}");
                con.Open();
                int affected = cmd.ExecuteNonQuery();
                Debug.WriteLine($"[Executive_ApplyDiscountUsage] ExecuteNonQuery affected => {affected}");
            }
        }

        public void VoidDiscountUsageBySaleId(int serviceSaleId, int voidedBy, string voidReason)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("dbo.Executive_VoidDiscountUsageBySaleId", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ServiceSaleId", serviceSaleId);
                cmd.Parameters.AddWithValue("@VoidedBy", voidedBy);
                cmd.Parameters.AddWithValue("@VoidReason", string.IsNullOrWhiteSpace(voidReason) ? (object)DBNull.Value : voidReason);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
