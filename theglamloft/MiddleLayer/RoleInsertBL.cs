using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class RoleInsertBL
    {
        RoleAddDAL addRole = new RoleAddDAL();
        public DataTable InsertRole(string RoleName, int InsertUser)
        {
            return addRole.InsertRole(RoleName, InsertUser);
        }
        public DataTable FilterRole(int RoleId)
        {
            return addRole.FilterRole(RoleId);
        }
        public DataTable UpdateRole(int RoleId, string RoleName, int ModifyUser, DateTime ModifyDate)
        {
            return addRole.UpdateRole(RoleId, RoleName, ModifyUser, ModifyDate);
        }

        public DataTable FilterRoleName(int RoleId, string RoleName)
        {
            return addRole.FilterRoleName(RoleId, RoleName);
        }
    }
}