using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class EmployeeAssignBL
    {
        EmployeeAssignDL eadal = new EmployeeAssignDL();

        public DataTable GetServicePerson(int id)
        {
            return eadal.GetServicePerson(id);
        }

        public DataTable GetBranch(string id)
        {
            return eadal.GetBranch(id);
        }

        public DataTable GetCustomer(int customerid)
        {
            return eadal.GetCustomer(customerid);
        }

        public DataTable GetCustomerbyphone(string mobileno)
        {
            return eadal.GetCustomerbyphone(mobileno);
        }

        public string Savedata(string customerName, string phoneno, string date, int serviceperson, int branchid, int insertuser)
        {
            return eadal.Savedata(customerName, phoneno, date, serviceperson, branchid, insertuser);
        }

        public DataTable GetTodaysQueList(int branchId, DateTime date)
        {
            return eadal.GetTodaysQueList(branchId, date);
        }

        public DataTable GetServicePersonCode(int id)
        {
            return eadal.GetServicePersonCode(id);
        }
    }
}
