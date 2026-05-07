using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class CustomerFeedbackDAL
    {
        private readonly string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable SyncCustomerFeedbackQueue(int loginUserId, int? branchId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("SyncCustomerFeedbackQueue", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LoginUserId", loginUserId);
                cmd.Parameters.AddWithValue("@BranchId", (object)branchId ?? DBNull.Value);
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
        }

        public DataTable GetPendingCustomerFeedbackGrid(int? branchId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("GetPendingCustomerFeedbackGrid", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BranchId", (object)branchId ?? DBNull.Value);
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
        }

        public DataTable GetFeedbackReceptionists(int? branchId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("GetFeedbackReceptionists", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BranchId", (object)branchId ?? DBNull.Value);
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
        }

        public DataTable SubmitCustomerFeedback(int customerFeedbackId, string feedbackText, int collectedByUserId, int loginUserId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("SubmitCustomerFeedback", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerFeedbackId", customerFeedbackId);
                cmd.Parameters.AddWithValue("@FeedbackText", feedbackText ?? string.Empty);
                cmd.Parameters.AddWithValue("@CollectedByUserId", collectedByUserId);
                cmd.Parameters.AddWithValue("@LoginUserId", loginUserId);
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
        }

        public DataTable GetCustomerFeedbackSummary(DateTime reportDate, int? branchId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("GetCustomerFeedbackSummary", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ReportDate", reportDate);
                cmd.Parameters.AddWithValue("@BranchId", (object)branchId ?? DBNull.Value);
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
        }

        public DataTable GetCustomerFeedbackWhatsAppRecipients()
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("GetCustomerFeedbackWhatsAppRecipients", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
        }

        public DataTable GetCustomerFeedbackFailureEmailRecipients()
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("GetCustomerFeedbackFailureEmailRecipients", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
        }

    }
}
