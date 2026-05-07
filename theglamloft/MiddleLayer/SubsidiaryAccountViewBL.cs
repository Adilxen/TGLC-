using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class SubsidiaryAccountViewBL
    {
        SubsidiaryAccountViewDAL subviewdal = new SubsidiaryAccountViewDAL();

        public DataTable GetSubsidiaryAccount()
        {
            return subviewdal.GetSubsidiaryAccount();
        }

        public DataTable SubsidiaryAccountFilterSearch(string Code, string Title, string AccountNo, string Control, int PageNo, int NoofRecord)
        {
            return subviewdal.SubsidiaryAccountFilterSearch(Code, Title, AccountNo, Control, PageNo, NoofRecord);
        }

        public DataTable DeleteSubsidiaryAccount(int id, int UserId)
        {
            return subviewdal.DeleteSubsidiaryAccount(id, UserId);
        }
    }
}
