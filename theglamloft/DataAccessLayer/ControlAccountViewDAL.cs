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
    public class ControlAccountViewDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetControlAccounts() 
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetControlAccount", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AccountId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@AccountCode", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@AccountTitle", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@MasterAccount", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32("10"));
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable ControlAccountFilterSearch(string Code, string Title, string Master, int PageNo, int NoofRecord)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetControlAccount", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AccountId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@AccountCode", Code);
            cmd.Parameters.AddWithValue("@AccountTitle", Title);
            cmd.Parameters.AddWithValue("@MasterAccount", Master);
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Number", PageNo);
            cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable CheckDelete(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Subsidiary_Account where Control_Account = @id and Active = 1",con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;

        }

        public DataTable DeleteControlAccount(int id, int UserId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("update Control_Account set Active = 0, Update_Date = GETDATE(), Update_User = @UserId where Control_Account_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@UserId", UserId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;

        }

    }
}
