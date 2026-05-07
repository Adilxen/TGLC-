using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class CustomerViewBL
    {
        CustomerViewDAL CustDALobj = new CustomerViewDAL();
        
        public DataTable AdminGetCustomers(int BranchId)
        {
            return CustDALobj.AdminGetCustomers(BranchId);
        }

        /// <summary>
        /// Filter customers with all advanced filter options
        /// </summary>
        public DataTable FilterCustomerAdvanced(
            string CustomerCode,
            string CustomerName, 
            string MobileNo, 
            DateTime? RegistrationDateFrom,
            DateTime? RegistrationDateTo,
            int IsApp,  // -1 = All, 0 = No, 1 = Yes
            string CustomerSourceIds,  // Comma-separated, '0' for NULL sources
            int BranchId, 
            int PageNo, 
            int NoofRecord)
        {
            return CustDALobj.FilterCustomerAdvanced(CustomerCode, CustomerName, MobileNo, 
                RegistrationDateFrom, RegistrationDateTo, IsApp, CustomerSourceIds, 
                BranchId, PageNo, NoofRecord);
        }

        // Keep old methods for backward compatibility
        public DataTable FilterCustomer(string CustomerName, string CustomerSO_WO, string MobileNo, string CNIC, int BranchId, int PageNo, int NoofRecord)
        {
            return CustDALobj.FilterCustomer(CustomerName, CustomerSO_WO, MobileNo, CNIC, BranchId, PageNo, NoofRecord);
        }
        public DataTable FilterCustomer1(int BranchId, int PageNo, int NoofRecord)
        {
            return CustDALobj.FilterCustomer1(BranchId, PageNo, NoofRecord);
        }
    }
}
