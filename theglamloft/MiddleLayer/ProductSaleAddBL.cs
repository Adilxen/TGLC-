using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class ProductSaleAddBL
    {
        ProductSaleAddDAL addsal = new ProductSaleAddDAL();
        public DataTable AdminGetProductsLookup(int SaleMasterId)
        {
            return addsal.AdminGetProductsLookup(SaleMasterId);
        }
        public DataTable ProductLookupSearch(string ProductCode, string ProductName, string BrandName, string CategoryName, int PageNo, int NoofRecord, int SaleMasterId)
        {
            return addsal.ProductLookupSearch(ProductCode, ProductName, BrandName, CategoryName, PageNo, NoofRecord, SaleMasterId);
        }
        public DataTable GetProductStock(int ProductId, int BranchId)
        {
            return addsal.GetProductStock(ProductId, BranchId);
        }
        public void SaveSaleMaster(int CustomerId, string CustomerName, string CustomerCode, string CustPhoneNo, DateTime SaleDate, string AccountNo, int PaymentMethodId, string ReferenceNo, decimal CashAmount, decimal BankAmount, string AccountNoBank, decimal TotalAmount, decimal ReceiveAmount, int BranchId, int InsertUser, DataTable dtProducts, int CustomerSourceId)
        {
            addsal.SaveSaleMaster(CustomerId, CustomerName, CustomerCode, CustPhoneNo, SaleDate, AccountNo, PaymentMethodId, ReferenceNo, CashAmount, BankAmount, AccountNoBank, TotalAmount, ReceiveAmount, BranchId, InsertUser, dtProducts, CustomerSourceId);
        }
        public DataTable GetMasterDataForEdit(int ProductSaleId)
        {
            return addsal.GetMasterDataForEdit(ProductSaleId);
        }
        public DataTable GetDetailDataForEdit(int ProductSaleId)
        {
            return addsal.GetDetailDataForEdit(ProductSaleId);
        }
        public DataTable CheckDataForUpdate(int id, int proid)
        {
            return addsal.CheckDataForUpdate(id, proid);
        }
        public void UpdateSaleMaster(DateTime SaleDate, string AccountNo, int PaymentMethodId, string ReferenceNo, decimal CashAmount, decimal BankAmount, string AccountNoBank, decimal TotalAmount, decimal ReceiveAmount, int UpdateUser, int id, DataTable dtProducts, int proid)
        {
            addsal.UpdateSaleMaster(SaleDate, AccountNo , PaymentMethodId, ReferenceNo,CashAmount, BankAmount,AccountNoBank, TotalAmount, ReceiveAmount, UpdateUser, id, dtProducts, proid);
        }
        public void UpdateMasterInsertDetail(DateTime SaleDate, string AccountNo, int PaymentMethodId, string ReferenceNo, decimal CashAmount, decimal BankAmount, string AccountNoBank, decimal TotalAmount, decimal ReceiveAmount, int UpdateUser, int id, DataTable dtProducts)
        {
            addsal.UpdateMasterInsertDetail(SaleDate, AccountNo, PaymentMethodId, ReferenceNo, CashAmount, BankAmount, AccountNoBank, TotalAmount, ReceiveAmount,UpdateUser, id, dtProducts);
        }
        public void DeleteSaleProduct(DateTime SaleDate, string AccountNo, int PaymentMethodId, string ReferenceNo, decimal CashAmount, decimal BankAmount, string AccountNoBank, decimal TotalAmount, decimal ReceiveAmount, int UpdateUser, int id, DataTable dtProducts)
        {
            addsal.DeleteSaleProduct(SaleDate, AccountNo, PaymentMethodId, ReferenceNo, CashAmount, BankAmount, AccountNoBank, TotalAmount, ReceiveAmount, UpdateUser, id, dtProducts );
        }
        public void DeleteSaleMaster(int id)
        {
            addsal.DeleteSaleMaster(id);
        }
        public void DeleteSaleDetail(int id)
        {
            addsal.DeleteSaleDetail(id);
        }
        public DataTable GetProductCost(int ProductId, int BranchId)
        {
            return addsal.GetProductCost(ProductId, BranchId);
        }
        
        /// <summary>
        /// Updates Customer Source for existing customer with NULL source
        /// </summary>
        public void UpdateCustomerSource(int customerId, int customerSourceId, int modifyUser)
        {
            CommonDAL commonDal = new CommonDAL();
            commonDal.UpdateCustomerSource(customerId, customerSourceId, modifyUser);
        }
    }
}
