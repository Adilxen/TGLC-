using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class RoleWebFormInsertBL
    {
        RoleWebFormAddDAL addRoleWebForm = new RoleWebFormAddDAL();

        public void SaveRoleWebForm(DataTable dttable, int InsertUser)
        {
            addRoleWebForm.SaveRoleWebForm(dttable, InsertUser);
        }
        public DataTable GetRoleWebForm(int RoleId)
        {
            return addRoleWebForm.GetRoleWebForm(RoleId);
        }
        public void DeleteRoleWebForm(DataTable dttable)
        {
            addRoleWebForm.DeleteRoleWebForm(dttable);
        }
        public DataTable GetRoles()
        {
            return addRoleWebForm.GetRoles();
        }
        public DataTable GetWebForms()
        {
            return addRoleWebForm.GetWebForms();
        }
        
    }
}
