using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;

namespace DataAccessLayer
{
    public class LoanDeductViewDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetLoanDeduct(int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetLoanDeduct", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@LoanId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@EmployeeCode", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@EmployeeName", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@DeductionDate", "");
            cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32("10"));
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable LoanDeductSearchFilter(string EmployeeCode, string EmployeeName, string DeductionDate, int BranchId, int PageNo, int NoofRecord)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetLoanDeduct", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@LoanId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@EmployeeCode", EmployeeCode);
            cmd.Parameters.AddWithValue("@EmployeeName", EmployeeName);
            cmd.Parameters.AddWithValue("@DeductionDate", DeductionDate);
            cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Number", PageNo);
            cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        
        public DataTable CheckLoanSalaryProcess(int LoanDeductionId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Loan_Deduction ld inner join Salary_Detail sd on sd.LoanDeduction_Id = ld.LoanDeduction_Id where ld.LoanDeduction_Id = @LoanDeductionId", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@LoanDeductionId", LoanDeductionId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
    }
}
