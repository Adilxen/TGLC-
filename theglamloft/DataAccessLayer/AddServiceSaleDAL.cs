using AjaxControlToolkit;
using AjaxControlToolkit.HtmlEditor.ToolbarButtons;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;

namespace DataAccessLayer
{
    public class AddServiceSaleDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();
        string MarketingHubDB = ConfigurationManager.ConnectionStrings["MarketingHubDB"].ToString();




        public DataTable UseReferralCode(string referralCode, string customerPhone, int companyId, decimal saleAmount, int createdBy, string refValue)
        {
            using (SqlConnection con = new SqlConnection(MarketingHubDB))
            {
                try
                {
                    using (SqlCommand cmd = new SqlCommand("UseReferralCode", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@ReferralCode", referralCode);
                        cmd.Parameters.AddWithValue("@CustomerPhone", customerPhone);
                        cmd.Parameters.AddWithValue("@CompanyId", companyId);
                        cmd.Parameters.AddWithValue("@SaleAmount", saleAmount);
                        cmd.Parameters.AddWithValue("@CreatedBy", createdBy);
                        cmd.Parameters.AddWithValue("@Ref", refValue);

                        // 🔹 Log all parameter values and types
                        Debug.WriteLine("===== UseReferralCode: Parameters Sent to SQL =====");
                        foreach (SqlParameter p in cmd.Parameters)
                        {
                            string val = p.Value != null ? p.Value.ToString() : "NULL";
                            Debug.WriteLine($"{p.ParameterName} = {val} (Type: {p.SqlDbType}, C# Type: {p.Value?.GetType().Name ?? "null"})");
                        }
                        Debug.WriteLine("===================================================");

                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        sda.Fill(dt);

                        Debug.WriteLine("✅ UseReferralCode executed successfully.");
                        return dt;
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"❌ Error in DAL.UseReferralCode: {ex.Message}");
                    throw;
                }
            }
        }



        public DataTable VerifyReferral(string customerPhone, string referralCode, int companyId)
        {
            string marketingConn = ConfigurationManager.ConnectionStrings["MarketingHubDB"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(marketingConn))
            {
                using (SqlCommand cmd = new SqlCommand("VerifyReferralCode", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CustomerPhone", customerPhone);
                    cmd.Parameters.AddWithValue("@ReferralCode", referralCode);
                    cmd.Parameters.AddWithValue("@CompanyId", companyId);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        public DataTable GetCustomerType()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Customer_type where active = 1", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetBranch(string id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Branch where Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetLastSaleMasterData()
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    string query = "SELECT TOP 1 * FROM ServiceSale_Master ORDER BY Service_Id DESC";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.CommandType = CommandType.Text;

                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        sda.Fill(dt);

                        return dt;
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"❌ Error in GetLastSaleMasterData: {ex.Message}");
                    return null;
                }
            }
        }

        public DataTable GetBranch()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("select * from Branch where active = 1", con);
                cmd.CommandType = System.Data.CommandType.Text;
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable GetService()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Services where Active = 1", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public DataTable GetDeal()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Deal where active = 1", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetServicePerson(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Employees where emp_category = 4 and active = 1 and Branch_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;

        }

        public DataTable GetCustomer(string mobileno)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Customers where Mobile_No = @mobileno and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@mobileno", mobileno);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public DataTable GetCustomermid(int customerid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select mobile_no from customers where customer_id = @customerid and active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@customerid", customerid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetServicePrice(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Services where Service_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public DataTable GetDealPrice(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Deal where Deal_id = @dealid and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("dealid", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable CheckCashSaleAccount(string AccountTitle)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Subsidiary_Account where Subsidiary_Account_Title = @Title and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@Title", AccountTitle);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetAgentSubAccountDetail()
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    string query = "SELECT * FROM [dbo].[Control_Account] WHERE Control_Account_Title LIKE '%Agent%'\r\nand Master_Account = 5\r\nOR Control_Account_Title LIKE '%Commissions%'\r\n";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.CommandType = CommandType.Text;

                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);

                    return dt;
                }
                catch (Exception ex)
                {
                    // Log or handle the error as needed
                    Debug.WriteLine($"Error in GetAgentSubAccountDetail: {ex.Message}");
                    return null;
                }
            }
        }




