using DataAccessLayer;
using System;
using System.Data;

namespace MiddleLayer
{
    public class BookingViewBL
    {
        BookingViewDAL bookingDAL = new BookingViewDAL();

        // 🔹 Get All Bookings (default pagination)
        public DataTable GetBookingSummary(int BranchId)
        {
            return bookingDAL.GetBookingSummary(BranchId);
        }

        // 🔹 Get Filtered Bookings (with pagination)
        public DataTable GetBookingSummarySearchFilter(
            string BookingNo,
            string CustomerName,
            string BookingDate,
            string SaleDate,
            string InsertDate,
            int BranchId,
            int BookingStatusId,
            int PageNo,
            int NoOfRecord,
            string OrderBy = "BookingId DESC")
        {
            return bookingDAL.GetBookingSummarySearchFilter(
                BookingNo,
                CustomerName,
                BookingDate,
                SaleDate,
                InsertDate,
                BranchId,
                BookingStatusId,
                PageNo,
                NoOfRecord,
                OrderBy
            );
        }


    }
}
