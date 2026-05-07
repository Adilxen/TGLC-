using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace MiddleLayer
{
    public class HunDaysBL
    {
        HunDaysDAL hundaysdl = new HunDaysDAL();
        public DataTable GetCustomer()
        {
            return hundaysdl.GetCustomer();
        }
    }
}
