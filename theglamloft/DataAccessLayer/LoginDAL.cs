using AjaxControlToolkit.HtmlEditor.ToolbarButtons;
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
    public class LoginDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetBranch()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * From Branch Where Active = 1", con);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public DataTable isvalid(string username, string password, int branch, int IsSuperAdmin)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("select * from users where user_name=@User and password=@password and IsSuperAdmin = @IsSuperAdmin and active = 1 and branch_id=@branch", con);
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@User", username);
                cmd.Parameters.AddWithValue("@password", password);
                cmd.Parameters.AddWithValue("@branch", branch);
                cmd.Parameters.AddWithValue("@IsSuperAdmin", IsSuperAdmin);
                con.Open();
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                con.Close();
                return dt;
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        //Shahzeb Code to get User ID and Password for session
        //public int GetUserId(string UserName, string Password, int Branch)
        //{
        //    try
        //    {
        //        SqlConnection con = new SqlConnection(constr);
        //        SqlCommand cmd = new SqlCommand("SELECT User_Id FROM Users WHERE User_Name=@User AND Password=@password AND active = 1 AND Branch_id=@branch", con);
        //        cmd.CommandType = System.Data.CommandType.Text;
        //        cmd.Parameters.AddWithValue("@User", UserName);
        //        cmd.Parameters.AddWithValue("@password", Password);
        //        cmd.Parameters.AddWithValue("@branch", Branch);
        //        con.Open();
        //        object result = cmd.ExecuteScalar();
        //        con.Close();
        //        if (result != null)
        //        {
        //            return Convert.ToInt32(result);
        //        }
        //        else
        //        {
        //            return 0;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        /// <summary>
        /// Get Manager Emails - Users with Role_Id = 9 (Manager Role)
        /// </summary>
        /// <returns>DataTable containing Manager user details including Email</returns>
        public DataTable GetManagerEmails()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("GetManagerEmails", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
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
