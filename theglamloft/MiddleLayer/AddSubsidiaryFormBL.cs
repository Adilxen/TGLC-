using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static MiddleLayer.AddSubsidiaryFormBL;

namespace MiddleLayer
{
    public class AddSubsidiaryFormBL
    {
        AddSubsidiaryFormDAL addsubdal = new AddSubsidiaryFormDAL();

        public string GetCode()
        {
            return addsubdal.GetCode();
        }

        public DataTable GetControlAccount()
        {
            return addsubdal.GetControlAccount();
        }

        public DataTable GetDetailForAccountNo(int id)
        {
            return addsubdal.GetDetailForAccountNo(id);
        }

        public DataTable GetLastAccountNo(int id)
        {
            return addsubdal.GetLastAccountNo(id);
        }

        public DataTable CheckDuplication(string Title)
        {
            return addsubdal.CheckDuplication(Title);
        }

        public DataTable SaveSubsidiaryAccount(string Code, string Title, int Control, string AccountNo, int User)
        {
            return addsubdal.SaveSubsidiaryAccount(Code, Title, Control, AccountNo, User);
        }

            public bool UpdateCustomerAccountNo(string accountNo, int customerId)
            {
                // Basic business validations
                if (customerId <= 0)
                    throw new ArgumentException("Invalid Customer ID.");

                if (string.IsNullOrWhiteSpace(accountNo))
                    throw new ArgumentException("Account number cannot be empty.");

                // Optional: apply formatting or rules
                accountNo = accountNo.Trim();

                // Call DAL to perform database update
                bool isUpdated = addsubdal.UpdateCustomerAccountNo(accountNo, customerId);

                // Optional: perform additional logic, e.g., logging, cache refresh, etc.
                return isUpdated;
            }
        

        public DataTable GetEditData(int id)
        {
            return addsubdal.GetEditData(id);
        }

        public DataTable UpdateData(string Title, int User, int Id)
        {
            return addsubdal.UpdateData(Title, User, Id);
        }
    }
}
