using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class EmployeeDetailReportBL
    {
        EmployeeDetailReportDAL eddal = new EmployeeDetailReportDAL();

        public DataTable EmployeeDetail(int Branch)
        {
            return eddal.EmployeeDetailReport(Branch);
        }
        public DataTable EmployeeDetail1(string Date, int Branch,int EmployeeId)
        {
            return eddal.EmployeeDetailReport1(Branch, Date,EmployeeId);
        }
        public DataTable EmployeeDetail1( string StartDate, string EndDate, int Branch, int EmployeeId)
        {
            return eddal.EmployeeDetailReport1(Branch,StartDate, EndDate, EmployeeId);
        }
        public DataTable GetReportSetup()
        {
            return eddal.GetReportSetup();
        }
    }
}
