using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class BankReceiptVoucherReportBL
    {
        BankReceiptVoucherReportDAL brvreportdal = new BankReceiptVoucherReportDAL();

        public DataTable GetBankReceiptVoucherData(string VoucherCode, string StartDate, string EndDate, int BranchId)
        {
            return brvreportdal.GetBankReceiptVoucherData(VoucherCode, StartDate, EndDate, BranchId);
        }

        public DataTable GetReportSetup()
        {
            return brvreportdal.GetReportSetup();
        }
    }
}
