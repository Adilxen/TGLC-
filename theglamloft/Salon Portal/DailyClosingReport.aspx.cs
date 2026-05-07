using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using MiddleLayer;
using Salon_Portal.Common;
using static Salon_Portal.Common.Cls_Common;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text;
using System.IO;
using System.Diagnostics;
using System.Net.Mail;
using System.Net;


namespace Salon_Portal
{
    public partial class DailyClosingReport : System.Web.UI.Page
    {
        private string BranchId;
        private string UserId;
        private int userId;
        private bool canViewPreviousDaySales;
        ClosingReportBL crbl = new ClosingReportBL();
        ProductInsertBL insertproduct = new ProductInsertBL();
        protected void Page_Load(object sender, EventArgs e)
        {
            // Get user ID and check permission
            if (Session["User_Id"] != null)
            {
                userId = Convert.ToInt32(Session["User_Id"]);
                UserId = Session["User_Id"].ToString();  // Keep for backward compatibility
                canViewPreviousDaySales = Cls_Common.CanViewPreviousDaySales(userId);
            }

            if (!Page.IsPostBack)
            {
                GetBranch();

                // Set minimum date restrictions
                if (!canViewPreviousDaySales)
                {
                    DateTime serverTime = DateTime.Now;
                    DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                    txtStartDate.Attributes.Add("min", userTime.ToString("yyyy-MM-dd"));
                    txtEndDate.Attributes.Add("min", userTime.ToString("yyyy-MM-dd"));
                }
            }
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                if (Session["UserBranch"].ToString() == "0")
                {
                    ddlbranch.Enabled = true;
                }
                else
                {
                    BranchId = Session["UserBranch"].ToString();  // Safe conversion
                    ddlbranch.SelectedValue = Convert.ToString(BranchId);
                }
            }
        }


