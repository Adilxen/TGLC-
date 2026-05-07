using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class ProductSaleViewBL
    {
        ProductSaleViewDAL saldal = new ProductSaleViewDAL();
        public DataTable GetProductSale(int BranchId)
        {
            return saldal.GetProductSale(BranchId);
        }
        public DataTable ProductSaleSearchFilter(string SaleNo, string CustomerName, string CustomerPhoneNo, string ProductName, string SaleDate, int BranchId, int PageNo, int NoofRecord)
        {
            return saldal.ProductSaleSearchFilter(SaleNo, CustomerName, CustomerPhoneNo, ProductName, SaleDate, BranchId, PageNo, NoofRecord);
        }
        public void DeleteProductSaleMaster(int id, int UserId)
        {
            saldal.DeleteProductSaleMaster(id, UserId);
        }
        //public void DeleteProductSaleDetail(int id, int UserId, string ProductId)
        //{
        //    saldal.DeleteProductSaleDetail(id, UserId, ProductId);
        //}
    }
}
