using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class ReceivingViewBL
    {
        ReceivingViewDAL recdal = new ReceivingViewDAL();

        public DataTable GetReceiving(int BranchId)
        {
            return recdal.GetReceiving(BranchId);
        }

        public DataTable ReceivingSearchFilter(string ReceiveNo, string Vendor, decimal TotalAmount, string RecDate, int BranchId, int PageNo, int NoofRecord)
        {
            return recdal.ReceivingSearchFilter(ReceiveNo, Vendor, TotalAmount, RecDate, BranchId, PageNo, NoofRecord);
        }

        public void DeleteRecMaster(int id, int UserId)
        {
            recdal.DeleteRecMaster(id, UserId);
        }

        public void DeleteRecDetail(int id, int UserId)
        {
            recdal.DeleteRecDetail(id, UserId);
        }

        public void DeleteFromStock(int id, int UserId)
        {
            recdal.DeleteFromStock(id, UserId);
        }

        public void DeleteFromGL(int id, int UserId)
        {
            recdal.DeleteFromGL(id, UserId);
        }
    }
}
