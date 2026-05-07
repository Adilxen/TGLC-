using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using MiddleLayer;
namespace Salon_Portal
{
    public partial class AfterSaleInvoice1 : System.Web.UI.Page
    {
        AftersaleInvoiceBL afersaleinvoicebl = new AftersaleInvoiceBL();
        private readonly ExecutiveCustomerBL execbl = new ExecutiveCustomerBL();
        private string source;
        private int serviceid;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Source"]!= null)
            {
                source = Session["Source"].ToString();
            }
            //serviceid = Convert.ToInt32(Session["ServiceId"].ToString());
            if (!Page.IsPostBack)
            {
                // Prefer explicit service id (querystring > session)
                int qsId = 0;
                int.TryParse(Convert.ToString(Request.QueryString["ServiceId"]), out qsId);
                int sessionServiceId = 0;
                int.TryParse(Convert.ToString(Session["ServiceId"]), out sessionServiceId);
                int resolvedServiceId = qsId > 0 ? qsId : sessionServiceId;

                if (resolvedServiceId > 0)
                {
                    serviceid = resolvedServiceId;
                    string reportPath = Server.MapPath("~/Reports/Invoice.rdlc");
                    ReportViewer11.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                    ReportViewer11.LocalReport.ReportPath = reportPath;
                    ReportViewer11.LocalReport.DataSources.Clear();
                    DataTable saleInvoice = afersaleinvoicebl.GetInvoiceFromSale(serviceid);
                    NormalizeSaleNumberForReport(saleInvoice);
                    EnrichSaleDateForReport(saleInvoice, serviceid);
                    NormalizeInvoiceFinancialsForReport(saleInvoice);
                    ReportDataSource rptdatasource = new ReportDataSource("AfterSaleInvoice", saleInvoice);
                    ReportViewer11.LocalReport.DataSources.Add(rptdatasource);
                    ReportViewer11.LocalReport.Refresh();
                    TrySendAfterSaleInvoicePdfOnce(serviceid, saleInvoice);
                }
                else
                {
                    string reportPath = Server.MapPath("~/Reports/Invoice.rdlc");
                    ReportViewer11.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                    ReportViewer11.LocalReport.ReportPath = reportPath;
                    ReportViewer11.LocalReport.DataSources.Clear();
                    DataTable genericInvoice = afersaleinvoicebl.GetInvoice();
                    EnrichSaleDateForReport(genericInvoice, 0);
                    NormalizeInvoiceFinancialsForReport(genericInvoice);
                    ReportDataSource rptdatasource = new ReportDataSource("AfterSaleInvoice", genericInvoice);
                    ReportViewer11.LocalReport.DataSources.Add(rptdatasource);
                    ReportViewer11.LocalReport.Refresh();
                }
                Session.Remove("Source");
                Session.Remove("fromdb");
                Session.Remove("service");
            }
        }

