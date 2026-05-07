using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class ProductViewBL
    {
        ProductViewDAL ProdDALobj = new ProductViewDAL();
        public DataTable AdminGetProducts()
        {
            return ProdDALobj.AdminGetProducts();
        }
        public DataTable FilterProduct(string ProductName, string BrandName, string CategoryName, string ProductCode, int PageNo, int NoofRecord)
        {
            return ProdDALobj.FilterProduct(ProductName, BrandName, CategoryName, ProductCode, PageNo, NoofRecord);
        }
        public DataTable FilterProduct1(int PageNo, int NoofRecord)
        {
            return ProdDALobj.FilterProduct1(PageNo, NoofRecord);
        }

    }
}
