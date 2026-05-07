using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class SummaryStockReportBAL
    {
        SummaryStockReportDAL ssdal = new SummaryStockReportDAL();

        public DataTable GetStockSummary(int Branch)
        {
            return ssdal.GetStockSummary(Branch);
        }

        public DataTable GetReportSetup()
        {
            return ssdal.GetReportSetup();
        }
    }
}
