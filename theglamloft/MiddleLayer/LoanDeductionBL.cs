using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class LoanDeductionBL
    {
        LoanDeductionDAL loandal = new LoanDeductionDAL();
        public DataTable AdminGetEmployees(int BranchId)
        {
            return loandal.AdminGetEmployees(BranchId);
        }
        public DataTable FilterEmployee(string EmployeeCode, string EmployeeName, int BranchId)
        {
            return loandal.FilterEmployee(EmployeeCode, EmployeeName, BranchId);
        }
        public DataTable CheckRemainingLoan(int EmployeeId)
        {
            return loandal.CheckRemainingLoan(EmployeeId);
        }
        public void SaveLoanDeduction(int EmployeeId, decimal DeductionAmount, string DeductMonth, int BranchId, int InsertUser)
        {
            loandal.SaveLoanDeduction(EmployeeId, DeductionAmount, DeductMonth, BranchId, InsertUser);
        }
        public DataTable CheckDeductionLoan(int EmployeeId, int BranchId)
        {
            return loandal.CheckDeductionLoan(EmployeeId, BranchId);
        }
        public DataTable GetLoanDeductDataForEdit(int LoanDeductionId)
        {
            return loandal.GetLoanDeductDataForEdit(LoanDeductionId);
        }
        public DataTable GetLoanDeductforEdit(int EmployeeId)
        {
            return loandal.GetLoanDeductforEdit(EmployeeId);
        }
        public DataTable AdminGetEmployees()
        {
            return loandal.AdminGetEmployees();
        }

        public void UpdateLoanDeduction(int LoanDeductionId, int EmployeeId, decimal DeductionAmount, int InsertUser)
        {
            loandal.UpdateLoanDeduction(LoanDeductionId, EmployeeId, DeductionAmount, InsertUser);
        }
        public DataTable CheckSalaryProcess(int BranchId)
        {
            return loandal.CheckSalaryProcess(BranchId);
        }
    }
}
