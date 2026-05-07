using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class AddAdvanceFormBL
    {
        AddAdvanceFormDAL aafdal = new AddAdvanceFormDAL();

        public DataTable GetEmployee(string EmployeeCode, string EmployeeName, int BranchId)
        {
            return aafdal.GetEmployee(EmployeeCode, EmployeeName, BranchId);
        }

        public DataTable GetBranch()
        {
            return aafdal.GetBranch();
        }

        public DataTable GetApprovelperson(int BranchId)
        {
            return aafdal.GetApprovelperson(BranchId);
        }

        public int Employeewisebrancid(string Employeecode)
        {
            return aafdal.Employeewisebrancid(Employeecode);
        }

        public void SaveAdvance(int Employeeid, int Branchid, decimal AdvanceAmount, string ApprovalImage, int ApprovalPersonid, int PaymentMode, int InsertUser)
        {
            aafdal.SaveAdvance(Employeeid, Branchid, AdvanceAmount, ApprovalImage, ApprovalPersonid, PaymentMode, InsertUser);
        }

        public int GetEmployeeid(string EmpCode)
        {
            return aafdal.GetEmployeeid(EmpCode);
        }

        public DataTable GetDataForView(int id)
        {
            return aafdal.GetDataForView(id);
        }

        public DataTable CheckEmployeeAdvance(string EmployeeCode, int BranchId)
        {
            return aafdal.CheckEmployeeAdvance(EmployeeCode, BranchId);
        }
    }
}
