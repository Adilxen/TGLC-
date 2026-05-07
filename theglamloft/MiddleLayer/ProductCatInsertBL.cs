using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class ProductCatInsertBL
    {
        ProductCatAddDAL addProductCat = new ProductCatAddDAL();
        public DataTable InsertProductCat(int CategoryCode, string CategoryName, string CategoryDesc, int InsertUser)
        {
            return addProductCat.InsertProductCat(CategoryCode, CategoryName, CategoryDesc, InsertUser);
        }
        public DataTable FilterProductCat(int CategoryId)
        {
            return addProductCat.FilterProductCat(CategoryId);
        }
        public DataTable UpdateProductCat(int CategoryId, int CategoryCode, string CategoryName, string CategoryDesc, int ModifyUser, DateTime ModifyDate)
        {
            return addProductCat.UpdateProductCat(CategoryId, CategoryCode, CategoryName, CategoryDesc, ModifyUser, ModifyDate);
        }
        public string GetProdCategoryCode()
        {
            return addProductCat.GetProdCategoryCode();
        }
        public DataTable GetProductCat()
        {
            return addProductCat.GetProductCat();
        }
        public DataTable FilterCategoryName(int CategoryId, string CategoryName)
        {
            return addProductCat.FilterCategoryName(CategoryId, CategoryName);
        }
    }
}
