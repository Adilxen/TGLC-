using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class AddAdvanceFormDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetEmployee(string EmployeeCode, string EmployeeName, int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetEmployeesLookupForAdvance", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeId", 0);
            cmd.Parameters.AddWithValue("@EmployeeCode", EmployeeCode);
            cmd.Parameters.AddWithValue("@EmployeeName", EmployeeName);
            cmd.Parameters.AddWithValue("@PhoneNo", "");
            cmd.Parameters.AddWithValue("@JoiningDate", null);
            cmd.Parameters.AddWithValue("@EmpCategory", "");
            cmd.Parameters.AddWithValue("@BranchId", BranchId);
            cmd.Parameters.AddWithValue("@Active", 1);
            cmd.Parameters.AddWithValue("@Page_Number", 1);
            cmd.Parameters.AddWithValue("@Page_Size", 10);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetBranch()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Branch where Active = 1", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetApprovelperson(int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Employees where Emp_Category = 2 and Active = 1 and Branch_Id = @Branchid", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@Branchid", BranchId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public int Employeewisebrancid(string Employeecode)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("select Branch_Id from Employees where Employee_Code = @code", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@code", Employeecode);
            object result = cmd.ExecuteScalar();
            if (result != null && result != DBNull.Value)
            {
                int branchid = Convert.ToInt32(result);
                return branchid;
            }
            else
            {
                return 0;
            }
        }

        public void SaveAdvance(int Employeeid, int Branchid, decimal AdvanceAmount, string ApprovalImage, int ApprovalPersonid, int PaymentMode, int InsertUser)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("InsertEmployeeAdvance", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeId", Employeeid);
            cmd.Parameters.AddWithValue("@BranchId", Branchid);
            cmd.Parameters.AddWithValue("@AdvanceAmt", AdvanceAmount);
            cmd.Parameters.AddWithValue("@ApprovalImage", ApprovalImage);
            cmd.Parameters.AddWithValue("@ApprovalPersonId", ApprovalPersonid);
            cmd.Parameters.AddWithValue("@PaymentMode", PaymentMode);
            cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
            cmd.ExecuteNonQuery();
            con.Close();
        }


        public int GetEmployeeid(string EmpCode)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("select Employee_id from Employees where Employee_Code = @code", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@code", EmpCode);
            object result = cmd.ExecuteScalar();
            if (result != null && result != DBNull.Value)
            {
                int empcode = Convert.ToInt32(result);
                return empcode;
            }
            else
            {
                return 0;
            }
        }


        public DataTable GetDataForView(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select e.Employee_Code,e.Employee_Name,ea.Branch_Id,ea.Advance_Amount,ea.Approval_Person_Id,ea.paymentmode,ea.Approval_Image from Employee_Advance ea inner join Employees e on e.Employee_Id = ea.Employee_Id where ea.Advance_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public DataTable CheckEmployeeAdvance(string EmployeeCode, int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminCheckEmployeeAdvance", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeCode", EmployeeCode);
            cmd.Parameters.AddWithValue("@BranchId", BranchId);
            cmd.Parameters.AddWithValue("@Date", DateTime.Now.ToString("yyyy-MM-dd"));
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
    }
}
