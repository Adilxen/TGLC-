using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class LoanReportBL
    {
        LoanReportDAL loanReport = new LoanReportDAL();
        public DataTable GetLoanReport(int BranchId)
        {
            return loanReport.GetLoanReport(BranchId);
        }
        public DataTable GetLoanReport(string EmployeeCode, /*string EmployeeName,*/ int BranchId, int EmployeeId)
        {
            return loanReport.GetLoanReport(EmployeeCode, /*EmployeeName,*/ BranchId, EmployeeId);
        }

        public DataTable GetReportSetup()
        {
            return loanReport.GetReportSetup();
        }
    }
}
