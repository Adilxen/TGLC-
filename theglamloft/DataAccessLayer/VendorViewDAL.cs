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
    public class VendorViewDAL
    {
        string constring = ConfigurationManager.ConnectionStrings["Model"].ToString();

        public DataTable AdminGetVendors()
        {
            try
            {
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand("AdminGetVendors", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@VendorId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@VendorName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@VendorPhoneNo", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@VendorRepName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@VendorRepPhoneNo", Convert.ToString(""));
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

        public DataTable FilterVendor(string VendorName, string VendorPhoneNo, string VendorRepName, string VendorRepPhoneNo, int PageNo, int NoofRecord)
        {
            try
            {
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand("AdminGetVendors", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@VendorId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@VendorName", VendorName);
                cmd.Parameters.AddWithValue("@VendorPhoneNo", VendorPhoneNo);
                cmd.Parameters.AddWithValue("@VendorRepName", VendorRepName);
                cmd.Parameters.AddWithValue("@VendorRepPhoneNo", VendorRepPhoneNo);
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
        public DataTable FilterVendor1(int PageNo, int NoofRecord)
        {
            try
            {
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand("AdminGetVendors", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@VendorId", Convert.ToInt32(0));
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
    }
}
