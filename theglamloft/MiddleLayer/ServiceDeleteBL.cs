using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class ServiceDeleteBL
    {
        ServiceDeleteDAL DelServDALobj = new ServiceDeleteDAL();
        public DataTable DeleteService(int ServiceId, int UserId)
        {
            return DelServDALobj.DeleteService(ServiceId, UserId);
        }
    }
}
