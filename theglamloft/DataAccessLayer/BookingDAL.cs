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
    public class BookingDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["Model"].ToString();
        public DataTable GetService()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Services where Active = 1", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetServicePrice(int Service_Id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select Service_Price from Services where Active = 1 and Service_Id = @Service_Id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@Service_Id", Service_Id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetServicePerson(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Employees where emp_category = 4 and active = 1 and Branch_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;

        }
        public string GetCustomerCode()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("SELECT MAX(CONVERT(int, Customer_Code)) FROM Customers", con);
                    object result = cmd.ExecuteScalar();

                    int maxCode = 0;
                    if (result != DBNull.Value && result != null)
                        maxCode = Convert.ToInt32(result);

                    // Increment
                    maxCode++;

                    // Format with leading zeros (6 digits)
                    return maxCode.ToString("D6");
                }
            }
            catch (Exception ex)
            {
                throw; // no need to "throw ex;" (it loses stack trace)
            }
        }

        public DataTable InsertCustomer(
            string CustomerName,
            string MobileNo,
            DateTime RegistrationDate,
            int BranchId,
            int InsertUser,
            int Customer_Source_Id)
        {
            try
            {
                string customerCode = GetCustomerCode();

                using (SqlConnection con = new SqlConnection(constr))
                using (SqlCommand cmd = new SqlCommand("AdminInsertCustomer", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@CustomerCode", customerCode);
                    cmd.Parameters.AddWithValue("@CustomerName", CustomerName);
                    cmd.Parameters.AddWithValue("@CustomerSO_WO", "");
                    cmd.Parameters.AddWithValue("@MobileNo", MobileNo);
                    cmd.Parameters.AddWithValue("@CNIC", "");
                    cmd.Parameters.AddWithValue("@RegistrationDate", RegistrationDate);
                    cmd.Parameters.AddWithValue("@BranchId", BranchId);
                    cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                    cmd.Parameters.AddWithValue("@Customer_Source_Id", Customer_Source_Id);

                    DataTable dt = new DataTable();
                    SqlDataAdapter sda = new SqlDataAdapter(cmd);
                    sda.Fill(dt);
                    return dt;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }


        public DataTable InsertBooking(
            string bookingDetailsJson,
            string customerPhoneNo,
            int customerId,
            DateTime bookingDate,
            TimeSpan bookingTime,
            int branchId,
            int insertUserId,
            decimal totalAmount,
            string discountValue,
            decimal afterDiscountAmount,
            int paymentMethodId,
            decimal receivedAmount,
            decimal remainingAmount,
            bool isFutureBooking,
            decimal cashReceivedAmount,
            decimal bankReceivedAmount)
        {
            using (SqlConnection con = new SqlConnection(constr))
            using (SqlCommand cmd = new SqlCommand("InsertBooking", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@BookingDetailsJson", bookingDetailsJson);
                cmd.Parameters.AddWithValue("@CustomerPhoneNo", customerPhoneNo);
                cmd.Parameters.AddWithValue("@CustomerId", customerId);
                cmd.Parameters.AddWithValue("@BookingDate", bookingDate);
                cmd.Parameters.AddWithValue("@BookingTime", bookingTime);
                cmd.Parameters.AddWithValue("@BranchId", branchId);
                cmd.Parameters.AddWithValue("@InsertUser_Id", insertUserId);
                cmd.Parameters.AddWithValue("@TotalAmount", totalAmount);
                cmd.Parameters.AddWithValue("@DiscountValue", discountValue);
                cmd.Parameters.AddWithValue("@AfterDiscountAmount", afterDiscountAmount);
                cmd.Parameters.AddWithValue("@PaymentMethod_Id", paymentMethodId);
                cmd.Parameters.AddWithValue("@ReceivedAmount", receivedAmount);
                cmd.Parameters.AddWithValue("@RemainingAmount", remainingAmount);
                cmd.Parameters.AddWithValue("@IsFutureBooking", isFutureBooking);
                cmd.Parameters.AddWithValue("@CashReceivedAmount", cashReceivedAmount);
                cmd.Parameters.AddWithValue("@BankReceivedAmount", bankReceivedAmount);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();

                try
                {
                    con.Open();
                    da.Fill(dt);
                    return dt;
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("❌ Error in BookingDAL.InsertBooking: " + ex.Message);
                    throw;
                }
            }

        }





        public DataTable GetCustomerByPhone(string phoneNo, int? branchId = null)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                using (SqlCommand cmd = new SqlCommand(@"SELECT TOP 1 Customer_Id, Customer_Name, Mobile_No, Customer_Source_Id
                                                         FROM Customers
                                                         WHERE Mobile_No = @MobileNo
                                                           AND Active = 1
                                                           AND (@BranchId IS NULL OR @BranchId <= 0 OR Branch_Id = @BranchId)
                                                         ORDER BY Customer_Id DESC", con))
                {
                    cmd.Parameters.AddWithValue("@MobileNo", phoneNo);
                    cmd.Parameters.AddWithValue("@BranchId", (object)branchId ?? DBNull.Value);

                    DataTable dt = new DataTable();
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);

                    return dt;
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public int? GetCustomerSourceIdByPhone(string phoneNo, int? branchId = null)
        {
            try
            {
                DataTable dt = GetCustomerByPhone(phoneNo, branchId);
                if (dt != null && dt.Rows.Count > 0)
                {
                    if (dt.Rows[0]["Customer_Source_Id"] != DBNull.Value)
                    {
                        return Convert.ToInt32(dt.Rows[0]["Customer_Source_Id"]);
                    }
                }
                return null;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void UpdateCustomerSource(int customerId, int customerSourceId, int modifyUser)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(constr))
                using (SqlCommand cmd = new SqlCommand("UPDATE Customers SET Customer_Source_Id = @Customer_Source_Id, Modify_User = @ModifyUser, Modify_Date = SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time' WHERE Customer_Id = @CustomerId", con))
                {
                    cmd.Parameters.AddWithValue("@CustomerId", customerId);
                    cmd.Parameters.AddWithValue("@Customer_Source_Id", customerSourceId);
                    cmd.Parameters.AddWithValue("@ModifyUser", modifyUser);
                    
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }
        public DataTable GetDeal()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Deal where active = 1", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetDealServices(int id)
        {
            const string sql = @"
        SELECT 
            ds.Deal_Id, ds.Service_Id, s.Service_Name
         
        FROM dbo.Deal_Services ds
        INNER JOIN dbo.Services s ON s.Service_Id = ds.Service_Id
        WHERE ds.Active = 1
          AND s.Active = 1
          AND ds.Deal_Id = @dealid
        ORDER BY s.Service_Name;";

            using (var con = new SqlConnection(constr))
            using (var cmd = new SqlCommand(sql, con))
            using (var sda = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.Add("@dealid", SqlDbType.Int).Value = id; // AddWithValue se behtar
                var dt = new DataTable();
                sda.Fill(dt); // adapter connection ko khud open/close kar deta hai
                return dt;
            }
        }


        public DataTable GetDealPrice(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Deal where Deal_id = @dealid and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("dealid", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }



    }



}
