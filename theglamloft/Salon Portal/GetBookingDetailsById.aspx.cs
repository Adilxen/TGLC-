using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MiddleLayer;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Salon_Portal
{
    public partial class GetBookingDetailsById : System.Web.UI.Page
    {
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

                // Session/branch validation
                if (Session["User_Id"] == null || Session["UserBranch"] == null)
                {
                    Response.StatusCode = 401;
                    Response.ContentType = "application/json";
                    Response.Write(JsonConvert.SerializeObject(new { error = "Unauthorized: User session expired or not logged in" }));
                    Response.Flush();
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                    return;
                }

                string userBranch = Session["UserBranch"]?.ToString();
                string effectiveBranch = userBranch;
                if (userBranch == "0")
                {
                    effectiveBranch = Session["SuperAdminBranch"]?.ToString();
                }

                if (!int.TryParse(effectiveBranch, out int effectiveBranchId) || effectiveBranchId <= 0)
                {
                    Response.StatusCode = 400;
                    Response.ContentType = "application/json";
                    Response.Write(JsonConvert.SerializeObject(new { error = "Invalid branch context" }));
                    Response.Flush();
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                    return;
                }
                
                // Get BookingId from query string
                string bookingIdParam = Request.QueryString["bookingid"];
                
                if (string.IsNullOrEmpty(bookingIdParam) || !int.TryParse(bookingIdParam, out int bookingId))
                {
                    Response.StatusCode = 400;
                    Response.ContentType = "application/json";
                    Response.Write(JsonConvert.SerializeObject(new { error = "Invalid or missing bookingid parameter" }));
                    Response.Flush();
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                    return;
                }

                GetBookingDetailsByIdBL bookingDetailsBL = new GetBookingDetailsByIdBL();
                DataTable dt = bookingDetailsBL.GetBookingDetailsById(bookingId);

                if (dt == null || dt.Rows.Count == 0)
                {
                    Response.StatusCode = 404;
                    Response.ContentType = "application/json";
                    Response.Write(JsonConvert.SerializeObject(new { error = "Booking not found" }));
                    Response.Flush();
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                    return;
                }

                // Convert DataTable to Dictionary for JSON serialization
                DataRow row = dt.Rows[0];

                // Branch-level access control
                int bookingBranchId = row["BranchId"] != DBNull.Value ? Convert.ToInt32(row["BranchId"]) : 0;
                if (bookingBranchId > 0 && bookingBranchId != effectiveBranchId)
                {
                    Response.StatusCode = 403;
                    Response.ContentType = "application/json";
                    Response.Write(JsonConvert.SerializeObject(new { error = "Forbidden: You are not allowed to access this booking." }));
                    Response.Flush();
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                    return;
                }

                var bookingData = new Dictionary<string, object>();

                // Booking Information
                bookingData["BookingId"] = row["BookingId"] != DBNull.Value ? Convert.ToInt32(row["BookingId"]) : 0;
                bookingData["BookingNo"] = row["BookingNo"]?.ToString() ?? "";
                bookingData["BookingDate"] = row["BookingDate"] != DBNull.Value ? Convert.ToDateTime(row["BookingDate"]).ToString("yyyy-MM-dd") : "";
                bookingData["BookingTime"] = row["BookingTime"] != DBNull.Value ? row["BookingTime"].ToString() : "";
                bookingData["BookingDetailsJson"] = row["BookingDetailsJson"]?.ToString() ?? "[]";
                bookingData["TotalAmount"] = row["TotalAmount"] != DBNull.Value ? Convert.ToDecimal(row["TotalAmount"]) : 0;
                bookingData["DiscountValue"] = row["DiscountValue"]?.ToString() ?? "";
                bookingData["AfterDiscountAmount"] = row["AfterDiscountAmount"] != DBNull.Value ? Convert.ToDecimal(row["AfterDiscountAmount"]) : 0;
                bookingData["PaymentMethodId"] = row["PaymentMethodId"] != DBNull.Value ? Convert.ToInt32(row["PaymentMethodId"]) : 0;
                bookingData["PaymentMethodName"] = row["PaymentMethodName"]?.ToString() ?? "N/A";
                bookingData["ReceivedAmount"] = row["ReceivedAmount"] != DBNull.Value ? Convert.ToDecimal(row["ReceivedAmount"]) : 0;
                bookingData["RemainingAmount"] = row["RemainingAmount"] != DBNull.Value ? Convert.ToDecimal(row["RemainingAmount"]) : 0;
                bookingData["CashReceivedAmount"] = row["CashReceivedAmount"] != DBNull.Value ? Convert.ToDecimal(row["CashReceivedAmount"]) : 0;
                bookingData["BankReceivedAmount"] = row["BankReceivedAmount"] != DBNull.Value ? Convert.ToDecimal(row["BankReceivedAmount"]) : 0;
                bookingData["IsFutureBooking"] = row["IsFutureBooking"] != DBNull.Value ? Convert.ToBoolean(Convert.ToInt32(row["IsFutureBooking"])) : false;
                bookingData["Active"] = row["Active"] != DBNull.Value ? Convert.ToInt32(row["Active"]) : 0;
                bookingData["InsertDate"] = row["InsertDate"] != DBNull.Value ? Convert.ToDateTime(row["InsertDate"]).ToString("yyyy-MM-dd HH:mm:ss") : "";
                bookingData["InsertUserId"] = row["InsertUserId"] != DBNull.Value ? Convert.ToInt32(row["InsertUserId"]) : 0;

                // Customer Information
                bookingData["CustomerId"] = row["CustomerId"] != DBNull.Value ? Convert.ToInt32(row["CustomerId"]) : 0;
                bookingData["CustomerName"] = row["CustomerName"]?.ToString() ?? "";
                bookingData["Phone"] = row["Phone"]?.ToString() ?? "";
                bookingData["CustomerCode"] = row["CustomerCode"]?.ToString() ?? "";
                bookingData["CustomerSourceName"] = row["CustomerSourceName"]?.ToString() ?? "N/A";

                // Booking Status
                bookingData["BookingStatusId"] = row["BookingStatusId"] != DBNull.Value ? Convert.ToInt32(row["BookingStatusId"]) : 0;
                bookingData["BookingStatus"] = row["BookingStatus"]?.ToString() ?? "Pending";

                // Branch Information
                bookingData["BranchId"] = row["BranchId"] != DBNull.Value ? Convert.ToInt32(row["BranchId"]) : 0;
                bookingData["BranchName"] = row["BranchName"]?.ToString() ?? "";

                // User Information
                bookingData["CreatedByUserName"] = row["CreatedByUserName"]?.ToString() ?? "N/A";

                string json = JsonConvert.SerializeObject(bookingData);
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
                System.Diagnostics.Debug.WriteLine("GetBookingDetailsById Error: " + ex.ToString());
                
                Response.StatusCode = 500;
                Response.ContentType = "application/json";
                
                // Return detailed error in development, generic in production
                var errorResponse = new
                {
                    error = "Error retrieving booking details",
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
