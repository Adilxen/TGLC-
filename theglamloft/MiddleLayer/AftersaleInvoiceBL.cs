using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class AftersaleInvoiceBL
    {
        SalesAfterInvoiceDAL aftersaleinvocedal = new SalesAfterInvoiceDAL();   

        public DataTable GetInvoice ()
        {
            return aftersaleinvocedal.GetInvoice();
        }

        public DataTable GetInvoiceFromSale(int serviceid)
        {
            return aftersaleinvocedal.GetInvoiceFromSale(serviceid);
        }
    }
}
