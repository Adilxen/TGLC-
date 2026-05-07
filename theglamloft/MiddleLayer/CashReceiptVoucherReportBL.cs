using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class CashReceiptVoucherReportBL
    {
        CashReceiptVoucherReportDAL cpvreportdal = new CashReceiptVoucherReportDAL();

        public DataTable GetCashReceiptVoucherData(string VoucherCode, string StartDate, string EndDate, int BranchId)
        {
            return cpvreportdal.GetCashReceiptVoucherData(VoucherCode, StartDate, EndDate, BranchId);
        }


        public DataTable GetReportSetup()
        {
            return cpvreportdal.GetReportSetup();
        }
    }
}
