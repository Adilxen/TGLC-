using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class IssuanceViewDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetIssuance(int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetIssuance", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IssuanceId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@IssuanceNo", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@IssuedDate", "");
            cmd.Parameters.AddWithValue("@ProductCode", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@ProductName", Convert.ToString(""));
            //cmd.Parameters.AddWithValue("@IssuedBy", Convert.ToString(""));
            //cmd.Parameters.AddWithValue("@IssuedTo", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32("10"));
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable IssuanceSearchFilter(string IssuanceNo, string IssuedDate, string ProductCode, string ProductName, /*string IssuedBy, string IssuedTo,*/ int BranchId, int PageNo, int NoofRecord)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetIssuance", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@IssuanceId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@IssuanceNo", IssuanceNo);
            cmd.Parameters.AddWithValue("@IssuedDate", IssuedDate);
            cmd.Parameters.AddWithValue("@ProductCode", ProductCode);
            cmd.Parameters.AddWithValue("@ProductName", ProductName);
            //cmd.Parameters.AddWithValue("@IssuedBy", IssuedBy);
            //cmd.Parameters.AddWithValue("@IssuedTo", IssuedTo);
            cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Number", PageNo);
            cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public void DeleteIssueMaster(int id, int UserId)
        {



            SqlConnection con = new SqlConnection(constr);
            con.Open();
            //SqlCommand cmd = new SqlCommand("Update Issuance_Master set Active = 0, Modify_Date = GETDATE(), Modify_User = @UserId where IssuanceMaster_Id = @id", con);
            //cmd.CommandType = CommandType.Text;
            //cmd.Parameters.AddWithValue("@id", id);
            //cmd.Parameters.AddWithValue("@UserId", UserId);
            //cmd.ExecuteNonQuery();
            SqlCommand cmd = new SqlCommand("Select Count(*) from Issuance_Detail where IssuanceMaster_Id = @id and active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            int count = (int)cmd.ExecuteScalar();
            con.Close();

            if (count == 0)
            {
                con.Open();
                SqlCommand cmd1 = new SqlCommand("Update Issuance_Master set Active = 0, Modify_Date = GETDATE(), Modify_User = @UserId where IssuanceMaster_Id = @id", con);
                cmd1.CommandType = CommandType.Text;
                cmd1.Parameters.AddWithValue("@id", id);
                cmd1.Parameters.AddWithValue("@UserId", UserId);
                cmd1.ExecuteNonQuery();
                con.Close();

            }
        }

        public void DeleteIssueDetail(int id, int UserId, string ProductCode)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("Update Issuance_Detail set Active = 0, Modify_Date = GETDATE(), Modify_User = @UserId where IssuanceMaster_Id = @id and product_id = (select product_id from Products where Product_Code = @ProductCode)", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@UserId", UserId);
            cmd.Parameters.AddWithValue("@ProductCode", ProductCode);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void DeleteStock(int Issuancemasterid, string productcode)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("Update Stock set Active = 0 where issuance_id = @issuanceid and Product_Id =(select product_id from Products where Product_Code = @ProductCode)", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@issuanceid", Issuancemasterid);
            cmd.Parameters.AddWithValue("@ProductCode", productcode);
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}
