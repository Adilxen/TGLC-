using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class BankPaymentVoucherViewBL
    {
        BankPaymentVoucherViewDAL BPVDAL = new BankPaymentVoucherViewDAL();
        public DataTable GetBankPaymentVoucher(int BranchId)
        {
            return BPVDAL.GetBankPaymentVoucher(BranchId);
        }
        public DataTable GetBankPaymentVoucherSearchFilter(string BPVCode, string DebitAccountName, string CreditAccountName, string VoucherDate,int BranchId, int PageNo, int NoofRecord)
        {
            return BPVDAL.GetBankPaymentVoucherSearchFilter(BPVCode, DebitAccountName, CreditAccountName, VoucherDate, BranchId, PageNo, NoofRecord);
        }

        public void DeleteBankPaymentVoucher(int user, int id)
        {
            BPVDAL.DeleteBankPaymentVoucher(user, id);
        }
    }
}
