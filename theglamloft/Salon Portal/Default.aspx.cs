using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MiddleLayer;
using Newtonsoft.Json;


namespace Salon_Portal
{

    public partial class Default : System.Web.UI.Page
    {
        LoginBL objlogin = new LoginBL();
        protected void Page_Load(object sender, EventArgs e)
        {
            // IMPORTANT: Check for logout parameter and clear all sessions
            if (Request.QueryString["logout"] == "true")
            {
                ClearAllSessions();
                // Remove logout parameter from URL for security
                Response.Redirect("~/Default.aspx", true);
                return;
            }

            // IMPORTANT: Clear all sessions on login page load (handles logout scenario)
            // If user is already logged in and comes to login page, clear all sessions
            if (Session["User_Id"] != null || Session["UserName"] != null)
            {
                ClearAllSessions();
            }

            if (!Page.IsPostBack)
            {
                GetBranch();
                
                // Register OTP buttons for ScriptManager (prevent modal close on postback)
                var scriptManager = ScriptManager.GetCurrent(this);
                if (scriptManager != null)
                {
                    scriptManager.RegisterPostBackControl(btnVerifyOtp);
                    scriptManager.RegisterPostBackControl(btnResendOtp);
                }
                
                // Clear OTP session on page load to prevent auto-opening modal on reload
                // OTP should only be sent when user clicks Login button, not on page reload
                if (Session["LoginOtp"] != null)
                {
                    Session.Remove("LoginOtp");
                    Session.Remove("OtpGeneratedTime");
                    Session.Remove("OtpDeliveryStatus");
                    Session.Remove("TempUserInfo");
                }
            }
        }

        // Helper method to clear all sessions completely
        private void ClearAllSessions()
        {
            try
            {
                // Clear all user-related sessions
                Session.Remove("User_Id");
                Session.Remove("UserName");
                Session.Remove("UserBranch");
                Session.Remove("DeleteForm_Permissions");
                
                // Clear all OTP-related sessions
                Session.Remove("LoginOtp");
                Session.Remove("OtpGeneratedTime");
                Session.Remove("OtpDeliveryStatus");
                Session.Remove("OtpExpiryMinutes");
                Session.Remove("TempUserInfo");
                
                // Clear any other session variables that might exist
                // Clear seat-related sessions
                for (int i = 1; i <= 10; i++)
                {
                    Session.Remove("SelectedSeats" + i);
                }
                
                // Clear other potential session variables
                Session.Remove("SuperAdminBranch");
                Session.Remove("seatbranch");
                Session.Remove("seatid");
                Session.Remove("PageMode");
                Session.Remove("dtinsertsale");
                Session.Remove("dtinsertproducts");
                Session.Remove("dtinsertAppointment");
                
                // Abandon session completely to ensure all data is cleared
                Session.Abandon();
            }
            catch (Exception ex)
            {
                // Log error if needed, but continue execution
                Debug.WriteLine("Error clearing sessions: " + ex.Message);
            }
        }


