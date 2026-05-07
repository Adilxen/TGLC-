using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class ProductDeleteBL
    {
        ProductDeleteDAL DelProdDALobj = new ProductDeleteDAL();

        public DataTable DeleteProduct(int ProductId, int UserId)
        {
            return DelProdDALobj.DeleteProduct(ProductId, UserId);
        }
    }
}
