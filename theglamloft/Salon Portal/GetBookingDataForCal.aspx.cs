using System;
using System.Collections.Generic;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MiddleLayer;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Salon_Portal
{
    public partial class GetBookingDataForCal : System.Web.UI.Page
    {
        private string BranchId;
        private string SuperAdminBranch;
        
        protected override void OnPreInit(EventArgs e)
        {
            base.OnPreInit(e);
            // Prevent MasterPage from being applied
            this.MasterPageFile = null;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                // Clear any existing output
                Response.Clear();
                Response.BufferOutput = false;
                
                // Check if user is authenticated
                if (Session["User_Id"] == null || Session["UserBranch"] == null)
                {
                    Response.StatusCode = 401;
                    Response.ContentType = "application/json";
                    Response.Write(JsonConvert.SerializeObject(new { error = "Unauthorized: User session expired or not logged in" }));
                    Response.Flush();
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                    return;
                }
                
                // Get branch ID from session with null checks
                BranchId = Session["UserBranch"]?.ToString();
                if (string.IsNullOrEmpty(BranchId))
                {
                    Response.StatusCode = 400;
                    Response.ContentType = "application/json";
                    Response.Write(JsonConvert.SerializeObject(new { error = "Invalid session: UserBranch not found" }));
                    Response.Flush();
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                    return;
                }
                
                // Determine which branch to use
                if (BranchId == "0")
                {
                    // Super admin - use SuperAdminBranch if available
                    SuperAdminBranch = Session["SuperAdminBranch"]?.ToString();
                    if (string.IsNullOrEmpty(SuperAdminBranch))
                    {
                        Response.StatusCode = 400;
                        Response.ContentType = "application/json";
                        Response.Write(JsonConvert.SerializeObject(new { error = "SuperAdminBranch not selected" }));
                        Response.Flush();
                        HttpContext.Current.ApplicationInstance.CompleteRequest();
                        return;
                    }
                }
                else
                {
                    SuperAdminBranch = BranchId;
                }

                // Validate and convert branch ID
                if (!int.TryParse(SuperAdminBranch, out int branchIdInt))
                {
                    Response.StatusCode = 400;
                    Response.ContentType = "application/json";
                    Response.Write(JsonConvert.SerializeObject(new { error = "Invalid branch ID format" }));
                    Response.Flush();
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                    return;
                }

                // Get date range parameters from FullCalendar fetchInfo (optional)
                DateTime? startDate = null;
                DateTime? endDate = null;
                bool includePastBookings = false;
                bool includeClosedBookings = false;
                
                // Parse start date from query string (ISO 8601 format: yyyy-MM-ddTHH:mm:ss or yyyy-MM-dd)
                string startDateStr = Request.QueryString["start"];
                if (!string.IsNullOrEmpty(startDateStr))
                {
                    if (DateTime.TryParse(startDateStr, out DateTime parsedStartDate))
                    {
                        startDate = parsedStartDate;
                    }
                }
                
                // Parse end date from query string
                string endDateStr = Request.QueryString["end"];
                if (!string.IsNullOrEmpty(endDateStr))
                {
                    if (DateTime.TryParse(endDateStr, out DateTime parsedEndDate))
                    {
                        endDate = parsedEndDate;
                    }
                }
                
                // Parse includePastBookings flag (optional, default false)
                string includePastStr = Request.QueryString["includePast"];
                if (!string.IsNullOrEmpty(includePastStr))
                {
                    bool.TryParse(includePastStr, out includePastBookings);
                }
                
                // Parse includeClosedBookings flag (optional, default false)
                string includeClosedStr = Request.QueryString["includeClosed"];
                if (!string.IsNullOrEmpty(includeClosedStr))
                {
                    bool.TryParse(includeClosedStr, out includeClosedBookings);
                }

                // Get booking events with date range filtering for optimized performance
                GetBookingDataForCalBL bookingCalBL = new GetBookingDataForCalBL();
                var events = bookingCalBL.GetBookingEventsFromDatabase(branchIdInt, startDate, endDate, includePastBookings, includeClosedBookings);

                // Handle null or empty events
                if (events == null)
                {
                    events = new List<DataAccessLayer.BookingEvent>();
                }

                // Serialize events - start/end are now strings with explicit timezone (+05:00)
                // No DateTime conversion needed - strings are serialized as-is
                string json = JsonConvert.SerializeObject(events);
                
                Response.ContentType = "application/json";
                Response.Write(json);
                Response.Flush();
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
            catch (System.Threading.ThreadAbortException)
            {
                // ThreadAbortException is expected when using Response.End()
                // Re-throw to allow ASP.NET to handle it properly
                throw;
            }
            catch (Exception ex)
            {
                // Log the full exception for debugging
                System.Diagnostics.Debug.WriteLine("GetBookingDataForCal Error: " + ex.ToString());
                
                Response.StatusCode = 500;
                Response.ContentType = "application/json";
                
                // Return detailed error in development, generic in production
                var errorResponse = new
                {
                    error = "Error retrieving booking data",
                    message = ex.Message,
                    stackTrace = System.Diagnostics.Debugger.IsAttached ? ex.StackTrace : null
                };
                
                Response.Write(JsonConvert.SerializeObject(errorResponse));
                Response.Flush();
                HttpContext.Current.ApplicationInstance.CompleteRequest();
            }
        }
    }
}
