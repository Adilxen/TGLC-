using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class GeneralLedgerReportBL
    {
        GeneralLedgerReportDAL GLRDAL = new GeneralLedgerReportDAL();

        public DataTable GetSubsidiaryAccount()
        {
            return GLRDAL.GetSubsidiaryAccount();
        }

        public DataTable GetRecord(string AccountNo, int BranchId, string StartDate, string EndDate)
        {
            return GLRDAL.GetRecord(AccountNo, BranchId,StartDate,EndDate);
        }

        public DataTable GetReportSetup()
        {
            return GLRDAL.GetReportSetup();
        }
    }
}
