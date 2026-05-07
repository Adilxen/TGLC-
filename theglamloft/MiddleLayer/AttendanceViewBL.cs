using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class AttendanceViewBL
    {
       public AttendanceViewDAL attendDAL = new AttendanceViewDAL();

        public DataTable GetAttendance(int BranchId)
        {
            return attendDAL.GetAttendance(BranchId);
        }

        public DataTable AttendanceSearchFilter(string EmployeeCode, string EmployeeName, string AttendanceDate, int BranchId, int PageNo, int NoofRecord)
        {
            return attendDAL.AttendanceSearchFilter(EmployeeCode, EmployeeName, AttendanceDate, BranchId, PageNo, NoofRecord);
        }
        public string TransferAttendanceData()
        {
            try
            {
                return attendDAL.TransferAttendanceData();
            }
            catch (Exception ex)
            {
                return $"Attendance transfer failed: {ex.Message}";
            }
        }
    }
}
