using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class JournalVoucherViewBL
    {
        JournalVoucherViewDAL JVDAL = new JournalVoucherViewDAL();
        public DataTable GetJournalVoucher(int BranchId)
        {
            return JVDAL.GetJournalVoucher(BranchId);
        }
        public DataTable GetJournalVoucherSearchFilter(string JVCode, string DebitAccountName, string CreditAccountName, string VoucherDate, int BranchId, int PageNo, int NoofRecord)
        {
            return JVDAL.GetJournalVoucherSearchFilter(JVCode, DebitAccountName, CreditAccountName, VoucherDate, BranchId, PageNo, NoofRecord);
        }

        public void DeleteJournalVoucher(int user, int id)
        {
            JVDAL.DeleteJournalVoucher(user, id);
        }

        public DataTable CheckJVLinkedToSale(int JVid)
        {
            return JVDAL.CheckJVLinkedToSale(JVid);
        }
    }
}
