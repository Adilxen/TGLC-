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
    public class DailyReceivingReportBL
    {
        DailyReceivingReportDAL dailyrecrptdal = new DailyReceivingReportDAL();
        public DataTable GetReceiving(string StartDate, string EndDate, int Branch)
        {
            return dailyrecrptdal.GetReceiving(StartDate,EndDate,Branch);
        }

        public DataTable GetReceiving(string ReceiveNo, string StartDate, string EndDate, int Branch, int ProductId)
        {
            return dailyrecrptdal.GetReceiving(ReceiveNo, StartDate,EndDate, Branch, ProductId);
        }

        public DataTable GetReportSetup()
        {
            return dailyrecrptdal.GetReportSetup();
        }
        public DataTable GetProducts()
        {
            return dailyrecrptdal.GetProducts();
        }
    }
}
