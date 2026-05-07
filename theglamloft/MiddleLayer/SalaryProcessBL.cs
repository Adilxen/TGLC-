using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class SalaryProcessBL
    {
        SalaryProcessDAL spdal = new SalaryProcessDAL();

        public DataTable GetBranch()
        {
             return spdal.GetBranch();
        }

        public DataTable ProcessSalary(int Branchid, string Date)
        {
            return spdal.ProcessSalary(Branchid, Date);
        }

        public void SaveSalary(int Branchid, string SalaryMonth, decimal TotalSalaryAmount, int InsertUser, DataTable dtSalary)
        {
            spdal.SaveSalary(Branchid, SalaryMonth, TotalSalaryAmount, InsertUser, dtSalary);
        }

        public DataTable CheckSalaryProcess(string SalaryDate, int BranchId)//adding branch param bcz malir salary process is not saving
        {
            return spdal.CheckSalaryProcess(SalaryDate, BranchId);
        }

        public int GetDebitAccountId1()
        {
            return spdal.GetDebitAccountId1();
        }

        public int GetCreditAccountId1()
        {
            return spdal.GetCreditAccountId1();
        }

        public void InsertJV(string code, int debitid, int creditid, decimal amount, string Des, DateTime voucherdate, int userid, int branchid)
        {
            spdal.InsertJV(code, debitid, creditid, amount, Des, voucherdate, userid, branchid);
        }

        public int GetDebitAccountId2()
        {
            return spdal.GetDebitAccountId2();
        }

        public int GetCreditAccountId2()
        {
            return spdal.GetCreditAccountId2();
        }

        public int GetDebitAccountId3()
        {
            return spdal.GetDebitAccountId3();
        }
        public int GetCreditAccountId3()
        {
            return spdal.GetCreditAccountId3();
        }
        public int GetCreditAccount(string AccountNo)
        {
            return spdal.GetCreditAccount(AccountNo);
        }
        public DataTable ProcessSalarybyEmpId(int EmployeeId, int Branchid, string Date)
        {
            return spdal.ProcessSalarybyEmpId(EmployeeId, Branchid, Date);  
        }
        public DataTable CheckEmployeeLoanExist(int EmployeeId, string EmployeeCode, string EmployeeName, int BranchId)
        {
            return spdal.CheckEmployeeLoanExist(EmployeeId, EmployeeCode, EmployeeName, BranchId);
        }
        public DataTable GetRecoverableAttendance(int EmployeeId)
        {
            return spdal.GetRecoverableAttendance(EmployeeId);
        }
        public void UpdateAttendance(int AttendanceId, int EmployeeId, int IsRecoverable, int IsLeave, int InsertUser)
        {
            spdal.UpdateAttendance(AttendanceId, EmployeeId, IsRecoverable, IsLeave, InsertUser);
        }
        public DataTable GetCurrentMonAbsents(int EmployeeId, string Date)
        {
            return spdal.GetCurrentMonAbsents(EmployeeId, Date);
        }
        public void AdminInsertIsRecoverable(int EmployeeId, DateTime InDate, DateTime? OutDate, int IsRecoverable, int IsLeave, int BranchId, int InsertUser)
        {
            spdal.AdminInsertIsRecoverable(EmployeeId, InDate, OutDate, IsRecoverable, IsLeave, BranchId, InsertUser);
        }

        public void AdminInsertLeaveRecovery(int IsRecovered, int BranchId, DateTime RecoveredDate, int InsertUser)
        {
             spdal.AdminInsertLeaveRecovery(IsRecovered, BranchId, RecoveredDate, InsertUser);
        }
        public DataTable CheckLeaveRecovery(string Date, int BranchId)
        {
            return spdal.CheckLeaveRecovery(Date, BranchId);
        }
        public void SaveLoanMaster(int EmployeeId, decimal LoanAmount, DateTime LoanApproveMonth, int ApprovalPerson, int PaymentModeId, DateTime LoanPaymentDate, int LoanTypeId, int BranchId, int InsertUser)
        {
            spdal.SaveLoanMaster(EmployeeId, LoanAmount, LoanApproveMonth, ApprovalPerson, PaymentModeId, LoanPaymentDate, LoanTypeId, BranchId, InsertUser);
        }
        public int GetDebitAccountId4(string Title)
        {
            return spdal.GetDebitAccountId4(Title);
        }
        public DataTable CheckCurrMonAdvance(int EmployeeId, string Date, int BranchId)
        {
            return spdal.CheckCurrMonAdvance(EmployeeId, Date, BranchId);
        }
        //public void SaveSalaryDraft(DataTable dtSalary, string SalaryMonth, int InsertUser)
        //{
        //    spdal.SaveSalaryDraft(dtSalary, SalaryMonth, InsertUser);
        //}
        //public void AdminUpdateCompensateLeave(int CompensatedDays, int EmployeeId)
        //{
        //    spdal.AdminUpdateCompensateLeave(CompensatedDays, EmployeeId);
        //}
        public void AdminDeleteCompensateLeave(string Date, int EmployeeId, int BranchId)
        {
            spdal.AdminDeleteCompensateLeave(Date, EmployeeId, BranchId);
        }
        public void AdminInsertSalaryOther(int EmployeeId, decimal? OtherEarning, string OtherEarningDesc, decimal? OtherDeduction, string OtherDeductionDesc, decimal? Bonus, decimal? ServiceDeduction, string SalaryMonth, int BranchId, int InsertUser)
        {
            spdal.AdminInsertSalaryOther(EmployeeId, OtherEarning, OtherEarningDesc, OtherDeduction, OtherDeductionDesc, Bonus, ServiceDeduction, SalaryMonth, BranchId, InsertUser );
        }
        public void AdminUpdateSalaryOther(int SalaryOtherId, int EmployeeId, decimal? OtherEarning, string OtherEarningDesc, decimal? OtherDeduction, string OtherDeductionDesc, decimal? Bonus, decimal? ServiceDeduction, string SalaryMonth, int BranchId, int InsertUser)
        {
            spdal.AdminUpdateSalaryOther(SalaryOtherId, EmployeeId, OtherEarning, OtherEarningDesc, OtherDeduction, OtherDeductionDesc, Bonus, ServiceDeduction, SalaryMonth, BranchId, InsertUser);
        }
        public DataTable CheckBonus(int EmployeeId, string SalaryMonth)
        {
           return spdal.CheckBonus(EmployeeId, SalaryMonth);
        }
        public int GetCreditAccountId4()
        {
            return spdal.GetCreditAccountId4();
        }
        public DataTable GetJVCodeSalaryProcess(int DebitAccId, int CreditAccId)
        {
            return spdal.GetJVCodeSalaryProcess(DebitAccId, CreditAccId);
        }
        public DataTable CheckSalaryProcessSaved(int BranchId)
        {
            return spdal.CheckSalaryProcessSaved(BranchId);
        }

        public DataTable GetEmployees(int BranchId)
        {
            return spdal.GetEmployees(BranchId);
        }
    }
}
