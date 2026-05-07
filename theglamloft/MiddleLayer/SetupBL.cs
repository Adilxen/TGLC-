using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;
namespace MiddleLayer
{
    
    public class SetupBL
    {
        SetupDAL setupdl = new SetupDAL();

        public DataTable GetBranch()
        {
           return setupdl.GetBranch();
        }

        public DataTable GetDataCheck()
        {
            return setupdl.GetDataCheck();
        }

        public void InsertPortalSetup(string CompanyName, string DateFormat, int Insert_User)
        {
            setupdl.InsertPortalSetup(CompanyName, DateFormat, Insert_User);
        }

        public void UpdatePortalSetup(string CompanyName, string DateFormat, int Update_User)
        {
            setupdl.UpdatePortalSetup(CompanyName, DateFormat, Update_User);
        }
    }
}
