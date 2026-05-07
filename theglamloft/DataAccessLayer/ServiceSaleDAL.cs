using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class ServiceSaleDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetServiceSale(int Branch)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetServiceSale", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ServiceId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@ServiceNo", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@CustomerName", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@ServiceDate", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@ServicePerson", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@Branch", Convert.ToInt32(Branch));
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32("10"));
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetServiceSaleSearchFilter(string SerNo, string Name, string Date, string ServicePerson, int Branch, int PageNo, int NoofRecord)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetServiceSale", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ServiceId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@ServiceNo",SerNo);
            cmd.Parameters.AddWithValue("@CustomerName", Name);
            cmd.Parameters.AddWithValue("@ServiceDate", Date);
            cmd.Parameters.AddWithValue("@ServicePerson", ServicePerson);
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Branch", Convert.ToInt32(Branch));
            cmd.Parameters.AddWithValue("@Page_Number", PageNo);
            cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public void DeleteServiceSaleMaster(int user, int id)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("update ServiceSale_Master set Active = 0, Update_User = @user, Update_Date = GETDATE() where Service_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@user", user);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void DeleteServiceSaleDelete(int user, int id)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("update ServiceSale_Detail set Active = 0, Update_Date = GETDATE(), Update_User = @user where Service_Master_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@user", user);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public void DeleteServiceSaleProduct(int user, int id)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("update ServiceSaleProduct_Detail set Active = 0, Update_DateTime = GETDATE(), Update_User = @user where ServicesaleMaster_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@user", user);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void Deletefromstockinuse(int id, int user)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("update StockInUse set Active = 0, Update_User = @user, Update_Date = GetDate() where ServiceSale_Id = @servicesaleid", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@servicesaleid", id);
            cmd.Parameters.AddWithValue("@user", user);
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public void DeleteFromGeneralLedger(int id, int user)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("Update General_Ledger set Active = 0, Update_User = @user, Update_Date = GETDATE() where ServiceSale_Id = @servicesaleid ", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@servicesaleid", id);
            cmd.Parameters.AddWithValue("@user", user);
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public void DeleteFromAppointment(int id) //added due to FS-786 (update Iscomplete 0 if sale delete against appointment)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("IF ((Select AppointmentNo from ServiceSale_Master where Service_Id = @id) <> '')   BEGIN     UPDATE Appointment_Master   SET IsCompleted = 0  WHERE Appointment_No = (Select AppointmentNo from ServiceSale_Master where Service_Id = @id);    END", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            con.Close();
        }


        public void DeleteCustomerPoint(int user, int id)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("Update customer_points set active = 0 , Update_User = @user, Update_Date = GetDate() where ServiceMaster_id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@user", user);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}
