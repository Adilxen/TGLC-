using DocumentFormat.OpenXml.Drawing;
using MiddleLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Salon_Portal
{
    public partial class HunDays : System.Web.UI.Page
    {
        HunDaysBL hundaysbl = new HunDaysBL();
        protected void Page_Load(object sender, EventArgs e)
        {
            GetCustomer();
        }


        public void GetCustomer()
        {
            grdCustomer.DataSource = hundaysbl.GetCustomer();
            grdCustomer.DataBind();
        }
    }
}