        private void TrySendAfterSaleInvoicePdfOnce(int serviceId, DataTable saleInvoice)
        {
            try
            {
                if (serviceId <= 0 || saleInvoice == null || saleInvoice.Rows.Count == 0)
                {
                    return;
                }

                // Send only when sale creation explicitly armed this invoice open.
                // Viewing invoice later (e.g., ServiceSaleViewForm) must not resend to customer.
                if (!ConsumeInvoiceSendTriggerForService(serviceId))
                {
                    return;
                }

                string sentKey = "AfterSaleInvoiceSentServiceId";
                int alreadySentForServiceId;
                if (int.TryParse(Convert.ToString(Session[sentKey]), out alreadySentForServiceId) && alreadySentForServiceId == serviceId)
                {
                    return;
                }

                // Important: prefer customer mobile columns first. `Phone_No` in invoice dataset
                // can be branch/contact phone, which causes PDF to be sent to wrong number.
                string customerPhone = GetFirstExistingColumnValue(
                    saleInvoice.Rows[0],
                    "Mobile_No",
                    "Customer_Phone",
                    "CustomerPhoneNo",
                    "Phone",
                    "Phone_No");
                if (string.IsNullOrWhiteSpace(customerPhone))
                {
                    return;
                }

                string customerName = GetFirstExistingColumnValue(saleInvoice.Rows[0], "Customer_Name", "Name");
                byte[] pdfBytes = RenderInvoicePdf(saleInvoice);
                if (pdfBytes == null || pdfBytes.Length == 0)
                {
                    return;
                }

                string caption =
                    "The Glam Loft Salon & Spa\n" +
                    $"Dear {(string.IsNullOrWhiteSpace(customerName) ? "Customer" : customerName.Trim())} Your Invoice is Ready\n" +
                    "Thanks For Choosing us.";

                bool sent = SendInvoicePdfViaWhatsApp(customerPhone, pdfBytes, $"invoice-{serviceId}.pdf", caption);
                if (sent)
                {
                    Session[sentKey] = serviceId;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("After-sale invoice WhatsApp send failed: " + ex);
            }
        }

        private bool ConsumeInvoiceSendTriggerForService(int serviceId)
        {
            int armedServiceId = 0;
            int.TryParse(Convert.ToString(Session["InvoiceSendTriggerServiceId"]), out armedServiceId);
            if (armedServiceId <= 0 || armedServiceId != serviceId)
            {
                return false;
            }

            Session.Remove("InvoiceSendTriggerServiceId");
            return true;
        }

        private byte[] RenderInvoicePdf(DataTable saleInvoice)
        {
            LocalReport report = new LocalReport
            {
                ReportPath = Server.MapPath("~/Reports/Invoice.rdlc")
            };
            report.DataSources.Clear();
            report.DataSources.Add(new ReportDataSource("AfterSaleInvoice", saleInvoice));

            Warning[] warnings;
            string[] streamIds;
            string mimeType;
            string encoding;
            string fileExtension;

            return report.Render("PDF", null, out mimeType, out encoding, out fileExtension, out streamIds, out warnings);
        }

        private bool SendInvoicePdfViaWhatsApp(string phoneNumber, byte[] pdfBytes, string fileName, string caption)
        {
            using (var client = new HttpClient())
            {
                string formattedPhone = FormatPhoneNumber(phoneNumber);
                if (string.IsNullOrWhiteSpace(formattedPhone))
                {
                    return false;
                }

                var formData = new MultipartFormDataContent();
                var fileContent = new ByteArrayContent(pdfBytes);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                formData.Add(fileContent, "file", fileName);
                formData.Add(new StringContent(formattedPhone), "number");
                formData.Add(new StringContent(caption ?? string.Empty, Encoding.UTF8), "caption");

                HttpResponseMessage response = client.PostAsync(GetWhatsAppSendMediaUrl(), formData).GetAwaiter().GetResult();
                string responseBody = response.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                Debug.WriteLine("After-sale invoice media payload sent to: " + formattedPhone);

                if (!response.IsSuccessStatusCode)
                {
                    Debug.WriteLine("After-sale invoice WhatsApp send failed: " + responseBody);
                    return false;
                }

                Debug.WriteLine("After-sale invoice WhatsApp sent successfully: " + responseBody);
                return true;
            }
        }

        private static string GetFirstExistingColumnValue(DataRow row, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
            {
                if (row.Table.Columns.Contains(columnName))
                {
                    return Convert.ToString(row[columnName]);
                }
            }
            return string.Empty;
        }

        private static void NormalizeSaleNumberForReport(DataTable saleInvoice)
        {
            if (saleInvoice == null || saleInvoice.Rows.Count == 0)
            {
                return;
            }

            if (!saleInvoice.Columns.Contains("Sale") || !saleInvoice.Columns.Contains("Service_No"))
            {
                return;
            }

            foreach (DataRow row in saleInvoice.Rows)
            {
                string serviceNo = Convert.ToString(row["Service_No"]);
                if (!string.IsNullOrWhiteSpace(serviceNo))
                {
                    row["Sale"] = serviceNo;
                }
            }
        }

        private static void NormalizeInvoiceFinancialsForReport(DataTable saleInvoice)
        {
            if (saleInvoice == null || saleInvoice.Rows.Count == 0)
            {
                return;
            }

            if (!saleInvoice.Columns.Contains("Discount"))
            {
                return;
            }

            decimal grossTotal = 0m;
            foreach (DataRow row in saleInvoice.Rows)
            {
                grossTotal += ParseDecimalFromRow(row, "Total");
            }

            DataRow firstRow = saleInvoice.Rows[0];
            decimal discountAmount = ParseDecimalFromRow(firstRow, "Discount");

            // Fallback: in some invoice snapshots Discount is persisted as 0,
            // while Total_Amount already represents amount after discount.
            if (discountAmount <= 0m && saleInvoice.Columns.Contains("Total_Amount"))
            {
                decimal amountAfterDiscount = ParseDecimalFromRow(firstRow, "Total_Amount");
                if (grossTotal > 0m && amountAfterDiscount > 0m && grossTotal >= amountAfterDiscount)
                {
                    discountAmount = grossTotal - amountAfterDiscount;
                }
            }

            if (discountAmount < 0m)
            {
                discountAmount = 0m;
            }

            foreach (DataRow row in saleInvoice.Rows)
            {
                row["Discount"] = discountAmount;
            }
        }

        private void EnrichSaleDateForReport(DataTable saleInvoice, int serviceId)
        {
            if (saleInvoice == null)
            {
                return;
            }

            if (!saleInvoice.Columns.Contains("Sale_Date"))
            {
                saleInvoice.Columns.Add("Sale_Date", typeof(DateTime));
            }

            if (saleInvoice.Rows.Count == 0)
            {
                return;
            }

            DateTime saleDate = DateTime.MinValue;
            if (serviceId > 0)
            {
                try
                {
                    DataTable head = execbl.GetInvoiceMasterSnapshot(serviceId);
                    if (head != null && head.Rows.Count > 0 && head.Columns.Contains("Sale_Date") && head.Rows[0]["Sale_Date"] != DBNull.Value)
                    {
                        saleDate = Convert.ToDateTime(head.Rows[0]["Sale_Date"], CultureInfo.InvariantCulture);
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("EnrichSaleDateForReport failed: " + ex);
                }
            }

            if (saleDate == DateTime.MinValue)
            {
                return;
            }

            foreach (DataRow row in saleInvoice.Rows)
            {
                row["Sale_Date"] = saleDate;
            }
        }

        private static decimal ParseDecimalFromRow(DataRow row, params string[] columnNames)
        {
            foreach (string columnName in columnNames)
            {
                if (!row.Table.Columns.Contains(columnName))
                {
                    continue;
                }

                decimal parsed;
                if (decimal.TryParse(Convert.ToString(row[columnName]), out parsed))
                {
                    return parsed;
                }
            }
            return 0m;
        }

        private static string FormatPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
            {
                return string.Empty;
            }

            string cleaned = phoneNumber.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
            if (cleaned.StartsWith("+", StringComparison.Ordinal))
            {
                cleaned = cleaned.Substring(1);
            }

            return cleaned;
        }

        private string GetWhatsAppSendMediaUrl()
        {
            string configuredUrl = ConfigurationManager.AppSettings["WhatsAppSendMediaUrl"];
            if (!string.IsNullOrWhiteSpace(configuredUrl))
            {
                return configuredUrl.Trim();
            }
            return "https://bull-organic-quickly.ngrok-free.app/sessions/glam-loft/send-media";
        }
    }
}
