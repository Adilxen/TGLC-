using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class SalaryProcessReportBL
    {
        SalaryProcessReportDAL sprdl = new SalaryProcessReportDAL();

        public DataTable GetProcessSalary(int Branchid, string Date, int EmployeeId)
        {
            return sprdl.GetProcessSalary(Branchid, Date, EmployeeId);
        }
        public DataTable GetReportSetup()
        {
            return sprdl.GetReportSetup();
        }
    }
}
