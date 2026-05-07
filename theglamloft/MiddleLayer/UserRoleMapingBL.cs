using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class UserRoleMapingBL
    {
        UserRoleMappingDAL UserRoleMapDal = new UserRoleMappingDAL();

        public DataTable GetUsers()
        {
            return UserRoleMapDal.GetUsers();
        }

        public DataTable GetRole()
        {
            return UserRoleMapDal.GetRole();
        }

        public void SaveUserRole(DataTable dttable, int UserId)
        {
            UserRoleMapDal.SaveUserRole(dttable, UserId);
        }

        public DataTable GetUserRole(int Userid)
        {
            return UserRoleMapDal.GetUserRole(Userid);
        }

        public void DeleteUserRole(DataTable dttable)
        {
            UserRoleMapDal.DeleteUserRole(dttable);
        }
    }
}