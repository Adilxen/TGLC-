using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;


namespace MiddleLayer
{
    public class LoginBL
    {
        LoginDAL objlogindal = new LoginDAL();
        public DataTable GetBranch()
        {
            return objlogindal.GetBranch();
        }

        public DataTable LoginCheck(string UserName, string Password, int Branch, int IsSuperAdmin)
        {
            return objlogindal.isvalid(UserName, Password, Branch, IsSuperAdmin);

        }

        /// <summary>
        /// Get Manager Emails - Users with Role_Id = 9 (Manager Role)
        /// </summary>
        /// <returns>DataTable containing Manager user details including Email</returns>
        public DataTable GetManagerEmails()
        {
            return objlogindal.GetManagerEmails();
        }

        //public int GetUserId(string UserName, string Password, int Branch)
        //{
        //    return objlogindal.GetUserId(UserName, Password, Branch);

        //}
    }
}
