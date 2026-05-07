using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace DataAccessLayer
{
    public class EmployeeViewDAL
    {
        string constring = ConfigurationManager.ConnectionStrings["Model"].ToString();

        public DataTable AdminGetEmployees(int BranchId)
        {
            try
            {
                //string dateString = "05/05/2023"; // replace with your string representation of date
                //DateTime joinDate = DateTime.ParseExact(dateString, "dd/MM/yyyy", CultureInfo.InvariantCulture); // convert to DateTime
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand("AdminGetEmployees", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@EmployeeCode", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@EmployeeName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@PhoneNo", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@JoiningDate", null);
                cmd.Parameters.AddWithValue("@EmpCategory", Convert.ToString(""));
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

        public DataTable FilterEmployee(string EmployeeCode, string EmployeeName, string PhoneNo, string JoiningDate, string EmpCategory, int BranchId, int PageNo, int NoofRecord)
        {
            try
            {
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand("AdminGetEmployees", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@EmployeeCode", EmployeeCode);
                cmd.Parameters.AddWithValue("@EmployeeName", EmployeeName);
                cmd.Parameters.AddWithValue("@PhoneNo", PhoneNo);
                if (JoiningDate == "")
                {
                    cmd.Parameters.AddWithValue("@JoiningDate", null);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@JoiningDate", DateTime.ParseExact(JoiningDate, "dd/MM/yyyy", CultureInfo.InvariantCulture));
                }                
                cmd.Parameters.AddWithValue("@EmpCategory", @EmpCategory);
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
        public DataTable FilterEmployee1(int BranchId, int PageNo, int NoofRecord)
        {
            try
            {
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand("AdminGetEmployees", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeId", Convert.ToInt32(0));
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
    }
}
