using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class LoanViewBL
    {
        public LoanViewDAL loanDAL = new LoanViewDAL();

        public DataTable GetLoan(int BranchId)
        {
            return loanDAL.GetLoan(BranchId);
        }

        public DataTable LoanSearchFilter(string LoanCode, string EmployeeCode, string EmployeeName, string DeductionDate, int BranchId, int PageNo, int NoofRecord)
        {
            return loanDAL.LoanSearchFilter(LoanCode, EmployeeCode, EmployeeName, DeductionDate, BranchId, PageNo, NoofRecord);
        }
    }
}
