using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class ServiceSaleBL
    {
        ServiceSaleDAL saldal = new ServiceSaleDAL();

        public DataTable GetServiceSale(int Branch)
        {
            return saldal.GetServiceSale(Branch);
        }

        public DataTable GetServiceSaleSearchFilter(string SerNo, string Name, string Date, string ServicePerson, int Branch, int PageNo, int NoofRecord)
        {
            return saldal.GetServiceSaleSearchFilter(SerNo, Name, Date, ServicePerson, Branch, PageNo, NoofRecord);
        }

        public void DeleteServiceSaleMaster(int user, int id)
        {
            saldal.DeleteServiceSaleMaster(user, id);
        }

        public void DeleteServiceSaleDelete(int user, int id)
        {
            saldal.DeleteServiceSaleDelete(user, id);
        }
        public void DeleteServiceSaleProduct(int user, int id)
        {
            saldal.DeleteServiceSaleProduct(user, id);
        }

        public void Deletefromstockinuse(int id, int user)
        {
            saldal.Deletefromstockinuse(id, user);
        }
        public void DeleteFromGeneralLedger(int id, int user)
        {
            saldal.DeleteFromGeneralLedger(id, user);
        }
        public void DeleteFromAppointment(int id)
        {
            saldal.DeleteFromAppointment(id);
        }

        public void DeleteCustomerPoint(int user, int id)
        {
            saldal.DeleteCustomerPoint(user, id);
        }
    }
}
