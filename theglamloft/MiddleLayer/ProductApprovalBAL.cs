using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    
    public class ProductApprovalBAL
    {
        ProductApprovalDAL proapprovedal = new ProductApprovalDAL();

        public DataTable AdminGetProductsForApproval()
        {
            return proapprovedal.AdminGetProductsForApproval();
        }

        public DataTable ProductApprove(int Productid)
        {
            return proapprovedal.ProductApprove(Productid);
        }
    }
}
