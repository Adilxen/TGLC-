using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class VendorInsertBL
    {
        VendorAddDAL addVendor = new VendorAddDAL();
        public DataTable InsertVendor(string VendorCode, string VendorNTN, string VendorName, string VendorPhoneNo, string VendorAddress, string VendorRepName, string VendorRepPhoneNo, string AccountNo, int InsertUser)
        {
            return addVendor.InsertVendor(VendorCode, VendorNTN, VendorName, VendorPhoneNo, VendorAddress, VendorRepName, VendorRepPhoneNo, AccountNo, InsertUser);
        }
        public DataTable FilterVendor(int VendorId)
        {
            return addVendor.FilterVendor(VendorId);
        }
        public DataTable UpdateVendor(int VendorId, string VendorCode, string VendorNTN, string VendorName, string VendorPhoneNo, string VendorAddress, string VendorRepName, string VendorRepPhoneNo, int ModifyUser, DateTime ModifyDate)
        {
            return addVendor.UpdateVendor(VendorId, VendorCode, VendorNTN, VendorName, VendorPhoneNo, VendorAddress, VendorRepName, VendorRepPhoneNo, ModifyUser, ModifyDate);
        }
        public string GetVendorCode()
        {
            return addVendor.GetVendorCode();
        }
        public DataTable GetRole()
        {
            return addVendor.GetRole();
        }
        public DataTable FilterVendorNTN_Mob(string VendorCode, string VendorName, string VendorPhoneNo, string VendorRepPhoneNo)
        {
            return addVendor.FilterVendorNTN_Mob(VendorCode,VendorName, VendorPhoneNo, VendorRepPhoneNo);
        }
        public DataTable FilterVendorNTN(string VendorCode, string VendorNTN)
        {
            return addVendor.FilterVendorNTN(VendorCode, VendorNTN);
        }
        public DataTable CheckControlAccount()
        {
            return addVendor.CheckControlAccount();
        }
        public string GetLastAccountNo()
        {
            return addVendor.GetLastAccountNo();
        }
    }
}
