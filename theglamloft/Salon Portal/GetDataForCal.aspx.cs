using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;
using System.Web.UI.WebControls;
using MiddleLayer;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Salon_Portal
{
    public partial class GetDataForCal : System.Web.UI.Page
    {
        private string BranchId;
        private string SuperAdminBranch;
        protected void Page_Load(object sender, EventArgs e)
        {
            BranchId = (string)Session["UserBranch"];
            if(BranchId == "0" ) {
                SuperAdminBranch = (string)Session["SuperAdminBranch"]; //added this due to 558
            }
            else
            {
                SuperAdminBranch = (string)Session["UserBranch"];
            }
            
            GetDataForCalBL dataForCalBL = new GetDataForCalBL();
            //var events = dataForCalBL.GetEventsFromDatabase(Convert.ToInt32(BranchId));  //commented this due to 558
            var events = dataForCalBL.GetEventsFromDatabase(Convert.ToInt32(SuperAdminBranch)); //added this due to 558

            string json = JsonConvert.SerializeObject(events, new IsoDateTimeConverter
            {
                DateTimeFormat = "yyyy-MM-ddTHH:mm:ss"
            });
            Response.ContentType = "application/json";
            Response.Write(json);
            Response.End();
        }
    }
}