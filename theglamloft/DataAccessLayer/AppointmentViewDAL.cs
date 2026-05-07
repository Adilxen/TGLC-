using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Policy;

namespace DataAccessLayer
{
    public class AppointmentViewDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetAppointment(int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetAppointment", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AppointmentId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@AppointmentNo", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@CustomerName", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@CustomerPhoneNo", Convert.ToString(""));
            //cmd.Parameters.AddWithValue("@ServiceName", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@AppointmentDate", "");
            cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32("10"));
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable AppointmentSearchFilter(string AppointmentNo,  string CustomerName, string CustomerPhoneNo, /*string ServiceName,*/ string AppointmentDate, int BranchId, int PageNo, int NoofRecord)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetAppointment", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AppointmentId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@AppointmentNo", AppointmentNo);
            cmd.Parameters.AddWithValue("@CustomerName", CustomerName);
            cmd.Parameters.AddWithValue("@CustomerPhoneNo", CustomerPhoneNo);
            //cmd.Parameters.AddWithValue("@ServiceName", ServiceName);
            cmd.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Number", PageNo);
            cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        //General Ledger sy bhi delete krwana hoga ab Advance payment ki surat me
        public void DeleteAppointmentMaster(int id, int UserId)
        {
            //Delete me check krwana hy abhi k agr Appoinment no ya Appointment Id ServiceSale me mojod hy to phr delete nhi krskty.


            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd1 = new SqlCommand("Update Appointment_Master set Active = 0, Modify_Date = GETDATE(), Modify_User = @UserId where Appointment_Id = @id", con);            
            cmd1.CommandType = CommandType.Text;
            cmd1.Parameters.AddWithValue("@id", id);
            cmd1.Parameters.AddWithValue("@UserId", UserId);
            cmd1.ExecuteNonQuery();
            SqlCommand cmd = new SqlCommand("Update Appointment_Detail set Active = 0, Modify_Date = GETDATE(), Modify_User = @UserId where AppointmentMaster_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@UserId", UserId);
            cmd.ExecuteNonQuery();
            
            SqlCommand cmd2 = new SqlCommand("Update General_Ledger set Active = 0, Update_Date = GETDATE(), Update_User = @UserId where Appointment_Id = @id", con);
            cmd2.CommandType = CommandType.Text;
            cmd2.Parameters.AddWithValue("@id", id);
            cmd2.Parameters.AddWithValue("@UserId", UserId);
            cmd2.ExecuteNonQuery();

            con.Close();

            
        }
        //public void DeleteAppointmentDetail(int id, int UserId, string ServiceId)
        //{
        //    SqlConnection con = new SqlConnection(constr);
        //    con.Open();
        //    SqlCommand cmd = new SqlCommand("Update Appointment_Detail set Active = 0, Modify_Date = GETDATE(), Modify_User = @UserId where AppointmentMaster_Id = @id and Service_Id = @ServiceId", con);
        //    cmd.CommandType = CommandType.Text;
        //    cmd.Parameters.AddWithValue("@id", id);
        //    cmd.Parameters.AddWithValue("@UserId", UserId);
        //    cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
        //    cmd.ExecuteNonQuery();
        //    con.Close();
        //}
    }
}
