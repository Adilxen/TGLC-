using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class SalaryProcessDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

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

        public DataTable ProcessSalary(int Branchid, string Date)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("SalaryProcess", con);
            cmd.CommandTimeout = 0;
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@BranchId", Branchid);
            cmd.Parameters.AddWithValue("@Date", Date);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public void SaveSalary (int Branchid, string SalaryMonth, decimal TotalSalaryAmount, int InsertUser, DataTable dtSalary)
        {
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("InsertSalaryMaster", objConn, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@BranchId",Branchid );
                    cmd.Parameters.AddWithValue("@SalaryMonth", SalaryMonth);
                    cmd.Parameters.AddWithValue("@TotalSalaryAmount", TotalSalaryAmount);
                    cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                    cmd.ExecuteNonQuery();

                    int Count = 0;

                    if (dtSalary != null && dtSalary.Rows.Count > 0)
                    {
                        for (int i = 0; i <= dtSalary.Rows.Count - 1; i++)
                        {
                            SqlCommand cmdDetail = new SqlCommand("InsertSalaryDetail", objConn, objTrans);
                            cmdDetail.CommandType = System.Data.CommandType.StoredProcedure;
                            cmdDetail.Parameters.AddWithValue("@BranchId", Convert.ToInt32(dtSalary.Rows[i]["Branch_Id"]));
                            cmdDetail.Parameters.AddWithValue("@EmployeeId", Convert.ToInt32(dtSalary.Rows[i]["Employee_Id"]));
                            cmdDetail.Parameters.AddWithValue("@BasicSalary", Convert.ToInt32(dtSalary.Rows[i]["Employee_Salary"]));
                            cmdDetail.Parameters.AddWithValue("@DeductableAllownce", Convert.ToInt32(dtSalary.Rows[i]["Deductable_Allownce"]));
                            cmdDetail.Parameters.AddWithValue("@TotalDaysofMonth", Convert.ToInt32(dtSalary.Rows[i]["TotalDays"]));
                            cmdDetail.Parameters.AddWithValue("@PerDaySalary", Convert.ToInt32(dtSalary.Rows[i]["PerdaySalary"]));
                            cmdDetail.Parameters.AddWithValue("@PerdayAllowance", Convert.ToInt32(dtSalary.Rows[i]["PerdayAllowance"]));
                            cmdDetail.Parameters.AddWithValue("@NoofPresentDays", Convert.ToInt32(dtSalary.Rows[i]["Present_Days"]));
                            cmdDetail.Parameters.AddWithValue("@OffDays", Convert.ToInt32(dtSalary.Rows[i]["Off_Days"]));
                            cmdDetail.Parameters.AddWithValue("@CompensatedDays", Convert.ToInt32(dtSalary.Rows[i]["Compensated_Days"]));
                            cmdDetail.Parameters.AddWithValue("@AbsentDays", Convert.ToInt32(dtSalary.Rows[i]["Absent_Days"]));
                            cmdDetail.Parameters.AddWithValue("@GrossSalary", Convert.ToInt32(dtSalary.Rows[i]["Gross_Salary"]));
                            cmdDetail.Parameters.AddWithValue("@NonDeductableAllownce", Convert.ToInt32(dtSalary.Rows[i]["NonDeductable_Allownce"]));
                            cmdDetail.Parameters.AddWithValue("@Commission", Convert.ToInt32(dtSalary.Rows[i]["Commission"]));
                            object loanDeductionIdValue = dtSalary.Rows[i]["LoanDeduction_Id"];
                            cmdDetail.Parameters.AddWithValue("@LoanDeductionId", loanDeductionIdValue != DBNull.Value ? Convert.ToInt32(loanDeductionIdValue) : (object)DBNull.Value);
                            cmdDetail.Parameters.AddWithValue("@LoanAmount", Convert.ToInt32(dtSalary.Rows[i]["Loan_Amount"]));
                            cmdDetail.Parameters.AddWithValue("@AdvanceAmount", Convert.ToInt32(dtSalary.Rows[i]["Advance_Amount"]));
                            object OtherSalIdValue = dtSalary.Rows[i]["Salary_Other_Id"];
                            cmdDetail.Parameters.AddWithValue("@SalaryOtherId", OtherSalIdValue != DBNull.Value ? Convert.ToInt32(OtherSalIdValue) : (object)DBNull.Value);
                            cmdDetail.Parameters.AddWithValue("@OtherEarning", Convert.ToInt32(dtSalary.Rows[i]["Other_Earning"]));
                            cmdDetail.Parameters.AddWithValue("@OtherEarningDesc", Convert.ToString(dtSalary.Rows[i]["Other_EarningDesc"]));
                            cmdDetail.Parameters.AddWithValue("@OtherDeduction", Convert.ToInt32(dtSalary.Rows[i]["Other_Deduction"]));
                            cmdDetail.Parameters.AddWithValue("@OtherDeductionDesc", Convert.ToString(dtSalary.Rows[i]["Other_DeductionDesc"]));
                            cmdDetail.Parameters.AddWithValue("@Bonus", Convert.ToInt32(dtSalary.Rows[i]["Bonus"]));
                            cmdDetail.Parameters.AddWithValue("@RemainingCredit", Convert.ToInt32(dtSalary.Rows[i]["Remaining_Credit"]));
                            cmdDetail.Parameters.AddWithValue("@ServiceDeduction", Convert.ToInt32(dtSalary.Rows[i]["Service_Deduction"]));
                            cmdDetail.Parameters.AddWithValue("@NetSalary", Convert.ToInt32(dtSalary.Rows[i]["NetSalary"]));
                            cmdDetail.Parameters.AddWithValue("@OpeningLeaves", Convert.ToInt32(dtSalary.Rows[i]["Opening_Leaves"]));
                            cmdDetail.Parameters.AddWithValue("@OpeningLoan", Convert.ToInt32(dtSalary.Rows[i]["Opening_Loan"]));
                            cmdDetail.Parameters.AddWithValue("@InsertUser", InsertUser);
                            cmdDetail.ExecuteNonQuery();
                            Count += 1;
                        }

                        //Adding Code to update loaddetail and LoanMaster
                        foreach (DataRow dtrow in dtSalary.Rows)
                        {
                            if (dtrow["LoanDeduction_Id"] != DBNull.Value)
                            {
                                int loanDetailId = Convert.ToInt32(dtrow["LoanDeduction_Id"]);
                                SqlCommand cmdLoan = new SqlCommand("AdminUpdateLoanStatus", objConn, objTrans);
                                cmdLoan.CommandType = System.Data.CommandType.StoredProcedure;
                                cmdLoan.Parameters.AddWithValue("@LoanDetailId", Convert.ToInt32(loanDetailId));

                                cmdLoan.ExecuteNonQuery();

                            }
                        }


                        objTrans.Commit();
                    }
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


        public DataTable CheckSalaryProcess(string SalaryDate, int BranchId)//adding branch param bcz malir salary process is not saving
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Salary_Master where Salary_Month = @SalaryDate and Branch_Id = @BranchId", con); 
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@SalaryDate", SalaryDate);
            cmd.Parameters.AddWithValue("@BranchId", BranchId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;

        }

        public int GetDebitAccountId1()
        {
            int debitAccountId = 0;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT Subsidiary_Account_Id FROM Subsidiary_Account WHERE Subsidiary_Account_Title = 'Salary Expense'", con))
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        debitAccountId = Convert.ToInt32(result);
                    }
                }
            }
            return debitAccountId;
        }

        public int GetCreditAccountId1()
        {
            int creditAccountId = 0;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("select Subsidiary_Account_Id from Subsidiary_Account where Subsidiary_Account_Title = 'Salary Payable'", con))
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        creditAccountId = Convert.ToInt32(result);
                    }
                }
            }
            return creditAccountId;
        }

        public void InsertJV(string code, int debitid, int creditid, decimal amount, string Des, DateTime voucherdate, int userid, int branchid)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("AdminInsertJournalVoucher", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@JVCode", code);
            cmd.Parameters.AddWithValue("@DebitAccountId", debitid);
            cmd.Parameters.AddWithValue("@CreditAccountId", creditid);
            cmd.Parameters.AddWithValue("@Amount", amount);
            cmd.Parameters.AddWithValue("@Description", Des);
            cmd.Parameters.AddWithValue("@VoucherDate", voucherdate);
            cmd.Parameters.AddWithValue("@InsertUser", userid);
            cmd.Parameters.AddWithValue("@BranchId", branchid);
            cmd.ExecuteNonQuery();
            con.Close();

        }


        public int GetDebitAccountId2()
        {
            int debitAccountId = 0;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("select Subsidiary_Account_Id from Subsidiary_Account where Subsidiary_Account_Title = 'Salary Payable'", con))
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        debitAccountId = Convert.ToInt32(result);
                    }
                }
            }
            return debitAccountId;
        }

        public int GetCreditAccountId2()
        {
            int creditAccountId = 0;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("select Subsidiary_Account_Id from Subsidiary_Account where Subsidiary_Account_Title = 'Employee Loan Receivable'", con))
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        creditAccountId = Convert.ToInt32(result);
                    }
                }
            }
            return creditAccountId;
        }

        public int GetDebitAccountId3()
        {
            int debitAccountId = 0;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("select Subsidiary_Account_Id from Subsidiary_Account where Subsidiary_Account_Title = 'Salary Payable'", con))
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        debitAccountId = Convert.ToInt32(result);
                    }
                }
            }
            return debitAccountId;
        }

        public int GetCreditAccountId3()
        {
            int creditAccountId = 0;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("select Subsidiary_Account_Id from Subsidiary_Account where Subsidiary_Account_Title = 'Employee Advance Receivable'", con))
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        creditAccountId = Convert.ToInt32(result);
                    }
                }
            }
            return creditAccountId;
        }
        public int GetCreditAccount(string AccountNo)
        {
            int creditAccountId = 0;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("select Subsidiary_Account_Id from Subsidiary_Account where Account_No = @AccountNo", con))
                {
                    con.Open();
                    cmd.Parameters.AddWithValue("@AccountNo", AccountNo);
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        creditAccountId = Convert.ToInt32(result);
                    }
                }
            }
            return creditAccountId;
        }
        public DataTable ProcessSalarybyEmpId(int EmployeeId, int Branchid, string Date)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetSalaryProcessEmpId", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
            cmd.Parameters.AddWithValue("@BranchId", Branchid);
            cmd.Parameters.AddWithValue("@Date", Date);
            //cmd.Parameters.AddWithValue("@PrevDate", DateTime.Now.AddMonths(-1).ToString("yyyy-MM-dd"));
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable CheckEmployeeLoanExist(int EmployeeId, string EmployeeCode, string EmployeeName, int BranchId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetLoanRemainEmp", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                cmd.Parameters.AddWithValue("@EmployeeCode", EmployeeCode);
                cmd.Parameters.AddWithValue("@EmployeeName", EmployeeName);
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
        public DataTable GetRecoverableAttendance(int EmployeeId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetRecoverableAttendance", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public void UpdateAttendance(int AttendanceId, int EmployeeId, int IsRecoverable, int IsLeave, int InsertUser)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("AdminUpdateIsRecovered", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AttendanceId", AttendanceId);
                cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                cmd.Parameters.AddWithValue("@IsRecoverable", IsRecoverable);
                cmd.Parameters.AddWithValue("@IsLeave", IsLeave);
                cmd.Parameters.AddWithValue("@ModifyUser", InsertUser);
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }
        public DataTable GetCurrentMonAbsents(int EmployeeId, string Date)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetCurrentMonMissingDates", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
            cmd.Parameters.AddWithValue("@Date", Date);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public void AdminInsertIsRecoverable(int EmployeeId, DateTime InDate, DateTime? OutDate, int IsRecoverable, int IsLeave, int BranchId, int InsertUser)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("AdminInsertIsRecoverable", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                cmd.Parameters.AddWithValue("@InDate", InDate);
                cmd.Parameters.AddWithValue("@OutDate", OutDate);
                cmd.Parameters.AddWithValue("@IsRecoverable", IsRecoverable);
                cmd.Parameters.AddWithValue("@IsLeave", IsLeave);
                cmd.Parameters.AddWithValue("@BranchId", BranchId);
                cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }
        public void AdminInsertLeaveRecovery(int IsRecovered, int BranchId, DateTime RecoveredDate,  int InsertUser)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("AdminInsertLeaveRecovery", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@IsRecovered", IsRecovered);
                cmd.Parameters.AddWithValue("@BranchId", BranchId);
                cmd.Parameters.AddWithValue("@RecoveredDate", RecoveredDate);
                cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }
        public DataTable CheckLeaveRecovery(string Date, int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from LeaveRecovery where  Branch_Id = @BranchId and convert(date,Recovered_Date) >= (DATEFROMPARTS(YEAR(@Date), MONTH(@Date), 1)) and convert(date,Recovered_Date) <= (EOMONTH(@Date))", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@Date", Date);
            cmd.Parameters.AddWithValue("@BranchId", BranchId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;

        }
        public void SaveLoanMaster(int EmployeeId, decimal LoanAmount, DateTime LoanApproveMonth, int ApprovalPerson, int PaymentModeId, DateTime LoanPaymentDate, int LoanTypeId, int BranchId, int InsertUser)
        {
            DataTable dt = new DataTable();
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("AdminInsertLoanfromAdvance", objConn, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                    cmd.Parameters.AddWithValue("@LoanAmount", LoanAmount);
                    cmd.Parameters.AddWithValue("@LoanApproveMonth", LoanApproveMonth);
                    cmd.Parameters.AddWithValue("@ApprovalPerson", ApprovalPerson);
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
        public int GetDebitAccountId4(string Title)
        {
            int debitAccountId = 0;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("select Subsidiary_Account_Id from Subsidiary_Account where Subsidiary_Account_Title = @Title", con))
                {
                    con.Open();
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@Title", Title);
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        debitAccountId = Convert.ToInt32(result);
                    }
                }
            }
            return debitAccountId;
        }
        public DataTable CheckCurrMonAdvance(int EmployeeId, string Date, int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Update Employee_Advance set AdvancetoLoan = 1 where Branch_Id = @BranchId and Employee_Id = @EmployeeId and convert(date,Inser_Date) >= (DATEFROMPARTS(YEAR(@Date), MONTH(@Date), 1)) and convert(date,Inser_Date) <= (EOMONTH(@Date))", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
            cmd.Parameters.AddWithValue("@Date", Date);
            cmd.Parameters.AddWithValue("@BranchId", BranchId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;

        }
        //public void SaveSalaryDraft(DataTable dtSalary, string SalaryMonth, int InsertUser)
        //{
        //    SqlTransaction objTrans = null;
        //    using (SqlConnection objConn = new SqlConnection(constr))
        //    {
        //        try
        //        {
        //            objConn.Open();
        //            objTrans = objConn.BeginTransaction();
                    
        //            int Count = 0;

        //            if (dtSalary != null && dtSalary.Rows.Count > 0)
        //            {
        //                for (int i = 0; i <= dtSalary.Rows.Count - 1; i++)
        //                {
        //                    SqlCommand cmdDetail = new SqlCommand("InsertSalaryDraft", objConn, objTrans);
        //                    cmdDetail.CommandType = System.Data.CommandType.StoredProcedure;
        //                    cmdDetail.Parameters.AddWithValue("@EmployeeId", Convert.ToInt32(dtSalary.Rows[i]["Employee_Id"]));
        //                    cmdDetail.Parameters.AddWithValue("@EmployeeCode", Convert.ToString(dtSalary.Rows[i]["Employee_Code"]));
        //                    cmdDetail.Parameters.AddWithValue("@EmployeeName", Convert.ToString(dtSalary.Rows[i]["Employee_Name"]));
        //                    cmdDetail.Parameters.AddWithValue("@BranchId", Convert.ToInt32(dtSalary.Rows[i]["Branch_Id"]));
        //                    cmdDetail.Parameters.AddWithValue("@AccountNo", Convert.ToString(dtSalary.Rows[i]["Account_No"]));
        //                    cmdDetail.Parameters.AddWithValue("@EmployeeSalary", Convert.ToInt32(dtSalary.Rows[i]["Employee_Salary"]));
        //                    cmdDetail.Parameters.AddWithValue("@DeductableAllownce", Convert.ToInt32(dtSalary.Rows[i]["Deductable_Allownce"]));
        //                    cmdDetail.Parameters.AddWithValue("@TotalDaysofMonth", Convert.ToInt32(dtSalary.Rows[i]["TotalDays"]));
        //                    cmdDetail.Parameters.AddWithValue("@PerDaySalary", Convert.ToInt32(dtSalary.Rows[i]["PerdaySalary"]));
        //                    cmdDetail.Parameters.AddWithValue("@PerdayAllowance", Convert.ToInt32(dtSalary.Rows[i]["PerdayAllowance"]));
        //                    cmdDetail.Parameters.AddWithValue("@NoofPresentDays", Convert.ToInt32(dtSalary.Rows[i]["Present_Days"]));
        //                    cmdDetail.Parameters.AddWithValue("@OffDays", Convert.ToInt32(dtSalary.Rows[i]["Off_Days"]));
        //                    cmdDetail.Parameters.AddWithValue("@CompensatedDays", Convert.ToInt32(dtSalary.Rows[i]["Compensated_Days"]));
        //                    cmdDetail.Parameters.AddWithValue("@AbsentDays", Convert.ToInt32(dtSalary.Rows[i]["Absent_Days"]));
        //                    cmdDetail.Parameters.AddWithValue("@GrossSalary", Convert.ToInt32(dtSalary.Rows[i]["Gross_Salary"]));
        //                    cmdDetail.Parameters.AddWithValue("@NonDeductableAllownce", Convert.ToInt32(dtSalary.Rows[i]["NonDeductable_Allownce"]));
        //                    cmdDetail.Parameters.AddWithValue("@Commission", Convert.ToInt32(dtSalary.Rows[i]["Commission"]));
        //                    object loanDeductionIdValue = dtSalary.Rows[i]["LoanDeduction_Id"];
        //                    cmdDetail.Parameters.AddWithValue("@LoanDeductionId", loanDeductionIdValue != DBNull.Value ? Convert.ToInt32(loanDeductionIdValue) : (object)DBNull.Value);
        //                    cmdDetail.Parameters.AddWithValue("@LoanAmount", Convert.ToInt32(dtSalary.Rows[i]["Loan_Amount"]));
        //                    cmdDetail.Parameters.AddWithValue("@AdvanceAmount", Convert.ToInt32(dtSalary.Rows[i]["Advance_Amount"]));
        //                    object OtherSalIdValue = dtSalary.Rows[i]["Salary_Other_Id"];
        //                    cmdDetail.Parameters.AddWithValue("@SalaryOtherId", OtherSalIdValue != DBNull.Value ? Convert.ToInt32(OtherSalIdValue) : (object)DBNull.Value);
        //                    cmdDetail.Parameters.AddWithValue("@OtherEarning", Convert.ToInt32(dtSalary.Rows[i]["Other_Earning"]));
        //                    cmdDetail.Parameters.AddWithValue("@OtherEarningDesc", Convert.ToString(dtSalary.Rows[i]["Other_EarningDesc"]));
        //                    cmdDetail.Parameters.AddWithValue("@OtherDeduction", Convert.ToInt32(dtSalary.Rows[i]["Other_Deduction"]));
        //                    cmdDetail.Parameters.AddWithValue("@OtherDeductionDesc", Convert.ToString(dtSalary.Rows[i]["Other_DeductionDesc"]));
        //                    cmdDetail.Parameters.AddWithValue("@Bonus", Convert.ToInt32(dtSalary.Rows[i]["Bonus"]));
        //                    cmdDetail.Parameters.AddWithValue("@NetSalary", Convert.ToInt32(dtSalary.Rows[i]["NetSalary"]));
        //                    cmdDetail.Parameters.AddWithValue("@OpeningLeaves", Convert.ToInt32(dtSalary.Rows[i]["Opening_Leaves"]));
        //                    cmdDetail.Parameters.AddWithValue("@OpeningLoan", Convert.ToInt32(dtSalary.Rows[i]["Opening_Loan"]));
        //                    cmdDetail.Parameters.AddWithValue("@SalaryMonth", SalaryMonth);
        //                    cmdDetail.Parameters.AddWithValue("@InsertUser", InsertUser);
        //                    cmdDetail.ExecuteNonQuery();
        //                    Count += 1;
        //                }
        //                objTrans.Commit();
        //            }
        //        }
        //        catch (Exception ex)
        //        {

        //            objTrans.Rollback();
        //        }
        //        finally
        //        {
        //            objConn.Close();
        //        }
        //    }
        //}
        //public void AdminUpdateCompensateLeave(int CompensatedDays, int EmployeeId)
        //{
        //    using (SqlConnection con = new SqlConnection(constr))
        //    {
        //        con.Open();
        //        SqlCommand cmd = new SqlCommand("AdminUpdateCompensateLeave", con);
        //        cmd.CommandType = System.Data.CommandType.StoredProcedure;
        //        cmd.Parameters.AddWithValue("@CompensatedDays", CompensatedDays);
        //        cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
        //        cmd.ExecuteNonQuery();
        //        con.Close();
        //    }
        //}

        public void AdminDeleteCompensateLeave(string Date, int EmployeeId, int BranchId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DeleteCurrentMonAbsents", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Date", Date);
                cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                cmd.Parameters.AddWithValue("@BranchId", BranchId);
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }
        public void AdminInsertSalaryOther(int EmployeeId, decimal? OtherEarning, string OtherEarningDesc, decimal? OtherDeduction, string OtherDeductionDesc, decimal? Bonus, decimal? ServiceDeduction, string SalaryMonth, int BranchId, int InsertUser)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("AdminInsertSalaryOther", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                cmd.Parameters.AddWithValue("@OtherEarning", OtherEarning);
                cmd.Parameters.AddWithValue("@OtherEarningDesc", OtherEarningDesc);
                cmd.Parameters.AddWithValue("@OtherDeduction", OtherDeduction);
                cmd.Parameters.AddWithValue("@OtherDeductionDesc", OtherDeductionDesc);
                cmd.Parameters.AddWithValue("@Bonus", Bonus);
                cmd.Parameters.AddWithValue("@ServiceDeduction", ServiceDeduction);
                cmd.Parameters.AddWithValue("@SalaryMonth", SalaryMonth);
                cmd.Parameters.AddWithValue("@BranchId", BranchId);
                cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }
        public void AdminUpdateSalaryOther(int SalaryOtherId, int EmployeeId, decimal? OtherEarning, string OtherEarningDesc, decimal? OtherDeduction, string OtherDeductionDesc, decimal? Bonus, decimal? ServiceDeduction, string SalaryMonth, int BranchId, int InsertUser)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("AdminUpdateSalaryOther", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@SalaryOtherId", SalaryOtherId);
                cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                cmd.Parameters.AddWithValue("@OtherEarning", OtherEarning);
                cmd.Parameters.AddWithValue("@OtherEarningDesc", OtherEarningDesc);
                cmd.Parameters.AddWithValue("@OtherDeduction", OtherDeduction);
                cmd.Parameters.AddWithValue("@OtherDeductionDesc", OtherDeductionDesc);
                cmd.Parameters.AddWithValue("@Bonus", Bonus);
                cmd.Parameters.AddWithValue("@ServiceDeduction", ServiceDeduction);
                cmd.Parameters.AddWithValue("@SalaryMonth", SalaryMonth);
                cmd.Parameters.AddWithValue("@BranchId", BranchId);
                cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }
        public DataTable CheckBonus(int EmployeeId ,string SalaryMonth)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select Salary_Other_Id, Bonus, Salary_Month, Employee_Id from Salary_Other where Year(Salary_Month) = Year(@SalaryMonth) and Employee_Id = @EmployeeId and Bonus > 0", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@SalaryMonth", SalaryMonth);
            cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public int GetCreditAccountId4()
        {
            int creditAccountId = 0;
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("select Subsidiary_Account_Id from Subsidiary_Account where Subsidiary_Account_Title = 'Sales Receivable'", con))
                {
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        creditAccountId = Convert.ToInt32(result);
                    }
                }
            }
            return creditAccountId;
        }
        public DataTable GetJVCodeSalaryProcess(int DebitAccId, int CreditAccId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select Top(1) * from Journal_Voucher where DebitAccount_Id = @DebitAccId and CreditAccount_Id = @CreditAccId order by JournalVoucher_Id Desc", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@DebitAccId", DebitAccId);
            cmd.Parameters.AddWithValue("@CreditAccId", CreditAccId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable CheckSalaryProcessSaved(int BranchId)//FS-772
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Salary_Master where Active = 1 and Branch_Id = @BranchId Order by Salary_Master_Id desc", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@BranchId", BranchId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;

        }


        public DataTable GetEmployees(int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Employees where Branch_Id = @BranchId AND Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@BranchId", BranchId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
    }
}
