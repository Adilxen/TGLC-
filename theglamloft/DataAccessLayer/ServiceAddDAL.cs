using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class ServiceAddDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["Model"].ToString();
        public DataTable InsertService(int ServiceCode, string ServiceName, string ServiceDesc, decimal ServicePrice, int ServiceCat, int Gender, string ServiceImage, int points, int totalpoints, decimal minamt, decimal disamt, decimal appamount, string AccountNo, int InsertUser)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminInsertService", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ServiceCode", ServiceCode);
                cmd.Parameters.AddWithValue("@ServiceName", ServiceName);
                cmd.Parameters.AddWithValue("@ServiceDesc", ServiceDesc);
                cmd.Parameters.AddWithValue("@ServicePrice", ServicePrice);
                cmd.Parameters.AddWithValue("@ServiceCat", ServiceCat);
                cmd.Parameters.AddWithValue("@Gender", Gender);
                cmd.Parameters.AddWithValue("@ServiceImage", ServiceImage);
                cmd.Parameters.AddWithValue("@Points", points);
                cmd.Parameters.AddWithValue("@TotalPoints", totalpoints);
                cmd.Parameters.AddWithValue("@MinAmount", minamt);
                cmd.Parameters.AddWithValue("@DiscountAmount", disamt);
                cmd.Parameters.AddWithValue("@AppAmount", appamount);
                cmd.Parameters.AddWithValue("@AccountNo", AccountNo);
                cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                con.Open();
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                con.Close();
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable FilterService(int ServiceId)
        {
            try
            {
                string query = @"SELECT * FROM Services WHERE Service_Id = @ServiceId";
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand(query , con);
                cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable UpdateService(int ServiceId, int ServiceCode, string ServiceName, string ServiceDesc, decimal ServicePrice, int ServiceCat, int Gender, string ServiceImage, int point, int totalpoint, decimal minamt, decimal discountamount, decimal appamount, int ModifyUser, DateTime ModifyDate)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminUpdateService", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
                cmd.Parameters.AddWithValue("@ServiceCode", ServiceCode);
                cmd.Parameters.AddWithValue("@ServiceName", ServiceName);
                cmd.Parameters.AddWithValue("@ServiceDesc", ServiceDesc);
                cmd.Parameters.AddWithValue("@ServicePrice", ServicePrice);
                cmd.Parameters.AddWithValue("@ServiceCat", ServiceCat);
                cmd.Parameters.AddWithValue("@Gender", Gender);
                cmd.Parameters.AddWithValue("@ServiceImage", ServiceImage);
                cmd.Parameters.AddWithValue("@points", point);
                cmd.Parameters.AddWithValue("@totalpoints", totalpoint);
                cmd.Parameters.AddWithValue("@minamt", minamt);
                cmd.Parameters.AddWithValue("@DiscountAmount", discountamount);
                cmd.Parameters.AddWithValue("@AppAmount", appamount);
                cmd.Parameters.AddWithValue("@ModifyUser", ModifyUser);
                cmd.Parameters.AddWithValue("@ModifyDate", ModifyDate);
                con.Open();
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                con.Close();
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public string GetServiceCode()
        {
            try
            {
                string Service_Code;
                SqlConnection con = new SqlConnection(constr);
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT MAX(CONVERT(int, Service_Code)) FROM Services", con);
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    Service_Code = result.ToString();
                    if (Service_Code == "")
                    {
                        Service_Code = "0000";
                    }
                    con.Close();
                    return Service_Code;
                }
                else
                {
                    con.Close();
                    return "0000";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetServiceCat()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * from ServiceCat WHERE Active = 1", con);
                cmd.CommandType = CommandType.Text;
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetGender()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * from Gender", con);
                cmd.CommandType = CommandType.Text;
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable FilterServiceName(int ServiceId, string ServiceName)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * From Services Where Service_Id = @ServiceId OR Service_Name = @ServiceName", con);
                cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
                cmd.Parameters.AddWithValue("@ServiceName", ServiceName);
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable CheckControlAccount(string Title)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Control_Account where Control_Account_Title = @title and Active = 1 and Master_Account = 4", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@title", Title);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            return dt;
        }
        public string GetLastAccountNo()
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("Select Top 1 Right(Account_No,4) Account_No from Subsidiary_Account where Control_Account in (select Control_Account_Id from Control_Account where Control_Account_Title = 'Sales' and active = 1) order by Account_No desc ", con))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != null & result != DBNull.Value)
                    {
                        return result.ToString();
                    }
                    else
                    {
                        return "0000";
                    }
                }
            }
        }
    }
}
