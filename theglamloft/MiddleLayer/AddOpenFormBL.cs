using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class AddOpenFormBL
    {
        AddOpeningFormDAL addopendal = new AddOpeningFormDAL();
        public DataTable GetProducts()
        {
            return addopendal.GetProducts();
        }


        public string GetOpeningCode()
        {
            return addopendal.GetOpeningCode();
        }

        public DataTable GetProductFilter(string ProCode, string ProName)
        {
            return addopendal.GetProductFilter(ProCode, ProName);
        }


        public int GetProductid(string procode)
        {
            return addopendal.GetProductid(procode);
        }

        public void SaveOpening(string OpenNo, int productid, decimal qty, int openin, int branch, int user, decimal QtyOut)
        {
            addopendal.SaveOpening(OpenNo, productid, qty, openin, branch, user, QtyOut);
        }

        public DataTable GetDataForEdit(int openid)
        {
            return addopendal.GetDataForEdit(openid);
        }

        public void UpdateData(decimal qty, int user, int openid,decimal qtyout)
        {
            addopendal.UpdateData(qty, user, openid, qtyout);
        }

        public DataTable GetStockFromInUse(int Productid, int noofuse, int branch)
        {
            return addopendal.GetStockFromInUse(Productid, noofuse,branch);
        }

        public DataTable GetStockFromMasterStock(int Productid, int branchid)
        {
            return addopendal.GetStockFromMasterStock(Productid, branchid);
        }
        public DataTable GetBranch()
        {
            return addopendal.GetBranch();
        }
    }
}
