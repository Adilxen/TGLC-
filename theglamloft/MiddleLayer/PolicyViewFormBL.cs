using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class PolicyViewFormBL
    {
        PolicyViewFormDAL pvfdal = new PolicyViewFormDAL();

        public DataTable GetPolicyData(int Branch)
        {
            return pvfdal.GetPolicyData( Branch);
        }

        public DataTable PolicySearchFilter(int Policyid, string EmployeeName, int branch, int PageNo, int NoofRecord)
        {
            return pvfdal.PolicySearchFilter(Policyid, EmployeeName, branch, PageNo, NoofRecord);
        }

        public void DeletePolicy(int PolicyId, int User)
        {
            pvfdal.DeletePolicy(PolicyId, User);
        }

        public DataTable GetPolicyDataForEmployeeid(int Policyid)
        {
            return pvfdal.GetPolicyDataForEmployeeid(Policyid);
        }

        public void DeleteEmployeeInOutTime(int employeeid)
        {
            pvfdal.DeleteEmployeeInOutTime(employeeid);
        }

    }
}
