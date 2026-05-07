using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class IssuanceAddBL
    {
        IssuanceAddDAL addissuedal = new IssuanceAddDAL();

        public DataTable GetUsers()
        {
            return addissuedal.GetUsers();
        }

        public DataTable GetProductDetail(string ProductCode)
        {
            return addissuedal.GetProductDetail(ProductCode);
        }
        public DataTable GetProductStock(int ProductId, int BranchId)
        {
            return addissuedal.GetProductStock(ProductId,BranchId);
        }       

        public DataTable GetProducts()
        {
            return addissuedal.GetProducts();
        }
        public DataTable GetProductCode(int id)
        {
            return addissuedal.GetProductCode(id);
        }
        public DataTable GetBranch()
        {
            return addissuedal.GetBranch();
        }

        public DataTable GetProductbyBarcode(string barcode)
        {
            return addissuedal.GetProductbyBarcode(barcode);
        }

        public void SaveIssuanceMsater(int issueby, int issueto, int branch, DataTable dtProducts)
        {
            addissuedal.SaveIssuanceMsater(issueby, issueto, branch, dtProducts);
        }
    }
}
