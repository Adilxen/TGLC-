using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class AddToCartBL
    {
        AddToCartDAL addtocartdl = new AddToCartDAL();


        public DataTable GetAddToCart()
        {
            return addtocartdl.GetAddToCart();
        }

        public DataTable GetAddToCartFilter(string CustomerName, string PhoneNo, string Date, int PageNo, int NoofRecord)
        {
            return addtocartdl.GetAddToCartFilter(CustomerName, PhoneNo, Date, PageNo, NoofRecord);
        }
    }
}
