using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class ReportingDashBoardBL
    {
        ReportingDashBoardDAL rddal = new ReportingDashBoardDAL();

        public DataTable GetBranch()
        {
            return rddal.GetBranch();
        }

        public DataTable GetMonthlySaleExpense(string Branchid)
        {
            return rddal.GetMonthlySaleExpnese(Branchid);
        }

        public DataTable GetWeeklySaleExpnese(string Branchid)
        {
            return rddal.GetWeeklySaleExpnese(Branchid);
        }

        public DataTable GetDailySaleExpense(string Branchid)
        {
            return rddal.GetDailySaleExpense(Branchid);
        }

        public DataTable GetQuarterSaleExpense(string Branchid)
        {
            return rddal.GetQuarterSaleExpense(Branchid);
        }

        public DataTable GetHalfYearSaleExpense(string Branchid)
        {
            return rddal.GetHalfYearSaleExpense(Branchid);
        }

        public DataTable GetYearlySaleExpense(string Branchid)
        {
            return rddal.GetYearlySaleExpense(Branchid);
        }

        public DataTable GetCustomeSaleExpense(string Branchid, string StartDate, string EndDate)
        {
            return rddal.GetCustomeSaleExpense(Branchid, StartDate, EndDate);
        }

        public DataTable CurrentorPastSale(string Branchid)
        {
            return rddal.CurrentorPastSale(Branchid);
        }

        public DataTable CurrentorPastExp(string Branchid)
        {
            return rddal.CurrentorPastExp(Branchid);
        }

        public DataTable CurrentorPastCusCount(string Branchid)
        {
            return rddal.CurrentorPastCusCount(Branchid);
        }

        public DataTable CurrentorPastAppointCount(string Branchid)
        {
            return rddal.CurrentorPastAppointCount(Branchid);
        }

        public DataTable EmployeeWiseSalePieChart(string Branchid)
        {
            return rddal.EmployeeWiseSalePieChart(Branchid);
        }

        public DataTable ServiceWiseCountPieChart(string Branchid)
        {
            return rddal.ServiceWiseCountPieChart(Branchid);
        }
    }
}