        public void GetBranch()
        {
            DataTable dt = crbl.GetBranch();
            DataRow dr = dt.NewRow();
            dr["Branch_Name"] = "Please Select An Option";
            dr["Id"] = 0;
            dt.Rows.InsertAt(dr, 0);
            ddlbranch.DataSource = dt;
            ddlbranch.DataTextField = "Branch_Name";
            ddlbranch.DataValueField = "Id";
            ddlbranch.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            lblBranchErr.Text = "";
            lblstartdatemsg.Text = "";
            lblenddatemsg.Text = "";
            if (txtStartDate.Text == "" && txtEndDate.Text == "")
            {
                lblstartdatemsg.Text = "Please Select Date";
                lblenddatemsg.Text = "Please Select Date";
                return;
            }
            DateTime startDate, endDate;

            bool isStartDateValid = DateTime.TryParse(txtStartDate.Text, out startDate);
            bool isEndDateValid = DateTime.TryParse(txtEndDate.Text, out endDate);

            // Validate dates before processing if user is restricted
            if (!canViewPreviousDaySales)
            {
                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                DateTime currentDate = userTime.Date;

                // Validate dates before processing
                if (isStartDateValid && startDate.Date < currentDate)
                {
                    lblstartdatemsg.Text = Cls_Common.GetPreviousDaySalesRestrictionMessage();
                    ReportViewer15.Visible = false;
                    return;
                }

                if (isEndDateValid && endDate.Date < currentDate)
                {
                    lblenddatemsg.Text = Cls_Common.GetPreviousDaySalesRestrictionMessage();
                    ReportViewer15.Visible = false;
                    return;
                }
            }

            // Always proceed - current date ka data show hoga (date validation already done above)


            if (isStartDateValid && isEndDateValid)
            {
                if (endDate.Date >= startDate.Date)
                {
                    if (ddlbranch.SelectedIndex != 0)
                    {
                        BranchId = ddlbranch.SelectedValue;
                        string reportPath = Server.MapPath("~/Reports/DailyClosing.rdlc");
                        //ReportViewer15.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                        //ReportViewer15.LocalReport.ReportPath = reportPath;
                        //ReportViewer15.LocalReport.DataSources.Clear();
                        //ReportDataSource rptdatasource = new ReportDataSource("DailyClosingSummary", crbl.GetClosingSummaey(Convert.ToInt32(BranchId), txtStartDate.Text, txtEndDate.Text));
                        //ReportDataSource rptdatasource1 = new ReportDataSource("DailyClosingSaleDetail", crbl.GetClosingSaleDetail(Convert.ToInt32(BranchId), txtStartDate.Text, txtEndDate.Text));
                        //ReportViewer15.LocalReport.DataSources.Add(rptdatasource);
                        //ReportViewer15.LocalReport.DataSources.Add(rptdatasource1);
                        //ReportViewer15.LocalReport.Refresh();

                        ReportViewer15.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                        ReportViewer15.LocalReport.ReportPath = reportPath;


                        string dateFormat = Cls_Common.GetDateFormat();
                        ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                        ReportViewer15.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                        // Clear any existing data sources
                        ReportViewer15.LocalReport.DataSources.Clear();

                        // Create and add the data sources
                        ReportDataSource rptdatasource = new ReportDataSource("DailyClosingSummary", crbl.GetClosingSummaey(Convert.ToInt32(BranchId), txtStartDate.Text, txtEndDate.Text));
                        ReportDataSource rptdatasource1 = new ReportDataSource("DailyClosingSaleDetail", crbl.GetClosingSaleDetail(Convert.ToInt32(BranchId), txtStartDate.Text, txtEndDate.Text));
                        ReportDataSource rptdatasource2 = new ReportDataSource("DailyClosingExpenseDetail", crbl.GetClosingExpenseDetail(Convert.ToInt32(BranchId), txtStartDate.Text, txtEndDate.Text));
                        ReportDataSource rptdatasource3 = new ReportDataSource("DailyClosingEmployeeService", crbl.GetClosingEmploueeService(Convert.ToInt32(BranchId), txtStartDate.Text, txtEndDate.Text));
                        ReportDataSource rptdatasource4 = new ReportDataSource("DailyClosingEmpSaleDetail", crbl.GetClosingEmpSaleDetail(Convert.ToInt32(BranchId), txtStartDate.Text, txtEndDate.Text));
                        ReportDataSource rptdatasource6 = new ReportDataSource("CashDinomenation", crbl.GetCashDinomenation(Convert.ToInt32(BranchId), txtStartDate.Text, txtEndDate.Text));
                        ReportDataSource rptdatasource5 = new ReportDataSource("ReportSetup", crbl.GetReportSetup());
                        ReportDataSource rptAdvanceSummary = new ReportDataSource("CustomerAdvanceSummary",crbl.GetCustomerAdvanceSummary(Convert.ToInt32(BranchId),txtStartDate.Text,txtEndDate.Text));
                        ReportDataSource UserData = new ReportDataSource("UserName", crbl.GetUserName(Convert.ToInt32(UserId)));

                        ReportViewer15.LocalReport.DataSources.Add(rptdatasource);
                        ReportViewer15.LocalReport.DataSources.Add(rptdatasource1);
                        ReportViewer15.LocalReport.DataSources.Add(rptdatasource2);
                        ReportViewer15.LocalReport.DataSources.Add(rptdatasource3);
                        ReportViewer15.LocalReport.DataSources.Add(rptdatasource4);
                        ReportViewer15.LocalReport.DataSources.Add(rptdatasource5);
                        ReportViewer15.LocalReport.DataSources.Add(rptdatasource6);
                        ReportViewer15.LocalReport.DataSources.Add(rptAdvanceSummary);
                        ReportViewer15.LocalReport.DataSources.Add(UserData);

                        // Create and set report parameters
                        ReportParameter[] reportParameters = new ReportParameter[]
                        {
    new ReportParameter("ReportStartDate", txtStartDate.Text),
    new ReportParameter("ReportEndDate", txtEndDate.Text)
                        };
                        ReportViewer15.LocalReport.SetParameters(reportParameters);


                        // Refresh the report
                        ReportViewer15.LocalReport.Refresh();
                        
                        // Disable export and print controls for security
                        ReportViewer15.ShowExportControls = false;
                        ReportViewer15.ShowPrintButton = false;

                        // Show WhatsApp button after report is generated
                        whatsappSection.Style["display"] = "block";

                    }
                    else
                    {
                        lblBranchErr.Text = "Please Select Branch";
                        return;
                    }
                }
                else
                {
                    lblenddatemsg.Text = "Please Select Correct Date";
                    return;
                }
            }
            else
            {
                lblenddatemsg.Text = "Please Select Correct Date";
                return;
            }

        }

