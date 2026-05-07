using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class AdvanceViewFormBLcs
    {
        AdvanceViewFormDAL avfdal = new AdvanceViewFormDAL();

        public DataTable GetAdvance(int Branchid)
        {
            return avfdal.GetAdvance(Branchid);
        }

        public DataTable GetAdvanceFilter(int Advid, string Empcode, string Empname, int Branchid, int Pageno, int Noofrecord)
        {
            return avfdal.GetAdvanceFilter(Advid, Empcode, Empname, Branchid, Pageno, Noofrecord);
        }
    }
}