        private void TryApplyPendingExecutiveUsage(SqlConnection conn, SqlTransaction tran, int serviceMasterId, decimal totalAmount)
        {
            var ctx = HttpContext.Current;
            var session = ctx != null ? ctx.Session : null;
            if (session == null)
                return;

            if (!string.Equals(Convert.ToString(session["ExecUsagePending"]), "1", StringComparison.Ordinal))
                return;

            if (!int.TryParse(Convert.ToString(session["ExecUsageCustomerId"]), out int customerId) || customerId <= 0)
                return;

            int branchId = 0;
            int.TryParse(Convert.ToString(session["ExecUsageBranchId"]), out branchId);
            int usedBy = 0;
            int.TryParse(Convert.ToString(session["ExecUsageUsedBy"]), out usedBy);

            long qrId = 0;
            long.TryParse(Convert.ToString(session["ExecUsageQrId"]), out qrId);

            string discountType = Convert.ToString(session["ExecUsageDiscountType"]) ?? string.Empty;
            if (string.IsNullOrWhiteSpace(discountType))
                return;

            decimal discountPercent = 0m;
            decimal.TryParse(Convert.ToString(session["ExecUsageDiscountPercent"]), NumberStyles.Any, CultureInfo.InvariantCulture, out discountPercent);
            decimal discountAmount = totalAmount * (discountPercent / 100m);

            DateTime saleDate = DateTime.UtcNow;
            string saleDateRaw = Convert.ToString(session["ExecUsageSaleDate"]);
            if (!string.IsNullOrWhiteSpace(saleDateRaw))
            {
                DateTime parsed;
                if (DateTime.TryParse(saleDateRaw, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out parsed))
                    saleDate = parsed;
            }

            Debug.WriteLine("[DAL TryApplyPendingExecutiveUsage] params => "
                + $"ServiceSaleId={serviceMasterId}, CustomerId={customerId}, BranchId={branchId}, "
                + $"QrId={(qrId > 0 ? qrId.ToString() : "NULL")}, DiscountType={discountType}, "
                + $"DiscountPercent={discountPercent}, DiscountAmount={discountAmount}, SaleDate={saleDate:yyyy-MM-dd HH:mm:ss}, UsedBy={usedBy}");

            using (SqlCommand cmdExec = new SqlCommand("dbo.Executive_ApplyDiscountUsage", conn, tran))
            {
                cmdExec.CommandType = CommandType.StoredProcedure;
                cmdExec.Parameters.AddWithValue("@ServiceSaleId", serviceMasterId);
                cmdExec.Parameters.AddWithValue("@CustomerId", customerId);
                cmdExec.Parameters.AddWithValue("@BranchId", branchId);
                cmdExec.Parameters.AddWithValue("@QrId", qrId > 0 ? (object)qrId : DBNull.Value);
                cmdExec.Parameters.AddWithValue("@DiscountType", discountType);
                cmdExec.Parameters.AddWithValue("@DiscountPercent", discountPercent);
                cmdExec.Parameters.AddWithValue("@DiscountAmount", discountAmount);
                cmdExec.Parameters.AddWithValue("@SaleDate", saleDate);
                cmdExec.Parameters.AddWithValue("@UsedBy", usedBy);
                cmdExec.ExecuteNonQuery();
            }

            session.Remove("ExecUsagePending");
            session.Remove("ExecUsageCustomerId");
            session.Remove("ExecUsageQrId");
            session.Remove("ExecUsageDiscountType");
            session.Remove("ExecUsageDiscountPercent");
            session.Remove("ExecUsageSaleDate");
            session.Remove("ExecUsageUsedBy");
            session.Remove("ExecUsageBranchId");
        }

