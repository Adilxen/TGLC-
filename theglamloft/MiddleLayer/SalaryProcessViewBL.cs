using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class SalaryProcessViewBL
    {
        SalaryProcessViewDAL salaryProcess = new SalaryProcessViewDAL();
        public DataTable GetSalaryMaster(int BranchId)
        {
            return salaryProcess.GetSalaryMaster(BranchId);
        }
        public DataTable SalaryMasterSearchFilter(string SalaryNo, string SalaryMonth, int BranchId, int PageNo, int NoofRecord)
        {
            return salaryProcess.SalaryMasterSearchFilter(SalaryNo, SalaryMonth, BranchId, PageNo, NoofRecord);
        }

        public DataTable GetSalaryDetail(int SalaryMasterId)
        {
            return salaryProcess.GetSalaryDetail(SalaryMasterId);
        }
        public DataTable SalaryDetailSearchFilter(int SalaryMasterId, string EmployeeCode, string EmployeeName, int PageNo, int NoofRecord)
        {
            return salaryProcess.SalaryDetailSearchFilter(SalaryMasterId, EmployeeCode, EmployeeName, PageNo, NoofRecord);
        }
    }
}
