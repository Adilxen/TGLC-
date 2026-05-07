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
    public class UserViewDAL
    {
        string constring = ConfigurationManager.ConnectionStrings["Model"].ToString();

        public DataTable GetUser(int BranchId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand("Get_Users",con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@UserName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@PhoneNo", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@Email", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
                cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32(10));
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

        public DataTable FilterUser(string UserName, string Email, string PhoneNo, int BranchId, int PageNo, int NoofRecord)
        {
            try
            {
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand("Get_Users", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@UserName", UserName);
                cmd.Parameters.AddWithValue("@PhoneNo", PhoneNo);
                cmd.Parameters.AddWithValue("@Email", Email);
                cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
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
        public DataTable FilterUser1(int BranchId, int PageNo, int NoofRecord)
        {
            try
            {
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand("Get_Users", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@id", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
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
        public DataTable DeleteUser(int userid, int ModifyUser)
        {
            SqlConnection con = new SqlConnection(constring);
            SqlCommand cmd = new SqlCommand("update Users set Active = 0, Modify_Date = GETDATE(), Modify_User = @ModifyUser where User_Id = @userid", con);
            cmd.CommandType = System.Data.CommandType.Text;
            cmd.Parameters.AddWithValue("@userid", userid);
            cmd.Parameters.AddWithValue("@ModifyUser", ModifyUser);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            return dt;
        }

    }
}