        public int SaveSaleMaster(
      int CustomerType,
      int Customerid,
      string CustomerName,
      string CustomerPhoneNo,
      string CustomerCode,
      string AccountNo,
      int Branch,
      decimal Total,
      decimal Discount,
      int InsertUser,
      int PersonId,
      decimal RecAmount,
      DateTime SaleDate,
      int PaymentMethodId,
      string ReferenceNo,
      decimal CashAmount,
      decimal BankAmount,
      decimal CreditAmount,
      string AccountNoBank,
      DateTime StartTime,
      DateTime EndTime,
      string AppointmentNo,
      decimal AdvanceAmount,
      DataTable dttable,
      DataTable dttable1,
      int isemployee,
      int points,
      decimal tip,
      int auto,
      string BookingNo
 )
        {
            SqlTransaction objTrans = null;

            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();

                    Debug.WriteLine("===== SaveSaleMaster START =====");

                    SqlCommand cmd = new SqlCommand("AdminInsertServiceSaleMaster", objConn, objTrans);
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CustomerType", CustomerType);
                    cmd.Parameters.AddWithValue("@CustomerId", Customerid);
                    cmd.Parameters.AddWithValue("@CustomerName", CustomerName);
                    cmd.Parameters.AddWithValue("@AccountNo", AccountNo);
                    cmd.Parameters.AddWithValue("@BranchId", Branch);
                    cmd.Parameters.AddWithValue("@Total", Total);
                    cmd.Parameters.AddWithValue("@Discount", Discount);
                    cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                    cmd.Parameters.AddWithValue("@RecAmount", RecAmount);
                    cmd.Parameters.AddWithValue("@SaleDate", SaleDate);
                    cmd.Parameters.AddWithValue("@PaymentMethodId", PaymentMethodId);
                    cmd.Parameters.AddWithValue("@ReferenceNo", ReferenceNo);
                    cmd.Parameters.AddWithValue("@CashAmount", CashAmount);
                    cmd.Parameters.AddWithValue("@BankAmount", BankAmount);
                    cmd.Parameters.AddWithValue("@CreditAmount", CreditAmount);
                    cmd.Parameters.AddWithValue("@AccountNoBank", AccountNoBank);
                    cmd.Parameters.AddWithValue("@StartTime", StartTime);
                    cmd.Parameters.AddWithValue("@EndTime", EndTime);
                    cmd.Parameters.AddWithValue("@AppointmentNo", AppointmentNo);
                    cmd.Parameters.AddWithValue("@AdvanceAmount", AdvanceAmount);
                    cmd.Parameters.AddWithValue("@Isemployee", isemployee);
                    cmd.Parameters.AddWithValue("@Points", points);
                    cmd.Parameters.AddWithValue("@TipinBank", tip);
                    cmd.Parameters.AddWithValue("@auto", auto);
                    string safeBookingNo = string.IsNullOrWhiteSpace(BookingNo) ? null : BookingNo.Trim();
                    cmd.Parameters.AddWithValue("@BookingNo", (object)safeBookingNo ?? DBNull.Value);

                    // Prefer returned identity from SP when available.
                    object insertResult = cmd.ExecuteScalar();

                    // Insert Details
                    if (dttable != null && dttable.Rows.Count > 0)
                    {
                        foreach (DataRow row in dttable.Rows)
                        {
                            SqlCommand cmdDetail = new SqlCommand("AdminInsertServiceSaleDetail", objConn, objTrans);
                            cmdDetail.CommandType = CommandType.StoredProcedure;
                            cmdDetail.Parameters.AddWithValue("@ServiceId", row["Service_Id"]);
                            cmdDetail.Parameters.AddWithValue("@Price", row["Price"]);
                            cmdDetail.Parameters.AddWithValue("@ServicePersonId", row["Service_Person_Id"]);
                            cmdDetail.Parameters.AddWithValue("@InsertUser", InsertUser);
                            cmdDetail.ExecuteNonQuery();
                        }
                    }

                    // Get Master ID
                    int serviceMasterId = 0;
                    if (insertResult != null && insertResult != DBNull.Value)
                    {
                        int.TryParse(insertResult.ToString(), out serviceMasterId);
                    }

                    // Fallback for legacy SP versions that don't return inserted identity.
                    if (serviceMasterId <= 0)
                    {
                        SqlCommand getMasterIdCmd = new SqlCommand("SELECT MAX(Service_Id) FROM ServiceSale_Master", objConn, objTrans);
                        object maxIdObj = getMasterIdCmd.ExecuteScalar();
                        if (maxIdObj != null && maxIdObj != DBNull.Value)
                        {
                            int.TryParse(maxIdObj.ToString(), out serviceMasterId);
                        }
                    }

                    if (serviceMasterId <= 0)
                    {
                        throw new InvalidOperationException("Unable to determine ServiceSale master id after insert.");
                    }

                    // Ensure callers that do not capture return value still get the latest saved sale id.
                    if (HttpContext.Current != null && HttpContext.Current.Session != null)
                    {
                        HttpContext.Current.Session["ServiceId"] = serviceMasterId;
                    }

                    // Insert proportion points
                    SqlCommand pointsCmd = new SqlCommand("InsertCustomerPointsByProportion", objConn, objTrans);
                    pointsCmd.CommandType = CommandType.StoredProcedure;
                    pointsCmd.Parameters.AddWithValue("@ServiceMasterId", serviceMasterId);
                    pointsCmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                    pointsCmd.ExecuteNonQuery();

                    // Insert Products Usage
                    if (dttable1 != null && dttable1.Rows.Count > 0)
                    {
                        foreach (DataRow row in dttable1.Rows)
                        {
                            SqlCommand cmdDetail1 = new SqlCommand("AdminInsertServiceProducts", objConn, objTrans);
                            cmdDetail1.CommandType = CommandType.StoredProcedure;
                            cmdDetail1.Parameters.AddWithValue("@ServiceId", row["Service_Id"]);
                            cmdDetail1.Parameters.AddWithValue("@ProductId", row["Product_Id"]);
                            cmdDetail1.Parameters.AddWithValue("@NoofUse", row["No_Of_Use"]);
                            cmdDetail1.Parameters.AddWithValue("@ProductUsageCost", row["Product_Usage_Cost"]);
                            cmdDetail1.Parameters.AddWithValue("@InsertUser", InsertUser);
                            cmdDetail1.ExecuteNonQuery();
                        }
                    }

                    // Insert New Customer
                    if (!string.IsNullOrEmpty(CustomerPhoneNo) && !string.IsNullOrEmpty(CustomerCode))
                    {
                        SqlCommand cmdCustomer = new SqlCommand("AdminInsertCustomer", objConn, objTrans);
                        cmdCustomer.CommandType = CommandType.StoredProcedure;
                        cmdCustomer.Parameters.AddWithValue("@CustomerCode", CustomerCode);
                        cmdCustomer.Parameters.AddWithValue("@CustomerName", CustomerName);
                        cmdCustomer.Parameters.AddWithValue("@CustomerSO_WO", "");
                        cmdCustomer.Parameters.AddWithValue("@MobileNo", CustomerPhoneNo);
                        cmdCustomer.Parameters.AddWithValue("@CNIC", "");
                        cmdCustomer.Parameters.AddWithValue("@RegistrationDate", SaleDate);
                        cmdCustomer.Parameters.AddWithValue("@BranchId", Branch);
                        cmdCustomer.Parameters.AddWithValue("@InsertUser", InsertUser);
                        cmdCustomer.ExecuteNonQuery();
                    }


                    SqlCommand finalizeSharingCmd = new SqlCommand("FinalizeSalesSharingForServiceMaster", objConn, objTrans);
                    finalizeSharingCmd.CommandType = CommandType.StoredProcedure;
                    finalizeSharingCmd.Parameters.AddWithValue("@ServiceSaleMasterId", serviceMasterId);
                    finalizeSharingCmd.Parameters.AddWithValue("@InsertUserId", InsertUser);
                    finalizeSharingCmd.ExecuteNonQuery();

                    // Universal executive discount usage apply for all sale-save branches.
                    TryApplyPendingExecutiveUsage(objConn, objTrans, serviceMasterId, Total);

                    objTrans.Commit();
                    Debug.WriteLine("Transaction committed successfully.");
                    Debug.WriteLine("===== SaveSaleMaster END =====");
                    return serviceMasterId;

                    // --------------------------------------------
                    // COMMISSION LOGGING (AFTER TRANSACTION)
                    // --------------------------------------------

                    using (SqlConnection con = new SqlConnection(MarketingHubDB))
                    {
                        con.Open();

                        using (SqlCommand commissionCmd = new SqlCommand("ProcessServiceCommission", con))
                        {
                            commissionCmd.CommandType = CommandType.StoredProcedure;

                            commissionCmd.Parameters.Add("@CustomerPhone", SqlDbType.NVarChar, 50).Value = CustomerPhoneNo ?? "";
                            commissionCmd.Parameters.Add("@CompanyId", SqlDbType.Int).Value = 1;
                            commissionCmd.Parameters.Add("@SaleAmount", SqlDbType.Decimal).Value = AdvanceAmount + RecAmount;
                            commissionCmd.Parameters.Add("@SaleId", SqlDbType.Int).Value = serviceMasterId;
                            commissionCmd.Parameters.Add("@CreatedBy", SqlDbType.Int).Value = InsertUser;

                            using (SqlDataReader reader = commissionCmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    Debug.WriteLine("====== ProcessServiceCommission RESPONSE ======");
                                    SafeLog(reader, "Success");
                                    SafeLog(reader, "Message");
                                    SafeLog(reader, "AgentId");
                                    SafeLog(reader, "ReferralId");
                                    SafeLog(reader, "Commission");
                                    SafeLog(reader, "PointsEarned");
                                    SafeLog(reader, "CodeUsedDate");
                                    SafeLog(reader, "ValidUntilDate");
                                    Debug.WriteLine("================================================");
                                }
                                else
                                {
                                    Debug.WriteLine("ProcessServiceCommission returned no result.");
                                }
                            }
                        }
                    }
                }
                catch (Exception e)
                {
                    try
                    {
                        objTrans?.Rollback();
                    }
                    catch { }

                    Debug.WriteLine("Exception in SaveSaleMaster: " + e.Message);
                    Debug.WriteLine("StackTrace: " + e.StackTrace);
                    return 0;
                }
                finally
                {
                    objConn.Close();
                }
            }
        }

        /// <summary>
        /// Safe column read: prevents crashes for missing fields
        /// </summary>
        private void SafeLog(SqlDataReader r, string column)
        {
            for (int i = 0; i < r.FieldCount; i++)
            {
                if (r.GetName(i).Equals(column, StringComparison.InvariantCultureIgnoreCase))
                {
                    Debug.WriteLine($"{column}: {r[column]}");
                    return;
                }
            }

            Debug.WriteLine($"{column}: (not returned)");
        }

        public string GetCustomerCode()
        {
            try
            {
                string Customer_Code;
                SqlConnection con = new SqlConnection(constr);
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT MAX(CONVERT(int, Customer_Code)) FROM Customers", con);
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    Customer_Code = result.ToString();
                    if (Customer_Code == "")
                    {
                        Customer_Code = "000000";
                    }
                    con.Close();
                    return Customer_Code;
                }
                else
                {
                    con.Close();
                    return "000000";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable GetMasterDataForEdit(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from ServiceSale_Master where Service_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetUserPhone(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Customers where Customer_Id = @id and active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetEmployeePhone(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Employees where Employee_id = @id and active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetDetailDataForEdit(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select sd.Service_Id, s.Service_Name, sd.Price, sd.Service_Person_Id, e.Employee_Name, 0 as 'IsNew' from ServiceSale_Detail sd inner join Services s on s.Service_Id = sd.Service_Id inner join Employees e on e.Employee_Id = sd.Service_Person_Id where sd.Service_Master_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetServicePersonEdit(int BranchId)
        {
            string query;
            if (BranchId == 0)
            {
                query = @"select * from Employees";
            }
            else
            {
                query = @"select * from Employees where Branch_Id = @BranchId";
            }
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand(query, con);
            //SqlCommand cmd = new SqlCommand("select * from Employees where Branch_Id = @BranchId AND Active = 1", con); 
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@BranchId", BranchId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetServicePerson(int BranchId, DateTime SaleDate)
        {
            try
            {
                string query;
                if (BranchId == 0)
                {
                    query = @"Select DISTINCT e.*, att.* From Employees e
LEFT JOIN Attendance att on e.Employee_Id = att.Employee_Id AND att.In_Date = Convert(date,@saleDate)
Where e.Active = 1 
And (e.AttendanceFree = 1 
     OR (att.In_Date = Convert(date,@saleDate) And att.Active = 1 
         And att.IsOff = 0 And att.In_Time is not null))";
                }
                else
                {
                    query = @"Select DISTINCT e.*, att.* From Employees e
LEFT JOIN Attendance att on e.Employee_Id = att.Employee_Id AND att.In_Date = Convert(date,@saleDate)
Where e.Active = 1 And e.Branch_Id = @BranchId
And (e.AttendanceFree = 1 
     OR (att.In_Date = Convert(date,@saleDate) And att.Active = 1 
         And att.IsOff = 0 And att.In_Time is not null))";
                }

                using (SqlConnection con = new SqlConnection(constr))
                {
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.CommandType = CommandType.Text;
                        cmd.Parameters.AddWithValue("@saleDate", SaleDate);
                        
                        // Only add BranchId parameter if it's used in the query
                        if (BranchId != 0)
                        {
                            cmd.Parameters.AddWithValue("@BranchId", BranchId);
                        }

                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ Error in GetServicePerson: {ex.Message}");
                throw;
            }
        }

        public DataTable GetProducts(int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            //SqlCommand cmd = new SqlCommand("Select DISTINCT rd.Product_Id, p.Product_Name from Receiving_Detail rd inner join Products p on rd.Product_Id = p.Product_Id Where rd.active = 1 AND p.Active = 1", con);
            SqlCommand cmd = new SqlCommand("Select DISTINCT rd.Product_Id, p.Product_Name from Receiving_Detail rd inner join Products p on rd.Product_Id = p.Product_Id inner join Receiving_Master rm on rd.Receiving_Master_Id = rm.Receiving_Id Where rd.active = 1 AND p.Active = 1 AND rm.Branch_Id = @BranchId", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@BranchId", BranchId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetServiceName(int serviceid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Services where service_id = @serviceid", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@serviceid", serviceid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetServiceProducts(int Serviceid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select spd.Service_Id,s.Service_Name,spd.Product_Id, p.Product_Name, spd.No_Of_Use, Product_Usage_Cost,0 as 'IsNew' from ServiceSaleProduct_Detail spd inner join Services s on s.Service_Id = spd.Service_Id inner join Products p on p.Product_Id = spd.Product_Id where spd.Active = 1 and spd.ServiceSaleMaster_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", Serviceid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetPaymentMethod()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from PaymentMethod", con);
            cmd.CommandType = System.Data.CommandType.Text;
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetServiceDetail(int ServiceId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select spd.Service_Id,s.Service_Name,spd.Product_Id, p.Product_Name, spd.No_Of_Usage as No_Of_Use, 0.00 as Product_Usage_Cost, 0 as 'IsNew' from ServiceRecipeDetail spd inner join Services s on s.Service_Id = spd.Service_Id inner join Products p on p.Product_Id = spd.Product_Id where spd.Active = 1 and spd.Service_Id = @ServiceId", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetProductCost(int ProductId, int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("SELECT TOP(1) rd.Product_Id, rd.Price, p.No_of_Times, (rd.Price / p.No_of_Times) as Result FROM Receiving_Detail rd INNER JOIN Products p ON p.Product_Id = rd.Product_Id inner join Receiving_Master rm on rd.Receiving_Master_Id = rm.Receiving_Id WHERE rd.Product_Id = @ProductId AND rm.Branch_Id = @BranchId ORDER BY rd.Receiving_Detail_Id DESC", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@ProductId", ProductId);
            cmd.Parameters.AddWithValue("@BranchId", BranchId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public DataTable GetCustomerName(int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetCustomers", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CustomerId", 0);
            cmd.Parameters.AddWithValue("@CustomerName", "");
            cmd.Parameters.AddWithValue("@CustomerSO_WO", "");
            cmd.Parameters.AddWithValue("@MobileNo", "");
            cmd.Parameters.AddWithValue("@CNIC", "");
            cmd.Parameters.AddWithValue("@BranchId", BranchId);
            cmd.Parameters.AddWithValue("@Active", 1);
            cmd.Parameters.AddWithValue("@Page_Number", 1);
            cmd.Parameters.AddWithValue("@Page_Size", 10);

            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public DataTable GetCustomerNameSearch(string CustomerName, int BranchId)
        {
            string searchTerm = (CustomerName ?? string.Empty).Trim();
            string likeTerm = "%" + searchTerm + "%";

            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT
                    Customer_Id,
                    Customer_Code,
                    Customer_Name,
                    Mobile_No,
                    ISNULL(Customer_CNIC, '') AS CNIC,
                    Branch_Id,
                    Active
                FROM Customers
                WHERE Active = 1
                  AND (@BranchId = 0 OR Branch_Id = @BranchId)
                  AND (
                        @SearchTerm = ''
                        OR Customer_Name LIKE @LikeTerm
                        OR Mobile_No LIKE @LikeTerm
                        OR ISNULL(Customer_Code, '') LIKE @LikeTerm
                        OR ISNULL(Customer_CNIC, '') LIKE @LikeTerm
                      )
                ORDER BY Customer_Id DESC;", con))
            {
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@BranchId", BranchId);
                cmd.Parameters.AddWithValue("@SearchTerm", searchTerm);
                cmd.Parameters.AddWithValue("@LikeTerm", likeTerm);

                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
        }



        public DataTable CheckIssuance(int serviceid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select\r\n st.Product_Id,\r\n Sum(st.Qty_In) QtyIn,\r\n Sum(st.Qty_Out) QtyOut,\r\n (Sum(st.Qty_In)  - Sum(st.Qty_Out)) as Balance\r\nfrom StockInUse st\r\ninner join ServiceRecipeDetail srd on srd.Product_Id = st.Product_Id\r\nwhere srd.Service_Id = @serviceid\r\ngroup by st.Product_Id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@serviceid", serviceid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;

        }

        public DataTable checkproductstock(int product_id, int noofuse, int Branch)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Checkstockonsaleform", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@productid", product_id);
            cmd.Parameters.AddWithValue("@noofuse", noofuse);
            cmd.Parameters.AddWithValue("@Branch", Branch);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable ServiceCheckProducts(int serviceid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from ServiceRecipeDetail where Service_Id = @serviceid and Active = 1 and product_id > 0", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@serviceid", serviceid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable AdminGetAppointment(int BranchId, string SaleDate)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetAppointmentLookup", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@AppointmentNo", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@CustomerName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@MobileNo", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
                cmd.Parameters.AddWithValue("@SaleDate", SaleDate);
                cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32(99999999));
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable FilterCustomer(string AppointmentNo, string CustomerName, string MobileNo, int BranchId, string SaleDate, int PageNo, int NoofRecord)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetAppointmentLookup", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@AppointmentNo", AppointmentNo);
                cmd.Parameters.AddWithValue("@CustomerName", CustomerName);
                cmd.Parameters.AddWithValue("@MobileNo", MobileNo);
                cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
                cmd.Parameters.AddWithValue("@SaleDate", SaleDate);
                cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Number", PageNo);
                cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetAppointmentServices(string AppointmentNo)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetAppointmentServices", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AppointmentId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@AppointmentNo", AppointmentNo);
                cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable GetEmployeesForSale(int Branchid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetEmpforAttendance", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeId", Convert.ToInt32(0));
            cmd.Parameters.AddWithValue("@EmployeeCode", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@EmployeeName", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@PhoneNo", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@JoiningDate", null);
            cmd.Parameters.AddWithValue("@EmpCategory", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(Branchid));
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
            cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32(1));
            cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32(99999999));
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            return dt;
        }


        public DataTable GetEmployeeFilter(string EmployeeCode, string EmployeeName, string PhoneNo, int Branchid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetEmpforAttendance", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeId", Convert.ToInt32(0));
            cmd.Parameters.AddWithValue("@EmployeeCode", EmployeeCode);
            cmd.Parameters.AddWithValue("@EmployeeName", EmployeeName);
            cmd.Parameters.AddWithValue("@PhoneNo", PhoneNo);
            cmd.Parameters.AddWithValue("@JoiningDate", null);
            cmd.Parameters.AddWithValue("@EmpCategory", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(Branchid));
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
            cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32(1));
            cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32(99999999));
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            return dt;
        }


        public DataTable GetEmployeeid(string mobileno)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Employees where phone_No = @mobileno and active = 1", con);
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@mobileno", mobileno);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            return dt;
        }


        public DataTable GetEmployeeServiceTotal(int Employeeid, int IsEmployee)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from employeeservicetotal where employee_id = @empid and IsEmployee = @IsEmp", con);
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@empid", Employeeid);
            cmd.Parameters.AddWithValue("@IsEmp", IsEmployee);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            return dt;
        }

        //public void InsertEmployeeCredit(int Employeeid, decimal RecableAmount, decimal RecAmount, int IsEmployee)
        //{
        //    SqlConnection con = new SqlConnection(constr);
        //    con.Open();
        //    SqlCommand cmd = new SqlCommand("Insert into employeeservicetotal values (@Employeeid,@RecableAmount,@RecAmount,@IsEmp)", con);
        //    cmd.CommandType = CommandType.Text;
        //    cmd.Parameters.AddWithValue("@Employeeid", Employeeid);
        //    cmd.Parameters.AddWithValue("@RecableAmount", RecableAmount);
        //    cmd.Parameters.AddWithValue("@RecAmount", RecAmount);
        //    cmd.Parameters.AddWithValue("@IsEmp", IsEmployee);
        //    cmd.ExecuteNonQuery();
        //    con.Close();
        //}

        //public void UpdateEmployeeCredit(decimal Amount, int Employeeid, int IsEmployee)
        //{
        //    SqlConnection con = new SqlConnection(constr);
        //    con.Open();
        //    SqlCommand cmd = new SqlCommand("Update employeeservicetotal set ReceivableAmount = ReceivableAmount + @CreditAmt where employee_id = @empid and IsEmployee = @IsEmp", con);
        //    cmd.CommandType = CommandType.Text;
        //    cmd.Parameters.AddWithValue("@CreditAmt", Amount);
        //    cmd.Parameters.AddWithValue("@empid", Employeeid);
        //    cmd.Parameters.AddWithValue("@IsEmp", IsEmployee);
        //    cmd.ExecuteNonQuery();
        //    con.Close();
        //}

        public decimal GetRemCredit(int id, int Isemp)
        {
            decimal result = 0;
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("Select sum(Credit_Amount) - (select ISNULL(sum(Receive_Amount),0) From CreditServiceReceivings where Employee_Id = @id and IsEmployee = @Isemp and Active = 1 ) From ServiceSale_Master where Customer_Id = @id and IsEmployee = @Isemp and Active = 1 and Credit_Amount > 0 and Credit_Amount is not null", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@Isemp", Isemp);
            object objResult = cmd.ExecuteScalar();
            if (objResult != null && objResult != DBNull.Value)
            {
                // Parse the result to an integer
                result = Convert.ToInt32(objResult);
            }
            return result;
        }

        public decimal GetRemPoints(int id)
        {
            decimal result = 0;
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("Select (sum(points_collect) - sum(Redeem_Points)) as Points_collect from Customer_Points where Customer_Id = @customer_id and active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@customer_id", id);
            object objResult = cmd.ExecuteScalar();
            if (objResult != null && (objResult != DBNull.Value))
            {
                result = Convert.ToInt32(objResult);
            }
            return result;
        }

        public int GetServiceTotalPoints(string serviceid)
        {
            int result = 0;
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("Select Total_Points from Services where Service_Id = @id and active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", serviceid);
            object objResult = cmd.ExecuteScalar();
            if (objResult != null && (object)objResult != DBNull.Value)
            {
                result = Convert.ToInt32(objResult);
            }
            return result;
        }


        public decimal GetServiceDiscountPrice(string serviceid)
        {
            decimal result = 0;
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("Select Discounted_Price from Services where Service_Id = @id and active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", serviceid);
            object objResult = cmd.ExecuteScalar();
            if (objResult != null && (object)objResult != DBNull.Value)
            {
                result = Convert.ToDecimal(objResult);
            }
            return result;
        }

        public DataTable AppointmentDetails(int appointmentid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminAppointmentDetails", con);
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Appointment_id", appointmentid);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            return dt;
        }


        public DataTable GetNonAppUsers(int CustomerId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Customers where customer_id = @CustomerId and (isapp Is NULL or Isapp = 0)", con);
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@CustomerId", CustomerId);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            return dt;
        }


        public decimal TaxCharges(string settingkey)
        {
            decimal result = 0;
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("Select setting_Value from tax_settings where setting_Key = @settingkey and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@settingkey", settingkey);
            object objResult = cmd.ExecuteScalar();
            if (objResult != null && (object)objResult != DBNull.Value)
            {
                result = Convert.ToDecimal(objResult);
            }
            return result;
        }

        public DataTable GetBooking(string bookingNo, string BookingDate, out string resultMessage)
        {
            return GetBooking(bookingNo, BookingDate, false, out resultMessage);
        }

        public DataTable GetBooking(string bookingNo, string BookingDate, bool ignoreDateValidation, out string resultMessage)
        {
            DataTable dt = new DataTable();
            resultMessage = null;

            using (SqlConnection conn = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("GetBooking", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BookingNo", string.IsNullOrWhiteSpace(bookingNo) ? (object)DBNull.Value : bookingNo.Trim());
                cmd.Parameters.AddWithValue("@CustomerPhoneNo", DBNull.Value);
                cmd.Parameters.AddWithValue("@CustomerId", DBNull.Value);
                object bookingDateParameter = ignoreDateValidation || string.IsNullOrWhiteSpace(BookingDate)
                    ? (object)DBNull.Value
                    : BookingDate;
                cmd.Parameters.AddWithValue("@BookingDate", bookingDateParameter);
                cmd.Parameters.AddWithValue("@BookingTime", DBNull.Value);
                cmd.Parameters.AddWithValue("@BranchId", DBNull.Value);
                cmd.Parameters.AddWithValue("@Active", DBNull.Value);
                cmd.Parameters.AddWithValue("@ServiceStatusId", 3);
                cmd.Parameters.AddWithValue("@BookingStatusId", 2);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                // 👉 check if ResultMessage is returned
                if (dt.Rows.Count > 0 && dt.Columns.Contains("ResultMessage"))
                {
                    resultMessage = dt.Rows[0]["ResultMessage"].ToString();
                    dt.Clear(); // booking data clear because it's just a message
                }
            }
            Debug.WriteLine("BookingNo" + bookingNo);
            Debug.WriteLine("BookingDate" + (ignoreDateValidation ? "IGNORED" : BookingDate));
            Debug.WriteLine("Booking Result" + dt);

            return dt;
        }

        // 🔹 Get Booking List for Lookup (Confirmed Bookings Only)
        public DataTable GetBookingForLookup(int branchId, string bookingDate)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("GetBooking", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BookingNo", DBNull.Value);
                cmd.Parameters.AddWithValue("@CustomerPhoneNo", DBNull.Value);
                cmd.Parameters.AddWithValue("@CustomerId", DBNull.Value);
                // Date filter intentionally removed: lookup should be date-independent.
                cmd.Parameters.AddWithValue("@BookingDate", DBNull.Value);
                cmd.Parameters.AddWithValue("@BookingTime", DBNull.Value);
                cmd.Parameters.AddWithValue("@BranchId", branchId);
                cmd.Parameters.AddWithValue("@Active", 1);
                cmd.Parameters.AddWithValue("@ServiceStatusId", 3);
                cmd.Parameters.AddWithValue("@BookingStatusId", 2); // Confirmed only

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                // Remove ResultMessage rows if any
                if (dt.Rows.Count > 0 && dt.Columns.Contains("ResultMessage"))
                {
                    dt.Clear();
                }
            }

            // Remove duplicate BookingNo rows - keep only first occurrence
            if (dt.Rows.Count > 0 && dt.Columns.Contains("BookingNo"))
            {
                DataTable distinctDt = dt.Clone();
                var seenBookingNos = new HashSet<string>();
                foreach (DataRow row in dt.Rows)
                {
                    string bookingNo = row["BookingNo"].ToString();
                    if (!seenBookingNos.Contains(bookingNo))
                    {
                        seenBookingNos.Add(bookingNo);
                        distinctDt.ImportRow(row);
                    }
                }
                return distinctDt;
            }

            return dt;
        }

        // 🔹 Filter Booking for Lookup
        public DataTable FilterBookingForLookup(string bookingNo, string customerName, string customerPhone, int branchId, string bookingDate)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("GetBooking", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BookingNo", string.IsNullOrEmpty(bookingNo) ? DBNull.Value : (object)bookingNo);
                cmd.Parameters.AddWithValue("@CustomerPhoneNo", string.IsNullOrEmpty(customerPhone) ? DBNull.Value : (object)customerPhone);
                cmd.Parameters.AddWithValue("@CustomerId", DBNull.Value);
                // Date filter intentionally removed: lookup should be date-independent.
                cmd.Parameters.AddWithValue("@BookingDate", DBNull.Value);
                cmd.Parameters.AddWithValue("@BookingTime", DBNull.Value);
                cmd.Parameters.AddWithValue("@BranchId", branchId);
                cmd.Parameters.AddWithValue("@Active", 1);
                cmd.Parameters.AddWithValue("@ServiceStatusId", 3);
                cmd.Parameters.AddWithValue("@BookingStatusId", 2); // Confirmed only

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);

                // Remove ResultMessage rows if any
                if (dt.Rows.Count > 0 && dt.Columns.Contains("ResultMessage"))
                {
                    dt.Clear();
                }

                // Filter by customer name if provided (since SP might not support it)
                if (!string.IsNullOrEmpty(customerName) && dt.Rows.Count > 0 && dt.Columns.Contains("CustomerName"))
                {
                    DataTable filtered = dt.Clone();
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row["CustomerName"].ToString().ToLower().Contains(customerName.ToLower()))
                        {
                            filtered.ImportRow(row);
                        }
                    }
                    dt = filtered;
                }
            }

            // Remove duplicate BookingNo rows - keep only first occurrence
            if (dt.Rows.Count > 0 && dt.Columns.Contains("BookingNo"))
            {
                DataTable distinctDt = dt.Clone();
                var seenBookingNos = new HashSet<string>();
                foreach (DataRow row in dt.Rows)
                {
                    string bNo = row["BookingNo"].ToString();
                    if (!seenBookingNos.Contains(bNo))
                    {
                        seenBookingNos.Add(bNo);
                        distinctDt.ImportRow(row);
                    }
                }
                return distinctDt;
            }

            return dt;
        }


    }
}
