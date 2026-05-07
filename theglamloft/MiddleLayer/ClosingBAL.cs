using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class ClosingBAL
    {
        ClosingDal closedal = new ClosingDal();

        public DataTable InsertClosing(DateTime closingdate,int Note5k, int Note1k, int Note500, int Note100, int Note50, int Note20, int Note10, int Note5, int Note2, int Note1, decimal BankAmount, int Branchid, int InsertUser)
        {
            return closedal.InsertClosing(closingdate, Note5k,Note1k,Note500,Note100,Note50, Note20, Note10, Note5, Note2, Note1, BankAmount, Branchid, InsertUser);
        }

        public DataTable GetClosing(DateTime closingdate, int branch)
        {
            return closedal.GetClosing(closingdate,branch);
        }

        public DataTable Getcashclosing(int branch, DateTime startdate, DateTime enddate)
        {
            return closedal.Getcashclosing(branch, startdate, enddate);
        }
    }
}
