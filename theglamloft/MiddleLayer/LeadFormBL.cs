using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static LeadDAL;

namespace MiddleLayer
{
    public class LeadBL
    {
        private readonly LeadDAL dal = new LeadDAL();
        public string SaveLead(Lead lead)
        {
            int res = dal.InsertLead(lead);
            if (res == -1) return "Duplicate lead found!";
            if (res == 1) return "Lead saved successfully!";
            return "Unknown error";
        }
    }
}
