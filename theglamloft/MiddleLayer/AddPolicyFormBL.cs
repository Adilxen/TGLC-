using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class AddPolicyFormBL
    {
        AddPolicyDAL apfdal = new AddPolicyDAL();

        public DataTable GetEmployee(string EmployeeCode, string EmployeeName, int BranchId)
        {
            return apfdal.GetEmployee(EmployeeCode,EmployeeName,BranchId);
        }

        public DataTable GetBranch()
        {
            return apfdal.GetBranch();
        }

        public DataTable GetOffDays()
        {
            return apfdal.GetOffDays();
        }

        public int GetEmployeeid(string employeecode)
        {
            return apfdal.GetEmployeeid(employeecode);
        }

        public DataTable CheckDuplication(int employeeid)
        {
            return apfdal.CheckDuplication(employeeid);
        }


        public void SavePolicy(int Employeeid, int Branchid, int Offday, int Leaveallow, int Noofleaves, int Halfdayallow, int Halfdayhours, int Noofhalfday, int Advanceallow, int Loanallow, int User, DataTable dtinouttime)
        {
            apfdal.SavePolicy(Employeeid,Branchid,Offday,Leaveallow, Noofleaves, Halfdayallow, Halfdayhours, Noofhalfday, Advanceallow, Loanallow, User, dtinouttime);
        }


        public DataTable GetMasterDataForEdit(int policyid)
        {
            return apfdal.GetMasterDataForEdit(policyid);
        }

        public DataTable GetGridviewData(int Employeeid)
        {
            return apfdal.GetGridviewData(Employeeid);
        }

        public void UpdatePolicy(int Offday, int Leaveallow, int Noofleave, int Halfdayallow, int Halfdayhours, int Noofhalfday, int Advanceallow, int Loanallow, int updateuser, int Policyid, DataTable dtinouttime, int Employeeid)
        {
            apfdal.UpdatePolicy(Offday, Leaveallow, Noofleave, Halfdayallow, Halfdayhours, Noofhalfday, Advanceallow, Loanallow, updateuser, Policyid, dtinouttime, Employeeid);
        }

        public void UpdateAllEmployeePolicy(int Offday, int Leaveallow, int Noofleave, int Halfdayallow, int Halfdayhours, int Noofhalfday, int Advanceallow, int Loanallow, int updateuser, int branchid, DataTable dtinouttime)
        {
            apfdal.UpdateAllEmployeePolicy(Offday,Leaveallow,Noofleave, Halfdayallow,Halfdayhours,Noofhalfday, Advanceallow,Loanallow, updateuser, branchid, dtinouttime);
        }

        public int Employeewisebrancid(string Employeecode)
        {
            return apfdal.Employeewisebrancid(Employeecode);
        }
    }
}
