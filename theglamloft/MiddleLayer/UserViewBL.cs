using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class UserViewBL
    {
        UserViewDAL UserDALobj = new UserViewDAL();
        public DataTable GetUsers(int BranchId)
        {
            return UserDALobj.GetUser(BranchId);
        }

        public DataTable FilterUser(string UserName, string Email, string PhoneNo, int BranchId, int PageNo, int NoofRecord)
        {
            return UserDALobj.FilterUser(UserName, Email, PhoneNo, BranchId, PageNo, NoofRecord);
        }

        public DataTable FilterUser1(int BranchId, int PageNo, int NoofRecord)
        {
            return UserDALobj.FilterUser1(BranchId, PageNo, NoofRecord);
        }

        public DataTable DeleteUser(int userid, int ModifyUser)
        {
            return UserDALobj.DeleteUser(userid, ModifyUser);
        }
    }
}