        private byte[] GenerateReportAsPDF()
        {
            try
            {
                // #region agent log (H2) - PDF render entry
                WriteDbg("H2", "DailyClosingReport.aspx.cs:GenerateReportAsPDF", "enter", new { hasLocalReport = (ReportViewer15.LocalReport != null), reportPath = SafePath(ReportViewer15?.LocalReport?.ReportPath) });
                // #endregion

                if (ReportViewer15.LocalReport == null)
                {
                    throw new Exception("Report is not initialized. Please generate the report first.");
                }

                Warning[] warnings;
                string[] streams;
                string mimeType;
                string encoding;
                string fileNameExtension;

                byte[] pdfBytes = ReportViewer15.LocalReport.Render(
                    "PDF",
                    null,
                    out mimeType,
                    out encoding,
                    out fileNameExtension,
                    out streams,
                    out warnings
                );

                // #region agent log (H2) - PDF render exit
                WriteDbg("H2", "DailyClosingReport.aspx.cs:GenerateReportAsPDF", "exit", new { mimeType, fileNameExtension, byteLen = (pdfBytes == null ? 0 : pdfBytes.Length), warnings = (warnings == null ? 0 : warnings.Length) });
                // #endregion

                return pdfBytes;
            }
            catch (Exception ex)
            {
                // #region agent log (H2) - PDF render error
                WriteDbg("H2", "DailyClosingReport.aspx.cs:GenerateReportAsPDF", "exception", new { exType = ex.GetType().FullName, exMsg = ex.Message });
                // #endregion
                throw new Exception($"Error exporting report to PDF: {ex.Message}", ex);
            }
        }

