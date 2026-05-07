using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class ServiceViewBL
    {
        ServiceViewDAL ServDALobj = new ServiceViewDAL();
        public DataTable AdminGetServices()
        {
            return ServDALobj.AdminGetServices();
        }
        public DataTable FilterService(string ServiceName, string CategoryName, int Gender, int PageNo, int NoofRecord)
        {
            return ServDALobj.FilterService(ServiceName, CategoryName, Gender, PageNo, NoofRecord);
        }
        public DataTable FilterService1(int PageNo, int NoofRecord)
        {
            return ServDALobj.FilterService1(PageNo, NoofRecord);
        }
        public DataTable GetGender()
        {
            return ServDALobj.GetGender();
        }
    }
}
