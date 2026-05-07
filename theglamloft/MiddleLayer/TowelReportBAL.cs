using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class TowelReportBAL
    {
        TowelReportDAL trdal = new TowelReportDAL();

        public DataTable GetTowel(int Branchid, string Date)
        {
            return trdal.GetTowel(Branchid, Date);
        }
    }
}
