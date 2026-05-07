using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class PolicyViewFormDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();


        public DataTable GetPolicyData(int Branch)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetPolicy", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PolicyId", 0);
            cmd.Parameters.AddWithValue("@EmployeeName", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@Branch", Branch);
            cmd.Parameters.AddWithValue("@Active", 1);
            cmd.Parameters.AddWithValue("@Page_Number", 1);
            cmd.Parameters.AddWithValue("@Page_Size", 10);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable PolicySearchFilter(int Policyid, string EmployeeName, int branch,  int PageNo, int NoofRecord)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetPolicy", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@PolicyId", Policyid);
            cmd.Parameters.AddWithValue("@EmployeeName", EmployeeName);
            cmd.Parameters.AddWithValue("@Branch", branch);
            cmd.Parameters.AddWithValue("@Active", 1);
            cmd.Parameters.AddWithValue("@Page_Number", PageNo);
            cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public void DeletePolicy(int PolicyId, int User)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("Update Payroll_Policy set Active = 0 , Update_Date = GETDATE() , Update_User = @User where Policy_Id = @policyid", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@policyid", PolicyId);
            cmd.Parameters.AddWithValue("@User", User);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public DataTable GetPolicyDataForEmployeeid(int Policyid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Payroll_Policy where Policy_Id = @policyid", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@policyid", Policyid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public void DeleteEmployeeInOutTime(int employeeid)
        {
            SqlConnection con = new SqlConnection(constr); ;
            con.Open();
            SqlCommand cmd = new SqlCommand("Delete from Employee_InOutTime where Employee_Id = @empid", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@empid", employeeid);
            cmd.ExecuteNonQuery();
            con.Close();
        }


    }
}
