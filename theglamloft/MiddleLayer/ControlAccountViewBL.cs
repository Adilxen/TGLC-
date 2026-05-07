using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class ControlAccountViewBL
    {
        ControlAccountViewDAL controlaccountdal = new ControlAccountViewDAL();

        public DataTable GetControlAccount()
        {
            return controlaccountdal.GetControlAccounts();
        }

        public DataTable ControlAccountFilterSearch(string Code, string Title, string Master, int PageNo, int NoofRecord)
        {
            return controlaccountdal.ControlAccountFilterSearch(Code, Title, Master, PageNo, NoofRecord);
        }

        public DataTable CheckDelete(int id)
        {
            return controlaccountdal.CheckDelete(id);
        }

        public DataTable DeleteControlAccount(int id, int UserId)
        {
            return controlaccountdal.DeleteControlAccount(id, UserId);
        }
    }
}
