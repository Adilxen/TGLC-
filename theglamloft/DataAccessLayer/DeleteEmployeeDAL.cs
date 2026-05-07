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
    public class DeleteEmployeeDAL
    {
        string constring = ConfigurationManager.ConnectionStrings["Model"].ToString();
        public DataTable DeleteEmployee(int EmployeeId, int UserId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constring);
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Employees SET Active = 0, Modify_Date = GETDATE(), Modify_User = @UserId WHERE Employee_Id = @EmployeeId", con);
                cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                cmd.Parameters.AddWithValue("@UserId", UserId);
                cmd.ExecuteNonQuery();

                SqlCommand cmd1 = new SqlCommand("Update Employee_Benefits set Active = 0, Modify_Date = GETDATE(), Modify_User = @UserId where EmployeeId = @EmployeeId", con);
                cmd1.CommandType = CommandType.Text;
                cmd1.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                cmd1.Parameters.AddWithValue("@UserId", UserId);
                cmd1.ExecuteNonQuery();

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
    }
}
