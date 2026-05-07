using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class CashPaymentVoucherReportBL
    {
        CashPaymentVoucherReportDAL cpvvoucherdal = new CashPaymentVoucherReportDAL();

        public DataTable GetCashPaymentVoucher(int BranchId)
        {
            return cpvvoucherdal.GetCashPaymentVoucher(BranchId);
        }

        public DataTable GetCashPaymentVoucher(string VoucherCode, string StartDate, string EndDate, int BranchId)
        {
            return cpvvoucherdal.GetCashPaymentVoucher(VoucherCode, StartDate, EndDate,BranchId);
        }


        public DataTable GetReportSetup()
        {
            return cpvvoucherdal.GetReportSetup();
        }
    }
}
