using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class SeatBL
    {
        SeatDAL seatdal = new SeatDAL();

        public DataTable GetSeats(int BranchId)
        {
            return seatdal.GetSeats(BranchId);
        }

        public DataSet GetCurrentAndUpcomingQue(DateTime date)
        {
            
            return seatdal.GetCurrentAndUpcomingQue(date);
        }
    }
}
