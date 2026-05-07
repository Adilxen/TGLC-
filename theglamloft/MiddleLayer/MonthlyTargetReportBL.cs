using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class MonthlyTargetReportBL
    {
        MonthlyTargetReportDAL mtrdal = new MonthlyTargetReportDAL();

        public DataTable GetMonthlyReport(string StartDate, /*string EndDate,*/ int BranchId, int EmployeeId)
        {
            return mtrdal.GetMonthlyReport(StartDate, /*EndDate,*/ BranchId, EmployeeId);
        }
        public DataTable GetEmployees(int BranchId)
        {
            return mtrdal.GetEmployees(BranchId);
        }

        public DataTable GetReportSetup()
        {
            return mtrdal.GetReportSetup();
        }
    }
}
