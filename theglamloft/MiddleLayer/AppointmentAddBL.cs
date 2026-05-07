using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class AppointmentAddBL
    {
        AppointmentAddDAL addappointmentdal = new AppointmentAddDAL();
        public DataTable GetBranch()
        {
            return addappointmentdal.GetBranch();
        }
        public DataTable AdminGetCustomers(int BranchId)
        {
            return addappointmentdal.AdminGetCustomers(BranchId);
        }
        public DataTable FilterCustomer(string CustomerCode, string CustomerName, string MobileNo, string CNIC, int BranchId, int PageNo, int NoofRecord)
        {
            return addappointmentdal.FilterCustomer(CustomerCode, CustomerName, MobileNo, CNIC, BranchId, PageNo, NoofRecord);
        }
        public DataTable GetAvailableTimeSlots(string AppointmentDate, int BranchId, int CustomerId)
        {
            return addappointmentdal.GetAvailableTimeSlots(AppointmentDate, BranchId, CustomerId);
        }
        public DataTable GetAvailableTimeSlotsonEdit(string AppointmentDate, int BranchId, int CustomerId)
        {
            return addappointmentdal.GetAvailableTimeSlotsonEdit(AppointmentDate, BranchId, CustomerId);
        }
        public DataTable SaveAppointmentMaster(int CustomerId, string CustomerName, string CustomerCode, string CustPhoneNo, decimal TotalAmount, decimal AdvanceAmount, DateTime AppointmentDate, int TimeSlotId, int BranchId, int InsertUser, int serviceperson, int confirmation, int viacall, int viamsg, string comment, int confirm, int cancel, int reschedule, int reccure, DataTable dtServices)
        {
            return addappointmentdal.SaveAppointmentMaster(CustomerId, CustomerName, CustomerCode, CustPhoneNo, TotalAmount, AdvanceAmount, AppointmentDate, TimeSlotId, BranchId, InsertUser, serviceperson, confirm, viacall, viamsg, comment, confirm, cancel, reschedule, reccure, dtServices);
        }
        public DataTable GetMasterDataForEdit(int AppointmentId)
        {
            return addappointmentdal.GetMasterDataForEdit(AppointmentId);
        }
        public DataTable GetAppointmentServices(int AppointmentId)
        {
            return addappointmentdal.GetAppointmentServices(AppointmentId);
        }
        public DataTable CheckAppointmentSale(int AppointmentId)
        {
            return addappointmentdal.CheckAppointmentSale(AppointmentId);
        }
        public DataTable CheckDataForUpdate(int id, int servid)
        {
            return addappointmentdal.CheckDataForUpdate(id, servid);
        }
        public DataTable UpdateAppointment(decimal TotalAmount, decimal AdvanceAmount, DateTime AppointmentDate, int TimeSlotId, int UpdateUser, int id, int reccure, DataTable dtServices, int servid)
        {
            return addappointmentdal.UpdateAppointment(TotalAmount, AdvanceAmount, AppointmentDate, TimeSlotId, UpdateUser, id, reccure, dtServices, servid);
        }
        public DataTable UpdateMasterInsertDetail(decimal TotalAmount, decimal AdvanceAmount, DateTime AppointmentDate, int TimeSlotId, int UpdateUser, int id, int person, int reccure, DataTable dtServices)
        {
            return addappointmentdal.UpdateMasterInsertDetail(TotalAmount, AdvanceAmount, AppointmentDate, TimeSlotId, UpdateUser, id, person, reccure, dtServices);
        }

        public DataTable DeleteAppointService(decimal TotalAmount, decimal AdvanceAmount, DateTime AppointmentDate, int TimeSlotId, int UpdateUser, int id, int person, DataTable dtServices)
        {
            return addappointmentdal.DeleteAppointService(TotalAmount, AdvanceAmount, AppointmentDate, TimeSlotId, UpdateUser, id, person, dtServices);
        }
        public void DeleteAppointMaster(int id)
        {
            addappointmentdal.DeleteAppointMaster(id);
        }
        public void DeleteAppointDetail(int id)
        {
            addappointmentdal.DeleteAppointDetail(id);
        }
        public void DeleteAllAppointService(int UpdateUser, int id)
        {
            addappointmentdal.DeleteAllAppointService(UpdateUser, id);
        }
        public DataTable CheckCustomerIdinApp(string mobileno, string AppointmentDate, int BranchId)
        {
            return addappointmentdal.CheckCustomerIdinApp(mobileno, AppointmentDate, BranchId);
        }

        public void updatefllowup(int confirmation, bool viacall, bool viamsg, string comment, bool confirm, bool cancel, bool reschedule, int appointment_id)
        {
            addappointmentdal.updatefllowup(confirmation, viacall, viamsg, comment, confirm, cancel, reschedule, appointment_id);
        }

        public DataTable CheckUpdateFollowup(int id)
        {
            return addappointmentdal.CheckUpdateFollowup(id);
        }

        public void updateonlymaster(decimal totalamount, decimal advanceamount, DateTime appointmentdate, int timeslot, int updateuser, int id, int serviceperson, int recuure)
        {
            addappointmentdal.updateonlymaster(totalamount, advanceamount, appointmentdate, timeslot, updateuser, id, serviceperson, recuure);
        }


        public DataTable GetAppointmentdetailsfromtextbox(string appointmentDate, string timeslotid, string timeslot, int dealid)
        {
            DateTime parsedDate;
            string formattedDate = DateTime.TryParse(appointmentDate, out parsedDate)
                ? parsedDate.ToString("yyyy-MM-dd") // Format as "yyyy-MM-dd"
                : DateTime.Now.ToString("yyyy-MM-dd"); // Use current date if parsing fails     

            DataTable table = new DataTable();
            table.Columns.Add("Service_Id");
            table.Columns.Add("Service_Name");
            table.Columns.Add("Service_Amount");
            table.Columns.Add("Appointment_Date");
            table.Columns.Add("TimeSlot_Id");
            table.Columns.Add("Time");
            table.Columns.Add("DealId");
            table.Columns.Add("IsNew");

            DataTable dbData = addappointmentdal.GetDealServices(dealid);

            foreach (DataRow dbRow in dbData.Rows)
            {
                DataRow row = table.NewRow();
                row["Service_Id"] = dbRow["Service_Id"];
                row["Service_Name"] = dbRow["Service_Name"];
                row["Service_Amount"] = dbRow["Actual_Price"];
                row["Appointment_Date"] = formattedDate; // Save as date only
                row["TimeSlot_Id"] = timeslotid;          // From textbox
                row["Time"] = timeslot;
                row["DealId"] = dealid; // From textbox
                row["IsNew"] = dbRow["IsNew"];                    

                table.Rows.Add(row);
            }
            return table;
        }
    }
}
