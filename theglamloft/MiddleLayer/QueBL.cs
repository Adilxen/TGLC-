using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class QueBL
    {
        QueDAL quedal = new QueDAL();

        public DataTable GetServicePerson(int id)
        {
            return quedal.GetServicePerson(id);
        }

        public DataTable GetBranch(string id)
        {
            return quedal.GetBranch(id);
        }

        public DataTable GetCustomer(int customerid)
        {
            return quedal.GetCustomer(customerid);
        }

        public DataTable GetCustomerbyphone(string mobileno)
        {
            return quedal.GetCustomerbyphone(mobileno);
        }

        public string SaveQue(string customerName, string phoneno, string date, int serviceperson, int branchid, int insertuser)
        {
            return quedal.SaveQue(customerName, phoneno, date, serviceperson, branchid, insertuser);
        }

        public DataTable GetTodaysQueList(int branchId, DateTime date)
        {
            return quedal.GetTodaysQueList(branchId, date);
        }

        public string UpdateSystemSerial(int id, int serial)
        {
            try
            {
                return new QueDAL().UpdateSystemSerial(id, serial);
            }
            catch
            {
                return "The requested System Serial is already assigned to a started service on this date.";
            }
        }

        public string manualstartend(int id, int start, int end)
        {
            return quedal.manualstartend(id, start, end);
        }
    }
}
