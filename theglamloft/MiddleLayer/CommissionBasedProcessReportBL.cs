using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class CommissionBasedProcessReportBL
    {

        CommssionBasedProcessReportDAL CommissionReport = new CommssionBasedProcessReportDAL();
        public DataTable GetBranch()
        {
            return CommissionReport.GetBranch();
        }
       public DataTable GetCommissionReport(int Branchid, string Date)
        {
            return CommissionReport.GetCommissionReport(Branchid, Date);
        }
        public DataTable GetReportSetup()
        {
            return CommissionReport.GetReportSetup();
        }
    }
}
