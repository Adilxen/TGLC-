using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class AddReceivingFormBL
    {
        AddReceivingFormDAL addrecdal = new AddReceivingFormDAL();

        public DataTable GetVendor()
        {
            return addrecdal.GetVendor();
        }

        public DataTable GetProductDetail(string ProductCode)
        {
            return addrecdal.GetProductDetail(ProductCode);
        }

        public DataTable GetProductPrice(string ProductCode)
        {
            return addrecdal.GetProductPrice(ProductCode);
        }

        public void SaveRecMaster(int VendorId, decimal TotalAmount, string DiscountValue, decimal PaidAmount, string BillNo, int BranchId, int InsertUser, DataTable dtProducts)
        {
            addrecdal.SaveRecMaster(VendorId, TotalAmount, DiscountValue, PaidAmount, BillNo, BranchId, InsertUser, dtProducts);
        }

        public DataTable GetMasterDataForEdit(int id)
        {
            return addrecdal.GetMasterDataForEdit(id);
        }
        public DataTable GetReceivingProducts(int id)
        {
            return addrecdal.GetReceivingProducts(id);
        }

        public DataTable CheckDataForUpdate(int id, int proid)
        {
            return addrecdal.CheckDataForUpdate(id, proid);
        }

        public void UpdateReciving(decimal TotalAmount, string DiscountValue, decimal PaidAmount, int UpdateUser, int id, DataTable dtProducts, int proid)
        {
            addrecdal.UpdateReciving(TotalAmount, DiscountValue, PaidAmount, UpdateUser, id, dtProducts, proid);
        }
        public void UpdateInsertReciving(decimal TotalAmount, string DiscountValue, decimal PaidAmount, int UpdateUser, int id, DataTable dtProducts)
        {
            addrecdal.UpdateInsertReciving(TotalAmount, DiscountValue, PaidAmount, UpdateUser, id, dtProducts);
        }
        public void DeleteRecProduct(decimal TotalAmount, string DiscountValue, decimal PaidAmount, int UpdateUser, int id, DataTable dtProducts)
        {
            addrecdal.DeleteRecProduct(TotalAmount, DiscountValue, PaidAmount, UpdateUser, id, dtProducts);
        }
        public void DeleteRecMaster(int id)
        {
            addrecdal.DeleteRecMaster(id);
        }

        public void DeleteRecDetail(int id)
        {
            addrecdal.DeleteRecDetail(id);
        }
        public DataTable GetProducts()
        {
            return addrecdal.GetProducts();
        }
        public DataTable GetProductCode(int id)
        {
            return addrecdal.GetProductCode(id);
        }
        public DataTable GetBranch()
        {
            return addrecdal.GetBranch();
        }

        public DataTable GetProductbyBarcode(string Barcode)
        {
            return addrecdal.GetProductbyBarcode(Barcode);
        }
    }
}
