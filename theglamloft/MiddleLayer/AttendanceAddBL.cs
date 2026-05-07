using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class AttendanceAddBL
    {
        AttendanceAddDAL addattendancedal = new AttendanceAddDAL();

        public DataTable AdminGetEmployees(int BranchId)
        {
            return addattendancedal.AdminGetEmployees(BranchId);
        }
        public DataTable FilterEmployee(string EmployeeCode, string EmployeeName, string PhoneNo, string JoiningDate, string EmpCategory, int BranchId, int PageNo, int NoofRecord)
        {
            return addattendancedal.FilterEmployee(EmployeeCode, EmployeeName, PhoneNo, JoiningDate, EmpCategory, BranchId, PageNo, NoofRecord);
        }
        public DataTable CheckEmpAttendance(int EmployeeId, string AttendanceDate)
        {
            return addattendancedal.CheckEmpAttendance(EmployeeId, AttendanceDate);
        }
        public void SaveAttendance(int EmployeeId, DateTime InDate, DateTime? OutDate, TimeSpan? InTime, TimeSpan? OutTime, int BranchId, int IsOff, int InsertUser)
        {
            addattendancedal.SaveAttendance(EmployeeId, InDate, OutDate, InTime, OutTime, BranchId, IsOff, InsertUser);
        }
        public DataTable GetAttendanceDataForEdit(int AttendanceId)
        {
            return addattendancedal.GetAttendanceDataForEdit(AttendanceId);
        }
        public void UpdateAttendance(int AttendanceId, int EmployeeId, DateTime InDate, DateTime? OutDate, TimeSpan? InTime, TimeSpan? OutTime, int BranchId, int IsOff, int InsertUser)
        {
            addattendancedal.UpdateAttendance(AttendanceId, EmployeeId, InDate, OutDate, InTime, OutTime, BranchId, IsOff, InsertUser);
        }
        public DataTable GetEmpBranch(int EmployeeId)
        {
            return addattendancedal.GetEmpBranch(EmployeeId);
        }
        public DataTable CheckEmployeeIsOff(int EmployeeId, DateTime Date)
        {
            return addattendancedal.CheckEmployeeIsOff(EmployeeId,Date);
        }
        public DataTable CheckEmployeeIsRecoverable(int EmployeeId)
        {
            return addattendancedal.CheckEmployeeIsRecoverable(EmployeeId);
        }

        public DataTable CheckEmployeeJoining(string EmployeeCode)
        {
            return addattendancedal.CheckEmployeeJoining(EmployeeCode);
        }
    }
}
