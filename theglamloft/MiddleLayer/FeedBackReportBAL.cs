using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class FeedBackReportBAL
    {
        FeedBackReportDAL fbrdal = new FeedBackReportDAL();

        public DataTable GetFeedback(int Branch, string startdate, string enddate)
        {
            return fbrdal.GetFeedBack(Branch, startdate,enddate);
        }

        public DataTable GetReportSetup()
        {
            return fbrdal.GetReportSetup();
        }

        public DataTable GetFeedBack1(int branchid, string startdate, string enddate)
        {
            return fbrdal.GetFeedBack1(branchid, startdate, enddate);
        }
    }
}
