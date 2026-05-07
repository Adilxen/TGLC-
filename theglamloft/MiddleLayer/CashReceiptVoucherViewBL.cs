using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class CashReceiptVoucherViewBL
    {
        CashReceiptVoucherViewDAL CRVDAL = new CashReceiptVoucherViewDAL();
        public DataTable GetCashReceiptVoucher(int BranchId)
        {
            return CRVDAL.GetCashReceiptVoucher(BranchId);
        }
        public DataTable GetCashReceiptVoucherSearchFilter(string CRVCode, string DebitAccountName, string CreditAccountName, string VoucherDate, int BranchId, int PageNo, int NoofRecord)
        {
            return CRVDAL.GetCashReceiptVoucherSearchFilter(CRVCode, DebitAccountName, CreditAccountName, VoucherDate, BranchId, PageNo, NoofRecord);
        }

        public void DeleteCashReceiptVoucher(int user, int id)
        {
            CRVDAL.DeleteCashReceiptVoucher(user, id);
        }
        public DataTable CheckEditLoanReceivable(int VoucherId)
        {
            return CRVDAL.CheckEditLoanReceivable(VoucherId);
        }
    }
}