   private void SendApiFailureEmail(string phoneNumber, string responseStatus, string responseBody)
        {
            try
            {
                DataTable emailTable = insertproduct.GetAllEmails();  // Get all registered emails
                List<string> emailList = new List<string>();

                foreach (DataRow row in emailTable.Rows)
                {
                    emailList.Add(row["Email"].ToString());
                }

                using (var smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential("noreply@50shadesforu.com", "jumz zzow fdqh eibz");
                    smtp.EnableSsl = true;

                    var mail = new MailMessage
                    {
                        From = new MailAddress("noreply@50shadesforu.com"),
                        Subject = "WhatsApp API Issue - The Glam Loft",
                        Body = $"Please check WhatsApp API.\n\n" +
                               $"Phone: {phoneNumber}\n" +
                               $"Response: {responseStatus} - {responseBody}\n\n" +
                               $"Date: {DateTime.Now}"
                    };

                    foreach (var email in emailList)
                    {
                        mail.To.Add(email);
                    }

                    smtp.Send(mail);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("❌ Failed to send API failure email: " + ex.Message);
            }
        }

        protected async void btnSendToWhatsApp_Click(object sender, EventArgs e)
        {
            lblWhatsAppStatus.Text = "";
            lblWhatsAppStatus.CssClass = "";
            
            try
            {
                Debug.WriteLine("btnSendToWhatsApp_Click entered");
                // #region agent log (H1) - Send click entry
                WriteDbg("H1", "DailyClosingReport.aspx.cs:btnSendToWhatsApp_Click", "enter", new { hasLocalReport = (ReportViewer15.LocalReport != null), reportPath = SafePath(ReportViewer15?.LocalReport?.ReportPath) });
                // #endregion

                // Step 1: Validate report is generated
                if (ReportViewer15.LocalReport == null || string.IsNullOrEmpty(ReportViewer15.LocalReport.ReportPath))
                {
                    lblWhatsAppStatus.Text = "Please generate the report first by clicking Search.";
                    lblWhatsAppStatus.CssClass = "error-message";
                    return;
                }
                
                // Step 2: Get phone numbers from SP (hardcoded list)
                DataTable dtPhones = crbl.GetPhoneForClosingReportSharing();

                // #region agent log (H3) - SP results
                WriteDbg("H3", "DailyClosingReport.aspx.cs:btnSendToWhatsApp_Click", "sp_result", new { rows = (dtPhones == null ? -1 : dtPhones.Rows.Count), cols = (dtPhones == null ? -1 : dtPhones.Columns.Count) });
                // #endregion
                
                if (dtPhones == null || dtPhones.Rows.Count == 0)
                {
                    lblWhatsAppStatus.Text = "No phone numbers found for report sharing.";
                    lblWhatsAppStatus.CssClass = "error-message";
                    return;
                }
                
                // Step 3: Generate PDF
                byte[] pdfBytes = GenerateReportAsPDF();
                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    lblWhatsAppStatus.Text = "Error generating PDF report.";
                    lblWhatsAppStatus.CssClass = "error-message";
                    return;
                }
                
                // Create filename: TheGlamLoft_branch_date_closing.pdf
                string branchName = ddlbranch.SelectedItem.Text;
                // Clean branch name for filename (remove spaces and special characters)
                branchName = branchName.Replace(" ", "_").Replace("/", "_").Replace("\\", "_").Replace(":", "_").Replace("*", "_").Replace("?", "_").Replace("\"", "_").Replace("<", "_").Replace(">", "_").Replace("|", "_");
                
                string dateEnd = txtEndDate.Text.Replace("/", "-");
                string dateStart = txtStartDate.Text.Replace("/", "-");
                string fileName = $"TheGlamLoft_{branchName}_{dateStart}_to_{dateEnd}_closing.pdf";

                string generatedTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                string caption = $"Daily Closing Report\nFrom: {txtStartDate.Text}\nTo: {txtEndDate.Text}\nBranch: {ddlbranch.SelectedItem.Text}\nGenerated Time: {generatedTime}";

                // #region agent log (H2) - Ready to send
                WriteDbg("H2", "DailyClosingReport.aspx.cs:btnSendToWhatsApp_Click", "pdf_ready", new { pdfLen = pdfBytes.Length, fileName, captionLen = (caption == null ? 0 : caption.Length) });
                // #endregion
                
                // Step 5: Send to all phone numbers from SP
                int successCount = 0;
                int failureCount = 0;
                List<string> failedNumbers = new List<string>();
                
                foreach (DataRow row in dtPhones.Rows)
                {
                    try
                    {
                        string phoneNumber = row["PhoneNo"].ToString();
                        
                        if (string.IsNullOrEmpty(phoneNumber))
                        {
                            failureCount++;
                            failedNumbers.Add("EmptyNumber");
                            continue;
                        }
                        
                        // Step 6: Call WhatsApp API
                        bool sent = await SendPDFViaWhatsApp(phoneNumber, pdfBytes, fileName, caption);
                        
                        if (sent)
                        {
                            successCount++;
                        }
                        else
                        {
                            failureCount++;
                            failedNumbers.Add(phoneNumber);
                            

                            // show EXACT API response once (so user can copy/share)
                            var exactErr = GetAndClearLastWaApiError();
                            if (!string.IsNullOrEmpty(exactErr) && string.IsNullOrEmpty(lblWhatsAppStatus.Text))
                            {
                                lblWhatsAppStatus.Text = exactErr;
                                lblWhatsAppStatus.CssClass = "error-message";
                            }
                        }
                        
                        // Small delay to avoid rate limiting
                        await Task.Delay(500);
                    }
                    catch (Exception ex)
                    {
                        failureCount++;
                        failedNumbers.Add($"{row["PhoneNo"]} ({ex.Message})");
                        System.Diagnostics.Debug.WriteLine($"Error sending to number: {ex.Message}");
                    }
                }
                
                // Step 7: Show result message
                if (successCount > 0 && failureCount == 0)
                {
                    lblWhatsAppStatus.Text = $"Report sent successfully ";
                    lblWhatsAppStatus.CssClass = "text-success";
                }
                else if (successCount > 0 && failureCount > 0)
                {
                    lblWhatsAppStatus.Text = $"Report sent to {successCount} number(s). Failed: {failureCount} number(s).";
                    lblWhatsAppStatus.CssClass = "text-warning";
                    if (failedNumbers.Count > 0)
                    {
                        lblWhatsAppStatus.Text += " Failed: " + string.Join(", ", failedNumbers.Take(5));
                        if (failedNumbers.Count > 5)
                        {
                            lblWhatsAppStatus.Text += $" and {failedNumbers.Count - 5} more.";
                        }
                    }
                }
                else
                {
                    lblWhatsAppStatus.Text = $"Failed to send report to all numbers.";
                    lblWhatsAppStatus.CssClass = "error-message";
                }
            }
            catch (Exception ex)
            {
                // #region agent log (H1) - Send click outer exception
                WriteDbg("H1", "DailyClosingReport.aspx.cs:btnSendToWhatsApp_Click", "exception", new { exType = ex.GetType().FullName, exMsg = ex.Message });
                // #endregion
                lblWhatsAppStatus.Text = $"Error: {ex.Message}";
                lblWhatsAppStatus.CssClass = "error-message";
                System.Diagnostics.Debug.WriteLine($"Error in btnSendToWhatsApp_Click: {ex.Message}");
            }
        }

