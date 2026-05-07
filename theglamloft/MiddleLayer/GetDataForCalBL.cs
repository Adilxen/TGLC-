using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class GetDataForCalBL
    {
        public List<Event> GetEventsFromDatabase(int branchid)
        {
            GetDataForCalDAL datadal = new GetDataForCalDAL();
            return datadal.GetEventsFromDatabase(branchid);
        }
    }
}
