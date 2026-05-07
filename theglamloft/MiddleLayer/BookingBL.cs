using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class BookingBL
    {
        BookingDAL bookingdal = new BookingDAL();
        public DataTable GetService()
        {
            return bookingdal.GetService();
        }
        public DataTable GetServicePrice(int Service_Id)
        {
            return bookingdal.GetServicePrice(Service_Id);
        }
        public DataTable GetServicePerson(int id)
        {
            return bookingdal.GetServicePerson(id);

        }
        public (int bookingId, string bookingNo) InsertBooking(
            string bookingDetailsJson,
            string customerPhoneNo,
            int customerId,
            DateTime bookingDate,
            TimeSpan bookingTime,
            string BranchId,
            int userId,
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
            try
            {
                // DAL se DataTable milega
                var dt = bookingdal.InsertBooking(
                    bookingDetailsJson,
                    customerPhoneNo,
                    customerId,
                    bookingDate,
                    bookingTime,
                    Convert.ToInt32(BranchId),
                    userId,
                    totalAmount,
                    discountValue,
                    afterDiscountAmount,
                    paymentMethodId,
                    receivedAmount,
                    remainingAmount,
                    isFutureBooking,
                    cashReceivedAmount,
                    bankReceivedAmount
                );

                // Tuple banake return karte hain
                int bookingId = 0;
                string bookingNo = "";

                if (dt != null && dt.Rows.Count > 0)
                {
                    bookingId = Convert.ToInt32(dt.Rows[0]["BookingId"]);
                    bookingNo = dt.Rows[0]["BookingNo"].ToString();
                }

                return (bookingId, bookingNo);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("❌ Error in BookingBL.InsertBooking: " + ex.Message);
                throw;
            }
        }



        public DataTable InsertCustomer(
            string customerName,
            string mobileNo,
            DateTime registrationDate,
            int branchId,
            int insertUser,
            int customerSourceId)
        {
            // Validation: Source is required for new customers
            if (customerSourceId == null || customerSourceId == 0)
            {
                throw new Exception("Customer Source is required.");
            }

            return bookingdal.InsertCustomer(
                customerName,
                mobileNo,
                registrationDate,
                branchId,
                insertUser,
                customerSourceId
            );
        }

        public DataTable GetCustomerSource(int? existingSourceId = null)
        {
            CommonDAL commonDAL = new CommonDAL();
            return commonDAL.GetCustomerSource(existingSourceId);
        }

        public int GetCustomerIdByPhone(string phoneNo, int? branchId = null)
        {
            DataTable dt = bookingdal.GetCustomerByPhone(phoneNo, branchId);

            if (dt != null && dt.Rows.Count > 0)
            {
                return Convert.ToInt32(dt.Rows[0]["Customer_Id"]);
            }
            return 0;
        }
        public string GetCustomerNameByPhone(string phoneNo, int? branchId = null)
        {
            DataTable dt = bookingdal.GetCustomerByPhone(phoneNo, branchId);

            if (dt != null && dt.Rows.Count > 0)
            {
                return Convert.ToString(dt.Rows[0]["Customer_Name"]);
            }
            return "";
        }

        public int? GetCustomerSourceIdByPhone(string phoneNo, int? branchId = null)
        {
            return bookingdal.GetCustomerSourceIdByPhone(phoneNo, branchId);
        }

        public void UpdateCustomerSource(int customerId, int customerSourceId, int modifyUser)
        {
            bookingdal.UpdateCustomerSource(customerId, customerSourceId, modifyUser);
        }
        public DataTable GetDeal()
        {
            return bookingdal.GetDeal();
        }
        public DataTable GetDealPrice(int id)
        {
            return bookingdal.GetDealPrice(id);
        }
        public DataTable GetDealServices(int id)
        {
            return bookingdal.GetDealServices(id);
        }


    }
}
