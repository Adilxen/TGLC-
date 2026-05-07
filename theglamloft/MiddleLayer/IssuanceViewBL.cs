using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class IssuanceViewBL
    {
        IssuanceViewDAL issuedal = new IssuanceViewDAL();
        public DataTable GetIssuance(int BranchId)
        {
            return issuedal.GetIssuance(BranchId);
        }
        public DataTable IssuanceSearchFilter(string IssuanceNo, string IssuedDate, string ProductCode, string ProductName, /*string IssuedBy, string IssuedTo,*/ int BranchId, int PageNo, int NoofRecord)
        {
            return issuedal.IssuanceSearchFilter(IssuanceNo, IssuedDate, ProductCode, ProductName, /*IssuedBy, IssuedTo,*/ BranchId, PageNo, NoofRecord);
        }
        public void DeleteIssueMaster(int id, int UserId)
        {
            issuedal.DeleteIssueMaster(id, UserId);
        }
        public void DeleteIssueDetail(int id, int UserId, string ProductCode)
        {
            issuedal.DeleteIssueDetail(id, UserId,ProductCode);
        }

        public void DeleteStock(int Issuancemasterid, string productcode)
        {
            issuedal.DeleteStock(Issuancemasterid, productcode);
        }
    }
}
