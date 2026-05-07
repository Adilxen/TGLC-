using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class ServiceCatViewBL
    {
        ServiceCatViewDAL ServCatDALobj = new ServiceCatViewDAL();
        public DataTable AdminGetServiceCat()
        {
            return ServCatDALobj.AdminGetServiceCat();
        }
        public DataTable FilterCategory(string CategoryName, int PageNo, int NoofRecord)
        {
            return ServCatDALobj.FilterCategory(CategoryName, PageNo, NoofRecord);
        }
        public DataTable FilterCategory1(int PageNo, int NoofRecord)
        {
            return ServCatDALobj.FilterCategory1(PageNo, NoofRecord);
        }
    }
}
