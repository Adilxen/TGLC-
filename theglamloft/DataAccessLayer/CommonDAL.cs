using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class CommonDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["Model"].ToString();

        /// <summary>
        /// Gets customer sources from Customer_Source_Master table.
        /// If existingSourceId is provided, includes that source even if inactive.
        /// </summary>
        /// <param name="existingSourceId">Optional: Source ID of existing customer to include even if inactive</param>
        /// <returns>DataTable with Source_Id, Source_Name, Source_Code, Active</returns>
        public DataTable GetCustomerSource(int? existingSourceId = null)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    string query = existingSourceId.HasValue
                        ? @"SELECT Source_Id, Source_Name, Source_Code, Active 
                           FROM Customer_Source_Master 
                           WHERE Active = 1 OR Source_Id = @ExistingSourceId
                           ORDER BY Source_Name"
                        : @"SELECT Source_Id, Source_Name, Source_Code, Active 
                           FROM Customer_Source_Master 
                           WHERE Active = 1
                           ORDER BY Source_Name";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (existingSourceId.HasValue)
                        {
                            cmd.Parameters.AddWithValue("@ExistingSourceId", existingSourceId.Value);
                        }
                        cmd.CommandType = CommandType.Text;

                        SqlDataAdapter sda = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        return dt;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Gets customer details by Customer_Id including Customer_Source_Id
        /// </summary>
        /// <param name="customerId">Customer ID to lookup</param>
        /// <returns>DataTable with customer details</returns>
        public DataTable GetCustomerById(int customerId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                using (SqlCommand cmd = new SqlCommand("SELECT Customer_Id, Customer_Name, Mobile_No, Customer_Source_Id FROM Customers WHERE Customer_Id = @CustomerId AND Active = 1", con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@CustomerId", customerId);

                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    sda.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Updates Customer Source for existing customer with NULL source (one-time update)
        /// </summary>
        /// <param name="customerId">Customer ID to update</param>
        /// <param name="customerSourceId">Source ID to set</param>
        /// <param name="modifyUser">User performing the update</param>
        public void UpdateCustomerSource(int customerId, int customerSourceId, int modifyUser)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                using (SqlCommand cmd = new SqlCommand(@"UPDATE Customers 
                    SET Customer_Source_Id = @CustomerSourceId, 
                        Modify_User = @ModifyUser, 
                        Modify_Date = SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time' 
                    WHERE Customer_Id = @CustomerId AND Customer_Source_Id IS NULL", con))
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@CustomerId", customerId);
                    cmd.Parameters.AddWithValue("@CustomerSourceId", customerSourceId);
                    cmd.Parameters.AddWithValue("@ModifyUser", modifyUser);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
