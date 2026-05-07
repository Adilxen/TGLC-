using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class ClosingReportDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        private static void TryAppend(string path, string content)
        {
            try
            {
                var dir = System.IO.Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !System.IO.Directory.Exists(dir))
                {
                    System.IO.Directory.CreateDirectory(dir);
                }
                System.IO.File.AppendAllText(path, content);
            }
            catch
            {
                // swallow - logging must never crash runtime
            }
        }

        private static void Dbg(string message, string data)
        {
            try
            {
                var ts = System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString();
                var line = "{\"sessionId\":\"debug-session\",\"runId\":\"run2\",\"hypothesisId\":\"H3\",\"location\":\"ClosingReportDAL.cs:GetPhoneForClosingReportSharing\",\"message\":\"" +
                           message.Replace("\\", "\\\\").Replace("\"", "\\\"") +
                           "\",\"data\":\"" +
                           (data ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"") +
                           "\",\"timestamp\":" + ts + "}" + System.Environment.NewLine;

                // Primary (may fail)
                TryAppend(@"d:\OfficeWork\CSharp\theglamloft\.cursor\debug.log", line);

                // Fallback: web root App_Data
                var appPath = System.Web.HttpRuntime.AppDomainAppPath;
                if (!string.IsNullOrEmpty(appPath))
                {
                    var fallback = System.IO.Path.Combine(appPath, "App_Data", "cursor_debug.log");
                    TryAppend(fallback, line);
                }
            }
            catch { }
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
        public DataTable GetCustomerAdvanceSummary(int Branchid, string StartDate, string EndDate)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetCustomerAdvanceSummary", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@BranchId", Branchid);
            cmd.Parameters.AddWithValue("@StartDate", StartDate);
            cmd.Parameters.AddWithValue("@EndDate", EndDate);

            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetClosingSummaey(int Branchid, string StartDate, string EndDate)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetDailyClosing", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Branchid", Branchid);
            cmd.Parameters.AddWithValue("@StartDate", StartDate);
            cmd.Parameters.AddWithValue("@EndDate", EndDate);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            return dt;
        }


        public DataTable GetClosingSaleDetail(int Branchid, string StartDate, string EndDate)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetDailyClosingSaleDetail", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Branchid", Branchid);
            cmd.Parameters.AddWithValue("@StartDate", StartDate);
            cmd.Parameters.AddWithValue("@EndDate", EndDate);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            return dt;
        }


        public DataTable GetClosingExpenseDetail(int Branchid, string StartDate, string EndDate)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetDailyClosingExpenseDetail", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Branchid", Branchid);
            cmd.Parameters.AddWithValue("@StartDate", StartDate);
            cmd.Parameters.AddWithValue("@EndDate", EndDate);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            return dt;
        }


        public DataTable GetClosingEmploueeService(int Branchid, string StartDate, string EndDate)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetDailyClosingEmployeeService", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Branchid", Branchid);
            cmd.Parameters.AddWithValue("@StartDate", StartDate);
            cmd.Parameters.AddWithValue("@EndDate", EndDate);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            return dt;
        }


        public DataTable GetClosingEmpSaleDetail(int Branchid, string StartDate, string EndDate)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetDailyClosingEmpSaleDetail", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Branchid", Branchid);
            cmd.Parameters.AddWithValue("@StartDate", StartDate);
            cmd.Parameters.AddWithValue("@EndDate", EndDate);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            return dt;
        }


        public DataTable GetCashDinomenation(int Branchid, string StartDate, string EndDate)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetClosingDenomination", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@BranchId", Branchid);
            cmd.Parameters.AddWithValue("@StartDate", StartDate);
            cmd.Parameters.AddWithValue("@EndDate", EndDate);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetReportSetup()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("ReportSetup", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetPhoneForClosingReportSharing()
        {
            try
            {
                // #region agent log (H3) - SP call entry
                Dbg("enter", "sp=GetPhoneForClosingReportSharing");
                // #endregion

                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("GetPhoneForClosingReportSharing", con);
                cmd.CommandType = CommandType.StoredProcedure;

                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);

                // #region agent log (H3) - SP call exit
                Dbg("exit", "rows=" + dt.Rows.Count.ToString() + ",cols=" + dt.Columns.Count.ToString());
                // #endregion

                return dt;
            }
            catch (Exception ex)
            {
                // #region agent log (H3) - SP call exception
                try
                {
                    Dbg("exception", ex.GetType().FullName + ":" + ex.Message);
                }
                catch { }
                // #endregion
                throw;
            }
        }

        public DataTable GetUserName(int User_ID)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("select * from Users where active = 1 and User_Id = @Users_Id", con);
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@Users_Id", User_ID);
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
    }
}
