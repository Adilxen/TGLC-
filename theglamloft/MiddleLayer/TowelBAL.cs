using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class TowelBAL
    {
        TowelDAL tdal = new TowelDAL();

        public DataTable InsertTowel(DateTime Date, int NewTowel, int WashedTowel, int InDeycleanTowel, int ForDryCleanTowel, int BranchId, int InsertUser)
        {
            return tdal.InsertTowel(Date, NewTowel, WashedTowel, InDeycleanTowel, ForDryCleanTowel, BranchId, InsertUser);
        }

        public DataTable GetTowel(DateTime Date, int branch)
        {
            return tdal.GetTowel(Date, branch);
        }
    }
}
