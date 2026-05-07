using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class CustomerInsertBL
    {
        CustomerAddDAL addCustomer = new CustomerAddDAL();
        CommonDAL commonDAL = new CommonDAL();
        
        public DataTable InsertCustomer(string CustomerCode, string CustomerName, string CustomerSO_WO, string MobileNo, string CNIC, DateTime RegistrationDate, int BranchId, int InsertUser, int Customer_Source_Id)
        {
            return addCustomer.InsertCustomer(CustomerCode, CustomerName, CustomerSO_WO, MobileNo, CNIC, RegistrationDate, BranchId, InsertUser, Customer_Source_Id);
        }
        
        public DataTable GetCustomerSource(int? existingSourceId = null)
        {
            return commonDAL.GetCustomerSource(existingSourceId);
        }
        public DataTable FilterCustomer(int CustomerId)
        {
            return addCustomer.FilterCustomer(CustomerId);
        }
        public DataTable UpdateCustomer(int CustomerId, string CustomerCode, string CustomerName, string CustomerSO_WO, string MobileNo, string CNIC, DateTime RegistrationDate, int BranchId, int ModifyUser, DateTime ModifyDate)
        {
            return addCustomer.UpdateCustomer(CustomerId, CustomerCode, CustomerName, CustomerSO_WO, MobileNo, CNIC, RegistrationDate, BranchId, ModifyUser, ModifyDate);
        }
        public string GetCustomerCode()
        {
            return addCustomer.GetCustomerCode();
        }
        public DataTable GetRole()
        {
            return addCustomer.GetRole();
        }
        public DataTable GetBranch()
        {
            return addCustomer.GetBranch();
        }
        public DataTable FilterCustMob(int CustomerId, string MobileNo)
        {
            return addCustomer.FilterCustMob(CustomerId, MobileNo);
        }
        public DataTable FilterCustCNIC(int CustomerId, string CNIC)
        {
            return addCustomer.FilterCustCNIC(CustomerId, CNIC);
        }
        
        /// <summary>
        /// Update Customer Source for existing customers with NULL source
        /// </summary>
        public void UpdateCustomerSource(int customerId, int customerSourceId, int modifyUser)
        {
            addCustomer.UpdateCustomerSource(customerId, customerSourceId, modifyUser);
        }
    }
}
