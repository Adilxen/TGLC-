using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class ClosingReportBL
    {
        ClosingReportDAL crdal = new ClosingReportDAL();


        public DataTable GetBranch()
        {
            return crdal.GetBranch();
        }
        public DataTable GetCustomerAdvanceSummary(int Branchid, string StartDate, string EndDate)
        {
            return crdal.GetCustomerAdvanceSummary(Branchid, StartDate, EndDate);
        }

        public DataTable GetClosingSummaey(int Branchid, string StartDate, string EndDate)
        {
            return crdal.GetClosingSummaey(Branchid, StartDate, EndDate);
        }

        public DataTable GetClosingSaleDetail(int Branchid, string StartDate, string EndDate)
        {
            return crdal.GetClosingSaleDetail(Branchid, StartDate, EndDate);
        }

        public DataTable GetClosingExpenseDetail(int Branchid, string StartDate, string EndDate)
        {
            return crdal.GetClosingExpenseDetail(Branchid, StartDate, EndDate);
        }

        public DataTable GetClosingEmploueeService(int Branchid, string StartDate, string EndDate)
        {
            return crdal.GetClosingEmploueeService(Branchid, StartDate, EndDate);
        }

        public DataTable GetClosingEmpSaleDetail(int Branchid, string StartDate, string EndDate)
        {
            return crdal.GetClosingEmpSaleDetail(Branchid, StartDate, EndDate);
        }

        public DataTable GetCashDinomenation(int Branchid, string StartDate, string EndDate)
        {
            return crdal.GetCashDinomenation(Branchid, StartDate, EndDate);
        }
        public DataTable GetReportSetup()
        {
            return crdal.GetReportSetup();
        }

        public DataTable GetPhoneForClosingReportSharing()
        {
            return crdal.GetPhoneForClosingReportSharing();
        }

        public DataTable GetUserName(int User_ID)
        {
            return crdal.GetUserName(User_ID);
        }
    }
}
