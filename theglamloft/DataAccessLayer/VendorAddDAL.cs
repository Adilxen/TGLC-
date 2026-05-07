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
    public class VendorAddDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable InsertVendor(string VendorCode, string VendorNTN, string VendorName, string VendorPhoneNo, string VendorAddress, string VendorRepName, string VendorRepPhoneNo, string AccountNo, int InsertUser)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminInsertVendor", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@VendorCode", VendorCode);
                cmd.Parameters.AddWithValue("@VendorNTN", VendorNTN);
                cmd.Parameters.AddWithValue("@VendorName", VendorName);
                cmd.Parameters.AddWithValue("@VendorPhoneNo", VendorPhoneNo);
                cmd.Parameters.AddWithValue("@VendorAddress", VendorAddress);
                cmd.Parameters.AddWithValue("@VendorRepName", VendorRepName);
                cmd.Parameters.AddWithValue("@AccountNo", AccountNo);
                cmd.Parameters.AddWithValue("@VendorRepPhoneNo", VendorRepPhoneNo);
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
        public DataTable FilterVendor(int VendorId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * From Vendors Where Vendor_Id = @VendorId", con);
                cmd.Parameters.AddWithValue("@VendorId", VendorId);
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
        public DataTable UpdateVendor(int VendorId, string VendorCode, string VendorNTN, string VendorName, string VendorPhoneNo, string VendorAddress, string VendorRepName, string VendorRepPhoneNo, int ModifyUser, DateTime ModifyDate)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminUpdateVendor", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@VendorId", VendorId);
                cmd.Parameters.AddWithValue("@VendorCode", VendorCode);
                cmd.Parameters.AddWithValue("@VendorNTN", VendorNTN);
                cmd.Parameters.AddWithValue("@VendorName", VendorName);
                cmd.Parameters.AddWithValue("@VendorPhoneNo", VendorPhoneNo);
                cmd.Parameters.AddWithValue("@VendorAddress", VendorAddress);
                cmd.Parameters.AddWithValue("@VendorRepName", VendorRepName);
                cmd.Parameters.AddWithValue("@VendorRepPhoneNo", VendorRepPhoneNo);
                cmd.Parameters.AddWithValue("@ModifyUser", ModifyUser);
                cmd.Parameters.AddWithValue("@ModifyDate", ModifyDate);
                con.Open();
                int result = cmd.ExecuteNonQuery();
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
        public string GetVendorCode()
        {
            try
            {
                string Vendor_Code;
                SqlConnection con = new SqlConnection(constr);
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT MAX(CONVERT(int, Vendor_Code)) FROM Vendors", con);
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    Vendor_Code = result.ToString();
                    if (Vendor_Code == "")
                    {
                        Vendor_Code = "0000";
                    }
                    con.Close();
                    return Vendor_Code;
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
        public DataTable GetRole()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("select * from Roles WHERE Active = 1", con);
                cmd.CommandType = System.Data.CommandType.Text;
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
        //using this Filter to check duplication of VendorMob/VendorRepMob/NTN
        public DataTable FilterVendorNTN_Mob(string VendorCode, string VendorName, string VendorPhoneNo, string VendorRepPhoneNo)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                StringBuilder query = new StringBuilder("Select * From Vendors Where ");
                List<string> conditions = new List<string>();
                
                if (!string.IsNullOrEmpty(VendorCode))
                {
                    conditions.Add("Vendor_Code = @VendorCode");
                }
                if (!string.IsNullOrEmpty(VendorName))
                {
                    conditions.Add("Vendor_Name = @VendorName");
                }
                if (!string.IsNullOrEmpty(VendorPhoneNo))
                {
                    conditions.Add("Vendor_PhoneNo = @VendorPhoneNo");
                }
                if (!string.IsNullOrEmpty(VendorRepPhoneNo))
                {
                    conditions.Add("Vendor_Rep_PhoneNo = @VendorRepPhoneNo");
                }
                
                if (conditions.Count == 0)
                {
                    // If all parameters are empty, return empty DataTable
                    return new DataTable();
                }
                
                query.Append(string.Join(" OR ", conditions));
                
                SqlCommand cmd = new SqlCommand(query.ToString(), con);
                if (!string.IsNullOrEmpty(VendorCode))
                {
                    cmd.Parameters.AddWithValue("@VendorCode", VendorCode);
                }
                if (!string.IsNullOrEmpty(VendorName))
                {
                    cmd.Parameters.AddWithValue("@VendorName", VendorName);
                }
                if (!string.IsNullOrEmpty(VendorPhoneNo))
                {
                    cmd.Parameters.AddWithValue("@VendorPhoneNo", VendorPhoneNo);
                }
                if (!string.IsNullOrEmpty(VendorRepPhoneNo))
                {
                    cmd.Parameters.AddWithValue("@VendorRepPhoneNo", VendorRepPhoneNo);
                }
                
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
        public DataTable FilterVendorNTN(string VendorCode, string VendorNTN)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                StringBuilder query = new StringBuilder("Select * From Vendors Where ");
                List<string> conditions = new List<string>();
                
                if (!string.IsNullOrEmpty(VendorCode))
                {
                    conditions.Add("Vendor_Code = @VendorCode");
                }
                if (!string.IsNullOrEmpty(VendorNTN))
                {
                    conditions.Add("Vendor_NTN = @VendorNTN");
                }
                
                if (conditions.Count == 0)
                {
                    // If all parameters are empty, return empty DataTable
                    return new DataTable();
                }
                
                query.Append(string.Join(" OR ", conditions));
                
                SqlCommand cmd = new SqlCommand(query.ToString(), con);
                if (!string.IsNullOrEmpty(VendorCode))
                {
                    cmd.Parameters.AddWithValue("@VendorCode", VendorCode);
                }
                if (!string.IsNullOrEmpty(VendorNTN))
                {
                    cmd.Parameters.AddWithValue("@VendorNTN", VendorNTN);
                }
                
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
        public DataTable CheckControlAccount()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select Control_Account_Code from Control_Account where Control_Account_Title = 'Accounts Payable' and Active = 1", con);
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
                using (SqlCommand cmd = new SqlCommand("Select Top 1 Right(Account_No,4) Account_No from Subsidiary_Account where Control_Account in (select Control_Account_Id from Control_Account where Control_Account_Title = 'Accounts Payable' and active = 1) order by Account_No desc  ", con))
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
