using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class ProductInsertBL
    {
        ProductAddDAL addProduct = new ProductAddDAL();
        public DataTable InsertProduct(/*string ProductCode,*/ string ProductName, string proname, string ProductDesc, int Brand, string Weight, int Unit, int Category, decimal UnitPrice, decimal CompanyPrice, decimal MinPrice, decimal MaxPrice, string ProductImage, int InsertUser, string AccountNo, int NoofTimes, string Barcode)
        {
            return addProduct.InsertProduct(/*ProductCode,*/ ProductName, proname, ProductDesc, Brand, Weight, Unit, Category, UnitPrice, CompanyPrice, MinPrice, MaxPrice, ProductImage, InsertUser, AccountNo, NoofTimes, Barcode);
        }
        public DataTable FilterProduct(int ProductId)
        {
            return addProduct.FilterProduct(ProductId);
        }
        public DataTable UpdateProduct(int ProductId, string ProductCode, string ProductName, string proname, string ProductDesc, int Brand, string weight, int unit, int Category, decimal UnitPrice, decimal CompanyPrice, decimal MinPrice, decimal MaxPrice, string ProductImage, int ModifyUser, DateTime ModifyDate , int NoofTimes, string Barcode)
        {
            return addProduct.UpdateProduct(ProductId, ProductCode, ProductName, proname, ProductDesc, Brand, weight, unit, Category, UnitPrice, CompanyPrice, MinPrice, MaxPrice, ProductImage, ModifyUser, ModifyDate, NoofTimes, Barcode);
        }
        public string GetProductCode()
        {
            return addProduct.GetProductCode();
        }
        public DataTable GetBrands()
        {
            return addProduct.GetBrands();
        }
        public DataTable GetCategories()
        {
            return addProduct.GetCategories();
        }
        public DataTable FilterProductName(int ProductId, string ProductCode, string ProductName)
        {
            return addProduct.FilterProductName(ProductId, ProductCode, ProductName);
        }
        public DataTable CheckControlAccount()
        {
            return addProduct.CheckControlAccount();
        }
        public string GetLastAccountNo()
        {
            return addProduct.GetLastAccountNo();
        }

        public DataTable CheckBarcode(string Barcode)
        {
            return addProduct.CheckBarcode(Barcode);
        }

        public DataTable GetAllEmails()
        {
            return addProduct.GetAllEmails();
        }

        public DataTable GetUnit()
        {
            return addProduct.GetUnit();
        }

        public string Procode()
        {
            return addProduct.Procode();
        }

        public string genbarcode()
        {
            return addProduct.genbarcode();
        }
    }
}
