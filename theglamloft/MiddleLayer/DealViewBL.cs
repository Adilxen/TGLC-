using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;


namespace MiddleLayer
{
    public class DealViewBL
    {
        DealViewDAL dealdal = new DealViewDAL();

        public DataTable GetDeal()
        {
            return dealdal.GetDeals();
        }

        public DataTable SearchFilterDeal(string DealName, int DealType, int PageNo, int NoofRecord)
        {
            return dealdal.SearchFilterDeal(DealName, DealType, PageNo, NoofRecord);
        }
    }
}