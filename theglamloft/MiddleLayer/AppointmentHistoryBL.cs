using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;
using MiddleLayer;

namespace MiddleLayer
{
    public class AppointmentHistoryBL
    {
        AppointmentHistoryDAL appdal = new AppointmentHistoryDAL();

        public DataTable getData(int customerid, string startdate, string enddate, int branch)
        {
            return appdal.getData(customerid, startdate, enddate, branch);
        }

        public DataTable GetEmployee()
        {
            return appdal.GetCustomer();
        }

        public DataTable GetSaleData(int customerid, string startdate, string enddate, int branch)
        {
            return appdal.GetSaleData(customerid, startdate, enddate, branch);
        }

        public DataTable GetProductSaleData(int customerid, string startdate, string enddate, int branch)
        {
            return appdal.GetProductSaleData(customerid, startdate, enddate, branch);
        }

        public DataTable GetReportSetup()
        {
            return appdal.GetReportSetup();
        }
    }
}
