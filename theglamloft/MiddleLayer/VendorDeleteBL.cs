using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class VendorDeleteBL
    {
        VendorDeleteDAL DelVenDALobj =new VendorDeleteDAL();
        public DataTable DeleteVendor(int VendorId, int UserId)
        {
            return DelVenDALobj.DeleteVendor(VendorId, UserId);
        }
    }
}
