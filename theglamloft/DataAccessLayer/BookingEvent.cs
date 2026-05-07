using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class BookingEvent
    {
        public string title { get; set; }
        public string start { get; set; }  // Changed to string with explicit timezone: "2026-02-28T15:28:00+05:00"
        public string end { get; set; }    // Changed to string with explicit timezone: "2026-02-28T16:28:00+05:00"
        public int bookingid { get; set; }
        public string bookingno { get; set; }
        public string phone { get; set; }
        public decimal totalamount { get; set; }
        public string bookingstatus { get; set; }
        public string color { get; set; }
        public string servicenames { get; set; }
    }
}
