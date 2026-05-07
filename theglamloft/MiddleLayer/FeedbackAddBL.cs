using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class FeedbackAddBL
    {
        FeedbackAddDAL feedbackdal = new FeedbackAddDAL();

        public DataTable GetBranch()
        {
            return feedbackdal.GetBranch();
        }

        public DataTable AdminGetCustomers(int BranchId)
        {
            return feedbackdal.AdminGetCustomers(BranchId);
        }

        public DataTable FilterCustomer(string CustomerCode, string CustomerName, string MobileNo, string CNIC, int BranchId, int PageNo, int NoofRecord)
        {
            return feedbackdal.FilterCustomer(CustomerCode, CustomerName, MobileNo, CNIC, BranchId, PageNo, NoofRecord);
        }

        public DataTable Insert_feedback(int Customerid, string customerphone, string customername, string q1, int a1, string q2, int a2, string q3, string a3, string q4, int a4, string des, int branchid, int userid)
        {
            return feedbackdal.InsertFeedback(Customerid,customerphone, customername, q1, a1, q2, a2, q3, a3,q4,a4,des, branchid, userid);
        }
    }
}
