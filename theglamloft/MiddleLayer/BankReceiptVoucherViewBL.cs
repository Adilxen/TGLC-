using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class BankReceiptVoucherViewBL
    {
        BankReceiptVoucherViewDAL BRVDAL = new BankReceiptVoucherViewDAL();
        public DataTable GetBankReceiptVoucher(int BranchId)
        {
            return BRVDAL.GetBankReceiptVoucher(BranchId);
        }
        public DataTable GetBankReceiptVoucherSearchFilter(string BRVCode, string DebitAccountName, string CreditAccountName, string VoucherDate, int BranchId, int PageNo, int NoofRecord)
        {
            return BRVDAL.GetBankReceiptVoucherSearchFilter(BRVCode, DebitAccountName, CreditAccountName, VoucherDate, BranchId, PageNo, NoofRecord);
        }

        public void DeleteBankReceiptVoucher(int user, int id)
        {
            BRVDAL.DeleteBankReceiptVoucher(user, id);
        }
        public DataTable CheckEditLoanReceivable(int VoucherId)
        {
            return BRVDAL.CheckEditLoanReceivable(VoucherId);
        }
    }
}
