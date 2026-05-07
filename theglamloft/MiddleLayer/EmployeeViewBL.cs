using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class EmployeeViewBL
    {
        EmployeeViewDAL EmpDALobj = new EmployeeViewDAL();
        public DataTable AdminGetEmployees(int BranchId)
        {
            return EmpDALobj.AdminGetEmployees(BranchId);
        }

        public DataTable FilterEmployee (string EmployeeCode, string EmployeeName, string PhoneNo, string JoiningDate, string EmpCategory, int BranchId, int PageNo, int NoofRecord)
        {
            return EmpDALobj.FilterEmployee(EmployeeCode, EmployeeName, PhoneNo, JoiningDate, EmpCategory, BranchId, PageNo, NoofRecord);
        }

        public DataTable FilterEmployee1(int BranchId, int PageNo, int NoofRecord)
        {
            return EmpDALobj.FilterEmployee1(BranchId, PageNo, NoofRecord);
        }
    }
}
