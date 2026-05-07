using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class RoleViewBL
    {
        RoleViewDAL RoleDALobj = new RoleViewDAL();

        public DataTable AdminGetRoles()
        {
            return RoleDALobj.AdminGetRoles();
        }
        public DataTable FilterRole(string RoleName, int PageNo, int NoofRecord)
        {
            return RoleDALobj.FilterRole(RoleName, PageNo, NoofRecord);
        }
        public DataTable FilterRole1(int PageNo, int NoofRecord)
        {
            return RoleDALobj.FilterRole1(PageNo, NoofRecord);
        }
    }
}
