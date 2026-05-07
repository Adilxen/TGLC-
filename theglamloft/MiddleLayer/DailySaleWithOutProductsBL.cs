using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class DailySaleWithOutProductsBL
    {
        DailySaleWithOutProductsDAL dsldal = new DailySaleWithOutProductsDAL();
        public DataTable GetServiceswithoutProducts(int Branch)
        {
            return dsldal.GetServiceswithoutProducts(Branch);
        }
        public DataTable DailySaleData1(string ServiceNo, string Date, int Branch)
        {
            return dsldal.GetServiceswithoutProducts1(ServiceNo, Date, Branch);
        }
        public DataTable GetServiceswithoutProducts1(string ServiceNo, string StartDate, string EndDate, int Branch, int EmployeeId)
        {
            return dsldal.GetServiceswithoutProducts1(ServiceNo, StartDate, EndDate, Branch, EmployeeId);
        }
        public DataTable GetReportSetup()
        {
            return dsldal.GetReportSetup();
        }
    }
}
