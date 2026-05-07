using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class AppointmentViewBL
    {
        AppointmentViewDAL appointdal = new AppointmentViewDAL();
        public DataTable GetAppointment(int BranchId)
        {
            return appointdal.GetAppointment(BranchId);
        }
        public DataTable AppointmentSearchFilter(string AppointmentNo, string CustomerName, string CustomerPhoneNo, string ServiceName, string AppointmentDate, int BranchId, int PageNo, int NoofRecord)
        {
            return appointdal.AppointmentSearchFilter(AppointmentNo, CustomerName, CustomerPhoneNo, /*ServiceName,*/ AppointmentDate, BranchId, PageNo, NoofRecord);
        }
        public void DeleteAppointmentMaster(int id, int UserId)
        {
            appointdal.DeleteAppointmentMaster(id, UserId);
        }
        //public void DeleteAppointmentDetail(int id, int UserId, string ServiceId)
        //{
        //    appointdal.DeleteAppointmentDetail(id, UserId, ServiceId);
        //}
    }
}
