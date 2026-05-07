using Azure.Core;
using DataAccessLayer;
using MiddleLayer;
using Newtonsoft.Json;
using System;
using System.Data;
using System.Diagnostics;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class CashRequest : System.Web.UI.Page
    {
        private readonly CashRequestBL cashRequestBL = new CashRequestBL();
        CashPaymentVoucherAddBL insertCPVBL = new CashPaymentVoucherAddBL();
        AddServiceSaleBL servicesalebl = new AddServiceSaleBL();
        string key = "CPV";

        protected void Page_Load(object sender, EventArgs e
            )
        {
            if (!Page.IsPostBack)
            {
                LoadCashRequests();
                LoadPageNumbers();
                LoadTotalRecords();

                // Safe ScriptManager registration — register only once
                var scriptManager = ScriptManager.GetCurrent(this);
                if (scriptManager != null)
                {
                    scriptManager.RegisterPostBackControl(btnSendOtp);
                    scriptManager.RegisterPostBackControl(btnVerifyOtp);
                }
            }
        }




        private void BindGrid(DataTable dt)
        {
            grdCashRequest.DataSource = dt;
            grdCashRequest.DataBind();
            lblNoRecordsFound.Visible = dt.Rows.Count == 0;
        }

        private void LoadCashRequests(int pageNumber = 1, int pageSize = 10)
        {
            DataTable dt = cashRequestBL.GetCashRequests(pageNumber, pageSize);
            BindGrid(dt);
        }

        private void LoadPageNumbers()
        {
            ddlPageNo.Items.Clear();
            DataTable dt = cashRequestBL.GetCashRequests(1, Convert.ToInt32(drpNoofRecord.SelectedValue));
            if (dt.Rows.Count > 0)
            {
                int totalPages = Convert.ToInt32(dt.Rows[0]["Page_Count"]);
                for (int i = 1; i <= totalPages; i++)
                    ddlPageNo.Items.Add(new ListItem(i.ToString(), i.ToString()));
            }
        }

        private void LoadTotalRecords()
        {
            DataTable dt = cashRequestBL.GetCashRequests(1, Convert.ToInt32(drpNoofRecord.SelectedValue));
            if (dt.Rows.Count > 0)
                lblRecordCount.Text = "Total Records: " + dt.Rows[0]["Record_Count"].ToString();
        }

        protected void drpSearchby_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtSearch.Visible = drpSearchby.SelectedValue != "3";
            ddlStatus.Visible = drpSearchby.SelectedValue == "3";
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            int pageSize = Convert.ToInt32(drpNoofRecord.SelectedValue);
            string name = "", phone = "";
            bool? isReceived = null;

            if (drpSearchby.SelectedValue == "1")
                name = txtSearch.Text.Trim();
            else if (drpSearchby.SelectedValue == "2")
                phone = txtSearch.Text.Trim();
            else if (drpSearchby.SelectedValue == "3")
            {
                switch (ddlStatus.SelectedValue)
                {
                    case "0": isReceived = null; break;
                    case "1": isReceived = false; break;
                    case "2": isReceived = true; break;
                }
            }

            DataTable dt = cashRequestBL.GetCashRequestsFiltered(name: name, phoneNo: phone, isReceived: isReceived, pageNumber: 1, pageSize: pageSize);
            BindGrid(dt);

            if (dt.Rows.Count > 0)
            {
                lblRecordCount.Text = "Total Records: " + dt.Rows[0]["Record_Count"].ToString();
                LoadPageDropdown(dt);
            }
        }


        private void LoadPageDropdown(DataTable dt)
        {
            ddlPageNo.Items.Clear();
            int totalPages = Convert.ToInt32(dt.Rows[0]["Page_Count"]);
            for (int i = 1; i <= totalPages; i++)
                ddlPageNo.Items.Add(new ListItem(i.ToString(), i.ToString()));
        }

        protected void drpNoofRecord_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadCashRequests(1, Convert.ToInt32(drpNoofRecord.SelectedValue));
            LoadPageNumbers();
        }

        protected void ddlPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selectedPage = Convert.ToInt32(ddlPageNo.SelectedValue);
            int pageSize = Convert.ToInt32(drpNoofRecord.SelectedValue);
            DataTable dt = cashRequestBL.GetCashRequests(selectedPage, pageSize);
            BindGrid(dt);
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            drpSearchby.SelectedIndex = 0;
            txtSearch.Text = "";
            ddlStatus.SelectedIndex = 0;
            txtSearch.Visible = true;
            ddlStatus.Visible = false;

            LoadCashRequests();
            LoadPageNumbers();
            LoadTotalRecords();
        }

        protected void grdCashRequest_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "PayNow")
            {
                int marketingDbId = Convert.ToInt32(e.CommandArgument);

                ScriptManager.RegisterStartupScript(this, this.GetType(),
                    "ShowOtpSendModal", $"showSendOtpModal({marketingDbId});", true);
            }
        }


        protected void btnSendOtp_Click(object sender, EventArgs e)
        {

            int marketingDbId = 0;
            if (!int.TryParse(hdnMarketingDbId.Value, out marketingDbId))
            {
                lblOtpErrorSend.CssClass = "text-danger";
                lblOtpErrorSend.Text = "Invalid Request Id.";
                lblOtpErrorSend.Visible = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(),
                    "ShowOtpSendModalInvalid", "showSendOtpModal(0);", true);
                return;
            }

            string otp = new Random().Next(100000, 999999).ToString();
            bool otpSent = false;
            string sendMethod = "";

            // ✅ Read radio button value
            string otpMethod = Request.Form["otpMethod"];

            if (otpMethod == "App")
            {
                DataTable dt = cashRequestBL.SetOTP(marketingDbId, otp);
                if (dt.Rows.Count > 0 && Convert.ToBoolean(dt.Rows[0]["Success"]) == true)
                {
                    otpSent = true;
                    sendMethod = "App";
                }
            }
            else if (otpMethod == "WhatsApp")
            {
                DataTable dtReq = cashRequestBL.GetCashRequestsFiltered(marketingDbId: marketingDbId);
                DataRow row = dtReq.Rows[0];
                string phoneNumber = Convert.ToString(row["Phone_no"]);

                otpSent = ApiHelper.SendOTP(phoneNumber, otp);
                sendMethod = "WhatsApp";

            }

            if (otpSent)
            {
                // ✅ Store OTP only
                Session["SentOtp"] = otp;

                lblOtpErrorSend.Visible = false;
                // ✅ Use client script block with slight delay
                ScriptManager.RegisterStartupScript(this, this.GetType(),
                    "ShowVerifyOtpModal", "$('#otpSendModal').modal('hide'); setTimeout(function(){ showVerifyOtpModal(); }, 300);", true);

            }
            else
            {
                lblOtpErrorSend.CssClass = "text-danger";
                lblOtpErrorSend.Text = $"Failed to send OTP via {sendMethod}.";
                lblOtpErrorSend.Visible = true;

                ScriptManager.RegisterStartupScript(this, this.GetType(),
                    "ReopenOtpSendModalFail", $"showSendOtpModal({marketingDbId});", true);
            }
        }






        //protected void btnVerifyOtp_Click(object sender, EventArgs e)
        //{
        //    Debug.WriteLine("========================");
        //    lblOtpError.Visible = false;

        //    string enteredOtp = txtOtp.Text.Trim();
        //    if (string.IsNullOrEmpty(enteredOtp))
        //    {
        //        lblOtpError.Text = "Please enter OTP.";
        //        lblOtpError.Visible = true;
        //        ScriptManager.RegisterStartupScript(this, this.GetType(),
        //            "KeepVerifyOtpModal", "showVerifyOtpModal();", true);
        //        return;
        //    }

        //    string sessionOtp = Session["SentOtp"] as string;
        //    bool isValid = !string.IsNullOrEmpty(sessionOtp) && enteredOtp == sessionOtp;


        //    if (isValid)
        //    {
        //        DataTable result = cashRequestBL.CompleteCashRequest(hdnMarketingDbId, agentId, 1, points, cash);

        //        Debug.WriteLine("=============  OTP is Corrected ===========");
        //        // Clear OTP Session immediately
        //        Session.Remove("SentOtp");

        //        if (result.Rows.Count > 0 && Convert.ToBoolean(result.Rows[0]["Success"]))
        //        {
        //            // Close modal, cleanup, refresh UI
        //            ScriptManager.RegisterStartupScript(this, this.GetType(),
        //                "CloseVerifyOtpModal", "closeVerifyOtpModal(); setTimeout(function(){ $('body').removeClass('modal-open'); $('.modal-backdrop').remove(); }, 350);", true);

        //            hdnMarketingDbId.Value = string.Empty;
        //            LoadCashRequests();
        //            LoadPageNumbers();
        //            LoadTotalRecords();
        //        }

        //    }
        //    else
        //    {
        //        lblOtpError.Text = "Incorrect OTP. Please try again.";
        //        lblOtpError.Visible = true;
        //        ScriptManager.RegisterStartupScript(this, this.GetType(),
        //            "KeepVerifyOtpModal", "showVerifyOtpModal();", true);
        //    }
        //}
        public string GetCPVCode()
        {
            string currentCode = insertCPVBL.GetCPVCode();
            int currentcodeno = int.Parse(currentCode) + 1;
            string newJVcode = currentcodeno.ToString("00000");
            string AccountNo = key.ToString().ToUpper() + newJVcode;
            return AccountNo;
        }
        public int GetCreditAccount()
        {
            DataTable dt = insertCPVBL.GetCreditAccount();

            if (dt != null && dt.Rows.Count > 0)
            {
                // Pehla record ka Subsidiary_Account_Id lo
                int creditAccountId = Convert.ToInt32(dt.Rows[0]["Subsidiary_Account_Id"]);
                return creditAccountId;
            }

            return 0; // agar record na mile
        }

        protected void btnVerifyOtp_Click(object sender, EventArgs e)
        {
            lblOtpError.Visible = false;
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            //userTime = userTime.Date.ToString("yyyy-MM-dd");
            string enteredOtp = txtOtp.Text.Trim();
            if (!int.TryParse(hdnMarketingDbId.Value, out int marketingDbId))
                marketingDbId = 0;

            if (string.IsNullOrEmpty(enteredOtp))
            {
                lblOtpError.Text = "Please enter OTP.";
                lblOtpError.Visible = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(),
                    "KeepVerifyOtpModal", "showVerifyOtpModal();", true);
                return;
            }

            // ✅ Check OTP session
            if (Session["SentOtp"] == null)
            {
                lblOtpError.Text = "OTP session expired. Please resend OTP.";
                lblOtpError.Visible = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(),
                    "KeepVerifyOtpModal", "showVerifyOtpModal();", true);
                return;
            }

            string sentOtp = Session["SentOtp"].ToString();
            bool isValid = enteredOtp == sentOtp;

            if (isValid)
            {
                // ✅ Clear OTP session
                Session.Remove("SentOtp");
                txtOtp.Text = string.Empty.ToString();
                lblOtpError.Visible = false;
                // ✅ Fetch current request details using BL
                DataTable dtReq = cashRequestBL.GetCashRequestsFiltered(marketingDbId: marketingDbId);

                if (dtReq != null && dtReq.Rows.Count > 0)
                {
                    DataRow row = dtReq.Rows[0];
                    int requestId = Convert.ToInt32(row["Id"]);
                    int agentId = Convert.ToInt32(row["Insert_User"]);  // Assuming Insert_User = AgentId
                    int companyId = 1; // You can fetch dynamically if available in DB
                    int points = Convert.ToInt32(row["Points"]);
                    string phoneNo = Convert.ToString(row["Phone_no"]);
                    decimal cash = Convert.ToDecimal(row["Cash"]);

                    // ✅ Call SP through BL
                    Debug.WriteLine("============  Payload========= ");
                    Debug.WriteLine("requestId:" + requestId + "marketingDbId :" + marketingDbId + "agentId:" + agentId);
                    DataTable result = cashRequestBL.CompleteCashRequest(requestId, agentId, companyId, points, cash);
                    DataTable resultMarketing = cashRequestBL.CompleteCashRequestMarketing(marketingDbId, agentId, companyId, points, cash);


                    if (result.Rows.Count > 0 && Convert.ToBoolean(result.Rows[0]["Success"]))
                    {
                        // ✅ Close verify modal and refresh data
                        ScriptManager.RegisterStartupScript(this, this.GetType(),
                            "CloseVerifyOtpModal",
                            "closeVerifyOtpModal(); setTimeout(function(){ $('body').removeClass('modal-open'); $('.modal-backdrop').remove(); }, 350);",
                            true);
                        string CPVCode = GetCPVCode();
                        int CreditAccountId = GetCreditAccount();
                        DataTable exist = servicesalebl.GetCustomer(phoneNo);
                        DataRow Customerrow = exist.Rows[0];

                        string AccountNo = Convert.ToString(Customerrow["AccountNo"]);
                        DataTable Account = cashRequestBL.GetAgentDebitAccount(AccountNo);
                        DataRow AccountRow = Account.Rows[0];

                        int AccountId = Convert.ToInt32(AccountRow["Subsidiary_Account_Id"]);
                        int branchId = Session["UserBranch"] != null ? Convert.ToInt32(Session["UserBranch"]) : 0;
                        int userId = Session["User_Id"] != null ? Convert.ToInt32(Session["User_Id"]) : 0;

                        insertCPVBL.InsertCashPaymentVoucher(CPVCode, AccountId, Convert.ToInt32(CreditAccountId), cash, "Agent ", userTime, userId, 0, Convert.ToInt32(branchId));

                        hdnMarketingDbId.Value = string.Empty;
                        LoadCashRequests();
                        LoadPageNumbers();
                        LoadTotalRecords();

                    }
                    else
                    {
                        lblOtpError.Text = result.Rows[0]["Message"].ToString();
                        lblOtpError.Visible = true;
                        ScriptManager.RegisterStartupScript(this, this.GetType(),
                            "KeepVerifyOtpModal", "showVerifyOtpModal();", true);
                    }
                }
                else
                {
                    lblOtpError.Text = "Request not found.";
                    lblOtpError.Visible = true;
                    ScriptManager.RegisterStartupScript(this, this.GetType(),
                        "KeepVerifyOtpModal", "showVerifyOtpModal();", true);
                }
            }
            else
            {
                lblOtpError.Text = "Incorrect OTP. Please try again.";
                lblOtpError.Visible = true;
                ScriptManager.RegisterStartupScript(this, this.GetType(),
                    "KeepVerifyOtpModal", "showVerifyOtpModal();", true);
            }
        }




        protected void grdCashRequest_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Get the Status column value
                string status = DataBinder.Eval(e.Row.DataItem, "Status")?.ToString();

                // Find the PayNow button in the current row
                Button btnPayNow = (Button)e.Row.FindControl("btnPayNow");

                if (btnPayNow != null)
                {
                    if (status != null && status.Equals("Paid", StringComparison.OrdinalIgnoreCase))
                    {
                        // Disable the button if status is Paid
                        btnPayNow.Enabled = false;
                        btnPayNow.CssClass = "btn btn-secondary btn-sm"; // Optional: gray-out style
                        btnPayNow.Text = "Paid"; // Optional: change text
                    }
                }
            }
        }




        // Helper for sending message
        public static class ApiHelper
        {
            public static bool SendOTP(string phoneNumber, string otp)
            {
                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/glam-loft/send-message";
                var payload = new
                {
                    number = phoneNumber,
                    message = $"{otp} : Show this OTP at the salon to collect your cash. For your security, do not share this code. This code expires in 05 minutes.",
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
                return false;
            }
        }
    }
}
