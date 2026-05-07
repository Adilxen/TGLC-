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
    public class ServiceViewDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["Model"].ToString();
        public DataTable AdminGetServices()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetServices", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ServiceId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@ServiceName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@ServiceDesc", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@CategoryName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@Gender", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32(10));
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
        public DataTable FilterService(string ServiceName, string CategoryName, int Gender, int PageNo, int NoofRecord)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetServices", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ServiceId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@ServiceName", ServiceName);
                cmd.Parameters.AddWithValue("@ServiceDesc", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@CategoryName", CategoryName);
                cmd.Parameters.AddWithValue("@Gender", Gender);
                cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Number", PageNo);
                cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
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
        public DataTable FilterService1(int PageNo, int NoofRecord)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetServices", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ServiceId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@Gender", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Number", PageNo);
                cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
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
    }
}