        public void GetBranch()
        {

            DataTable dt = objlogin.GetBranch();

            if (dt != null && dt.Rows.Count > 0)
            {
                drpBranch.DataSource = dt;
                drpBranch.DataTextField = "Branch_Name";
                drpBranch.DataValueField = "id";
                drpBranch.DataBind();

                // Default first branch select
                drpBranch.SelectedValue = dt.Rows[0]["id"].ToString();

                // Dropdown disable (user change nahi kar sakta)
                drpBranch.Enabled = false;
            }
            else
            {
                drpBranch.Items.Clear();
                drpBranch.Enabled = false;
            }


        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUserName.Text != "" && txtPassword.Text != "" && drpBranch.SelectedValue != "0")
            {
                int Branchid;
                if(chkIsSuperAdmin.Checked == true)
                {
                    Branchid = 0;
                }
                else
                {
                    Branchid = Convert.ToInt32(drpBranch.SelectedValue);
                }
                DataTable dt = objlogin.LoginCheck(txtUserName.Text, txtPassword.Text, Branchid, Convert.ToInt32(chkIsSuperAdmin.Checked));
                if (dt.Rows.Count > 0)
                {
                    // Get user info
                    int userId = Convert.ToInt32(dt.Rows[0]["User_Id"]);
                    string phoneNo = dt.Rows[0]["Phone_No"] != DBNull.Value ? dt.Rows[0]["Phone_No"].ToString() : "";

                    // Validate phone number
                    if (string.IsNullOrEmpty(phoneNo))
                    {
                        lblmsg.Text = "Phone number not registered. Please contact administrator.";
                        lblmsg.Visible = true;
                        return;
                    }

                    // Generate OTP (reuse existing pattern from CashRequest)
                    string otp = new Random().Next(100000, 999999).ToString();
                    Session["LoginOtp"] = otp;
                    Session["OtpGeneratedTime"] = DateTime.Now;
                    Session["TempUserInfo"] = new Dictionary<string, object>
                    {
                        { "UserName", txtUserName.Text },
                        { "Password", txtPassword.Text },
                        { "BranchId", Branchid },
                        { "IsSuperAdmin", Convert.ToInt32(chkIsSuperAdmin.Checked) },
                        { "UserId", userId },
                        { "PhoneNo", phoneNo }
                    };

                    // Send OTP via WhatsApp (reuse ApiHelper pattern)
                    bool otpSent = ApiHelper.SendOTP(phoneNo, otp, txtUserName.Text);

                    // Always show modal (key requirement)
                    // Clear all OTP-related content to reset modal state
                    lblOtpError.Visible = false;
                    lblOtpError.Text = ""; // Clear error message text
                    lblOtpSuccess.Visible = false;
                    lblOtpSuccess.Text = ""; // Clear success message text
                    txtOtp.Text = ""; // Clear OTP input
                    
                    // Store OTP delivery status in session for modal message
                    Session["OtpDeliveryStatus"] = otpSent ? "WhatsApp" : "Email";
                    
                    // Set conditional OTP expiry time based on delivery method
                    // WhatsApp: 2 minutes, Email: 5 minutes
                    int expiryMinutes = otpSent ? 2 : 5;
                    Session["OtpExpiryMinutes"] = expiryMinutes;
                    
                    // Set message based on delivery status
                    string otpMessage = "";
                    if (otpSent)
                    {
                        // Case 1: WhatsApp success - show message as per requirement
                        otpMessage = "Please check your WhatsApp. The OTP has been sent to your WhatsApp number.";
                    }
                    else
                    {
                        // Send email to manager (reuse email pattern)
                        SendOtpFailureEmailToManager(txtUserName.Text, phoneNo, otp);
                        // Case 2: Manager email - show message as per requirement
                        otpMessage = "Please contact your manager to get the OTP and enter it for verification.";
                    }
                    
                    // Set message on server side (for resend scenario)
                    lblOtpMessage.Text = otpMessage;
                    lblOtpMessage.CssClass = "d-block mb-3 text-center";
                    lblOtpMessage.Visible = true;
                    lblOtpSuccess.Visible = false;

                    // Show modal with message set via JavaScript to ensure it displays properly
                    // This ensures message is visible even if UpdatePanel doesn't refresh the label
                    // Escape special characters for JavaScript
                    string escapedMessage = otpMessage.Replace("'", "\\'").Replace("\"", "\\\"").Replace("\r\n", " ").Replace("\n", " ");
                    string script = $@"
                        setTimeout(function() {{
                            // IMPORTANT: Clear all modal content before opening to prevent previous state
                            var txtOtp = document.getElementById('{txtOtp.ClientID}');
                            var lblOtpError = document.getElementById('{lblOtpError.ClientID}');
                            var lblOtpSuccess = document.getElementById('{lblOtpSuccess.ClientID}');
                            
                            // Clear OTP input field
                            if (txtOtp) {{
                                txtOtp.value = '';
                                txtOtp.textContent = '';
                            }}
                            
                            // Clear and hide error message
                            if (lblOtpError) {{
                                lblOtpError.innerHTML = '';
                                lblOtpError.textContent = '';
                                lblOtpError.style.display = 'none';
                                lblOtpError.style.visibility = 'hidden';
                            }}
                            
                            // Clear and hide success message
                            if (lblOtpSuccess) {{
                                lblOtpSuccess.innerHTML = '';
                                lblOtpSuccess.textContent = '';
                                lblOtpSuccess.style.display = 'none';
                                lblOtpSuccess.style.visibility = 'hidden';
                            }}
                            
                            var modalElement = document.getElementById('otpModal');
                            var messageLabel = document.getElementById('{lblOtpMessage.ClientID}');
                            if (messageLabel) {{
                                messageLabel.innerHTML = '{escapedMessage}';
                                messageLabel.className = 'd-block mb-3 text-center';
                                messageLabel.style.display = 'block';
                                messageLabel.style.visibility = 'visible';
                            }}
                            // Start countdown timer
                            startOtpCountdown({expiryMinutes});
                            // Update button visibility
                            updateOtpButtons();
                            if (modalElement && typeof bootstrap !== 'undefined') {{
                                var modal = new bootstrap.Modal(modalElement);
                                modal.show();
                            }} else if (typeof $ !== 'undefined') {{
                                $('#otpModal').modal('show');
                            }}
                        }}, 200);";
                    
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "ShowOtpModal", script, true);
                }
                else
                {
                    lblmsg.Text = "Wrong Credentials";
                    txtUserName.Text = "";
                    txtPassword.Text = "";
                    chkIsSuperAdmin.Checked = false;
                    drpBranch.Enabled = true;
                    drpBranch.Visible = true;
                    lblBranch.Visible = true;
                }
            }
            else
            {
                lblmsg.Text = "Please Fill All Fields";
            }
        }

        protected void chkIsSuperAdmin_CheckedChanged(object sender, EventArgs e)
        {
            if(chkIsSuperAdmin.Checked == true)
            {
                drpBranch.Enabled = false;
                drpBranch.Visible = false;
                lblBranch.Visible = false;
            }
            else
            {
                drpBranch.Enabled = true;
                drpBranch.Visible = true;
                lblBranch.Visible = true;
            }
        }

        protected void btnVerifyOtp_Click(object sender, EventArgs e)
        {
            // Reuse existing validation pattern from CashRequest
            lblOtpError.Visible = false;
            lblOtpSuccess.Visible = false; // Hide success message during verification
            string enteredOtp = txtOtp.Text.Trim();
            
            if (string.IsNullOrEmpty(enteredOtp))
            {
                lblOtpError.Text = "<i class='fas fa-exclamation-circle'></i> Please enter the 6-digit OTP.";
                lblOtpError.Visible = true;
                lblOtpError.CssClass = "alert alert-danger d-block mb-2";
                
                // Re-initialize timer and buttons after validation error
                string reinitScript = GetReinitializeOtpScript();
                ScriptManager.RegisterStartupScript(this, this.GetType(),
                    "KeepOtpModal", $@"setTimeout(function(){{ 
                        var modalElement = document.getElementById('otpModal'); 
                        {reinitScript}
                        if(modalElement && typeof bootstrap !== 'undefined') {{ 
                            var modal = new bootstrap.Modal(modalElement); 
                            modal.show(); 
                        }} else if(typeof $ !== 'undefined') {{ 
                            $('#otpModal').modal('show'); 
                        }} 
                    }}, 100);", true);
                return;
            }

            // Reuse existing session check pattern
            if (Session["LoginOtp"] == null)
            {
                lblOtpError.Text = "<i class='fas fa-exclamation-triangle'></i> OTP session expired. Please login again.";
                lblOtpError.Visible = true;
                lblOtpError.CssClass = "alert alert-danger d-block mb-2";
                ScriptManager.RegisterStartupScript(this, this.GetType(),
                    "KeepOtpModal", "setTimeout(function(){ var modalElement = document.getElementById('otpModal'); if(modalElement && typeof bootstrap !== 'undefined') { var modal = new bootstrap.Modal(modalElement); modal.show(); } else if(typeof $ !== 'undefined') { $('#otpModal').modal('show'); } }, 100);", true);
                return;
            }

            // Check OTP expiry (conditional: 2 min for WhatsApp, 5 min for Email)
            if (Session["OtpGeneratedTime"] != null)
            {
                DateTime otpTime = (DateTime)Session["OtpGeneratedTime"];
                int expiryMinutes = Session["OtpExpiryMinutes"] != null ? Convert.ToInt32(Session["OtpExpiryMinutes"]) : 5;
                
                if (DateTime.Now.Subtract(otpTime).TotalMinutes > expiryMinutes)
                {
                    lblOtpError.Text = $"<i class='fas fa-clock'></i> OTP has expired (valid for {expiryMinutes} minutes). Please click 'Resend OTP' to get a new one.";
                    lblOtpError.Visible = true;
                    lblOtpError.CssClass = "alert alert-danger d-block mb-2";
                    Session.Remove("LoginOtp");
                    Session.Remove("OtpGeneratedTime");
                    Session.Remove("OtpDeliveryStatus");
                    Session.Remove("OtpExpiryMinutes");
                    // Update button visibility - show only Resend button
                    ScriptManager.RegisterStartupScript(this, this.GetType(),
                        "KeepOtpModal", "setTimeout(function(){ var modalElement = document.getElementById('otpModal'); updateOtpButtons(); if(modalElement && typeof bootstrap !== 'undefined') { var modal = new bootstrap.Modal(modalElement); modal.show(); } else if(typeof $ !== 'undefined') { $('#otpModal').modal('show'); } }, 100);", true);
                    return;
                }
            }

            // Reuse existing comparison pattern
            string storedOtp = Session["LoginOtp"].ToString();
            bool isValid = enteredOtp == storedOtp;

            if (isValid)
            {
                // Reuse existing session clearing pattern
                Session.Remove("LoginOtp");
                Session.Remove("OtpGeneratedTime");
                Session.Remove("OtpDeliveryStatus");
                
                // Complete login
                Dictionary<string, object> userInfo = (Dictionary<string, object>)Session["TempUserInfo"];
                if (userInfo != null)
                {
                    Session["UserName"] = userInfo["UserName"].ToString();
                    Session["User_Id"] = Convert.ToInt32(userInfo["UserId"]);
                    Session["UserBranch"] = userInfo["BranchId"].ToString();
                    Session.Remove("TempUserInfo");
                    Response.Redirect("Home.aspx");
                }
                else
                {
                    lblOtpError.Text = "<i class='fas fa-exclamation-triangle'></i> Session expired. Please login again.";
                    lblOtpError.Visible = true;
                    lblOtpError.CssClass = "alert alert-danger d-block mb-2";
                    ScriptManager.RegisterStartupScript(this, this.GetType(),
                        "KeepOtpModal", "setTimeout(function(){ var modalElement = document.getElementById('otpModal'); if(modalElement && typeof bootstrap !== 'undefined') { var modal = new bootstrap.Modal(modalElement); modal.show(); } else if(typeof $ !== 'undefined') { $('#otpModal').modal('show'); } }, 100);", true);
                }
            }
            else
            {
                // Reuse existing error display pattern
                lblOtpError.Text = "<i class='fas fa-times-circle'></i> Incorrect OTP. Please check and enter the correct OTP.";
                lblOtpError.Visible = true;
                lblOtpError.CssClass = "alert alert-danger d-block mb-2";
                txtOtp.Text = "";
                
                // Re-initialize timer and buttons after validation error
                string reinitScript = GetReinitializeOtpScript();
                ScriptManager.RegisterStartupScript(this, this.GetType(),
                    "KeepOtpModal", $@"setTimeout(function(){{ 
                        var modalElement = document.getElementById('otpModal'); 
                        {reinitScript}
                        if(modalElement && typeof bootstrap !== 'undefined') {{ 
                            var modal = new bootstrap.Modal(modalElement); 
                            modal.show(); 
                        }} else if(typeof $ !== 'undefined') {{ 
                            $('#otpModal').modal('show'); 
                        }} 
                    }}, 100);", true);
            }
        }

        protected void btnResendOtp_Click(object sender, EventArgs e)
        {
            Dictionary<string, object> userInfo = (Dictionary<string, object>)Session["TempUserInfo"];
            
            if (userInfo == null)
            {
                lblOtpError.Text = "<i class='fas fa-exclamation-triangle'></i> Session expired. Please login again.";
                lblOtpError.Visible = true;
                lblOtpError.CssClass = "alert alert-danger d-block mb-2";
                lblOtpSuccess.Visible = false;
                ScriptManager.RegisterStartupScript(this, this.GetType(),
                    "KeepOtpModal", "setTimeout(function(){ var modalElement = document.getElementById('otpModal'); if(modalElement && typeof bootstrap !== 'undefined') { var modal = new bootstrap.Modal(modalElement); modal.show(); } else if(typeof $ !== 'undefined') { $('#otpModal').modal('show'); } }, 100);", true);
                return;
            }

            string phoneNo = userInfo["PhoneNo"].ToString();
            string userName = userInfo["UserName"].ToString();

            // Generate new OTP (reuse existing pattern)
            string otp = new Random().Next(100000, 999999).ToString();
            Session["LoginOtp"] = otp;
            Session["OtpGeneratedTime"] = DateTime.Now;

            // Send OTP via WhatsApp (reuse ApiHelper pattern)
            bool otpSent = ApiHelper.SendOTP(phoneNo, otp, userName);

            // Clear previous messages
            lblOtpError.Visible = false;
            lblOtpError.Text = ""; // Clear error message text
            lblOtpSuccess.Visible = false;
            lblOtpSuccess.Text = ""; // Clear success message text
            txtOtp.Text = ""; // Clear OTP input

            // Store delivery status
            Session["OtpDeliveryStatus"] = otpSent ? "WhatsApp" : "Email";
            
            // Set conditional OTP expiry time based on delivery method
            // WhatsApp: 2 minutes, Email: 5 minutes
            int expiryMinutes = otpSent ? 2 : 5;
            Session["OtpExpiryMinutes"] = expiryMinutes;

            if (otpSent)
            {
                // Case 1: WhatsApp success - same message as initial send
                lblOtpMessage.Text = "Please check your WhatsApp. The OTP has been sent to your WhatsApp number.";
                lblOtpMessage.CssClass = "d-block mb-3 text-center";
                lblOtpSuccess.Visible = false;
            }
            else
            {
                // Send email to manager if WhatsApp fails
                SendOtpFailureEmailToManager(userName, phoneNo, otp);
                // Case 2: Manager email - same message as initial send
                lblOtpMessage.Text = "Please contact your manager to get the OTP and enter it for verification.";
                lblOtpMessage.CssClass = "d-block mb-3 text-center";
                lblOtpSuccess.Visible = false;
            }

            // Keep modal open (don't close on resend) - Important fix
            // Restart countdown timer and update button visibility
            // Also clear any previous error/success messages
            ScriptManager.RegisterStartupScript(this, this.GetType(),
                "KeepOtpModal", $@"setTimeout(function(){{ 
                    // Clear any previous error/success messages
                    var lblOtpError = document.getElementById('{lblOtpError.ClientID}');
                    var lblOtpSuccess = document.getElementById('{lblOtpSuccess.ClientID}');
                    if (lblOtpError) {{
                        lblOtpError.innerHTML = '';
                        lblOtpError.textContent = '';
                        lblOtpError.style.display = 'none';
                        lblOtpError.style.visibility = 'hidden';
                    }}
                    if (lblOtpSuccess) {{
                        lblOtpSuccess.innerHTML = '';
                        lblOtpSuccess.textContent = '';
                        lblOtpSuccess.style.display = 'none';
                        lblOtpSuccess.style.visibility = 'hidden';
                    }}
                    var modalElement = document.getElementById('otpModal'); 
                    startOtpCountdown({expiryMinutes});
                    updateOtpButtons();
                    if(modalElement && typeof bootstrap !== 'undefined') {{ 
                        var modal = new bootstrap.Modal(modalElement); 
                        modal.show(); 
                    }} else if(typeof $ !== 'undefined') {{ 
                        $('#otpModal').modal('show'); 
                    }} 
                }}, 100);", true);
        }

        // Helper method to send OTP via WhatsApp (reuse ApiHelper pattern from CashRequest)
        public static class ApiHelper
        {
            public static bool SendOTP(string phoneNumber, string otp, string userName)
            {
                try
                {
                    string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/glam-loft/send-message";
                    //  string apiUrl = "http://saudia.dyndns.org:3000/sessions/glam-loft/send-message";
                    var payload = new
                    {
                        number = phoneNumber,
                        message = $"Your login otp for Glam Loft portal is {otp}\n\n*don't share this with anyone.*",
                        isGroup = false
                    };

                    using (var client = new HttpClient())
                    {
                        var json = JsonConvert.SerializeObject(payload);
                        var content = new StringContent(json, Encoding.UTF8, "application/json");
                        var response = client.PostAsync(apiUrl, content).Result;

                        if (response.IsSuccessStatusCode)
                        {
                            string result = response.Content.ReadAsStringAsync().Result;
                            dynamic res = JsonConvert.DeserializeObject(result);
                            return res.success == true;
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"Error sending WhatsApp OTP: {ex.Message}");
                }
                return false;
            }
        }

        // Helper method to send email to manager when WhatsApp fails (reuse email pattern from BookingForm)
        private void SendOtpFailureEmailToManager(string userName, string phoneNumber, string otp)
        {
            try
            {
                // Get manager emails from database (Role_Id = 9)
                DataTable managerTable = objlogin.GetManagerEmails();
                List<string> emailList = new List<string>();

                foreach (DataRow row in managerTable.Rows)
                {
                    string email = row["Email"] != DBNull.Value ? row["Email"].ToString() : "";
                    if (!string.IsNullOrEmpty(email))
                    {
                        emailList.Add(email);
                    }
                }

                if (emailList.Count == 0)
                {
                    Debug.WriteLine("No manager emails found with Role_Id = 9");
                    return;
                }

                // Reuse existing SMTP pattern
                using (var smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential("noreply@50shadesforu.com", "jumz zzow fdqh eibz");
                    smtp.EnableSsl = true;

                    var mail = new MailMessage
                    {
                        From = new MailAddress("noreply@50shadesforu.com"),
                        Subject = "Login OTP - WhatsApp Delivery Failed - The Glam Loft",
                        Body = $"Dear Manager,\n\n" +
                               $"The Login OTP could not be delivered to the Receptionist.\n\n\n" +
                               $"Receptionist: {userName}\n" +
                               $"If you want {userName} to log in to the portal now, please share this OTP {otp} with him.\n\n\n" +
                               $"Regards,\nThe Glam Loft System"
                    };

                    // Reuse existing email loop pattern
                    foreach (var email in emailList)
                    {
                        mail.To.Add(email);
                    }

                    smtp.Send(mail);
                }
            }
            catch (Exception ex)
            {
                // Reuse existing error logging pattern
                Debug.WriteLine("❌ Failed to send OTP failure email: " + ex.Message);
            }
        }

        // Helper method to get JavaScript code for re-initializing OTP timer and buttons
        private string GetReinitializeOtpScript()
        {
            if (Session["OtpGeneratedTime"] != null && Session["OtpExpiryMinutes"] != null)
            {
                DateTime otpTime = (DateTime)Session["OtpGeneratedTime"];
                int expiryMinutes = Convert.ToInt32(Session["OtpExpiryMinutes"]);
                DateTime expiryTime = otpTime.AddMinutes(expiryMinutes);
                
                // Calculate remaining time
                TimeSpan timeLeft = expiryTime - DateTime.Now;
                double remainingSeconds = timeLeft.TotalSeconds;
                
                // Add buffer (10 seconds) to handle server/client time differences and network delays
                // Only consider expired if remaining time is less than -10 seconds
                if (remainingSeconds > -10)
                {
                    // Use remaining seconds approach to avoid timezone/date parsing issues
                    // Calculate expiry time on client side using current client time + remaining seconds
                    // This is more reliable than passing absolute server time
                    int remainingSecondsInt = Math.Max(0, (int)Math.Floor(remainingSeconds));
                    return $@"
                        var timerContainer = document.getElementById('otpTimerContainer');
                        if (timerContainer) {{
                            timerContainer.style.display = 'block';
                        }}
                        // Clear any existing interval
                        if (otpCountdownInterval) {{
                            clearInterval(otpCountdownInterval);
                            otpCountdownInterval = null;
                        }}
                        // Calculate expiry time on client side using remaining seconds
                        // This avoids server/client time difference issues
                        var now = new Date();
                        var remainingSeconds = {remainingSecondsInt};
                        if (remainingSeconds > 0) {{
                            otpExpiryTime = new Date(now.getTime() + remainingSeconds * 1000);
                        }} else {{
                            otpExpiryTime = new Date(now.getTime() + 1000); // 1 second buffer
                        }}
                        // Update timer immediately
                        updateOtpTimer();
                        // Start countdown interval
                        otpCountdownInterval = setInterval(function() {{
                            updateOtpTimer();
                            updateOtpButtons();
                        }}, 1000);
                        // Update button visibility
                        updateOtpButtons();";
                }
                else
                {
                    // Expired - hide timer, show resend button
                    return @"
                        var timerContainer = document.getElementById('otpTimerContainer');
                        if (timerContainer) {
                            timerContainer.style.display = 'none';
                        }
                        otpExpiryTime = null;
                        if (otpCountdownInterval) {
                            clearInterval(otpCountdownInterval);
                            otpCountdownInterval = null;
                        }
                        updateOtpButtons();";
                }
            }
            else
            {
                // No session - just update buttons
                return "updateOtpButtons();";
            }
        }


        //protected void btnLogin_Click(object sender, EventArgs e)
        //{
        //    if (txtUserName.Text != "" && txtPassword.Text != "" && drpBranch.SelectedValue != "0")
        //    {
        //        string userName = txtUserName.Text;
        //        string password = txtPassword.Text;
        //        int branchId = Convert.ToInt32(drpBranch.SelectedValue);
        //        int userId = objlogin.GetUserId(userName, password, branchId);
        //        if (userId != 0)
        //        {
        //            Session["UserId"] = userId;
        //            Session["UserName"] = userName;
        //            Response.Redirect("Home.aspx");
        //        }
        //        else
        //        {
        //            lblmsg.Text = "Wrong Credentials";
        //            txtUserName.Text = "";
        //            txtPassword.Text = "";
        //        }
        //    }
        //    else
        //    {
        //        lblmsg.Text = "Plesae Fill All Fields";
        //    }
        //}


    }
}
