using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class CashPaymentVoucherViewBL
    {
        CashPaymentVoucherViewDAL CPVDAL = new CashPaymentVoucherViewDAL();
        public DataTable GetCashPaymentVoucher(int BranchId)
        {
            return CPVDAL.GetCashPaymentVoucher(BranchId);
        }
        public DataTable GetCashPaymentVoucherSearchFilter(string CPVCode, string DebitAccountName, string CreditAccountName, string VoucherDate, int BranchId, int PageNo, int NoofRecord)
        {
            return CPVDAL.GetCashPaymentVoucherSearchFilter(CPVCode, DebitAccountName, CreditAccountName, VoucherDate, BranchId, PageNo, NoofRecord);
        }

        public void DeleteCashPaymentVoucher(int user, int id)
        {
            CPVDAL.DeleteCashPaymentVoucher(user, id);
        }
        public DataTable AdminCheckLoanCPVoucher(int CPVid)
        {
            return CPVDAL.AdminCheckLoanCPVoucher(CPVid);
        }
    }
}
