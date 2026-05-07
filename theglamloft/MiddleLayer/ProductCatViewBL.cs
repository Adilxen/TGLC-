using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class ProductCatViewBL
    {
        ProductCatViewDAL ProdCatDALobj = new ProductCatViewDAL();
        public DataTable AdminGetProductCat()
        {
            return ProdCatDALobj.AdminGetProductCat();
        }
        public DataTable FilterCategory(string CategoryName, int PageNo, int NoofRecord)
        {
            return ProdCatDALobj.FilterCategory(CategoryName, PageNo, NoofRecord);
        }
        public DataTable FilterCategory1(int PageNo, int NoofRecord)
        {
            return ProdCatDALobj.FilterCategory1(PageNo, NoofRecord);
        }
    }
}
