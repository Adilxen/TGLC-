using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class RoleDeleteBL
    {
        RoleDeleteDAL DelRoleDALobj = new RoleDeleteDAL();
        public DataTable DeleteRole(int RoleId, int UserId)
        {
            return DelRoleDALobj.DeleteRole(RoleId, UserId);
        }
    }
}
