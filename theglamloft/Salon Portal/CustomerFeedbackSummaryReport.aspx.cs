using System;
using System.Collections.Generic;
using System.Data;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net;
using System.Net.Mail;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI;
using Microsoft.Reporting.WebForms;
using MiddleLayer;

namespace Salon_Portal
{
    public partial class CustomerFeedbackSummaryReport : Page
    {
        private readonly CustomerFeedbackBL customerFeedbackBL = new CustomerFeedbackBL();
        private readonly AddServiceSaleBL addServiceSaleBL = new AddServiceSaleBL();

        private string branchId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] == null || Session["UserBranch"] == null)
            {
                Response.Redirect("~/Default.aspx", true);
                return;
            }

            branchId = Session["UserBranch"].ToString();
            if (!IsPostBack)
            {
                BindBranch();
                txtReportDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
                BindReport();
            }
        }

        private void BindBranch()
        {
            DataTable dt = addServiceSaleBL.GetBranch();
            DataRow dr = dt.NewRow();
            dr["Branch_Name"] = "Please Select An Option";
            dr["Id"] = 0;
            dt.Rows.InsertAt(dr, 0);

            ddlBranch.DataSource = dt;
            ddlBranch.DataTextField = "Branch_Name";
            ddlBranch.DataValueField = "Id";
            ddlBranch.DataBind();

            if (branchId == "0")
            {
                ddlBranch.Enabled = true;
                string branchFromQuery = Request.QueryString["BranchId"];
                if (!string.IsNullOrWhiteSpace(branchFromQuery) && ddlBranch.Items.FindByValue(branchFromQuery) != null)
                {
                    ddlBranch.SelectedValue = branchFromQuery;
                }
            }
            else
            {
                ddlBranch.SelectedValue = branchId;
                ddlBranch.Enabled = false;
            }
        }

        private int? GetSelectedBranchId()
        {
            if (branchId != "0")
            {
                return Convert.ToInt32(branchId);
            }

            if (ddlBranch.SelectedIndex <= 0)
            {
                return null;
            }

            return Convert.ToInt32(ddlBranch.SelectedValue);
        }

        private bool ValidateInput()
        {
            lblDateMsg.Text = string.Empty;
            lblBranchMsg.Text = string.Empty;

            DateTime dateValue;
            if (!DateTime.TryParse(txtReportDate.Text, out dateValue))
            {
                lblDateMsg.Text = "Please select report date.";
                return false;
            }

            if (branchId == "0" && !GetSelectedBranchId().HasValue)
            {
                lblBranchMsg.Text = "Please Select Branch";
                return false;
            }

            return true;
        }

        private void BindReport()
        {
            if (!ValidateInput())
            {
                ReportViewerFeedbackSummary.Visible = false;
                whatsappSection.Style["display"] = "none";
                return;
            }

            DateTime reportDate = DateTime.Parse(txtReportDate.Text);
            int? selectedBranch = GetSelectedBranchId();
            DataTable summary = customerFeedbackBL.GetCustomerFeedbackSummary(reportDate, selectedBranch);
            DataTable reportData = PrepareSummaryForReport(summary, reportDate);

            ReportViewerFeedbackSummary.ProcessingMode = ProcessingMode.Local;
            ReportViewerFeedbackSummary.LocalReport.ReportPath = Server.MapPath("~/Reports/CustomerFeedbackSummary.rdlc");
            ReportViewerFeedbackSummary.LocalReport.DataSources.Clear();
            ReportViewerFeedbackSummary.LocalReport.DataSources.Add(new ReportDataSource("CustomerFeedbackSummary", reportData));

            ReportViewerFeedbackSummary.LocalReport.Refresh();
            ReportViewerFeedbackSummary.ShowExportControls = false;

            bool hasData = summary.Rows.Count > 0;
            lblNoRecordsFound.Visible = !hasData;
            ReportViewerFeedbackSummary.Visible = hasData;
            whatsappSection.Style["display"] = hasData ? "block" : "none";
        }

        private DataTable PrepareSummaryForReport(DataTable summary, DateTime reportDate)
        {
            DataTable reportData = summary.Copy();
            if (!reportData.Columns.Contains("ReportDateText"))
            {
                reportData.Columns.Add("ReportDateText", typeof(string));
            }

            string reportDateText = "Date: " + reportDate.ToString("dd MMMM yyyy");
            foreach (DataRow row in reportData.Rows)
            {
                row["ReportDateText"] = reportDateText;
            }

            return reportData;
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindReport();
        }

        protected void btnBackToQueue_Click(object sender, EventArgs e)
        {
            Response.Redirect("CustomerFeedbackQueue.aspx");
        }

        private byte[] GenerateReportAsPdf()
        {
            Warning[] warnings;
            string[] streams;
            string mimeType;
            string encoding;
            string fileNameExtension;

            return ReportViewerFeedbackSummary.LocalReport.Render(
                "PDF",
                null,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,
                out warnings);
        }

        protected void btnSendToWhatsApp_Click(object sender, EventArgs e)
        {
            RegisterAsyncTask(new PageAsyncTask(SendToWhatsAppAsync));
        }

        private async Task SendToWhatsAppAsync()
        {
            lblWhatsAppStatus.Text = string.Empty;
            lblWhatsAppStatus.CssClass = string.Empty;

            try
            {
                if (!ValidateInput())
                {
                    return;
                }

                if (ReportViewerFeedbackSummary.LocalReport == null || string.IsNullOrEmpty(ReportViewerFeedbackSummary.LocalReport.ReportPath))
                {
                    lblWhatsAppStatus.Text = "Please generate report first.";
                    lblWhatsAppStatus.CssClass = "error-message";
                    return;
                }

                DataTable recipients = customerFeedbackBL.GetCustomerFeedbackWhatsAppRecipients();
                if (recipients == null || recipients.Rows.Count == 0)
                {
                    lblWhatsAppStatus.Text = "No WhatsApp recipients found.";
                    lblWhatsAppStatus.CssClass = "error-message";
                    return;
                }

                byte[] pdfBytes = GenerateReportAsPdf();
                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    lblWhatsAppStatus.Text = "Unable to generate PDF.";
                    lblWhatsAppStatus.CssClass = "error-message";
                    return;
                }

                int successCount = 0;
                int failureCount = 0;
                string firstFailureReason = string.Empty;
                List<string> failedNumbers = new List<string>();
                string fileName = "TheGlamLoft_FeedbackSummary_" + txtReportDate.Text.Replace("/", "-") + ".pdf";
                string caption = "The Glam Loft Feedback Summary - " + txtReportDate.Text;

                foreach (DataRow row in recipients.Rows)
                {
                    string phone = row["PhoneNo"] == DBNull.Value ? string.Empty : row["PhoneNo"].ToString();
                    string trimmedPhone = phone.Trim();

                    // Skip placeholder/test values and empty rows so user gets meaningful status.
                    if (string.IsNullOrWhiteSpace(trimmedPhone) || trimmedPhone.Contains("X") || trimmedPhone.Contains("x"))
                    {
                        failureCount++;
                        if (string.IsNullOrEmpty(firstFailureReason))
                        {
                            firstFailureReason = "Invalid recipient number configured in GetCustomerFeedbackWhatsAppRecipients.";
                        }
                        continue;
                    }

                    WhatsAppSendResult result = await SendPdfViaWhatsApp(trimmedPhone, pdfBytes, fileName, caption);
                    if (!result.Success && !string.IsNullOrWhiteSpace(result.Error) && result.Error.IndexOf("WidFactory", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        // Fallback to reliable text endpoint used in booking flow when media API fails.
                        string fallbackMessage = "The Glam Loft Feedback Summary (" + txtReportDate.Text + ") is ready, but PDF attachment failed. Please check media API session.";
                        WhatsAppSendResult textFallback = await SendTextMessageViaWhatsApp(trimmedPhone, fallbackMessage);
                        if (textFallback.Success)
                        {
                            result = WhatsAppSendResult.Fail("PDF media failed (WidFactory). Fallback summary text sent.");
                        }
                    }

                    if (result.Success)
                    {
                        successCount++;
                    }
                    else
                    {
                        failureCount++;
                        failedNumbers.Add(trimmedPhone);
                        if (string.IsNullOrEmpty(firstFailureReason))
                        {
                            firstFailureReason = result.Error;
                        }
                    }

                    await Task.Delay(500);
                }

                if (successCount > 0 && failureCount == 0)
                {
                    lblWhatsAppStatus.Text = "PDF sent successfully on WhatsApp.";
                    lblWhatsAppStatus.CssClass = "text-success";
                }
                else if (successCount > 0)
                {
                    bool emailFallbackSent = SendReportFallbackEmail(pdfBytes, fileName, caption, firstFailureReason, failedNumbers);
                    if (emailFallbackSent)
                    {
                        lblWhatsAppStatus.Text = "PDF sent on WhatsApp to " + successCount + " recipient(s). For failed " + failureCount + " recipient(s), PDF sent via Email fallback.";
                        lblWhatsAppStatus.CssClass = "text-warning";
                    }
                    else
                    {
                        lblWhatsAppStatus.Text = "PDF sent on WhatsApp to " + successCount + " recipient(s). Email fallback could not be sent for failed " + failureCount + " recipient(s).";
                        lblWhatsAppStatus.CssClass = "error-message";
                    }
                }
                else
                {
                    bool emailFallbackSent = SendReportFallbackEmail(pdfBytes, fileName, caption, firstFailureReason, failedNumbers);
                    if (emailFallbackSent)
                    {
                        lblWhatsAppStatus.Text = "WhatsApp delivery failed, but PDF sent successfully via Email fallback.";
                        lblWhatsAppStatus.CssClass = "text-warning";
                    }
                    else
                    {
                        lblWhatsAppStatus.Text = "Unable to send PDF on WhatsApp and Email fallback. " + (string.IsNullOrEmpty(firstFailureReason) ? string.Empty : ("Reason: " + firstFailureReason));
                        lblWhatsAppStatus.CssClass = "error-message";
                    }
                }
            }
            catch (Exception ex)
            {
                bool emailFallbackSent = SendReportFallbackEmail(null, "FeedbackSummary.pdf", "The Glam Loft Feedback Summary - " + txtReportDate.Text, ex.Message, new List<string>());
                if (emailFallbackSent)
                {
                    lblWhatsAppStatus.Text = "An error occurred during WhatsApp delivery, but details were sent via Email fallback.";
                    lblWhatsAppStatus.CssClass = "text-warning";
                    return;
                }
                lblWhatsAppStatus.Text = "Error: " + ex.Message;
                lblWhatsAppStatus.CssClass = "error-message";
            }
        }

        private async Task<WhatsAppSendResult> SendPdfViaWhatsApp(string phoneNumber, byte[] pdfBytes, string fileName, string caption)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string formattedPhone = FormatPhoneNumber(phoneNumber);
                    if (string.IsNullOrWhiteSpace(formattedPhone))
                    {
                        return WhatsAppSendResult.Fail("Phone format is invalid.");
                    }

                    MultipartFormDataContent formData = new MultipartFormDataContent();
                    ByteArrayContent fileContent = new ByteArrayContent(pdfBytes);
                    fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");

                    formData.Add(fileContent, "file", fileName);
                    formData.Add(new StringContent(formattedPhone), "number");
                    formData.Add(new StringContent(caption ?? string.Empty), "caption");

                    string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/glam-loft/send-media";
                    HttpResponseMessage response = await client.PostAsync(apiUrl, formData);
                    string responseBody = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        return WhatsAppSendResult.Fail("HTTP " + (int)response.StatusCode + ": " + responseBody);
                    }

                    WhatsAppApiResponse apiResult = null;
                    try
                    {
                        apiResult = Newtonsoft.Json.JsonConvert.DeserializeObject<WhatsAppApiResponse>(responseBody);
                    }
                    catch
                    {
                        return WhatsAppSendResult.Fail("API response parse failed: " + responseBody);
                    }

                    if (apiResult != null && apiResult.success)
                    {
                        return WhatsAppSendResult.Ok();
                    }

                    return WhatsAppSendResult.Fail("API rejected request: " + (apiResult == null ? responseBody : apiResult.message));
                }
            }
            catch (Exception ex)
            {
                return WhatsAppSendResult.Fail(ex.Message);
            }
        }

        private async Task<WhatsAppSendResult> SendTextMessageViaWhatsApp(string phoneNumber, string message)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string formattedPhone = FormatPhoneNumber(phoneNumber);
                    if (string.IsNullOrWhiteSpace(formattedPhone))
                    {
                        return WhatsAppSendResult.Fail("Phone format is invalid for text fallback.");
                    }

                    var payload = new
                    {
                        message = message,
                        number = formattedPhone,
                        isGroup = false
                    };

                    string json = Newtonsoft.Json.JsonConvert.SerializeObject(payload);
                    StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                    string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/glam-loft/send-message";

                    HttpResponseMessage response = await client.PostAsync(apiUrl, content);
                    string responseBody = await response.Content.ReadAsStringAsync();
                    if (!response.IsSuccessStatusCode)
                    {
                        return WhatsAppSendResult.Fail("Text fallback failed: HTTP " + (int)response.StatusCode + ": " + responseBody);
                    }

                    WhatsAppApiResponse apiResult = null;
                    try
                    {
                        apiResult = Newtonsoft.Json.JsonConvert.DeserializeObject<WhatsAppApiResponse>(responseBody);
                    }
                    catch
                    {
                        return WhatsAppSendResult.Fail("Text fallback parse failed: " + responseBody);
                    }

                    if (apiResult != null && apiResult.success)
                    {
                        return WhatsAppSendResult.Ok();
                    }

                    return WhatsAppSendResult.Fail("Text fallback rejected: " + (apiResult == null ? responseBody : apiResult.message));
                }
            }
            catch (Exception ex)
            {
                return WhatsAppSendResult.Fail("Text fallback exception: " + ex.Message);
            }
        }

        private static string FormatPhoneNumber(string phoneNumber)
        {
            string cleaned = (phoneNumber ?? string.Empty)
                .Replace(" ", "")
                .Replace("-", "")
                .Replace("(", "")
                .Replace(")", "")
                .Trim();

            // Keep plus format if already provided (matches working booking flow style).
            if (cleaned.StartsWith("+92"))
            {
                return cleaned;
            }

            if (cleaned.StartsWith("92"))
            {
                return "+" + cleaned;
            }

            if (cleaned.StartsWith("0") && cleaned.Length >= 11)
            {
                return "+92" + cleaned.Substring(1);
            }

            return string.Empty;
        }

        private class WhatsAppApiResponse
        {
            public bool success { get; set; }
            public string message { get; set; }
        }

        private bool SendReportFallbackEmail(byte[] pdfBytes, string fileName, string caption, string failureReason, List<string> failedNumbers)
        {
            try
            {
                DataTable emailTable = customerFeedbackBL.GetCustomerFeedbackFailureEmailRecipients();
                List<string> emailList = new List<string>();

                foreach (DataRow row in emailTable.Rows)
                {
                    string email = row["Email"] == DBNull.Value ? string.Empty : row["Email"].ToString().Trim();
                    if (!string.IsNullOrWhiteSpace(email))
                    {
                        emailList.Add(email);
                    }
                }

                if (emailList.Count == 0)
                {
                    return false;
                }

                string branchName = ddlBranch.SelectedItem != null ? ddlBranch.SelectedItem.Text : string.Empty;
                string reportDate = txtReportDate.Text;
                string failedList = failedNumbers != null && failedNumbers.Count > 0
                    ? string.Join(", ", failedNumbers)
                    : "N/A";

                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential("noreply@50shadesforu.com", "jumz zzow fdqh eibz");
                    smtp.EnableSsl = true;

                    using (MailMessage mail = new MailMessage
                    {
                        From = new MailAddress("noreply@50shadesforu.com"),
                        Subject = "Feedback Summary - WhatsApp Failed, Email Fallback - The Glam Loft",
                        Body = "WhatsApp delivery failed, so feedback summary is being sent via email fallback.\n\n"
                             + "Report Date: " + reportDate + "\n"
                             + "Branch: " + branchName + "\n"
                             + "Caption: " + caption + "\n"
                             + "Failed WhatsApp Numbers: " + failedList + "\n"
                             + "Endpoint: send-media/send-message\n"
                             + "Failure Reason: " + failureReason + "\n"
                             + "Logged At: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    })
                    {

                        if (pdfBytes != null && pdfBytes.Length > 0)
                        {
                            MemoryStream stream = new MemoryStream(pdfBytes);
                            Attachment attachment = new Attachment(stream, string.IsNullOrWhiteSpace(fileName) ? "FeedbackSummary.pdf" : fileName, "application/pdf");
                            mail.Attachments.Add(attachment);
                        }

                        foreach (string email in emailList)
                        {
                            mail.To.Add(email);
                        }

                        smtp.Send(mail);
                    }
                }

                return true;
            }
            catch
            {
                // Keep report flow resilient even if alert email fails.
                return false;
            }
        }

        private class WhatsAppSendResult
        {
            public bool Success { get; set; }
            public string Error { get; set; }

            public static WhatsAppSendResult Ok()
            {
                return new WhatsAppSendResult { Success = true, Error = string.Empty };
            }

            public static WhatsAppSendResult Fail(string error)
            {
                return new WhatsAppSendResult { Success = false, Error = error ?? string.Empty };
            }
        }
    }
}
