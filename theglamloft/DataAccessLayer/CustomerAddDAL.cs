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
    public class CustomerAddDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["Model"].ToString();
        public DataTable InsertCustomer(string CustomerCode, string CustomerName, string CustomerSO_WO, string MobileNo, string CNIC, DateTime RegistrationDate, int BranchId, int InsertUser, int Customer_Source_Id)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminInsertCustomer", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerCode", CustomerCode);
                cmd.Parameters.AddWithValue("@CustomerName", CustomerName);
                cmd.Parameters.AddWithValue("@CustomerSO_WO", CustomerSO_WO);
                cmd.Parameters.AddWithValue("@MobileNo", MobileNo);
                cmd.Parameters.AddWithValue("@CNIC", CNIC);
                cmd.Parameters.AddWithValue("@RegistrationDate", RegistrationDate);
                cmd.Parameters.AddWithValue("@BranchId", BranchId);
                cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                cmd.Parameters.AddWithValue("@Customer_Source_Id", Customer_Source_Id);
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
        public DataTable FilterCustomer(int CustomerId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * From Customers Where Customer_Id = @CustomerId", con);
                cmd.Parameters.AddWithValue("@CustomerId", CustomerId);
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
        public DataTable UpdateCustomer(int CustomerId, string CustomerCode, string CustomerName, string CustomerSO_WO, string MobileNo, string CNIC, DateTime RegistrationDate, int BranchId, int ModifyUser, DateTime ModifyDate)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminUpdateCustomer", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", CustomerId);
                cmd.Parameters.AddWithValue("@CustomerCode", CustomerCode);
                cmd.Parameters.AddWithValue("@CustomerName", CustomerName);
                cmd.Parameters.AddWithValue("@CustomerSO_WO", CustomerSO_WO);
                cmd.Parameters.AddWithValue("@MobileNo", MobileNo);
                cmd.Parameters.AddWithValue("@CNIC", CNIC);
                cmd.Parameters.AddWithValue("@RegistrationDate", RegistrationDate);
                cmd.Parameters.AddWithValue("@BranchId", BranchId);
                cmd.Parameters.AddWithValue("@Modify_User", ModifyUser);
                cmd.Parameters.AddWithValue("@Modify_Date", ModifyDate);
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
        public string GetCustomerCode()
        {
            try
            {
                string Customer_Code;
                SqlConnection con = new SqlConnection(constr);
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT MAX(CONVERT(int, Customer_Code)) FROM Customers", con);
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    Customer_Code = result.ToString();
                    if (Customer_Code == "")
                    {
                        Customer_Code = "000000";
                    }
                    con.Close();
                    return Customer_Code;
                }
                else
                {
                    con.Close();
                    return "000000";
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
        public DataTable GetBranch()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("select * from Branch", con);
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
        public DataTable FilterCustMob(int CustomerId, string MobileNo)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * From Customers Where Customer_Id = @CustomerId OR Mobile_No = @MobileNo", con);
                cmd.Parameters.AddWithValue("@CustomerId", CustomerId);
                cmd.Parameters.AddWithValue("@MobileNo", MobileNo);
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
        public DataTable FilterCustCNIC(int CustomerId, string CNIC)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * From Customers Where Customer_Id = @CustomerId OR Customer_CNIC = @CNIC", con);
                cmd.Parameters.AddWithValue("@CustomerId", CustomerId);
                cmd.Parameters.AddWithValue("@CNIC", CNIC);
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
        
        /// <summary>
        /// Update Customer Source for existing customers with NULL source
        /// </summary>
        public void UpdateCustomerSource(int customerId, int customerSourceId, int modifyUser)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("UPDATE Customers SET Customer_Source_Id = @Customer_Source_Id, Modify_User = @ModifyUser, Modify_Date = SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time' WHERE Customer_Id = @CustomerId", con);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@Customer_Source_Id", customerSourceId);
                cmd.Parameters.AddWithValue("@ModifyUser", modifyUser);
                
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
