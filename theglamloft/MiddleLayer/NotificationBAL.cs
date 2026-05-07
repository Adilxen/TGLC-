using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class NotificationBAL
    {
        NotificationDAL Notdal = new NotificationDAL();

        public DataTable GetCustomer()
        {
            return Notdal.GetCustomer();
        }
    }
}
