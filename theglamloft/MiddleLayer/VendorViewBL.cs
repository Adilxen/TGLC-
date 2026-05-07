using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class VendorViewBL
    {
        VendorViewDAL VenDALobj = new VendorViewDAL();
        public DataTable AdminGetVendors()
        {
            return VenDALobj.AdminGetVendors();
        }
        public DataTable FilterVendor(string VendorName, string VendorPhoneNo, string VendorRepName, string VendorRepPhoneNo, int PageNo, int NoofRecord)
        {
            return VenDALobj.FilterVendor(VendorName, VendorPhoneNo, VendorRepName, VendorRepPhoneNo, PageNo, NoofRecord);
        }
        public DataTable FilterVendor1(int PageNo, int NoofRecord)
        {
            return VenDALobj.FilterVendor1(PageNo, NoofRecord);
        }
    }
}
