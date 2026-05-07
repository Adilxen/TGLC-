using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class BankPaymentVoucherReportBL
    {
        BankPaymentVoucherReportDAL bpvreportdal = new BankPaymentVoucherReportDAL();

        public DataTable GetBankPaymentVoucher(string VoucherCode, string StartDate, string EndDate, int BranchId)
        {
            return bpvreportdal.GetBankPaymentVoucher(VoucherCode, StartDate, EndDate,BranchId);
        }

        public DataTable GetReportSetup()
        {
            return bpvreportdal.GetReportSetup();
        }
    }
}
