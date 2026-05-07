using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class JournalVoucherReportBL
    {
        JournalVoucherReportDAL jvvoucherdal = new JournalVoucherReportDAL();

        public DataTable GetJournalVoucher(int BranchId)
        {
            return jvvoucherdal.GetJournalVoucher(BranchId);
        }

        public DataTable GetJournalVoucher(string VoucherCode, string StartDate, string EndDate, int BranchId)
        {
            return jvvoucherdal.GetJournalVoucher(VoucherCode, StartDate, EndDate, BranchId);
        }

        public DataTable GetReportSetup()
        {
            return jvvoucherdal.GetReportSetup();
        }
    }
}
