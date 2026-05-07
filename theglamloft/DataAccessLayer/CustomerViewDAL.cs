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
    public class CustomerViewDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["Model"].ToString();

        public DataTable AdminGetCustomers(int BranchId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetCustomers", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@CustomerName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@CustomerSO_WO", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@MobileNo", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@CNIC", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
                cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32(10));
                // New parameters with defaults
                cmd.Parameters.AddWithValue("@Customer_Code", "");
                cmd.Parameters.AddWithValue("@Registration_Date_From", DBNull.Value);
                cmd.Parameters.AddWithValue("@Registration_Date_To", DBNull.Value);
                cmd.Parameters.AddWithValue("@IsApp", -1);
                cmd.Parameters.AddWithValue("@Customer_Source_Ids", "");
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
        /// Filter customers with all filter options including new parameters
        /// </summary>
        public DataTable FilterCustomerAdvanced(
            string CustomerCode,
            string CustomerName, 
            string MobileNo, 
            DateTime? RegistrationDateFrom,
            DateTime? RegistrationDateTo,
            int IsApp,  // -1 = All, 0 = No, 1 = Yes
            string CustomerSourceIds,  // Comma-separated, '0' for NULL sources
            int BranchId, 
            int PageNo, 
            int NoofRecord)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                using (SqlCommand cmd = new SqlCommand("AdminGetCustomers", con))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CustomerId", 0);
                    cmd.Parameters.AddWithValue("@CustomerName", CustomerName ?? "");
                    cmd.Parameters.AddWithValue("@CustomerSO_WO", "");
                    cmd.Parameters.AddWithValue("@MobileNo", MobileNo ?? "");
                    cmd.Parameters.AddWithValue("@CNIC", "");
                    cmd.Parameters.AddWithValue("@BranchId", BranchId);
                    cmd.Parameters.AddWithValue("@Active", 1);
                    cmd.Parameters.AddWithValue("@Page_Number", PageNo);
                    cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
                    // New parameters
                    cmd.Parameters.AddWithValue("@Customer_Code", CustomerCode ?? "");
                    cmd.Parameters.AddWithValue("@Registration_Date_From", (object)RegistrationDateFrom ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Registration_Date_To", (object)RegistrationDateTo ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@IsApp", IsApp);
                    cmd.Parameters.AddWithValue("@Customer_Source_Ids", CustomerSourceIds ?? "");

                    DataTable dt = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        // Keep old methods for backward compatibility
        public DataTable FilterCustomer(string CustomerName, string CustomerSO_WO, string MobileNo, string CNIC, int BranchId, int PageNo, int NoofRecord)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetCustomers", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@CustomerName", CustomerName);
                cmd.Parameters.AddWithValue("@CustomerSO_WO", CustomerSO_WO);
                cmd.Parameters.AddWithValue("@MobileNo", MobileNo);
                cmd.Parameters.AddWithValue("@CNIC", CNIC);
                cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
                cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Number", PageNo);
                cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
                // New parameters with defaults
                cmd.Parameters.AddWithValue("@Customer_Code", "");
                cmd.Parameters.AddWithValue("@Registration_Date_From", DBNull.Value);
                cmd.Parameters.AddWithValue("@Registration_Date_To", DBNull.Value);
                cmd.Parameters.AddWithValue("@IsApp", -1);
                cmd.Parameters.AddWithValue("@Customer_Source_Ids", "");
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

        public DataTable FilterCustomer1(int BranchId, int PageNo, int NoofRecord)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetCustomers", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
                cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Number", PageNo);
                cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
                // New parameters with defaults
                cmd.Parameters.AddWithValue("@Customer_Code", "");
                cmd.Parameters.AddWithValue("@CustomerName", "");
                cmd.Parameters.AddWithValue("@CustomerSO_WO", "");
                cmd.Parameters.AddWithValue("@MobileNo", "");
                cmd.Parameters.AddWithValue("@CNIC", "");
                cmd.Parameters.AddWithValue("@Registration_Date_From", DBNull.Value);
                cmd.Parameters.AddWithValue("@Registration_Date_To", DBNull.Value);
                cmd.Parameters.AddWithValue("@IsApp", -1);
                cmd.Parameters.AddWithValue("@Customer_Source_Ids", "");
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