        public class WhatsAppApiResponse
        {
            public bool success { get; set; }
            public string message { get; set; }
        }

        private async Task<bool> SendPDFViaWhatsApp(string phoneNumber, byte[] pdfBytes, string fileName, string caption)
        {
            HttpResponseMessage response = null;
            string responseBody = null;

            try
            {
                using (var client = new HttpClient())
                {
                    string formattedPhone = FormatPhoneNumber(phoneNumber);

                    WriteDbg("H4", "DailyClosingReport.aspx.cs:SendPDFViaWhatsApp", "before_http",
                        new
                        {
                            to = MaskPhone(phoneNumber),
                            formatted = MaskPhone(formattedPhone),
                            pdfLen = (pdfBytes == null ? 0 : pdfBytes.Length),
                            fileName
                        });

                    var formData = new MultipartFormDataContent();

                    var fileContent = new ByteArrayContent(pdfBytes);
                    fileContent.Headers.ContentType =
                        new System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf");

                    formData.Add(fileContent, "file", fileName);
                    formData.Add(new StringContent(formattedPhone), "number");
                    formData.Add(new StringContent(caption ?? ""), "caption");

                    string apiUrl =
                        "https://bull-organic-quickly.ngrok-free.app/sessions/glam-loft/send-media";

                    response = await client.PostAsync(apiUrl, formData);
                    responseBody = await response.Content.ReadAsStringAsync();

                    WriteDbg("H4", "DailyClosingReport.aspx.cs:SendPDFViaWhatsApp", "after_http",
                        new
                        {
                            to = MaskPhone(phoneNumber),
                            status = (int)response.StatusCode,
                            ok = response.IsSuccessStatusCode,
                            bodyLen = (responseBody == null ? 0 : responseBody.Length)
                    
                        });

                    Debug.WriteLine("Response :" + response);
                    Debug.WriteLine("Response Body :" + responseBody);
                    var apiResult = Newtonsoft.Json.JsonConvert
                                                  .DeserializeObject<WhatsAppApiResponse>(responseBody);

                    WriteDbg("H4", "DailyClosingReport.aspx.cs:SendPDFViaWhatsApp", "after_http",
                        new
                        {
                            to = MaskPhone(phoneNumber),
                            status = (int)response.StatusCode,
                            apiSuccess = apiResult?.success,
                            apiMessage = apiResult?.message
                        });

                    if (apiResult != null && apiResult.success)
                    {
                        Debug.WriteLine($"✅ WhatsApp report sent successfully to {phoneNumber}");
                        return true;
                    }

                    SaveLastWaApiErrorExact((int)response.StatusCode, responseBody);
                    AppendRawApiErrorToWorkspaceLog((int)response.StatusCode, responseBody);
                    SendApiFailureEmail(phoneNumber, response.StatusCode.ToString(), responseBody);

                    return false;
                }
            }
            catch (Exception ex)
            {
                SendApiFailureEmail(phoneNumber, response?.StatusCode.ToString(), responseBody);

                WriteDbg("H4", "DailyClosingReport.aspx.cs:SendPDFViaWhatsApp", "exception",
                    new
                    {
                        to = MaskPhone(phoneNumber),
                        exType = ex.GetType().FullName,
                        exMsg = ex.Message
                    });

                Debug.WriteLine($"❌ Error sending WhatsApp: {ex}");
                return false;
            }
        }

