using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class ProductExpiryReportBAL
    {
        ProductExpiryReportDAL predal = new ProductExpiryReportDAL();

        public DataTable GetProductExpiry(int Branch, string Startdate, string Enddate)
        {
            return predal.GetProductExpiry(Branch, Startdate, Enddate);
        }

        public DataTable GetReportSetup()
        {
            return predal.GetReportSetup();
        }
    }
}
