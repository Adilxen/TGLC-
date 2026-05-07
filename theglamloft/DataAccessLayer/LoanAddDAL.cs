using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Remoting.Metadata.W3cXsd2001;

namespace DataAccessLayer
{
    public class LoanAddDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable AdminGetEmployees(int BranchId)
        {
            try
            {
                //string dateString = "05/05/2023"; // replace with your string representation of date
                //DateTime joinDate = DateTime.ParseExact(dateString, "dd/MM/yyyy", CultureInfo.InvariantCulture); // convert to DateTime
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetEmpforLoan", con);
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
                cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32(99999999));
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
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetEmpforLoan", con);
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

        public DataTable CheckEmpLoan(int EmployeeId)
        {
            try
            {   //checking if employee's loan complete
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminCheckEmployeeLoan", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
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

        //public DataTable CheckEmpLoan(int EmployeeId)
        //{
        //    try
        //    {   //checking if employee's loan complete
        //        SqlConnection con = new SqlConnection(constr);
        //        SqlCommand cmd = new SqlCommand("select top(1) e.Employee_Code, e.Employee_Name, a.* from Loan_Master a inner join Employees e on e.Employee_Id = a.Employee_Id where a.Employee_Id = @EmployeeId order by Loan_Id Desc", con);
        //        cmd.CommandType = System.Data.CommandType.Text;
        //        cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
        //        DataTable dt = new DataTable();
        //        SqlDataAdapter sda = new SqlDataAdapter(cmd);
        //        sda.Fill(dt);
        //        return dt;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        public DataTable GetEmpSalary(int EmployeeId)
        {
            try
            {   //checking if employee's loan complete
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("select * from Employees where Employee_Id = @EmployeeId", con);
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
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
        public DataTable GetPaymentMode()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from PaymentMode", con);
            cmd.CommandType = System.Data.CommandType.Text;
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            return dt;
        }


        public void SaveLoanMaster(int EmployeeId, decimal LoanAmount, DateTime LoanApproveMonth, int ApprovalPerson, string AttachmentImgDoc, int PaymentModeId, DateTime LoanPaymentDate, int LoanTypeId, int BranchId, int InsertUser)
        {
            DataTable dt = new DataTable();
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("AdminInsertLoanMaster", objConn, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                    cmd.Parameters.AddWithValue("@LoanAmount", LoanAmount);
                    cmd.Parameters.AddWithValue("@LoanApproveMonth", LoanApproveMonth);
                    cmd.Parameters.AddWithValue("@ApprovalPerson", ApprovalPerson);
                    cmd.Parameters.AddWithValue("@AttachmentImgDoc", AttachmentImgDoc);
                    cmd.Parameters.AddWithValue("@PaymentModeId", PaymentModeId);
                    cmd.Parameters.AddWithValue("@LoanPaymentDate", LoanPaymentDate);
                    cmd.Parameters.AddWithValue("@LoanTypeId", LoanTypeId);
                    cmd.Parameters.AddWithValue("@BranchId", BranchId);
                    cmd.Parameters.AddWithValue("@InsertUser", InsertUser);

                    cmd.ExecuteNonQuery();
                                      
                   
                    objTrans.Commit();
                   
                }
                catch (Exception ex)
                {

                    objTrans.Rollback();
                   
                }
                finally
                {
                    objConn.Close();
                }
            }
        }
        public DataTable GetMasterDataForView(int LoanId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select e.Employee_Code, lm.* from Loan_Master lm inner join Employees e on e.Employee_Id = lm.Employee_Id where Loan_Id = @LoanId", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@LoanId", LoanId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetLoanInstallments(int LoanId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select Installment_No, ld.Deduction_Amount, Installment_Date, 0 as 'IsNew' from Loan_Detail ld inner join Loan_Master lm on lm.Loan_Id = ld.LoanMaster_Id where lm.Loan_Id = @LoanId and ld.Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@LoanId", LoanId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public DataTable CheckEmpLoanLastMonth(int EmployeeId)
        {
            try
            {   //checking if employee's loan complete
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminCheckEmpLoanLastMonth", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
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
        public DataTable GetLoanType()
        {
            try
            {   //checking if employee's loan complete
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * from Loan_Type where Active = 1", con);
                cmd.CommandType = CommandType.Text;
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
