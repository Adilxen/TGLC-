using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{

    public class MasterPageBL
    {
        MasterPageDAL MasterDal = new MasterPageDAL();

        public DataTable GetUserRoleandPermission(int UserId)
        {
            return MasterDal.GetUserRoleAndPermission(UserId);
        }

        public DataTable GetRestrictedUsersForPreviousDaySales()
        {
            return MasterDal.GetRestrictedUsersForPreviousDaySales();
        }
    }
}