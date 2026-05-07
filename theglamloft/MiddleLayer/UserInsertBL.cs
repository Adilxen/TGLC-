using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class UserInsertBL
    {
        UserAddDAL userdal = new UserAddDAL();

        public DataTable GetBranch()
        {
            return userdal.GetBranch();
        }

        public DataTable InsertUser(string UserName, string Password, string PhoneNo, string Email, int Branch, int InsertUser)
        {
            return userdal.InsertUser(UserName, Password, PhoneNo, Email, Branch, InsertUser);
        }

        public DataTable GetEditData(int Userid)
        {
            return userdal.GetEditData(Userid);
        }

        public DataTable CheckDeplicateOnAdd(string username, string email, string phoneno)
        {
            return userdal.CheckDeplicateOnAdd(username, email, phoneno);
        }

        public DataTable UpdateUser(string UserName, string Email, string PhoneNo, string Password, int ModifyUser, int id)
        {
            return userdal.UpdateUser(UserName, Email, PhoneNo, Password, ModifyUser, id);
        }

        public DataTable CheckDeplicateOnEdit(string username, string email, string phoneno, int id)
        {
            return userdal.CheckDeplicateOnEdit(username, email, phoneno, id);
        }
    }
}