using System;
using System.Collections.Generic;
using DataAccessLayer;

namespace MiddleLayer
{
    public class GetBookingDataForCalBL
    {
        public List<BookingEvent> GetBookingEventsFromDatabase(int branchid, DateTime? startDate = null, DateTime? endDate = null, bool includePastBookings = false, bool includeClosedBookings = false)
        {
            GetBookingDataForCalDAL bookingDAL = new GetBookingDataForCalDAL();
            return bookingDAL.GetBookingEventsFromDatabase(branchid, startDate, endDate, includePastBookings, includeClosedBookings);
        }
    }
}
