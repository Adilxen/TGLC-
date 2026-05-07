using DataAccessLayer;
using MiddleLayer;
using Microsoft.Reporting.WebForms;
using Newtonsoft.Json;
using PusherServer;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Mail;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;



namespace Salon_Portal
{
    public partial class BookingForm : System.Web.UI.Page
    {
        BookingBL bookingbl = new BookingBL();
        ProductInsertBL insertproduct = new ProductInsertBL();
        AddServiceSaleBL servicesalebl = new AddServiceSaleBL();
        private readonly ExecutiveCustomerBL execbl = new ExecutiveCustomerBL();
        AftersaleInvoiceBL aftersaleinvoicebl = new AftersaleInvoiceBL();
        private string BranchId;
        private int userId;
        int branch;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];
                BranchId = (string)Session["UserBranch"];
                branch = ResolveBranchId();
            }

            // ✅ Always initialize DataTables (safe check inside)
            InitializeDataTable();

            if (!IsPostBack)
            {
                txtphone.Text = "+92";
                // --- Set default current Date & Time ---
                // --- Always use Pakistan Standard Time ---
                TimeZoneInfo pkZone = TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time");
                DateTime pkTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, pkZone);

                dtBookingDate.Text = pkTime.ToString("yyyy-MM-dd"); // for <input type="date">
                txtTime.Text = pkTime.ToString("HH:mm");            // for <input type="time">


                GetService();
                GetDeal();

                DataTable dt = servicesalebl.GetCustomerName(GetCurrentBranchId());
                BindCustomerLookupGrid(dt);

                GetPaymentMethod();

                // Remove last four items if needed
                while (ddlPaymentMethod.Items.Count > 4)
                {
                    ddlPaymentMethod.Items.RemoveAt(ddlPaymentMethod.Items.Count - 1);
                }

                // Load Customer Source dropdown
                GetCustomerSource();
            }
            else
            {
                RebindGridViewsFromSession();

                // Hard fallback: even if Search click event is skipped, run lookup search
                // whenever lookup text is present in the postback payload.
                NameValueCollection form = Request?.Form;
                string eventTarget = (form == null ? string.Empty : (form["__EVENTTARGET"] ?? string.Empty)).Trim();
                bool isPhonePostback = string.Equals(eventTarget, txtphone.UniqueID, StringComparison.OrdinalIgnoreCase);

                string lookupTerm = (txtSearch.Text ?? string.Empty).Trim();
                if (string.IsNullOrEmpty(lookupTerm) && form != null)
                {
                    lookupTerm = (form[txtSearch.UniqueID] ?? form[txtSearch.ClientID] ?? string.Empty).Trim();
                }

                if (!isPhonePostback && !string.IsNullOrWhiteSpace(lookupTerm))
                {
                    ExecuteLookupSearch(lookupTerm);
                }
            }

            ApplyPaymentSectionVisibility();
        }

        // =====================================================
        // 🔹 EXECUTIVE CUSTOMER (Booking)
        // =====================================================

        private void ClearExecutiveBookingState()
        {
            hdnExecCustomerId.Value = string.Empty;
            hdnExecQrId.Value = string.Empty;
            hdnExecMonthlyPercent.Value = string.Empty;
            hdnExecRegularPercent.Value = string.Empty;
            hdnExecMonthlyEligible.Value = string.Empty;
            hdnExecQrPlain.Value = string.Empty;
            hdnExecDiscountActive.Value = string.Empty;

            pnlExecutiveSummary.Visible = false;
            pnlExecutiveDiscountPayment.Visible = false;

            if (lnkExecOpenHistory != null)
                lnkExecOpenHistory.Visible = false;

            if (lblExecHistoryEmpty != null)
            {
                lblExecHistoryEmpty.Visible = false;
                lblExecHistoryEmpty.Text = "No invoices in the last 12 months.";
            }

            if (grdExecHistory != null)
            {
                grdExecHistory.DataSource = null;
                grdExecHistory.DataBind();
            }

            if (lblExecInvDetailSummary != null)
                lblExecInvDetailSummary.Text = string.Empty;

            if (grdExecInvoiceDetail != null)
            {
                grdExecInvoiceDetail.DataSource = null;
                grdExecInvoiceDetail.DataBind();
            }

            if (lblExecQrMsg != null)
            {
                lblExecQrMsg.Visible = false;
                lblExecQrMsg.Text = string.Empty;
            }

            if (lblExecDiscountMsg != null)
            {
                lblExecDiscountMsg.Visible = false;
                lblExecDiscountMsg.Text = string.Empty;
            }

            if (ddlExecDiscountType != null)
                ddlExecDiscountType.SelectedValue = string.Empty;

            if (txtDiscount != null)
                txtDiscount.Enabled = true;
        }

        private bool IsMonthlyEligibleFromHidden()
        {
            string s = (hdnExecMonthlyEligible.Value ?? string.Empty).Trim();
            bool b;
            if (bool.TryParse(s, out b))
                return b;
            if (s == "1")
                return true;
            if (s == "0")
                return false;
            return false;
        }

        /// <summary>
        /// Re-check monthly eligibility from DB at save-time so stale page state cannot apply monthly more than once.
        /// </summary>
        private bool ValidateExecutiveDiscountBeforeSave(DateTime bookingDate)
        {
            if (string.IsNullOrWhiteSpace(hdnExecCustomerId.Value))
                return true;

            string selectedType = ddlExecDiscountType.SelectedValue ?? string.Empty;
            if (string.IsNullOrWhiteSpace(selectedType))
            {
                lblExecDiscountMsg.Visible = true;
                lblExecDiscountMsg.Text = "Please select Monthly or Regular executive discount.";
                return false;
            }

            if (!string.Equals(selectedType, "Monthly", StringComparison.OrdinalIgnoreCase))
                return true;

            string qrPlain = (hdnExecQrPlain.Value ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(qrPlain))
            {
                lblExecDiscountMsg.Visible = true;
                lblExecDiscountMsg.Text = "Executive QR context is missing. Please scan executive card again.";
                return false;
            }

            int branchId = ResolveBranchId();
            DataTable dt = execbl.GetExecutiveByQr(qrPlain, branchId, bookingDate);
            if (dt == null || dt.Rows.Count == 0)
            {
                lblExecDiscountMsg.Visible = true;
                lblExecDiscountMsg.Text = "Executive card not found / not assigned. Please scan again.";
                return false;
            }

            bool monthlyEligible = dt.Rows[0]["IsMonthlyEligible"] == DBNull.Value
                ? true
                : Convert.ToBoolean(dt.Rows[0]["IsMonthlyEligible"]);

            hdnExecMonthlyEligible.Value = monthlyEligible ? "1" : "0";
            if (!monthlyEligible)
            {
                ddlExecDiscountType.SelectedValue = "Regular";
                lblExecDiscountMsg.Visible = true;
                lblExecDiscountMsg.Text = "Monthly discount already used for this calendar month. Switched to Regular.";
                ddlExecDiscountType_SelectedIndexChanged(ddlExecDiscountType, EventArgs.Empty);
                return false;
            }

            return true;
        }

        /// <summary>Normalizes customer mobile to +92 followed by 10 digits for the booking phone field.</summary>
        private static string NormalizeExecutiveMobileForBooking(string mobile)
        {
            if (string.IsNullOrWhiteSpace(mobile))
                return string.Empty;

            string d = Regex.Replace(mobile.Trim(), @"\s+", "");
            if (Regex.IsMatch(d, @"^\+92\d{10}$"))
                return d;
            if (Regex.IsMatch(d, @"^0092\d{10}$"))
                return "+" + d.Substring(2);
            if (Regex.IsMatch(d, @"^92\d{10}$"))
                return "+" + d;
            if (Regex.IsMatch(d, @"^0\d{10}$"))
                return "+92" + d.Substring(1);

            string digits = Regex.Replace(d, @"\D", "");
            if (digits.Length == 12 && digits.StartsWith("92", StringComparison.Ordinal))
                return "+" + digits;
            if (digits.Length == 10 && digits[0] == '3')
                return "+92" + digits;

            return d;
        }

        private static string MaskExecutiveQrForDisplay(string qrPlain)
        {
            string s = (qrPlain ?? string.Empty).Trim();
            if (s.Length <= 8)
                return s;
            return s.Substring(0, 4) + new string('*', s.Length - 8) + s.Substring(s.Length - 4, 4);
        }

        protected void txtExecQr_TextChanged(object sender, EventArgs e)
        {
            string raw = (txtExecQr.Text ?? string.Empty).Trim();
            string qrPlain = raw.Contains("*") && !string.IsNullOrWhiteSpace(hdnExecQrPlain.Value)
                ? hdnExecQrPlain.Value.Trim()
                : raw;
            bool hadExecutiveContext = !string.IsNullOrWhiteSpace(hdnExecCustomerId.Value);
            ClearExecutiveBookingState();

            if (string.IsNullOrWhiteSpace(qrPlain))
            {
                if (hadExecutiveContext)
                {
                    txtphone.Text = "+92";
                    txtCustomerName.Text = "";
                    txtphone.Enabled = true;
                    txtCustomerName.Enabled = true;
                }
                ApplyPaymentSectionVisibility();
                return;
            }

            int branchId = ResolveBranchId();
            DataTable dt = execbl.GetExecutiveByQr(qrPlain, branchId, DateTime.UtcNow);
            if (dt == null || dt.Rows.Count == 0)
            {
                lblExecQrMsg.Visible = true;
                lblExecQrMsg.Text = "Executive card not found / not assigned.";
                ApplyPaymentSectionVisibility();
                return;
            }

            DataRow r = dt.Rows[0];
            int customerId = Convert.ToInt32(r["Customer_Id"]);
            long qrId = Convert.ToInt64(r["QrId"]);
            string customerName = (Convert.ToString(r["Customer_Name"]) ?? string.Empty).Trim();
            string mobileRaw = Convert.ToString(r["Mobile_No"]);
            bool isMonthlyConfigured = r["MonthlyDiscountPercent"] != DBNull.Value;
            bool isRegularConfigured = r["RegularDiscountPercent"] != DBNull.Value;
            if (!isMonthlyConfigured && !isRegularConfigured)
            {
                lblExecQrMsg.Visible = true;
                lblExecQrMsg.Text = "Executive discount is not configured for this customer. Please configure discount policy first.";
                ApplyPaymentSectionVisibility();
                return;
            }
            string mobileNorm = NormalizeExecutiveMobileForBooking(mobileRaw);
            if (mobileNorm.Length != 13 || !mobileNorm.StartsWith("+92", StringComparison.Ordinal))
            {
                lblExecQrMsg.Visible = true;
                lblExecQrMsg.Text = "Executive profile phone is not in +92xxxxxxxxxx format; update customer mobile.";
                ApplyPaymentSectionVisibility();
                return;
            }

            hdnExecQrPlain.Value = qrPlain;
            txtExecQr.Text = MaskExecutiveQrForDisplay(qrPlain);

            FillFieldsFromCustomer(mobileNorm, customerName);
            decimal monthlyPercent = r["MonthlyDiscountPercent"] == DBNull.Value ? 0m : Convert.ToDecimal(r["MonthlyDiscountPercent"]);
            decimal regularPercent = r["RegularDiscountPercent"] == DBNull.Value ? 0m : Convert.ToDecimal(r["RegularDiscountPercent"]);
            bool monthlyEligible = r["IsMonthlyEligible"] == DBNull.Value ? true : Convert.ToBoolean(r["IsMonthlyEligible"]);

            hdnExecCustomerId.Value = customerId.ToString(CultureInfo.InvariantCulture);
            hdnExecQrId.Value = qrId.ToString(CultureInfo.InvariantCulture);
            hdnExecMonthlyPercent.Value = monthlyPercent.ToString(CultureInfo.InvariantCulture);
            hdnExecRegularPercent.Value = regularPercent.ToString(CultureInfo.InvariantCulture);
            hdnExecMonthlyEligible.Value = monthlyEligible ? "1" : "0";
            hdnExecDiscountActive.Value = "1";

            pnlExecutiveSummary.Visible = true;
            lblExecCustomerValue.Text = customerName + " (" + mobileNorm + ")";
            lblExecPercentPreview.Text = $"Monthly {monthlyPercent:0.##}% | Regular {regularPercent:0.##}%";

            BindExecutiveHistory(customerId, branchId);

            if (lnkExecOpenHistory != null)
                lnkExecOpenHistory.Visible = true;

            ApplyPaymentSectionVisibility();

            if (!monthlyEligible)
            {
                ddlExecDiscountType.SelectedValue = "Regular";
                lblExecDiscountMsg.Visible = true;
                lblExecDiscountMsg.Text = "Monthly already used for this calendar month. Regular is available.";
                ddlExecDiscountType_SelectedIndexChanged(ddlExecDiscountType, EventArgs.Empty);
            }
            else
            {
                ddlExecDiscountType.SelectedValue = string.Empty;
            }

            SyncLookupSelectionFromForm();
        }

        private void BindExecutiveHistory(int customerId, int branchId)
        {
            try
            {
                DataTable dt = execbl.GetExecutiveHistory12Months(customerId, branchId, DateTime.UtcNow);
                bool hasRows = dt != null && dt.Rows.Count > 0;
                if (lblExecHistoryEmpty != null)
                {
                    lblExecHistoryEmpty.Visible = !hasRows;
                    lblExecHistoryEmpty.Text = "No invoices in the last 12 months.";
                }

                grdExecHistory.DataSource = dt ?? new DataTable();
                grdExecHistory.DataBind();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Executive history bind failed (booking): " + ex);
                if (lblExecHistoryEmpty != null)
                {
                    lblExecHistoryEmpty.Visible = true;
                    lblExecHistoryEmpty.Text = "Unable to load invoice history.";
                }
                grdExecHistory.DataSource = new DataTable();
                grdExecHistory.DataBind();
            }
        }

        protected void lnkExecOpenHistory_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(hdnExecCustomerId.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int customerId) || customerId <= 0)
                return;

            int branchId = ResolveBranchId();
            BindExecutiveHistory(customerId, branchId);

            string key = "execHistOff_" + Guid.NewGuid().ToString("N");
            const string script = @"(function(){var el=document.getElementById('offcanvasExecHistory');if(!el||typeof bootstrap==='undefined')return;var o=bootstrap.Offcanvas.getOrCreateInstance(el);o.show();})();";
            ScriptManager.RegisterStartupScript(this, GetType(), key, script, true);
        }

        protected void grdExecHistory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!string.Equals(e.CommandName, "ViewInvoice", StringComparison.OrdinalIgnoreCase))
                return;

            if (!int.TryParse(Convert.ToString(e.CommandArgument, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out int serviceSaleId) || serviceSaleId <= 0)
                return;

            BindExecutiveInvoiceDetailModal(serviceSaleId);

            string key = "execInvModal_" + Guid.NewGuid().ToString("N");
            const string script = @"(function(){var el=document.getElementById('modalExecInvoiceDetail');if(!el||typeof bootstrap==='undefined')return;var m=bootstrap.Modal.getOrCreateInstance(el);m.show();})();";
            ScriptManager.RegisterStartupScript(this, GetType(), key, script, true);
        }

        private void BindExecutiveInvoiceDetailModal(int serviceSaleId)
        {
            if (lblExecInvDetailSummary != null)
                lblExecInvDetailSummary.Text = string.Empty;

            if (grdExecInvoiceDetail != null)
            {
                grdExecInvoiceDetail.DataSource = null;
                grdExecInvoiceDetail.DataBind();
            }

            try
            {
                DataTable head = execbl.GetInvoiceMasterSnapshot(serviceSaleId);
                if (head != null && head.Rows.Count > 0 && lblExecInvDetailSummary != null)
                {
                    DataRow hr = head.Rows[0];
                    string no = Convert.ToString(hr["Service_No"], CultureInfo.InvariantCulture);
                    DateTime saleDate = hr["Sale_Date"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(hr["Sale_Date"], CultureInfo.InvariantCulture);
                    string branchName = (Convert.ToString(hr["Branch_Name"], CultureInfo.InvariantCulture) ?? string.Empty).Trim();
                    decimal total = hr["Total_Amount"] == DBNull.Value ? 0m : Convert.ToDecimal(hr["Total_Amount"], CultureInfo.InvariantCulture);
                    decimal paid = hr["Receive_Amount"] == DBNull.Value ? 0m : Convert.ToDecimal(hr["Receive_Amount"], CultureInfo.InvariantCulture);
                    lblExecInvDetailSummary.Text = string.Format(CultureInfo.InvariantCulture,
                        "Invoice {0} · {1:yyyy-MM-dd} · {2} · Total Rs.{3:N0} · Received Rs.{4:N0}",
                        no,
                        saleDate,
                        string.IsNullOrEmpty(branchName) ? "—" : branchName,
                        total,
                        paid);
                }
                else if (lblExecInvDetailSummary != null)
                {
                    lblExecInvDetailSummary.Text = "Invoice header not found.";
                }

                DataTable lines = execbl.GetInvoiceDetail(serviceSaleId);
                if (grdExecInvoiceDetail != null)
                {
                    grdExecInvoiceDetail.DataSource = lines ?? new DataTable();
                    grdExecInvoiceDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Executive invoice detail (booking): " + ex);
                if (lblExecInvDetailSummary != null)
                    lblExecInvDetailSummary.Text = "Unable to load invoice lines.";
            }
        }

        protected void ddlExecDiscountType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(hdnExecCustomerId.Value))
                return;

            lblExecDiscountMsg.Visible = false;
            lblExecDiscountMsg.Text = string.Empty;

            string mode = ddlExecDiscountType.SelectedValue ?? string.Empty;
            if (string.IsNullOrWhiteSpace(mode))
            {
                txtDiscount.Text = string.Empty;
                txtDiscount_TextChanged(txtDiscount, EventArgs.Empty);
                return;
            }

            if (mode == "Monthly" && !IsMonthlyEligibleFromHidden())
            {
                ddlExecDiscountType.SelectedValue = "Regular";
                lblExecDiscountMsg.Visible = true;
                lblExecDiscountMsg.Text = "Monthly discount already used for this calendar month. Switched to Regular.";
                mode = "Regular";
            }

            string percStr = mode == "Monthly" ? hdnExecMonthlyPercent.Value : hdnExecRegularPercent.Value;
            if (!decimal.TryParse(percStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal perc))
                perc = 0m;

            txtDiscount.Text = $"{perc:0.##}%";
            txtDiscount_TextChanged(txtDiscount, EventArgs.Empty);
        }

        public void GetCustomerSource(int? existingSourceId = null)
        {
            try
            {
                DataTable dt = bookingbl.GetCustomerSource(existingSourceId);
                
                // Create "Please Select" option
                DataRow dr = dt.NewRow();
                dr["Source_Name"] = "Please Select";
                dr["Source_Id"] = "0";
                dt.Rows.InsertAt(dr, 0);

                ddlCustomerSource.DataSource = dt;
                ddlCustomerSource.DataTextField = "Source_Name";
                ddlCustomerSource.DataValueField = "Source_Id";
                ddlCustomerSource.DataBind();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error in GetCustomerSource: " + ex.Message);
                throw;
            }
        }

        private int GetCurrentBranchId()
        {
            if (branch > 0)
            {
                return branch;
            }

            branch = ResolveBranchId();
            return branch;
        }

        private int ResolveBranchId()
        {
            if (!string.IsNullOrWhiteSpace(BranchId) && int.TryParse(BranchId, out int parsedBranchId))
            {
                if (parsedBranchId > 0)
                {
                    return parsedBranchId;
                }

                // Super admin flow: use selected branch context.
                if (parsedBranchId == 0 && Session["SuperAdminBranch"] != null)
                {
                    if (int.TryParse(Convert.ToString(Session["SuperAdminBranch"]), out int superAdminBranchId) && superAdminBranchId > 0)
                    {
                        return superAdminBranchId;
                    }
                }
            }

            return 0;
        }

        private void BindCustomerLookupGrid(DataTable dt)
        {
            Session["BookingCustomerLookup"] = dt;
            grdCus.DataSource = dt;
            grdCus.DataBind();
            SyncLookupSelectionFromForm();
        }

        private void SyncLookupSelectionFromForm()
        {
            string selectedPhone = (txtphone.Text ?? string.Empty).Trim();
            string selectedName = (txtCustomerName.Text ?? string.Empty).Trim();

            foreach (GridViewRow row in grdCus.Rows)
            {
                CheckBox chkSelect = row.FindControl("chkSelect") as CheckBox;
                Label lblCusName = row.FindControl("lblCusName") as Label;
                Label lblMobile = row.FindControl("lblmobile") as Label;

                if (chkSelect == null || lblCusName == null || lblMobile == null)
                {
                    continue;
                }

                string rowName = (lblCusName.Text ?? string.Empty).Trim();
                string rowPhone = (lblMobile.Text ?? string.Empty).Trim();

                bool isSelected = !string.IsNullOrEmpty(selectedPhone)
                                  && !string.Equals(selectedPhone, "+92", StringComparison.Ordinal)
                                  && string.Equals(selectedPhone, rowPhone, StringComparison.OrdinalIgnoreCase);

                // Fallback match by name when phone is not usable.
                if (!isSelected && string.IsNullOrEmpty(selectedPhone) && !string.IsNullOrEmpty(selectedName))
                {
                    isSelected = string.Equals(selectedName, rowName, StringComparison.OrdinalIgnoreCase);
                }

                chkSelect.Checked = isSelected;
            }
        }

        private DataTable FilterLookupResults(DataTable source, string searchTerm)
        {
            if (source == null)
            {
                return new DataTable();
            }

            string term = (searchTerm ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(term))
            {
                return source;
            }

            DataTable filtered = source.Clone();

            foreach (DataRow row in source.Rows)
            {
                string name = source.Columns.Contains("Customer_Name") ? Convert.ToString(row["Customer_Name"]) : string.Empty;
                string mobile = source.Columns.Contains("Mobile_No") ? Convert.ToString(row["Mobile_No"]) : string.Empty;
                string customerCode = source.Columns.Contains("Customer_Code") ? Convert.ToString(row["Customer_Code"]) : string.Empty;
                string cnic = source.Columns.Contains("CNIC") ? Convert.ToString(row["CNIC"]) : string.Empty;

                bool isMatch =
                    (!string.IsNullOrEmpty(name) && name.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (!string.IsNullOrEmpty(mobile) && mobile.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (!string.IsNullOrEmpty(customerCode) && customerCode.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (!string.IsNullOrEmpty(cnic) && cnic.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0);

                if (isMatch)
                {
                    filtered.ImportRow(row);
                }
            }

            return filtered;
        }

        private string ResolveLookupSearchTerm()
        {
            string term = (txtSearch.Text ?? string.Empty).Trim();
            if (!string.IsNullOrEmpty(term))
            {
                return term;
            }

            try
            {
                NameValueCollection form = Request?.Form;
                if (form == null || form.Count == 0)
                {
                    return string.Empty;
                }

                string byUniqueId = (form[txtSearch.UniqueID] ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(byUniqueId))
                {
                    return byUniqueId;
                }

                string byClientId = (form[txtSearch.ClientID] ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(byClientId))
                {
                    return byClientId;
                }

                foreach (string key in form.AllKeys)
                {
                    if (string.IsNullOrEmpty(key))
                    {
                        continue;
                    }

                    if (key.EndsWith("$txtSearch", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(key, "txtSearch", StringComparison.OrdinalIgnoreCase))
                    {
                        string value = (form[key] ?? string.Empty).Trim();
                        if (!string.IsNullOrEmpty(value))
                        {
                            return value;
                        }
                    }
                }
            }
            catch
            {
                // Keep existing behavior if request parsing fails for any reason.
            }

            return string.Empty;
        }

        private bool IsLookupSearchRequested()
        {
            NameValueCollection form = Request?.Form;
            if (form == null || form.Count == 0)
            {
                return false;
            }

            string eventTarget = (form["__EVENTTARGET"] ?? string.Empty).Trim();
            if (string.Equals(eventTarget, btnSearch.UniqueID, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            // Submit button render mode posts the control name.
            if (!string.IsNullOrEmpty(form[btnSearch.UniqueID]) || !string.IsNullOrEmpty(form[btnSearch.ID]))
            {
                return true;
            }

            string eventArgument = (form["__EVENTARGUMENT"] ?? string.Empty).Trim();
            if (string.Equals(eventArgument, "LookupSearch", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            return false;
        }

        private void ExecuteLookupSearch(string term)
        {
            string safeTerm = (term ?? string.Empty).Trim();
            txtSearch.Text = safeTerm;

            int currentBranchId = GetCurrentBranchId();
            DataTable dt = servicesalebl.GetCustomerNameSearch(safeTerm, currentBranchId);
            if ((dt == null || dt.Rows.Count == 0) && currentBranchId > 0)
            {
                // Fallback to global scope so DB-wide lookup still works when branch scoping returns zero rows.
                dt = servicesalebl.GetCustomerNameSearch(safeTerm, 0);
            }

            DataTable filtered = FilterLookupResults(dt, safeTerm);

            BindCustomerLookupGrid(filtered);
            lblNoRecordsFound.Visible = filtered == null || filtered.Rows.Count == 0;
            lblNoRecordsFound.Text = lblNoRecordsFound.Visible ? "No customer found." : "";
        }

        private int GetCustomerIdByPhoneSafe(string phoneNo)
        {
            int customerId = bookingbl.GetCustomerIdByPhone(phoneNo, GetCurrentBranchId());
            if (customerId == 0)
            {
                customerId = bookingbl.GetCustomerIdByPhone(phoneNo, null);
            }
            return customerId;
        }

        private int? GetCustomerSourceIdByPhoneSafe(string phoneNo)
        {
            int? sourceId = bookingbl.GetCustomerSourceIdByPhone(phoneNo, GetCurrentBranchId());
            if (!sourceId.HasValue)
            {
                sourceId = bookingbl.GetCustomerSourceIdByPhone(phoneNo, null);
            }
            return sourceId;
        }

        private string GetCustomerNameByPhoneSafe(string phoneNo)
        {
            string customerName = bookingbl.GetCustomerNameByPhone(phoneNo, GetCurrentBranchId());
            if (string.IsNullOrWhiteSpace(customerName))
            {
                customerName = bookingbl.GetCustomerNameByPhone(phoneNo, null);
            }
            return customerName;
        }

        private void ResetCustomerSelectionState()
        {
            txtphone.Text = "+92";
            txtCustomerName.Text = "";
            txtphone.Enabled = true;
            txtCustomerName.Enabled = true;
            GetCustomerSource();
            ddlCustomerSource.SelectedValue = "0";
            ddlCustomerSource.Enabled = true;
            lblCustomerSourceError.Text = "";
            lblCustomerSourceError.Visible = false;
        }

        private void FillFieldsFromCustomer(string phoneNo, string fallbackCustomerName = "")
        {
            string sanitizedPhone = (phoneNo ?? string.Empty).Trim();
            int customerId = GetCustomerIdByPhoneSafe(sanitizedPhone);

            if (customerId > 0)
            {
                txtCustomerName.Text = string.IsNullOrWhiteSpace(fallbackCustomerName)
                    ? GetCustomerNameByPhoneSafe(sanitizedPhone)
                    : fallbackCustomerName;
                txtCustomerName.Enabled = false;
                txtphone.Text = sanitizedPhone;
                txtphone.Enabled = false;

                int? sourceId = GetCustomerSourceIdByPhoneSafe(sanitizedPhone);
                if (sourceId.HasValue)
                {
                    GetCustomerSource(sourceId.Value);
                    ddlCustomerSource.SelectedValue = sourceId.Value.ToString();
                    ddlCustomerSource.Enabled = false;
                }
                else
                {
                    GetCustomerSource();
                    ddlCustomerSource.SelectedValue = "0";
                    ddlCustomerSource.Enabled = true;
                }
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(fallbackCustomerName) && !string.IsNullOrWhiteSpace(sanitizedPhone))
                {
                    // Keep selected grid values even if strict lookup misses.
                    txtCustomerName.Text = fallbackCustomerName;
                    txtCustomerName.Enabled = false;
                    txtphone.Text = sanitizedPhone;
                    txtphone.Enabled = false;
                    GetCustomerSource();
                    ddlCustomerSource.SelectedValue = "0";
                    ddlCustomerSource.Enabled = true;
                }
                else
                {
                    txtCustomerName.Text = "";
                    txtCustomerName.Enabled = true;
                    txtphone.Enabled = true;
                    GetCustomerSource();
                    ddlCustomerSource.SelectedValue = "0";
                    ddlCustomerSource.Enabled = true;
                }
            }
        }

        //public void GetServicePerson()
        //{
        //    DataTable dt = bookingbl.GetServicePerson(Convert.ToInt32(BranchId));
        //    DataRow dr = dt.NewRow();
        //    dr["Employee_Name"] = "Please Select Person";
        //    dr["Employee_Id"] = "0";
        //    dt.Rows.InsertAt(dr, 0);
        //    ddlServicePerson.DataSource = dt;
        //    ddlServicePerson.DataTextField = "Employee_Name";
        //    ddlServicePerson.DataValueField = "Employee_Id";
        //    ddlServicePerson.DataBind();
        //}



        public void GetDeal()
        {
            DataTable dt = bookingbl.GetDeal();
            DataRow dr = dt.NewRow();
            dr["Deal_Name"] = "Please Select Deal";
            dr["Deal_Id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            ddlDeal.DataSource = dt;
            ddlDeal.DataTextField = "Deal_Name";
            ddlDeal.DataValueField = "Deal_Id";
            ddlDeal.DataBind();
        }

        public void GetService()
        {
            // DataTable ko fetch kar rahe hain (yeh aapke case mein service ki data ko laa raha hai)
            DataTable dt = bookingbl.GetService();

            // Placeholder ke liye first row insert kar rahe hain
            DataRow dr = dt.NewRow();
            dr["Service_Name"] = "Please Select Service";
            dr["Service_Id"] = "0";
            dr["Service_Price"] = "0"; // Default price set to 0 for the placeholder
            dt.Rows.InsertAt(dr, 0);

            // Dropdown ko set karte hain, jisme data bind hoga
            ddlService.Items.Clear();  // First clear existing items (if any)

            // Loop through each row of data and add it to the dropdown
            foreach (DataRow row in dt.Rows)
            {
                // ListItem ko create karte hain
                ListItem item = new ListItem();
                item.Text = row["Service_Name"].ToString();  // Displayed text
                item.Value = row["Service_Id"].ToString();  // Value sent to server
                item.Attributes["data-Service_Price"] = row["Service_Price"].ToString();  // Set custom data attribute for price

                // Item ko dropdown mein add karte hain
                ddlService.Items.Add(item);
            }
        }




        private void InitializeDataTable()
        {
            try
            {
                // ✅ Session null check (critical for deployment - session might timeout)
                if (Session == null)
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ Session is null in InitializeDataTable");
                    return; // Exit if session is null
                }

                // Services table (as-is)
                if (Session["BookingServices"] == null)
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("ServiceName", typeof(string));
                    dt.Columns.Add("ServiceId", typeof(string));
                    dt.Columns.Add("ServicePrice", typeof(decimal));
                    Session["BookingServices"] = dt;
                }

                // Deals table (normalized column names)
                if (Session["BookingDeal"] == null)
                {
                    DataTable dtDeal = new DataTable();
                    dtDeal.Columns.Add("DealName", typeof(string));
                    dtDeal.Columns.Add("Deal_Id", typeof(int));
                    dtDeal.Columns.Add("Deal_Price", typeof(decimal));

                    // HTML string: <ol><li>...</li></ol>
                    dtDeal.Columns.Add("DealServicesHtml", typeof(string));
                    Session["BookingDeal"] = dtDeal;
                }
            }
            catch (Exception ex)
            {
                // ✅ Silent fail - don't break page load
                System.Diagnostics.Debug.WriteLine("⚠️ InitializeDataTable error: " + ex.Message);
            }
        }

        /// <summary>True when at least one service line or deal line exists for this booking.</summary>
        private bool HasSelectedServiceOrDealRows()
        {
            try
            {
                if (Session == null)
                    return false;
                var svc = Session["BookingServices"] as DataTable;
                var deals = Session["BookingDeal"] as DataTable;
                int n = (svc != null ? svc.Rows.Count : 0) + (deals != null ? deals.Rows.Count : 0);
                return n > 0;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>Payment / discount / executive-discount UI only after at least one service or deal line (same rule as AddServiceSale).</summary>
        private void ApplyPaymentSectionVisibility()
        {
            bool showPaymentSection = HasSelectedServiceOrDealRows();
            divPaymentSection.Visible = showPaymentSection;
            if (showPaymentSection)
            {
                if (!string.IsNullOrWhiteSpace(hdnExecCustomerId.Value))
                {
                    pnlExecutiveDiscountPayment.Visible = true;
                    txtDiscount.Enabled = false;
                }
                else
                {
                    pnlExecutiveDiscountPayment.Visible = false;
                    txtDiscount.Enabled = true;
                }
            }
            else
            {
                pnlExecutiveDiscountPayment.Visible = false;
            }
        }

        private HashSet<string> GetServiceIdsFromExistingDeals()
        {
            var result = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var dtDeals = Session["BookingDeal"] as DataTable;
            if (dtDeals == null) return result;

            foreach (DataRow d in dtDeals.Rows)
            {
                int dealId = Convert.ToInt32(d["Deal_Id"]);
                DataTable dealSvc = bookingbl.GetDealServices(dealId); // columns: Service_Id, Service_Name
                if (dealSvc == null) continue;

                foreach (DataRow s in dealSvc.Rows)
                {
                    string sid = Convert.ToString(s["Service_Id"]);
                    if (!string.IsNullOrWhiteSpace(sid))
                        result.Add(sid);
                }
            }
            return result;
        }

        private (HashSet<string> ids, Dictionary<string, string> idToName) GetDealServiceIdsAndNames(int dealId)
        {
            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            var dtSvc = bookingbl.GetDealServices(dealId); // Service_Id, Service_Name
            if (dtSvc != null)
            {
                foreach (DataRow s in dtSvc.Rows)
                {
                    string sid = Convert.ToString(s["Service_Id"]);
                    string sname = Convert.ToString(s["Service_Name"]);
                    if (!string.IsNullOrWhiteSpace(sid))
                    {
                        ids.Add(sid);
                        if (!map.ContainsKey(sid)) map[sid] = sname;
                    }
                }
            }
            return (ids, map);
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            InitializeDataTable();

            // 1) Deal selected? -> Add Deal row in GridListDeal
            if (ddlDeal.SelectedIndex > 0)
            {
                AddSelectedDeal();
                return;
            }

            // 2) Service selected? -> Existing service flow
            if (ddlService.SelectedIndex > 0)
            {
                AddSelectedService();
                return;
            }

            // 3) Nothing selected
            lblserviceError.CssClass = "error";
            lblserviceError.Text = "Please select a Service or Deal.";
        }
        private void AddSelectedService()
        {
            lblserviceError.Text = "";
            lblDealError.Text = "";   // clear deal error too (optional)

            // ✅ Session null check (critical for deployment)
            if (Session == null || Session["BookingServices"] == null)
            {
                InitializeDataTable(); // Try to reinitialize
                if (Session == null || Session["BookingServices"] == null)
                {
                    lblserviceError.CssClass = "error";
                    lblserviceError.Text = "Session expired. Please refresh the page.";
                    return;
                }
            }

            DataTable dts = (DataTable)Session["BookingServices"];

            // duplicate in services grid?
            string selectedServiceName = ddlService.SelectedItem.Text;
            bool isDuplicate = dts.AsEnumerable()
                .Any(row => row.Field<string>("ServiceName") == selectedServiceName);

            if (isDuplicate)
            {
                lblserviceError.CssClass = "error";
                lblserviceError.Text = "This service has already been added.";
                return;
            }

            // NEW: service already included via selected deal(s)?
            string selectedServiceId = ddlService.SelectedItem.Value;
            var dealServiceIds = GetServiceIdsFromExistingDeals();
            if (dealServiceIds.Contains(selectedServiceId))
            {
                lblserviceError.CssClass = "error";
                lblserviceError.Text = "This service is already included in a selected deal.";
                return;
            }

            if (!decimal.TryParse(txtServicePrice.Text, out decimal servicePrice))
            {
                statusLabel.CssClass = "error";
                statusLabel.Text = "Invalid service price.";
                return;
            }

            DataRow drs = dts.NewRow();
            drs["ServiceName"] = selectedServiceName;
            drs["ServiceId"] = selectedServiceId;
            drs["ServicePrice"] = servicePrice;
            dts.Rows.Add(drs);

            Session["BookingServices"] = dts;
            GridList.DataSource = dts;
            GridList.DataBind();

            // ✅ Recalculate total from Session (Session already updated with new service)
            decimal totalFromSession = CalculateTotalFromSession();
            txtTotal.Text = totalFromSession.ToString("0.00", CultureInfo.InvariantCulture);
            CalculateRemainingAmount();

            ddlService.SelectedIndex = 0;
            txtServicePrice.Text = "";

            ApplyPaymentSectionVisibility();
        }

        private void AddSelectedDeal()
        {
            lblDealError.Text = "";
            lblserviceError.Text = ""; // clear service error too (optional)

            // ✅ Session null check (critical for deployment)
            if (Session == null || Session["BookingDeal"] == null)
            {
                InitializeDataTable(); // Try to reinitialize
                if (Session == null || Session["BookingDeal"] == null)
                {
                    lblDealError.CssClass = "error";
                    lblDealError.Text = "Session expired. Please refresh the page.";
                    return;
                }
            }

            DataTable dtDeal = (DataTable)Session["BookingDeal"];

            int dealId = Convert.ToInt32(ddlDeal.SelectedValue);
            string dealName = ddlDeal.SelectedItem.Text;

            // 1) duplicate deal check
            bool dealExists = dtDeal.AsEnumerable().Any(r => r.Field<int>("Deal_Id") == dealId);
            if (dealExists)
            {
                lblDealError.CssClass = "error";
                lblDealError.Text = "This deal has already been added.";
                return;
            }

            // 2) overlap with already added individual services?
            var (dealSvcIds, idToName) = GetDealServiceIdsAndNames(dealId);

            var dtServices = Session["BookingServices"] as DataTable;
            var alreadyAddedServiceIds = (dtServices == null)
                ? new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                : new HashSet<string>(
                    dtServices.AsEnumerable().Select(r => Convert.ToString(r["ServiceId"])),
                    StringComparer.OrdinalIgnoreCase
                  );

            var overlapping = dealSvcIds.Where(id => alreadyAddedServiceIds.Contains(id)).ToList();
            if (overlapping.Any())
            {
                // optional: show names in the message
                var names = overlapping.Select(id => idToName.TryGetValue(id, out var nm) ? nm : id).ToList();
                lblDealError.CssClass = "error";
                lblDealError.Text = "These services are already added individually: " +
                                    string.Join(", ", names) + ". Remove them first to add this deal.";
                return;
            }

            // --- Fetch Deal Price ---
            decimal dealPrice = 0;
            try
            {
                var dtPrice = bookingbl.GetDealPrice(dealId);
                if (dtPrice.Rows.Count > 0)
                {
                    decimal.TryParse(dtPrice.Rows[0]["Deal_Price"].ToString(), out dealPrice);
                }
                else
                {
                    var allDeals = bookingbl.GetDeal();
                    var row = allDeals.AsEnumerable().FirstOrDefault(x => x.Field<int>("Deal_Id") == dealId);
                    if (row != null) decimal.TryParse(row["Deal_Price"].ToString(), out dealPrice);
                }
            }
            catch { /* keep 0 if not found */ }

            // --- Build services HTML (as before) ---
            var dtServicesInDeal = bookingbl.GetDealServices(dealId);
            string htmlList = "<ol style='margin:0;padding-left:20px'>";
            if (dtServicesInDeal != null && dtServicesInDeal.Rows.Count > 0)
            {
                foreach (DataRow s in dtServicesInDeal.Rows)
                {
                    string sName = s["Service_Name"].ToString();
                    htmlList += $"<li>{System.Web.HttpUtility.HtmlEncode(sName)}</li>";
                }
            }
            else
            {
                htmlList += "<li>No services found</li>";
            }
            htmlList += "</ol>";

            // Add row to Deals DataTable
            DataRow dr = dtDeal.NewRow();
            dr["DealName"] = dealName;
            dr["Deal_Id"] = dealId;
            dr["Deal_Price"] = dealPrice;
            dr["DealServicesHtml"] = htmlList;
            dtDeal.Rows.Add(dr);

            Session["BookingDeal"] = dtDeal;
            GridListDeal.DataSource = dtDeal;
            GridListDeal.DataBind();

            // ✅ Recalculate total from Session (Session already updated with new deal)
            decimal totalFromSession = CalculateTotalFromSession();
            txtTotal.Text = totalFromSession.ToString("0.00", CultureInfo.InvariantCulture);
            CalculateRemainingAmount();

            ddlDeal.SelectedIndex = 0;

            ApplyPaymentSectionVisibility();
        }

        private void UpdateTotal(decimal delta)
        {
            // ✅ Calculate total from Session first (ensures accuracy after page reload)
            decimal sessionTotal = CalculateTotalFromSession();
            
            // Apply delta to session total
            decimal newTotal = sessionTotal + delta;
            if (newTotal < 0) newTotal = 0;

            txtTotal.Text = newTotal.ToString("0.00", CultureInfo.InvariantCulture);
        }

        // ✅ Helper method: Calculate total from Session data
        private decimal CalculateTotalFromSession()
        {
            decimal total = 0m;

            try
            {
                // ✅ Session null check (critical for deployment - session might timeout)
                if (Session == null)
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ Session is null in CalculateTotalFromSession");
                    return 0m;
                }

                // Calculate from Services
                var dtServices = Session["BookingServices"] as DataTable;
                if (dtServices != null && dtServices.Rows.Count > 0)
                {
                    total += dtServices.AsEnumerable()
                        .Sum(r => r.Field<decimal>("ServicePrice"));
                }

                // Calculate from Deals
                var dtDeals = Session["BookingDeal"] as DataTable;
                if (dtDeals != null && dtDeals.Rows.Count > 0)
                {
                    total += dtDeals.AsEnumerable()
                        .Sum(r => r.Field<decimal>("Deal_Price"));
                }
            }
            catch (Exception ex)
            {
                // ✅ Silent fail - return 0 if calculation fails
                System.Diagnostics.Debug.WriteLine("⚠️ CalculateTotalFromSession error: " + ex.Message);
                return 0m;
            }

            return total;
        }

        // ✅ Helper method: Rebind GridViews from Session on postback
        private void RebindGridViewsFromSession()
        {
            try
            {
                // ✅ Session null check (critical for deployment - session might timeout)
                if (Session == null)
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ Session is null in RebindGridViewsFromSession");
                    return;
                }

                // Rebind Services Grid
                var dtServices = Session["BookingServices"] as DataTable;
                if (dtServices != null && dtServices.Rows.Count > 0)
                {
                    GridList.DataSource = dtServices;
                    GridList.DataBind();

                    // ✅ Reinitialize Select2 after rebind (critical for deployment)
                    ScriptManager.RegisterStartupScript(this, GetType(), "ReinitSelect2OnPostback", 
                        "if (typeof $ !== 'undefined' && $.fn.select2) { $('.searchable-ddl').select2({ width: 'resolve', placeholder: 'Please Select', allowClear: true }); }", true);
                }

                // Rebind Deals Grid
                var dtDeals = Session["BookingDeal"] as DataTable;
                if (dtDeals != null && dtDeals.Rows.Count > 0)
                {
                    GridListDeal.DataSource = dtDeals;
                    GridListDeal.DataBind();
                }

                // Rebind Customer Lookup Grid (prevents event-validation mismatch on async postbacks)
                var dtCustomers = Session["BookingCustomerLookup"] as DataTable;
                if (dtCustomers != null)
                {
                    grdCus.DataSource = dtCustomers;
                    grdCus.DataBind();
                    SyncLookupSelectionFromForm();
                }

                // ✅ Recalculate and update total from Session data
                decimal totalFromSession = CalculateTotalFromSession();
                if (totalFromSession > 0)
                {
                    txtTotal.Text = totalFromSession.ToString("0.00", CultureInfo.InvariantCulture);
                }
                CalculateRemainingAmount();

                ApplyPaymentSectionVisibility();
            }
            catch (Exception ex)
            {
                // ✅ Silent fail - don't break existing functionality
                System.Diagnostics.Debug.WriteLine("⚠️ RebindGridViewsFromSession error: " + ex.Message);
            }
        }

        protected void btnList_Click(object sender, EventArgs e)
        {
            Response.Redirect("BookingviewForm.aspx");
        }

        void handleRest()
        {
            try
            {
                // --- 🔹 Basic input fields reset ---
                txtCustomerName.Text = "";
                txtCustomerName.Enabled = true;

                txtphone.Text = "+92";
                txtphone.Enabled = true; // Enable phone so it can trigger TextChanged event
                txtServicePrice.Text = "";
                txtTotal.Text = "0.00";
                txtDiscount.Text = "";
                txtAfterDiscount.Text = "";
                txtReceivedAmount.Text = "";
                txtRemainingAmount.Text = "";
                txtCashReceivedAmount.Text = "";
                txtBankReceivedAmount.Text = "";

                // --- 🔹 Date & Time reset (current date/time) ---
                TimeZoneInfo pkZone = TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time");
                DateTime pkTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, pkZone);

                dtBookingDate.Text = pkTime.ToString("yyyy-MM-dd");
                txtTime.Text = pkTime.ToString("HH:mm");


                // --- 🔹 Dropdowns reset ---
                if (ddlService.Items.Count > 0) ddlService.SelectedIndex = 0;
                if (ddlDeal.Items.Count > 0) ddlDeal.SelectedIndex = 0;
                if (ddlPaymentMethod.Items.Count > 0) ddlPaymentMethod.SelectedIndex = 0;
                
                // Reset Customer Source dropdown
                GetCustomerSource(); // Reload active sources
                ddlCustomerSource.SelectedValue = "0";
                ddlCustomerSource.Enabled = true;
                lblCustomerSourceError.Text = "";
                lblCustomerSourceError.Visible = false;

                // --- 🔹 Hide or reset conditional panels (payment visibility follows line items) ---
                divSingleReceived.Visible = false;
                divSplitPayment.Visible = false;

                // --- 🔹 Clear labels / messages ---
                lblserviceError.Text = "";
                lblDealError.Text = "";
                lblphoneError.Text = "";
                lblCustomerNameError.Text = "";
                lblDateError.Text = "";
                lblTimeError.Text = "";
                lblGridError.Text = "";
                statusLabel.Text = "";

                // --- 🔹 Re-initialize DataTables in Session ---
                InitializeDataTable();

                var svc = (DataTable)Session["BookingServices"];
                svc.Rows.Clear();
                Session["BookingServices"] = svc;

                var deals = (DataTable)Session["BookingDeal"];
                deals.Rows.Clear();
                Session["BookingDeal"] = deals;

                // --- 🔹 Rebind empty grids (to show headers cleanly) ---
                GridList.DataSource = svc;
                GridList.DataBind();

                GridListDeal.DataSource = deals;
                GridListDeal.DataBind();

                // --- 🔹 Reset Select2 dropdowns on client-side ---
                ScriptManager.RegisterStartupScript(
                    this, GetType(), "resetSelect2",
                    "$('.searchable-ddl').val('0').trigger('change');",
                    true
                );

                ApplyPaymentSectionVisibility();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("⚠️ handleRest error: " + ex.Message);
            }
        }


        protected void btnClear_Click(object sender, EventArgs e)
        {
            handleRest();
            statusLabel.Text = "";
        }

        protected void ddlService_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Fetching the price from the database
            DataTable dtSP = bookingbl.GetServicePrice(Convert.ToInt32(ddlService.SelectedValue));

            // Debugging log to check data in dtSP
            System.Diagnostics.Debug.WriteLine("dtSP Rows Count: " + dtSP.Rows.Count);  // To check if rows are being returned

            if (dtSP.Rows.Count > 0)
            {
                // Fetch the price from the DataTable and set it to the TextBox
                string servicePrice = dtSP.Rows[0]["Service_Price"].ToString();  // Assuming the column is named 'Service_Price'
                txtServicePrice.Text = servicePrice;
            }
            else
            {
                txtServicePrice.Text = "0";  // Default value in case no data is returned
            }
        }
        public void GetPaymentMethod()
        {
            DataTable dt = servicesalebl.GetPaymentMethod();
            ddlPaymentMethod.DataSource = dt;
            ddlPaymentMethod.DataTextField = "PaymentMethod_Name";
            ddlPaymentMethod.DataValueField = "PaymentMethod_Id";
            ddlPaymentMethod.DataBind();

            // 🔹 Add default item at the top
            ddlPaymentMethod.Items.Insert(0, new ListItem("Select a Method", "0"));
        }


        protected void ddlPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (int.TryParse(ddlPaymentMethod.SelectedValue, out int paymentMethodId))
                {
                    // Only update fields if payment section is already visible
                    if (divPaymentSection.Visible)
                    {
                        // Default: single payment mode
                        divSingleReceived.Visible = true;
                        divSplitPayment.Visible = false;

                        // Reset all fields once before logic
                        txtCashReceivedAmount.Text = "";
                        txtBankReceivedAmount.Text = "";

                        if (paymentMethodId == 3)
                        {
                            // Split payment
                            divSingleReceived.Visible = false;
                            divSplitPayment.Visible = true;
                        }
                        else if (paymentMethodId == 1)
                        {
                            // Cash only
                            txtCashReceivedAmount.Text = txtReceivedAmount.Text;
                        }
                        else if (paymentMethodId == 2)
                        {
                            // Bank only
                            txtBankReceivedAmount.Text = txtReceivedAmount.Text;
                        }
                    }
                }

                CalculateRemainingAmount();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error in ddlPaymentMethod_SelectedIndexChanged: " + ex.Message);
            }
        }

        protected void grdList_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                // Get the GridView row being deleted
                GridViewRow row = GridList.Rows[e.RowIndex];

                // ✅ Get the Delete button with null check (critical for deployment)
                LinkButton deleteButton = (LinkButton)row.FindControl("lnkDelete");
                if (deleteButton == null)
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ Delete button not found in GridView row");
                    return; // Exit if button not found (prevents NullReferenceException on deployment)
                }

                // ✅ Safely parse ServicePrice from CommandArgument with null check
                decimal servicePrice = 0;
                if (deleteButton.CommandArgument != null && !string.IsNullOrEmpty(deleteButton.CommandArgument))
                {
                    if (!decimal.TryParse(deleteButton.CommandArgument, out servicePrice))
                    {
                        servicePrice = 0; // agar null/invalid hai to 0 set karo
                    }
                }

                // Retrieve DataTable from Session
                DataTable dt = (DataTable)Session["BookingServices"];
                if (dt != null && dt.Rows.Count > e.RowIndex)
                {
                    dt.Rows[e.RowIndex].Delete();
                    dt.AcceptChanges();
                    Session["BookingServices"] = dt;

                    // Rebind Grid
                    GridList.DataSource = dt;
                    GridList.DataBind();

                    // ✅ Reinitialize Select2 after GridView rebind (critical for deployment)
                    ScriptManager.RegisterStartupScript(this, GetType(), "ReinitSelect2AfterDelete", 
                        "if (typeof $ !== 'undefined' && $.fn.select2) { $('.searchable-ddl').select2({ width: 'resolve', placeholder: 'Please Select', allowClear: true }); }", true);
                }

                // ✅ Recalculate total from Session (Session already updated, no need to subtract)
                decimal totalFromSession = CalculateTotalFromSession();
                txtTotal.Text = totalFromSession.ToString("0.00", CultureInfo.InvariantCulture);
                CalculateRemainingAmount();

                // ✅ Reset confirmation popup status for next delete
                ScriptManager.RegisterStartupScript(this, GetType(), "ResetConfirmDelete", 
                    "if (typeof objecta !== 'undefined') { objecta.status = false; objecta.ele = null; }", true);

                ApplyPaymentSectionVisibility();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("RowDeleting Error: " + ex.Message);
                throw;
            }
        }


        protected void grdListDeal_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                GridViewRow row = GridListDeal.Rows[e.RowIndex];
                
                // ✅ Get the Delete button with null check (critical for deployment)
                LinkButton deleteButton = (LinkButton)row.FindControl("lnkDealDelete");
                if (deleteButton == null)
                {
                    System.Diagnostics.Debug.WriteLine("⚠️ Delete button not found in Deal GridView row");
                    return; // Exit if button not found (prevents NullReferenceException on deployment)
                }

                // ✅ Safely parse DealPrice from CommandArgument with null check
                decimal dealPrice = 0;
                if (deleteButton.CommandArgument != null && !string.IsNullOrEmpty(deleteButton.CommandArgument))
                {
                    if (!decimal.TryParse(deleteButton.CommandArgument, out dealPrice))
                    {
                        dealPrice = 0;
                    }
                }

                DataTable dt = (DataTable)Session["BookingDeal"];
                if (dt != null && dt.Rows.Count > e.RowIndex)
                {
                    dt.Rows[e.RowIndex].Delete();
                    dt.AcceptChanges();
                    Session["BookingDeal"] = dt;

                    GridListDeal.DataSource = dt;
                    GridListDeal.DataBind();

                    // ✅ Reinitialize Select2 after GridView rebind (critical for deployment)
                    ScriptManager.RegisterStartupScript(this, GetType(), "ReinitSelect2AfterDelete", 
                        "if (typeof $ !== 'undefined' && $.fn.select2) { $('.searchable-ddl').select2({ width: 'resolve', placeholder: 'Please Select', allowClear: true }); }", true);
                }

                // ✅ Recalculate total from Session (Session already updated, no need to subtract)
                decimal totalFromSession = CalculateTotalFromSession();
                txtTotal.Text = totalFromSession.ToString("0.00", CultureInfo.InvariantCulture);
                CalculateRemainingAmount();

                // ✅ Reset confirmation popup status for next delete
                ScriptManager.RegisterStartupScript(this, GetType(), "ResetConfirmDelete", 
                    "if (typeof objecta !== 'undefined') { objecta.status = false; objecta.ele = null; }", true);

                ApplyPaymentSectionVisibility();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Deal RowDeleting Error: " + ex.Message);
                throw;
            }
        }

        protected void txtphone_TextChanged(object sender, EventArgs e)
        {
            string phoneNo = txtphone.Text.Trim();
            lblCustomerSourceError.Visible = false;
            lblCustomerSourceError.Text = "";

            // Only check if length == 13
            if (phoneNo.Length == 13 && phoneNo.StartsWith("+92"))
            {
                try
                {
                    FillFieldsFromCustomer(phoneNo);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine("Ex", ex);
                }
            }

            // Keep lookup modal selection in sync with currently selected customer.
            SyncLookupSelectionFromForm();
        }
        public bool IsFutureBooking(DateTime bookingDate, TimeSpan bookingTime)
        {
            DateTime now = DateTime.Now;
            DateTime bookingDateTime = bookingDate.Date.Add(bookingTime);
            return bookingDateTime >= now.AddMinutes(30);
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

        private async Task SendWhatsAppMessage(string phoneNumber, string customerName, TimeSpan bookingTime, string bookingNo, decimal amountReceived)
        {
            using (var client = new HttpClient())
            {
                string safeCustomerName = string.IsNullOrWhiteSpace(customerName) ? "Customer" : customerName.Trim();
                string message =
                    "The Glam Loft Salon & Spa\n" +
                    $"Dear {safeCustomerName} Your Booking is Confirmed\n" +
                    $"Your Booking No is {bookingNo}\n" +
                    $"Your Time Slot {bookingTime:hh\\:mm}\n" +
                    $"Amount Received: {amountReceived:0.##}\n" +
                    "Thanks For Choosing us.";

                var payload = new
                {
                    message = message,
                    number = phoneNumber,
                    isGroup = false
                };

                var json = Newtonsoft.Json.JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                Debug.WriteLine("WhatsApp Payload: " + json);
                HttpResponseMessage response = await client.PostAsync(GetWhatsAppSendMessageUrl(), content);
                string responseBody = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    System.Diagnostics.Debug.WriteLine("❌ WhatsApp message failed: " + responseBody);

                    // 📧 Send email alert
                    SendApiFailureEmail(phoneNumber, response.StatusCode.ToString(), responseBody);

                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("✔️ WhatsApp message sent successfully: " + responseBody);
                }
            }
        }

        private string GetWhatsAppSendMessageUrl()
        {
            string configuredUrl = ConfigurationManager.AppSettings["WhatsAppSendMessageUrl"];
            if (!string.IsNullOrWhiteSpace(configuredUrl))
            {
                return configuredUrl.Trim();
            }

            return "https://bull-organic-quickly.ngrok-free.app/sessions/glam-loft/send-message";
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

        private string SanitizeFileNamePart(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return "na";
            }

            char[] invalidChars = Path.GetInvalidFileNameChars();
            var sb = new StringBuilder(value.Length);
            foreach (char c in value)
            {
                sb.Append(invalidChars.Contains(c) ? '-' : c);
            }

            return sb.ToString().Replace(" ", "-");
        }

        private byte[] BuildPreInvoiceReportPdf(string bookingNo, string customerName, string phoneNumber, DateTime bookingDate, TimeSpan bookingTime, decimal totalAmount)
        {
            DataTable reportData = BuildPreInvoiceReportData(bookingNo, customerName, phoneNumber, bookingDate, bookingTime, totalAmount);
            string reportPath = Server.MapPath("~/Reports/PreInvoice.rdlc");

            LocalReport report = new LocalReport
            {
                ReportPath = reportPath
            };
            report.DataSources.Clear();
            report.DataSources.Add(new ReportDataSource("AfterSaleInvoice", reportData));

            Warning[] warnings;
            string[] streamIds;
            string mimeType;
            string encoding;
            string fileExtension;

            return report.Render("PDF", null, out mimeType, out encoding, out fileExtension, out streamIds, out warnings);
        }

        private async Task<bool> SendPreInvoicePdfViaWhatsApp(string phoneNumber, byte[] pdfBytes, string fileName, string caption)
        {
            using (var client = new HttpClient())
            {
                string formattedPhone = FormatPhoneNumber(phoneNumber);
                var formData = new MultipartFormDataContent();
                var fileContent = new ByteArrayContent(pdfBytes ?? new byte[0]);
                fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/pdf");
                formData.Add(fileContent, "file", fileName);
                formData.Add(new StringContent(formattedPhone), "number");
                formData.Add(new StringContent(caption ?? string.Empty), "caption");

                HttpResponseMessage response = await client.PostAsync(GetWhatsAppSendMediaUrl(), formData);
                string responseBody = await response.Content.ReadAsStringAsync();
                Debug.WriteLine("WhatsApp Media Payload: " + fileName + " => " + formattedPhone);

                if (!response.IsSuccessStatusCode)
                {
                    Debug.WriteLine("❌ WhatsApp media send failed: " + responseBody);
                    SendApiFailureEmail(phoneNumber, response.StatusCode.ToString(), responseBody);
                    return false;
                }

                Debug.WriteLine("✔️ WhatsApp media sent successfully: " + responseBody);
                return true;
            }
        }

        private string FormatPhoneNumber(string phoneNumber)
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

        private DataTable BuildPreInvoiceReportData(string bookingNo, string customerName, string phoneNumber, DateTime bookingDate, TimeSpan bookingTime, decimal totalAmount)
        {
            DataTable dt = new DataTable("AfterSaleInvoice");
            dt.Columns.Add("Service_Id", typeof(int));
            dt.Columns.Add("Customer_Name", typeof(string));
            dt.Columns.Add("Mobile_No", typeof(string));
            dt.Columns.Add("Sale", typeof(string));
            dt.Columns.Add("Sale_Type", typeof(string));
            dt.Columns.Add("Payment_Mode", typeof(string));
            dt.Columns.Add("Service_Name", typeof(string));
            dt.Columns.Add("Service_Price", typeof(int));
            dt.Columns.Add("Qty", typeof(int));
            dt.Columns.Add("Total", typeof(int));
            dt.Columns.Add("Branch_Name", typeof(string));
            dt.Columns.Add("Address", typeof(string));
            dt.Columns.Add("Phone_No", typeof(string));
            dt.Columns.Add("Advance_Amount", typeof(decimal));
            dt.Columns.Add("Total_Amount", typeof(decimal));
            dt.Columns.Add("Receive_Amount", typeof(decimal));
            dt.Columns.Add("Discount", typeof(decimal));
            dt.Columns.Add("Other_Services", typeof(decimal));
            dt.Columns.Add("Cash_Amount", typeof(decimal));
            dt.Columns.Add("Bank_Amount", typeof(decimal));
            dt.Columns.Add("Credit_Amount", typeof(decimal));
            dt.Columns.Add("QrImage", typeof(byte[]));

            decimal afterDiscount = ParseDecimalInvariant(txtAfterDiscount.Text);
            decimal receivedAmount = ParseDecimalInvariant(txtReceivedAmount.Text);
            decimal cashAmount = ParseDecimalInvariant(txtCashReceivedAmount.Text);
            decimal bankAmount = ParseDecimalInvariant(txtBankReceivedAmount.Text);
            decimal remainingAmount = ParseDecimalInvariant(txtRemainingAmount.Text);
            decimal discountAmount = ResolveDiscountAmount(totalAmount, txtDiscount.Text);
            byte[] qrImageBytes = BuildBookingQrPngBytes(bookingNo);
            int.TryParse(ddlPaymentMethod?.SelectedValue, out int paymentMethodId);

            // Normalize payment breakdown so report totals remain correct across modes.
            // Mode 1 = Cash, Mode 2 = Bank, Mode 3 = Split (Cash+Bank).
            if (paymentMethodId == 1)
            {
                if (cashAmount <= 0m && receivedAmount > 0m)
                {
                    cashAmount = receivedAmount;
                }
                bankAmount = 0m;
            }
            else if (paymentMethodId == 2)
            {
                if (bankAmount <= 0m && receivedAmount > 0m)
                {
                    bankAmount = receivedAmount;
                }
                cashAmount = 0m;
            }
            else if (paymentMethodId == 3)
            {
                receivedAmount = cashAmount + bankAmount;
            }

            if (receivedAmount <= 0m)
            {
                receivedAmount = cashAmount + bankAmount;
            }

            string paymentMode = ddlPaymentMethod?.SelectedItem?.Text ?? "N/A";
            string saleRef = bookingNo;
            string saleType = "Booking";
            var branchInfo = GetPreInvoiceBranchInfo();
            string branchName = branchInfo.name;
            string branchAddress = branchInfo.address;
            string branchPhone = branchInfo.phone;
            int serial = 1;

            var dtServices = Session["BookingServices"] as DataTable;
            if (dtServices != null)
            {
                foreach (DataRow row in dtServices.Rows)
                {
                    string serviceName = Convert.ToString(row["ServiceName"]);
                    int servicePrice = Convert.ToInt32(Math.Round(ParseDecimalInvariant(Convert.ToString(row["ServicePrice"]))));
                    int qty = 1;
                    int lineTotal = servicePrice * qty;

                    dt.Rows.Add(serial++, customerName, phoneNumber, saleRef, saleType, paymentMode, serviceName, servicePrice, qty, lineTotal, branchName, branchAddress, branchPhone, remainingAmount, afterDiscount > 0 ? afterDiscount : totalAmount, receivedAmount, discountAmount, 0m, cashAmount, bankAmount, 0m, qrImageBytes);
                }
            }

            var dtDeals = Session["BookingDeal"] as DataTable;
            if (dtDeals != null)
            {
                foreach (DataRow row in dtDeals.Rows)
                {
                    string dealName = Convert.ToString(row["DealName"]);
                    int dealPrice = Convert.ToInt32(Math.Round(ParseDecimalInvariant(Convert.ToString(row["Deal_Price"]))));
                    DataTable dealServices = null;
                    int dealId = 0;
                    if (row.Table.Columns.Contains("Deal_Id"))
                    {
                        int.TryParse(Convert.ToString(row["Deal_Id"]), out dealId);
                    }

                    if (dealId > 0)
                    {
                        dealServices = bookingbl.GetDealServices(dealId);
                    }

                    if (dealServices != null && dealServices.Rows.Count > 0)
                    {
                        decimal perServicePrice = 0m;
                        if (dealServices.Rows.Count > 0)
                        {
                            perServicePrice = dealPrice / dealServices.Rows.Count;
                        }

                        int serviceIndex = 0;
                        foreach (DataRow svc in dealServices.Rows)
                        {
                            string serviceName = Convert.ToString(svc["Service_Name"]);
                            string displayName = $"{serviceName} ({dealName})";

                            decimal distributedPrice = perServicePrice;
                            // Adjust last row to keep total exactly equal to deal price after rounding.
                            if (serviceIndex == dealServices.Rows.Count - 1)
                            {
                                decimal allocated = Math.Round(perServicePrice, 2) * (dealServices.Rows.Count - 1);
                                distributedPrice = dealPrice - allocated;
                            }

                            int servicePrice = Convert.ToInt32(Math.Round(distributedPrice));
                            int qty = 1;
                            int lineTotal = servicePrice * qty;
                            dt.Rows.Add(serial++, customerName, phoneNumber, saleRef, saleType, paymentMode, displayName, servicePrice, qty, lineTotal, branchName, branchAddress, branchPhone, remainingAmount, afterDiscount > 0 ? afterDiscount : totalAmount, receivedAmount, discountAmount, 0m, cashAmount, bankAmount, 0m, qrImageBytes);
                            serviceIndex++;
                        }
                    }
                    else
                    {
                        int qty = 1;
                        int lineTotal = dealPrice * qty;
                        string fallbackName = string.IsNullOrWhiteSpace(dealName) ? "Deal Service" : $"Deal ({dealName})";
                        dt.Rows.Add(serial++, customerName, phoneNumber, saleRef, saleType, paymentMode, fallbackName, dealPrice, qty, lineTotal, branchName, branchAddress, branchPhone, remainingAmount, afterDiscount > 0 ? afterDiscount : totalAmount, receivedAmount, discountAmount, 0m, cashAmount, bankAmount, 0m, qrImageBytes);
                    }
                }
            }

            if (dt.Rows.Count == 0)
            {
                dt.Rows.Add(serial, customerName, phoneNumber, saleRef, saleType, paymentMode, "Booking Services", 0, 1, 0, branchName, branchAddress, branchPhone, remainingAmount, afterDiscount > 0 ? afterDiscount : totalAmount, receivedAmount, discountAmount, 0m, cashAmount, bankAmount, 0m, qrImageBytes);
            }

            return dt;
        }

        private (string name, string address, string phone) GetPreInvoiceBranchInfo()
        {
            string defaultName = "The Glam Loft";
            string defaultAddress = string.Empty;
            string defaultPhone = string.Empty;

            try
            {
                int branchId = ResolveBranchId();
                if (branchId <= 0)
                {
                    return (defaultName, defaultAddress, defaultPhone);
                }

                DataTable dtBranch = servicesalebl.GetBranch(branchId.ToString());
                if (dtBranch == null || dtBranch.Rows.Count == 0)
                {
                    return (defaultName, defaultAddress, defaultPhone);
                }

                DataRow row = dtBranch.Rows[0];
                string name = GetFirstAvailableColumnValue(row, "Branch_Name", "Name", "BranchName");
                string address = GetFirstAvailableColumnValue(row, "Address", "Branch_Address", "Location", "BranchLocation", "BranchAddress");
                string phone = GetFirstAvailableColumnValue(row, "Phone_No", "PhoneNo", "Contact_No", "ContactNo");

                if (string.IsNullOrWhiteSpace(name))
                {
                    name = defaultName;
                }

                if (string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(phone))
                {
                    var invoiceInfo = TryGetBranchInfoFromAfterSaleInvoice(name);
                    if (string.IsNullOrWhiteSpace(address))
                    {
                        address = invoiceInfo.address;
                    }
                    if (string.IsNullOrWhiteSpace(phone))
                    {
                        phone = invoiceInfo.phone;
                    }
                    if (string.IsNullOrWhiteSpace(name) && !string.IsNullOrWhiteSpace(invoiceInfo.name))
                    {
                        name = invoiceInfo.name;
                    }
                }

                if (string.IsNullOrWhiteSpace(address))
                {
                    address = "Address not available";
                }

                return (name, address ?? string.Empty, phone ?? string.Empty);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"⚠️ Failed to read branch info for pre-invoice: {ex.Message}");
                return (defaultName, defaultAddress, defaultPhone);
            }
        }

        private string GetFirstAvailableColumnValue(DataRow row, params string[] candidates)
        {
            if (row == null || candidates == null)
            {
                return string.Empty;
            }

            foreach (string column in candidates)
            {
                if (string.IsNullOrWhiteSpace(column) || !row.Table.Columns.Contains(column))
                {
                    continue;
                }

                return Convert.ToString(row[column]) ?? string.Empty;
            }

            return string.Empty;
        }

        private byte[] BuildBookingQrPngBytes(string bookingNo)
        {
            try
            {
                string payload = (bookingNo ?? string.Empty).Trim();
                string qrUrl = "https://quickchart.io/qr?size=700&margin=2&format=png&text=" + HttpUtility.UrlEncode(payload);
                using (var webClient = new WebClient())
                {
                    return webClient.DownloadData(qrUrl);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"⚠️ QR generation failed for booking {bookingNo}: {ex.Message}");
                return null;
            }
        }

        private (string name, string address, string phone) TryGetBranchInfoFromAfterSaleInvoice(string expectedBranchName)
        {
            try
            {
                DataTable dt = aftersaleinvoicebl.GetInvoice();
                if (dt == null || dt.Rows.Count == 0)
                {
                    return (string.Empty, string.Empty, string.Empty);
                }

                DataRow selectedRow = null;
                if (!string.IsNullOrWhiteSpace(expectedBranchName) && dt.Columns.Contains("Branch_Name"))
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        string rowBranchName = Convert.ToString(row["Branch_Name"]);
                        if (string.Equals(rowBranchName, expectedBranchName, StringComparison.OrdinalIgnoreCase))
                        {
                            selectedRow = row;
                            break;
                        }
                    }
                }

                if (selectedRow == null)
                {
                    selectedRow = dt.Rows[0];
                }

                string name = GetFirstAvailableColumnValue(selectedRow, "Branch_Name");
                string address = GetFirstAvailableColumnValue(selectedRow, "Address");
                string phone = GetFirstAvailableColumnValue(selectedRow, "Phone_No");
                return (name, address, phone);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"⚠️ AfterSaleInvoice fallback for branch info failed: {ex.Message}");
                return (string.Empty, string.Empty, string.Empty);
            }
        }

        private decimal ParseDecimalInvariant(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return 0m;
            }

            if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal parsed))
            {
                return parsed;
            }

            return decimal.TryParse(value, NumberStyles.Any, CultureInfo.CurrentCulture, out parsed) ? parsed : 0m;
        }

        private decimal ResolveDiscountAmount(decimal totalAmount, string discountText)
        {
            string raw = (discountText ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(raw))
            {
                return 0m;
            }

            if (raw.EndsWith("%", StringComparison.Ordinal))
            {
                string pctText = raw.TrimEnd('%').Trim();
                decimal percentage = ParseDecimalInvariant(pctText);
                if (percentage <= 0)
                {
                    return 0m;
                }

                return Math.Round(totalAmount * percentage / 100m, 2);
            }

            return ParseDecimalInvariant(raw);
        }

        protected void DateOrTime_Changed(object sender, EventArgs e)
        {
            lblTimeError.Text = "";
            DateTime bookingDate;
            TimeSpan bookingTime;

            // Try parse inputs
            if (DateTime.TryParse(dtBookingDate.Text, out bookingDate) &&
                TimeSpan.TryParse(txtTime.Text, out bookingTime))
            {
                DateTime bookingDateTime = bookingDate.Date + bookingTime;
                DateTime current = DateTime.Now;

                // Validation 1️⃣: Past time not allowed
                if (bookingDateTime < current)
                {
                    lblTimeError.Text = "You cannot select a past date or time!";
                    divPaymentSection.Visible = false;
                    return;
                }


                // ✅ Validation passed
                lblTimeError.Text = "";

                ApplyPaymentSectionVisibility();
            }
            else
            {
                lblTimeError.Text = "Please enter a valid date and time.";
                divPaymentSection.Visible = false;
            }
        }

        protected void CalculateRemainingAmount()
        {
            try
            {
                // --- Core variables ---
                decimal total = 0m, discountValue = 0m, afterDiscount = 0m;
                decimal receivedAmount = 0m, cashAmount = 0m, bankAmount = 0m, remainingAmount = 0m;

                // --- Parse total ---
                total = ParseDecimalInvariant(txtTotal.Text);
                afterDiscount = total;

                // --- Parse Discount (supports both % and amount) ---
                string discountText = (txtDiscount.Text ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(discountText))
                {
                    if (discountText.Contains("%"))
                    {
                        discountText = discountText.Replace("%", "").Trim();
                        discountValue = ParseDecimalInvariant(discountText);
                        afterDiscount = total - (total * discountValue / 100m);
                    }
                    else
                    {
                        discountValue = ParseDecimalInvariant(discountText);
                        afterDiscount = total - discountValue;
                    }
                }

                // --- Sanity check ---
                if (afterDiscount < 0) afterDiscount = 0;

                // --- Parse payment method ---
                int.TryParse(ddlPaymentMethod.SelectedValue, out int paymentMethodId);

                // --- Parse received amounts based on selection ---
                if (paymentMethodId == 3) // Split
                {
                    cashAmount = ParseDecimalInvariant(txtCashReceivedAmount.Text);
                    bankAmount = ParseDecimalInvariant(txtBankReceivedAmount.Text);
                    receivedAmount = cashAmount + bankAmount;
                }
                else // Single or no method
                {
                    receivedAmount = ParseDecimalInvariant(txtReceivedAmount.Text);
                }

                // --- Calculate remaining ---
                remainingAmount = afterDiscount - receivedAmount;
                if (remainingAmount < 0) remainingAmount = 0;

                // --- Update UI fields ---
                txtAfterDiscount.Text = afterDiscount.ToString("0.00");
                txtRemainingAmount.Text = remainingAmount.ToString("0.00");

                // --- Optional Debugging ---
                Debug.WriteLine($"[CALC] Total={total}, Discount={discountValue}, AfterDiscount={afterDiscount}, Received={receivedAmount}, Remaining={remainingAmount}, Cash={cashAmount}, Bank={bankAmount}, Method={paymentMethodId}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("❌ Error in CalculateRemainingAmount: " + ex.Message);
            }
        }



        // --- DISCOUNT CHANGE HANDLER ---
        protected void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            CalculateRemainingAmount();
        }

        // --- RECEIVED AMOUNT CHANGE HANDLER ---
        protected void txtReceivedAmount_TextChanged(object sender, EventArgs e)
        {
            CalculateRemainingAmount();
        }



        //        protected async void btnSave_Click(object sender, EventArgs e)
        //        {
        //            // Reset old errors
        //            lblphoneError.Text = "";
        //            lblCustomerNameError.Text = "";
        //            lblDateError.Text = "";
        //            lblTimeError.Text = "";
        //            statusLabel.Text = "";

        //            bool isValid = true;

        //            // Validate Phone Number
        //            if (string.IsNullOrWhiteSpace(txtphone.Text) || txtphone.Text.Length != 13 || !txtphone.Text.StartsWith("+92"))
        //            {
        //                lblphoneError.CssClass = "error";
        //                lblphoneError.Text = "Phone must start with +92 and be 13 digits long.";
        //                isValid = false;
        //            }

        //            // Validate Customer Name
        //            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
        //            {
        //                lblCustomerNameError.CssClass = "error";
        //                lblCustomerNameError.Text = "Customer name is required.";
        //                isValid = false;
        //            }

        //            // Validate Booking Date
        //            if (string.IsNullOrWhiteSpace(dtBookingDate.Text))
        //            {
        //                lblDateError.CssClass = "error";
        //                lblDateError.Text = "Booking date is required.";
        //                isValid = false;
        //            }

        //            // Validate Time
        //            if (string.IsNullOrWhiteSpace(txtTime.Text))
        //            {
        //                lblTimeError.CssClass = "error";
        //                lblTimeError.Text = "Booking time is required.";
        //                isValid = false;
        //            }

        //            // Validate at least one Service OR Deal
        //            var dtServices = Session["BookingServices"] as DataTable;
        //            var dtDeals = Session["BookingDeal"] as DataTable;

        //            bool hasServices = dtServices != null && dtServices.Rows.Count > 0;
        //            bool hasDeals = dtDeals != null && dtDeals.Rows.Count > 0;

        //            if (!hasServices && !hasDeals)
        //            {
        //                statusLabel.CssClass = "error";
        //                statusLabel.Text = "Please add at least one service or a deal before saving.";
        //                isValid = false;
        //            }

        //            // Stop here if validation failed
        //            if (!isValid)
        //            {
        //                System.Diagnostics.Debug.WriteLine("❌ Validation failed. Booking not saved.");
        //                return;
        //            }

        //            try
        //            {


        //                // Create/Get Customer
        //                int customerId;
        //                if (txtCustomerName.Enabled) // New Customer
        //                {
        //                    DataTable customerDt = bookingbl.InsertCustomer(
        //                        txtCustomerName.Text,
        //                        txtphone.Text,
        //                        DateTime.Now,
        //                         Convert.ToInt32(BranchId),
        //                        userId

        //                    );
        //                    customerId = bookingbl.GetCustomerIdByPhone(txtphone.Text);
        //                }
        //                else
        //                {
        //                    customerId = bookingbl.GetCustomerIdByPhone(txtphone.Text);
        //                }

        //                // Build unified booking JSON (services + deal-services rows)
        //                string bookingDetailsJson = BuildBookingDetailsJson();

        //                // Convert inputs
        //                DateTime bookingDate = DateTime.Parse(dtBookingDate.Text, CultureInfo.InvariantCulture);
        //                TimeSpan bookingTime = TimeSpan.Parse(txtTime.Text, CultureInfo.InvariantCulture);



        //                // Call BL




        //                decimal totalAmount = 0m;


        //                if (!decimal.TryParse(txtTotal.Text, NumberStyles.Number, CultureInfo.InvariantCulture, out totalAmount))
        //                {

        //                    decimal.TryParse(txtTotal.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out totalAmount);
        //                }

        //                var result = bookingbl.InsertBooking(
        //    bookingDetailsJson,
        //    txtphone.Text,
        //    customerId,
        //    bookingDate,
        //    bookingTime,
        //    BranchId,
        //    userId,
        //    totalAmount
        //);

        //                int bookingId = result.bookingId;
        //                string bookingNo = result.bookingNo;


        //                // 🔹 Trigger Pusher Event (Real-Time Update to React Native)
        //                var options = new PusherServer.PusherOptions
        //                {
        //                    Cluster = ConfigurationManager.AppSettings["PusherCluster"],
        //                    Encrypted = true
        //                };

        //                var pusher = new PusherServer.Pusher(
        //                    ConfigurationManager.AppSettings["PusherAppId"],
        //                    ConfigurationManager.AppSettings["PusherKey"],
        //                    ConfigurationManager.AppSettings["PusherSecret"],
        //                    options
        //                );

        //                // 🔹 Prepare event data
        //                var pusherData = new
        //                {
        //                    bookingId = customerId,
        //                    customerName = txtCustomerName.Text,
        //                    phone = txtphone.Text,
        //                    bookingDate = bookingDate.ToString("yyyy-MM-dd"),
        //                    bookingTime = bookingTime.ToString(@"hh\:mm"),
        //                    totalAmount = totalAmount
        //                };

        //                // 🔹 Trigger event
        //                pusher.TriggerAsync("booking-events-" + BranchId, "booking-created", pusherData).GetAwaiter().GetResult();




        //                System.Diagnostics.Debug.WriteLine("✔️ Booking saved successfully!" + pusherData);
        //                // Success message update
        //                statusLabel.CssClass = "success";
        //                statusLabel.Text = $"✔️ Booking saved successfully! (Booking No: {bookingNo})";

        //                // 🔹 Send WhatsApp message (async, fire-and-forget)
        //                try
        //                {
        //                    await SendWhatsAppMessage(
        //txtphone.Text,
        //txtCustomerName.Text,
        //bookingDate,
        //bookingTime,
        //bookingNo
        //);
        //                }
        //                catch (Exception ex)
        //                {
        //                    System.Diagnostics.Debug.WriteLine("❌ Total Amount Parse Error: " + ex.Message);
        //                    totalAmount = 0m;
        //                }
        //                finally
        //                {

        //                    handleRest();
        //                }




        //            }
        //            catch (Exception ex)
        //            {
        //                statusLabel.CssClass = "error";
        //                statusLabel.Text = "❌ Error saving booking: " + ex.Message;
        //                System.Diagnostics.Debug.WriteLine("❌ Error while saving booking: " + ex.ToString());
        //            }
        //        }

        protected async void btnSave_Click(object sender, EventArgs e)
        {
            Debug.WriteLine($"Raw Date Text: {dtBookingDate.Text} | Server Time: {DateTime.Now}");

            // Reset errors
            lblphoneError.Text = "";
            lblCustomerNameError.Text = "";
            lblCustomerSourceError.Text = "";
            lblCustomerSourceError.Visible = false;
            lblDateError.Text = "";
            lblTimeError.Text = "";
            statusLabel.Text = "";

            bool isValid = true;

            // ✅ YAHAN in 3 lines ko paste karo 👇
            if (string.IsNullOrWhiteSpace(Request[txtReceivedAmount.UniqueID]))
                txtReceivedAmount.Text = "0";
            if (string.IsNullOrWhiteSpace(Request[txtCashReceivedAmount.UniqueID]))
                txtCashReceivedAmount.Text = "0";
            if (string.IsNullOrWhiteSpace(Request[txtBankReceivedAmount.UniqueID]))
                txtBankReceivedAmount.Text = "0";

            // --- DATE & TIME VALIDATION ---
            if (!DateTime.TryParseExact(dtBookingDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime bookingDate))
            {
                lblDateError.CssClass = "error";
                lblDateError.Text = "Please select a valid booking date.";
                isValid = false;
            }


            if (!TimeSpan.TryParse(txtTime.Text, out TimeSpan bookingTime))
            {
                lblTimeError.CssClass = "error";
                lblTimeError.Text = "Please select a valid booking time.";
                isValid = false;
            }


            if (!isValid)
            {
                statusLabel.CssClass = "error";
                statusLabel.Text = "Please fix the highlighted errors.";
                return;
            }

            bool isFutureBooking = IsFutureBooking(bookingDate, bookingTime);

            // --- BASIC VALIDATION ---
            if (string.IsNullOrWhiteSpace(txtphone.Text) || txtphone.Text.Length != 13 || !txtphone.Text.StartsWith("+92"))
            {
                lblphoneError.CssClass = "error";
                lblphoneError.Text = "Phone must start with +92 and be 13 digits long.";
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                lblCustomerNameError.CssClass = "error";
                lblCustomerNameError.Text = "Customer name is required.";
                isValid = false;
            }

            // --- SERVICE / DEAL VALIDATION ---
            var dtServices = Session["BookingServices"] as DataTable;
            var dtDeals = Session["BookingDeal"] as DataTable;
            bool hasServices = dtServices?.Rows.Count > 0;
            bool hasDeals = dtDeals?.Rows.Count > 0;

            if (!hasServices && !hasDeals)
            {
                statusLabel.CssClass = "error";
                statusLabel.Text = "Please add at least one service or deal before saving.";
                isValid = false;
            }

            // --- PAYMENT PARSING ---
            int.TryParse(ddlPaymentMethod.SelectedValue, out int paymentMethodId);

            decimal.TryParse(txtAfterDiscount.Text, out decimal afterDiscount);
            decimal.TryParse(txtRemainingAmount.Text, out decimal remainingAmount);

            // Initialize variables safely
            decimal receivedAmount = 0, cashAmount = 0, bankAmount = 0, totalEnteredAmount = 0;
            //string discountValue = txtDiscount.Text.Trim(); // store exactly as user entered (e.g. "10%" or "500")
            string input = txtDiscount.Text.Trim();
            string discountValue = "0"; // default
            if (!string.IsNullOrWhiteSpace(input))
            {
                // Regex: allows digits, optionally followed by a single '%'
                if (System.Text.RegularExpressions.Regex.IsMatch(input, @"^\d+%?$"))
                {
                    discountValue = input;
                }
                else
                {
                    statusLabel.CssClass = "error";
                    statusLabel.Text = "Invalid discount format! Please enter only numbers or numbers with %.";
                    isValid = false;

                }
            };
            // 🔹 CASE 1: Split Payment (PaymentMethodId = 3)
            if (paymentMethodId == 3)
            {
                
                decimal.TryParse(txtCashReceivedAmount.Text, out cashAmount);
                decimal.TryParse(txtBankReceivedAmount.Text, out bankAmount);

                // receivedAmount is total of both
                receivedAmount = cashAmount + bankAmount;
                totalEnteredAmount = receivedAmount;
                if (cashAmount <= 0 || bankAmount <= 0)
                {
                    statusLabel.CssClass = "error";
                    statusLabel.Text = "If the selected payment method is cash or bank, you must enter the amount in both fields.";
                    isValid = false;
                }
            }
            // 🔹 CASE 2: Cash Payment (PaymentMethodId = 1)
            else if (paymentMethodId == 1)
            {
                decimal.TryParse(txtReceivedAmount.Text, out receivedAmount);
                cashAmount = receivedAmount;
                bankAmount = 0;
                totalEnteredAmount = receivedAmount;
            }
            // 🔹 CASE 3: Bank Payment (PaymentMethodId = 2)
            else if (paymentMethodId == 2)
            {
                decimal.TryParse(txtReceivedAmount.Text, out receivedAmount);
                bankAmount = receivedAmount;
                cashAmount = 0;
                totalEnteredAmount = receivedAmount;
            }
            // 🔹 CASE 4: No payment method selected yet
            else if (paymentMethodId == 0)
            {
                // check if any amount is entered
                decimal.TryParse(txtReceivedAmount.Text, out receivedAmount);
                decimal.TryParse(txtCashReceivedAmount.Text, out cashAmount);
                decimal.TryParse(txtBankReceivedAmount.Text, out bankAmount);

                totalEnteredAmount = receivedAmount + cashAmount + bankAmount;

                if (totalEnteredAmount > 0)
                {
                    // ❌ user entered amount but didn't select payment method
                    statusLabel.CssClass = "error";
                    statusLabel.Text = "Please select a payment method for the entered amount.";
                    isValid = false;

                    // ⚠️ don't reset values (user may correct method selection)
                    return;
                }
                else
                {
                    // no amount entered at all
                    cashAmount = 0;
                    bankAmount = 0;
                    receivedAmount = 0;
                    totalEnteredAmount = 0;
                }
            }


            // 2️⃣ If payment method selected → At least one amount must be entered
            if (paymentMethodId > 0 && totalEnteredAmount <= 0)
            {
                statusLabel.CssClass = "error";
                statusLabel.Text = "Please enter received amount for the selected payment method.";
                isValid = false;
            }
            // No min/max validation on received amount – zyada ya kam dono allow (BookingForm)

            // Server-side guard: monthly executive discount can be used only once per calendar month.
            if (!ValidateExecutiveDiscountBeforeSave(bookingDate))
            {
                statusLabel.CssClass = "error";
                statusLabel.Text = "Executive discount validation failed. Please review selected discount type.";
                isValid = false;
            }



            // --- STOP IF VALIDATION FAILS ---
            if (!isValid)
            {
                Debug.WriteLine("❌ Validation failed. Booking not saved.");
                return;
            }

            try
            {
                // --- CUSTOMER CREATION / UPDATE ---
                int customerId;
                if (txtCustomerName.Enabled)
                {
                    // New customer - validate source is selected (required)
                    int sourceId = 0;
                    if (ddlCustomerSource.SelectedValue == "0" || string.IsNullOrEmpty(ddlCustomerSource.SelectedValue))
                    {
                        // Show error near Customer Source dropdown
                        lblCustomerSourceError.Text = "Customer Source is required.";
                        lblCustomerSourceError.Visible = true;
                        lblCustomerSourceError.CssClass = "error-message";
                        isValid = false;
                    }
                    else
                    {
                        sourceId = Convert.ToInt32(ddlCustomerSource.SelectedValue);
                        lblCustomerSourceError.Visible = false;
                        lblCustomerSourceError.Text = "";
                    }

                    if (!isValid)
                    {
                        return;
                    }

                    bookingbl.InsertCustomer(txtCustomerName.Text.Trim(), txtphone.Text.Trim(), DateTime.Now, Convert.ToInt32(BranchId), userId, sourceId);
                }
                else
                {
                    // Existing customer - check if source needs to be updated
                    customerId = GetCustomerIdByPhoneSafe(txtphone.Text.Trim());
                    int? existingSourceId = GetCustomerSourceIdByPhoneSafe(txtphone.Text.Trim());
                    
                    // If existing customer has NULL source and user selected a source, update it
                    if (!existingSourceId.HasValue && ddlCustomerSource.Enabled && ddlCustomerSource.SelectedValue != "0" && !string.IsNullOrEmpty(ddlCustomerSource.SelectedValue))
                    {
                        int selectedSourceId = Convert.ToInt32(ddlCustomerSource.SelectedValue);
                        bookingbl.UpdateCustomerSource(customerId, selectedSourceId, userId);
                        System.Diagnostics.Debug.WriteLine($"✅ Updated customer source: CustomerId={customerId}, SourceId={selectedSourceId}");
                    }
                }

                customerId = GetCustomerIdByPhoneSafe(txtphone.Text.Trim());
                if (customerId == 0)
                {
                    throw new Exception("Unable to resolve selected customer. Please re-select customer from lookup.");
                }

                // --- BOOKING JSON ---
                string bookingDetailsJson = BuildBookingDetailsJson();

                // --- TOTAL AMOUNT ---
                decimal.TryParse(txtTotal.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal totalAmount);

                // --- INSERT BOOKING ---
                var result = bookingbl.InsertBooking(
                    bookingDetailsJson,
                    txtphone.Text,
                    customerId,
                    bookingDate,
                    bookingTime,
                    BranchId,
                    userId,
                    totalAmount,
                    discountValue,
                    afterDiscount,
                    paymentMethodId,
                    totalEnteredAmount,  // use actual entered amount
                    remainingAmount,
                    isFutureBooking,
                    cashAmount,
                    bankAmount
                );

                int bookingId = result.bookingId;
                string bookingNo = result.bookingNo;

                // --- PUSHER EVENT ---
                var pusher = new PusherServer.Pusher(
                    ConfigurationManager.AppSettings["PusherAppId"],
                    ConfigurationManager.AppSettings["PusherKey"],
                    ConfigurationManager.AppSettings["PusherSecret"],
                    new PusherServer.PusherOptions
                    {
                        Cluster = ConfigurationManager.AppSettings["PusherCluster"],
                        Encrypted = true
                    }
                );

                var pusherData = new
                {
                    bookingId,
                    customerName = txtCustomerName.Text,
                    phone = txtphone.Text,
                    bookingDate = bookingDate.ToString("yyyy-MM-dd"),
                    bookingTime = bookingTime.ToString(@"hh\:mm"),
                    totalAmount
                };

                await pusher.TriggerAsync($"booking-events-{BranchId}", "booking-created", pusherData);

                // Booking flow now sends only text confirmation (no pre-invoice PDF).
                try
                {
                    await SendWhatsAppMessage(txtphone.Text, txtCustomerName.Text, bookingTime, bookingNo, totalEnteredAmount);
                }
                catch (Exception ex)
                {
                    Debug.WriteLine($"⚠️ Booking confirmation WhatsApp send failed: {ex.Message}");
                    Debug.WriteLine($"⚠️ Booking confirmation WhatsApp exception detail: {ex}");
                }

                handleRest();
                // --- SUCCESS ---
                statusLabel.CssClass = "success";
                statusLabel.Text = $"✔️ Booking saved successfully! (Booking No: {bookingNo})";
            }
            catch (Exception ex)
            {
                statusLabel.CssClass = "error";
                statusLabel.Text = "❌ Error saving booking: " + ex.Message;
                Debug.WriteLine($"❌ Error while saving booking: {ex}");
            }
        }

        protected void chkSelect_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chkSelect = (CheckBox)sender;
            GridViewRow row = (GridViewRow)chkSelect.NamingContainer;
            Label lblCusName = (Label)row.FindControl("lblCusName");
            Label lblmobile = (Label)row.FindControl("lblmobile");

            Debug.WriteLine("========" + chkSelect.Checked + "=====");

            if (chkSelect.Checked)
            {
                // Existing customer selected from grid
                txtCustomerName.Text = lblCusName.Text;
                txtCustomerName.Enabled = false;
                txtphone.Text = lblmobile.Text;
                txtphone.Enabled = false;

                // Uncheck all other checkboxes in the GridView
                foreach (GridViewRow gridViewRow in grdCus.Rows)
                {
                    if (gridViewRow != row)
                    {
                        CheckBox otherCheckbox = (CheckBox)gridViewRow.FindControl("chkSelect");
                        otherCheckbox.Checked = false;
                    }
                }

                FillFieldsFromCustomer(txtphone.Text, lblCusName.Text);
            }
            else
            {
                ResetCustomerSelectionState();
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "HidePopup", "closeModal();", true);
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            ExecuteLookupSearch((txtSearch.Text ?? string.Empty).Trim());
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            // Lookup reset should only reset lookup/filter state.
            txtSearch.Text = "";
            DataTable dt = servicesalebl.GetCustomerName(GetCurrentBranchId());
            BindCustomerLookupGrid(dt);
            lblNoRecordsFound.Visible = false;
            lblNoRecordsFound.Text = "";
        }


        // ---------- Helpers ----------

        // Unified JSON builder (services + each deal's services as separate rows)
        private string BuildBookingDetailsJson()
        {
            var list = new List<object>();

            // 1) Plain Services
            var dtServices = Session["BookingServices"] as DataTable;
            if (dtServices != null)
            {
                foreach (DataRow r in dtServices.Rows)
                {
                    string serviceId = Convert.ToString(r["ServiceId"]);
                    decimal servicePrice = 0m;
                    if (r["ServicePrice"] != DBNull.Value) servicePrice = Convert.ToDecimal(r["ServicePrice"]);

                    list.Add(new
                    {
                        ServiceId = serviceId,
                        ServicePrice = servicePrice,
                        ServiceProviderId = 0,   // per your current requirement
                        DealId = 0,
                        DealPrice = 0m
                    });
                }
            }

            // 2) Deals -> expand to per-service rows
            var dtDeals = Session["BookingDeal"] as DataTable;
            if (dtDeals != null)
            {
                foreach (DataRow d in dtDeals.Rows)
                {
                    int dealId = Convert.ToInt32(d["Deal_Id"]);
                    decimal dealPrice = 0m;
                    if (d["Deal_Price"] != DBNull.Value) dealPrice = Convert.ToDecimal(d["Deal_Price"]);

                    // TODO: Adjust method/column names to your DAL
                    // Must return rows with "Service_Id" (ids of services inside the deal)
                    DataTable dealSvc = bookingbl.GetDealServices(dealId);

                    if (dealSvc != null && dealSvc.Rows.Count > 0)
                    {
                        foreach (DataRow s in dealSvc.Rows)
                        {
                            string svcId = Convert.ToString(s["Service_Id"]);

                            list.Add(new
                            {
                                ServiceId = svcId,     // deal ke andar wali service id
                                ServicePrice = 0m,     // deal rows me service price 0
                                ServiceProviderId = 0,
                                DealId = dealId,
                                DealPrice = dealPrice  // repeat per row (server par distinct sum karein)
                            });
                        }
                    }
                    else
                    {
                        // Optional: Agar mapping nahi mili to fallback ek single row
                        // list.Add(new { ServiceId = "0", ServicePrice = 0m, ServiceProviderId = 0, DealId = dealId, DealPrice = dealPrice });
                    }
                }
            }

            return JsonConvert.SerializeObject(list);
        }





    }
}


