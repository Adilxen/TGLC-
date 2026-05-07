using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class BrandViewBL
    {
        BrandViewDAL BrandDALobj = new BrandViewDAL();

        public DataTable AdminGetBrands()
        {
            return BrandDALobj.AdminGetBrands();
        }
        public DataTable FilterBrand(string BrandName, int PageNo, int NoofRecord)
        {
            return BrandDALobj.FilterBrand(BrandName, PageNo, NoofRecord);
        }
        public DataTable FilterBrand1(int PageNo, int NoofRecord)
        {
            return BrandDALobj.FilterBrand1(PageNo, NoofRecord);
        }
    }
}
