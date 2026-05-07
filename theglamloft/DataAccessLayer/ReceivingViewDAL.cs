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
    public class ReceivingViewDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetReceiving (int BranchId)
        {
            SqlConnection con = new SqlConnection (constr);
            SqlCommand cmd = new SqlCommand("AdminGetReceiving", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ReceivingId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@ReceivingNo", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@Vendor", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@TotalAmount", Convert.ToDecimal("0"));
            cmd.Parameters.AddWithValue("@RecDate", "");
            cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32("10"));
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill (dt);
            return dt;
        }

        public DataTable ReceivingSearchFilter(string ReceiveNo, string Vendor, decimal TotalAmount, string RecDate, int BranchId, int PageNo, int NoofRecord)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetReceiving", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ReceivingId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@ReceivingNo", ReceiveNo);
            cmd.Parameters.AddWithValue("@Vendor", Vendor);
            cmd.Parameters.AddWithValue("@TotalAmount", TotalAmount);
            cmd.Parameters.AddWithValue("@RecDate", RecDate);
            cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Number", PageNo);
            cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public void DeleteRecMaster(int id, int UserId)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("update Receiving_Master set Active = 0, Update_Date = GETDATE(), Update_User = @UserId where Receiving_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@UserId", UserId);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void DeleteRecDetail(int id, int UserId)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("update Receiving_Detail set Active = 0, Update_Date = GETDATE(), Update_User = @UserId where Receiving_Master_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@UserId", UserId);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void DeleteFromStock(int id, int UserId)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("Update Stock set Active = 0, Update_User = @UserId, Update_Date = GetDate() where Receiving_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@UserId", UserId);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void DeleteFromGL(int id, int UserId)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("Update General_Ledger set Active = 0, Update_User = @UserId, Update_Date = GETDATE() where Receiving_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@UserId", UserId);
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}