        private static void SaveLastWaApiErrorExact(int statusCode, string responseBody)
        {
            try
            {
                var ctx = HttpContext.Current;
                if (ctx == null) return;
                ctx.Items["LastWaApiErrorExact"] = $"API ERROR {statusCode}: {responseBody}";
            }
            catch { }
        }

        private static string GetAndClearLastWaApiError()
        {
            try
            {
                var ctx = HttpContext.Current;
                if (ctx == null) return "";
                var val = ctx.Items["LastWaApiErrorExact"] as string;
                ctx.Items.Remove("LastWaApiErrorExact");
                return val ?? "";
            }
            catch { return ""; }
        }

        private static void AppendRawApiErrorToWorkspaceLog(int statusCode, string responseBody)
        {
            try
            {
                var ts = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                var line = $"[{ts}] STATUS={statusCode} BODY={responseBody}";
                TryAppend(@"d:\OfficeWork\CSharp\theglamloft\wa_send_media_api_error.log", line + Environment.NewLine + Environment.NewLine);
            }
            catch { }
        }

        private string FormatPhoneNumber(string phoneNumber)
        {
            // Remove spaces, dashes, parentheses
            string cleaned = phoneNumber.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
            
            // If doesn't start with country code, add default (e.g., 92 for Pakistan)
            if (!cleaned.StartsWith("92") && cleaned.Length == 10)
            {
                cleaned = "92" + cleaned;
            }
            
            return cleaned;
        }

        private static string MaskPhone(string phone)
        {
            if (string.IsNullOrEmpty(phone)) return "";
            var p = phone.Trim();
            var last4 = p.Length >= 4 ? p.Substring(p.Length - 4) : p;
            return $"***{last4}";
        }

        private static string SafePath(string path)
        {
            if (string.IsNullOrEmpty(path)) return "";
            // avoid leaking server file system structure; only keep filename
            try { return Path.GetFileName(path); } catch { return ""; }
        }

        private static void WriteDbg(string hypothesisId, string location, string message, object data)
        {
            try
            {
                // Minimal JSON writer (no external deps) for debug-mode evidence only.
                var ts = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
                var json = "{\"sessionId\":\"debug-session\"" +
                           ",\"runId\":\"run3\"" +
                           ",\"hypothesisId\":\"" + Esc(hypothesisId) + "\"" +
                           ",\"location\":\"" + Esc(location) + "\"" +
                           ",\"message\":\"" + Esc(message) + "\"" +
                           ",\"data\":\"" + Esc(DataToString(data)) + "\"" +
                           ",\"timestamp\":" + ts.ToString() +
                           "}";

                // Primary log path (requested by harness; may fail under IIS permissions)
                TryAppend(@"d:\OfficeWork\CSharp\theglamloft\.cursor\debug.log", json + Environment.NewLine);

                // Fallback: write under web root App_Data (typically writable)
                try
                {
                    var appPath = HttpRuntime.AppDomainAppPath; // requires System.Web
                    if (!string.IsNullOrEmpty(appPath))
                    {
                        var fallback = Path.Combine(appPath, "App_Data", "cursor_debug.log");
                        TryAppend(fallback, json + Environment.NewLine);
                    }
                }
                catch { }
            }
            catch
            {
                // never crash app due to debug logging
            }
        }

        private static void TryAppend(string path, string content)
        {
            try
            {
                var dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }
                File.AppendAllText(path, content);
            }
            catch
            {
                // swallow - logging must never crash runtime
            }
        }

        private static string DataToString(object data)
        {
            if (data == null) return "";
            try { return data.ToString(); } catch { return ""; }
        }

        private static string Esc(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", "\\r").Replace("\n", "\\n");
        }

    }

}