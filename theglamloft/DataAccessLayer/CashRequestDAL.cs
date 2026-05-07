using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;

namespace DataAccessLayer
{
    public class CashRequestDAL
    {
        private readonly string constr = ConfigurationManager.ConnectionStrings["model"].ToString();
        string MarketingHubDB = ConfigurationManager.ConnectionStrings["MarketingHubDB"].ToString();

        // Default: Fetch all active cash requests (paginated)
        public DataTable GetCashRequests(int pageNumber = 1, int pageSize = 10)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("GetCashRequests", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", 0);
                cmd.Parameters.AddWithValue("@MarketingDB_Id", 0);
                cmd.Parameters.AddWithValue("@Name", "");
                cmd.Parameters.AddWithValue("@Phone_no", "");
                cmd.Parameters.AddWithValue("@IsRecived", DBNull.Value);
                cmd.Parameters.AddWithValue("@Active", 1);
                cmd.Parameters.AddWithValue("@Page_Number", pageNumber);
                cmd.Parameters.AddWithValue("@Page_Size", pageSize);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
        }
        public DataTable SetOTP(int requestId, string otp)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(MarketingHubDB))
            {
                Debug.WriteLine("=====================================");
                Debug.WriteLine("RequestID: " + requestId);
                Debug.WriteLine("OTP: " + otp);
                SqlCommand cmd = new SqlCommand("SetOTP", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Request_Id", requestId);
                cmd.Parameters.AddWithValue("@OTP", otp);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);

                sda.Fill(dt);
            }
            Debug.WriteLine("=====================================");
            Debug.WriteLine("procedure... Result" + dt);

            return dt;
        }

        public DataTable CompleteCashRequest(int requestId, int agentId, int companyId, int points, decimal cash)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("CompleteCashRequest", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Request_Id", requestId);
                    cmd.Parameters.AddWithValue("@Agent_Id", agentId);
                    cmd.Parameters.AddWithValue("@Company_Id", companyId);
                    cmd.Parameters.AddWithValue("@Points", points);
                    cmd.Parameters.AddWithValue("@Cash", cash);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }
        public DataTable CompleteCashRequestMarketing(int requestId, int agentId, int companyId, int points, decimal cash)
        {
            DataTable dt = new DataTable();

            using (SqlConnection con = new SqlConnection(MarketingHubDB))
            {
                using (SqlCommand cmd = new SqlCommand("CompleteCashRequest", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@Request_Id", requestId);
                    cmd.Parameters.AddWithValue("@Agent_Id", agentId);
                    cmd.Parameters.AddWithValue("@Company_Id", companyId);
                    cmd.Parameters.AddWithValue("@Points", points);
                    cmd.Parameters.AddWithValue("@Cash", cash);

                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }

            return dt;
        }


        // Search with filters (pagination included)
        public DataTable GetCashRequestsFiltered(
            int id = 0,
            int marketingDbId = 0,
            string name = "",
            string phoneNo = "",
            bool? isReceived = null,
            bool? active = true,
            int pageNumber = 1,
            int pageSize = 10)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("GetCashRequests", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@MarketingDB_Id", marketingDbId);
                cmd.Parameters.AddWithValue("@Name", name ?? "");
                cmd.Parameters.AddWithValue("@Phone_no", phoneNo ?? "");
                cmd.Parameters.AddWithValue("@IsRecived", (object)isReceived ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Active", (object)active ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Page_Number", pageNumber);
                cmd.Parameters.AddWithValue("@Page_Size", pageSize);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
        }

        public DataTable GetAgentDebitAccount(string AccountNo)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("SELECT * FROM Subsidiary_Account WHERE Account_No = @AccountNo", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@AccountNo", AccountNo);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
    }
}
