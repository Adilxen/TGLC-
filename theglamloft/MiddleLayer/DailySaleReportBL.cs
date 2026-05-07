using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;
namespace MiddleLayer
{
    public class DailySaleReportBL
    {
        DailySaleReportDAL dsldal = new DailySaleReportDAL();
        public DataTable DailySaleData(int Branch)
        {
            return dsldal.GetDailySaleData(Branch);
        }
        public DataTable DailySaleData1(string ServiceNo, string Date, int Branch)
        {
            return dsldal.GetDailySaleData1(ServiceNo, Date, Branch);
        }
        public DataTable DailySaleData1(string ServiceNo, string StartDate, string EndDate, int Branch, int EmployeeId)
        {
            return dsldal.GetDailySaleData1(ServiceNo, StartDate, EndDate, Branch, EmployeeId);
        }

        public DataTable GetReportSetup()
        {
            return dsldal.GetReportSetup();
        }
    }
}