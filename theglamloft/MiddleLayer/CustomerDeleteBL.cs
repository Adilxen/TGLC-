using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class CustomerDeleteBL
    {
        CustomerDeleteDAL DelCustDALobj = new CustomerDeleteDAL();
        public DataTable DeleteCustomer(int CustomerId, int UserId)
        {
            return DelCustDALobj.DeleteCustomer(CustomerId, UserId);
        }
    }
}
