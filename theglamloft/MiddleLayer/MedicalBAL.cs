using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class MedicalBAL
    {
        MedicalDAL mdal = new MedicalDAL();

        public DataTable GetBranch()
        {
            return mdal.GetBranch();
        }

        public DataTable GetEmployee(int Branchid)
        {
            return mdal.GetEmployee(Branchid);
        }

        public void SaveRecord(int Employeeid, int Branchid, string Path,  DateTime ExpieryDate, int InsertUser)
        {
             mdal.SaveRecord(Employeeid, Branchid, Path, ExpieryDate, InsertUser);
        }

        public DataTable CheckExpiery(int employeeid)
        {
            return mdal.CheckExpiery(employeeid);
        }
    }
}
