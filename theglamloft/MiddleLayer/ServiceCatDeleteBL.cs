using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class ServiceCatDeleteBL
    {
        ServiceCatDeleteDAL DelServCatDALobj = new ServiceCatDeleteDAL();
        public DataTable DeleteServiceCat(int CategoryId, int UserId)
        {
            return DelServCatDALobj.DeleteServiceCat(CategoryId, UserId);
        }
    }
}
