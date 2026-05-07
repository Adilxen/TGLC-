using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class LoanDeductViewBL
    {
        public LoanDeductViewDAL loanDAL = new LoanDeductViewDAL();

        public DataTable GetLoanDeduct(int BranchId)
        {
            return loanDAL.GetLoanDeduct(BranchId);
        }

        public DataTable LoanDeductSearchFilter(string EmployeeCode, string EmployeeName, string DeductionDate, int BranchId, int PageNo, int NoofRecord)
        {
            return loanDAL.LoanDeductSearchFilter(EmployeeCode, EmployeeName, DeductionDate, BranchId, PageNo, NoofRecord);
        }
        public DataTable CheckLoanSalaryProcess(int LoanDeductionId)
        {
            return loanDAL.CheckLoanSalaryProcess(LoanDeductionId);
        }
    }
}
