using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class ProductCatDeleteBL
    {
        ProductCatDeleteDAL DelProdCatDALobj = new ProductCatDeleteDAL();
        public DataTable DeleteProductCat(int CategoryId, int UserId)
        {
            return DelProdCatDALobj.DeleteProductCat(CategoryId, UserId);
        }
    }
}
