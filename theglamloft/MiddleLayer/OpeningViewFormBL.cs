using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    
    public class OpeningViewFormBL
    {
        OpeningViewFormDAL opendal = new OpeningViewFormDAL();

        public DataTable GetOpening(int Branchid)
        {
            return opendal.GetOpening(Branchid);
        }

        public DataTable GetOpeningsearch(string OpeningNo, string ProductCode, string ProductName, string Openingin, int Branchid, int pageNo, int NoofRecord)
        {
            return opendal.GetOpeningsearch(OpeningNo, ProductCode, ProductName, Openingin, Branchid, pageNo, NoofRecord);
        }


        public void DeleteOpening(int Openingid)
        {
            opendal.DeleteOpening(Openingid);
        }

        public void DeleteFromStock(int Openingid)
        {
            opendal.DeleteFromStock(Openingid);
        }
    }
}
