using System;
using System.Data;
using DataAccessLayer;

namespace MiddleLayer
{
    public class GetBookingDetailsByIdBL
    {
        public DataTable GetBookingDetailsById(int bookingId)
        {
            GetBookingDetailsByIdDAL bookingDAL = new GetBookingDetailsByIdDAL();
            return bookingDAL.GetBookingDetailsById(bookingId);
        }
    }
}
