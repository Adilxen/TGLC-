using MiddleLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class ExecutiveDiscountConfig : System.Web.UI.Page
    {
        private readonly ExecutiveCustomerBL execbl = new ExecutiveCustomerBL();
        private readonly CustomerInsertBL insertcustomer = new CustomerInsertBL();
        private int userId;
        private int branchId;

        private Dictionary<long, Tuple<string, decimal, decimal>> _discountGroupById;

        private const string CustSelectCheckboxId = "chkCustSelect";

        private const string ApplyModeOne = "one";
        private const string ApplyModeAll = "all";
        private const string ApplyModeSelected = "selected";

        private const string MainTabPolicy = "policy";
        private const string MainTabApply = "apply";

        private const string ApplyDiscountModePolicy = "policy";
        private const string ApplyDiscountModeCustom = "custom";

        private string ApplyBranchRequiredMessage =>
            IsSuperAdminUserSession(Session) ? BranchDropdownRequiredMessage : BranchSelectionRequiredMessage;

        protected string MaskExecutiveQrCode(object value)
        {
            return Server.HtmlEncode(MaskExecutiveQrForDisplay(Convert.ToString(value)));
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null) userId = Convert.ToInt32(Session["User_Id"]);

            if (!IsPostBack)
            {
                if (!EnsureAuditUser()) return;
                try
                {
                    BindExecutiveBranchDropDown(ddlExecBranch, Session, insertcustomer.GetBranch());
                }
                catch
                {
                    // dropdown may stay empty if branch list fails
                }
            }

            branchId = GetExecutiveModuleBranchId(Session, ddlExecBranch);
            UpdateBranchContextPanels();

            if (!IsPostBack)
            {
                SetActiveMainTab(MainTabPolicy);
                BindPolicyGrid();
                BindCustomers(null);
                BindApplyPolicyDropdown(null);
            }
        }

        protected void ddlExecBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            branchId = GetExecutiveModuleBranchId(Session, ddlExecBranch);
            UpdateBranchContextPanels();
            SetActiveMainTab(MainTabApply);
            ClearPageMessages();
            ClearPolicyForm();
            BindPolicyGrid();
            BindCustomers(string.IsNullOrWhiteSpace(txtCustSearch.Text) ? null : txtCustSearch.Text.Trim());
        }

        private void UpdateBranchContextPanels()
        {
            branchId = GetExecutiveModuleBranchId(Session, ddlExecBranch);
            bool ok = HasExecutiveModuleBranchContext(Session, ddlExecBranch);
            if (pnlBranchScope != null) pnlBranchScope.Visible = !ok;
            if (pnlBranchOk != null)
            {
                pnlBranchOk.Visible = false;
                litBranchOk.Text = string.Empty;
            }
            if (litBranchScope != null)
            {
                litBranchScope.Text = HttpUtility.HtmlEncode(
                    IsSuperAdminUserSession(Session) ? BranchDropdownRequiredMessage : BranchSelectionRequiredMessage);
            }
        }

        /// <summary>Persists which Bootstrap main tab should stay active after postback (Discount Policy vs Apply).</summary>
        private void SetActiveMainTab(string tab)
        {
            if (hdnActiveMainTab == null) return;
            hdnActiveMainTab.Value = string.IsNullOrWhiteSpace(tab) ? MainTabPolicy : tab.Trim();
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            if (IsPostBack)
                RestoreMainTabAfterPostBack();
        }

        /// <summary>Bootstrap tabs reset on full postback; re-activate the Apply tab when the last action was on that tab.</summary>
        private void RestoreMainTabAfterPostBack()
        {
            if (hdnActiveMainTab == null) return;
            string tab = hdnActiveMainTab.Value ?? MainTabPolicy;
            if (!string.Equals(tab, MainTabApply, StringComparison.OrdinalIgnoreCase))
                return;

            ScriptManager.RegisterStartupScript(this, GetType(), "ExecDiscountRestoreApplyTab",
                "setTimeout(function(){var n=document.getElementById('tabApplyNav');if(n&&window.bootstrap){bootstrap.Tab.getOrCreateInstance(n).show();}},0);",
                true);
        }

        private void RefreshCustomerGrid()
        {
            string s = string.IsNullOrWhiteSpace(txtCustSearch.Text) ? null : txtCustSearch.Text.Trim();
            BindCustomers(s);
        }

        private void ClearPageMessages()
        {
            pnlPageError.Visible = false;
            pnlPageSuccess.Visible = false;
            litPageError.Text = string.Empty;
            litPageSuccess.Text = string.Empty;
        }

        private void DisplaySuccessMessage(string message)
        {
            pnlPageError.Visible = false;
            litPageError.Text = string.Empty;
            pnlPageSuccess.Visible = true;
            litPageSuccess.Text = HttpUtility.HtmlEncode(message ?? string.Empty);
        }

        private void DisplayErrorMessage(string message)
        {
            pnlPageSuccess.Visible = false;
            litPageSuccess.Text = string.Empty;
            pnlPageError.Visible = true;
            litPageError.Text = HttpUtility.HtmlEncode(message ?? string.Empty);
        }

        private bool EnsureAuditUser()
        {
            if (userId > 0) return true;
            DisplayErrorMessage("Your session has expired. Please sign in again and retry.");
            return false;
        }

        private void LogServerError(string action, Exception ex)
        {
            System.Diagnostics.Trace.TraceError("ExecutiveDiscountConfig error during {0}. UserId={1}, BranchId={2}, Message={3}", action, userId, branchId, ex.Message);
        }

        private void ClearModalError()
        {
            lblApplyModalError.Visible = false;
            lblApplyModalError.Text = string.Empty;
        }

        private void ShowModalError(string message)
        {
            lblApplyModalError.Visible = true;
            lblApplyModalError.Text = HttpUtility.HtmlEncode(message ?? string.Empty);
        }

        private static string FormatPercentDecimal(decimal p)
        {
            return p.ToString("0.##", CultureInfo.InvariantCulture) + "%";
        }

        private static string FriendlyPolicyNameFromListItem(ListItem li)
        {
            if (li == null || string.IsNullOrWhiteSpace(li.Text)) return "policy";
            string t = li.Text.Trim();
            int i = t.IndexOf(" (", StringComparison.Ordinal);
            if (i > 0) return t.Substring(0, i).Trim();
            return t;
        }

        #region Tab 1 - Policies

        private void BindPolicyGrid()
        {
            branchId = GetExecutiveModuleBranchId(Session, ddlExecBranch);
            UpdateBranchContextPanels();
            if (!HasExecutiveModuleBranchContext(Session, ddlExecBranch))
            {
                grdPolicies.DataSource = null;
                grdPolicies.DataBind();
                BindApplyPolicyDropdown(null);
                return;
            }

            DataTable dt = execbl.GetDiscountGroups(true, branchId);
            grdPolicies.DataSource = dt;
            grdPolicies.DataBind();
            BindApplyPolicyDropdown(null);
        }

        private void ClearPolicyForm()
        {
            hdnEditingPolicyId.Value = "0";
            txtPolName.Text = string.Empty;
            txtPolMonthly.Text = string.Empty;
            txtPolRegular.Text = string.Empty;
        }

        protected void btnNewPolicy_Click(object sender, EventArgs e)
        {
            SetActiveMainTab(MainTabPolicy);
            ClearPageMessages();
            ClearPolicyForm();
        }

        protected void btnSavePolicy_Click(object sender, EventArgs e)
        {
            SetActiveMainTab(MainTabPolicy);
            ClearPageMessages();
            if (!EnsureAuditUser()) return;

            long groupId = 0;
            long.TryParse(hdnEditingPolicyId.Value, out groupId);

            string name = txtPolName.Text == null ? string.Empty : txtPolName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                DisplayErrorMessage("Policy name is required.");
                return;
            }

            decimal monthly, regular;
            if (!decimal.TryParse(txtPolMonthly.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out monthly)
                || !decimal.TryParse(txtPolRegular.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out regular))
            {
                DisplayErrorMessage("Enter valid Monthly % and Regular %.");
                return;
            }
            if (monthly < 0 || monthly > 100 || regular < 0 || regular > 100)
            {
                DisplayErrorMessage("Percentages must be between 0 and 100.");
                return;
            }
            if (monthly == 0m && regular == 0m)
            {
                DisplayErrorMessage("Monthly % and Regular % cannot both be 0. Enter at least one value greater than 0.");
                return;
            }

            if (!HasExecutiveModuleBranchContext(Session, ddlExecBranch))
            {
                DisplayErrorMessage(ApplyBranchRequiredMessage);
                return;
            }

            branchId = GetExecutiveModuleBranchId(Session, ddlExecBranch);

            try
            {
                bool creatingNew = groupId == 0;
                DataTable res = execbl.UpsertDiscountGroup(groupId, name, monthly, regular, null, true, branchId, userId);
                long savedId = groupId;
                if (res != null && res.Rows.Count > 0 && res.Columns.Contains("DiscountGroupId"))
                    savedId = Convert.ToInt64(res.Rows[0]["DiscountGroupId"]);

                BindPolicyGrid();

                if (creatingNew)
                {
                    /* New policy: empty the form so the user can create another without stale values. */
                    ClearPolicyForm();
                    DisplaySuccessMessage("Policy created successfully. Enter another or pick Edit from the list.");
                }
                else
                {
                    hdnEditingPolicyId.Value = savedId.ToString(CultureInfo.InvariantCulture);
                    LoadPolicyIntoForm(savedId);
                    DisplaySuccessMessage("Policy updated successfully.");
                }
            }
            catch (ApplicationException ex)
            {
                LogServerError("SavePolicy", ex);
                DisplayErrorMessage(ex.Message);
            }
            catch (Exception ex)
            {
                LogServerError("SavePolicy", ex);
                DisplayErrorMessage("Unable to save policy. Please try again.");
            }
        }

        private void LoadPolicyIntoForm(long policyId)
        {
            if (policyId <= 0)
            {
                ClearPolicyForm();
                return;
            }

            branchId = GetExecutiveModuleBranchId(Session, ddlExecBranch);
            if (!HasExecutiveModuleBranchContext(Session, ddlExecBranch))
            {
                ClearPolicyForm();
                return;
            }

            DataTable dt = execbl.GetDiscountGroups(true, branchId);
            if (dt == null) return;
            foreach (DataRow row in dt.Rows)
            {
                if (Convert.ToInt64(row["DiscountGroupId"]) != policyId)
                    continue;
                txtPolName.Text = row["GroupName"] != DBNull.Value ? Convert.ToString(row["GroupName"]) : string.Empty;
                txtPolMonthly.Text = row["MonthlyDiscountPercent"] != DBNull.Value
                    ? Convert.ToDecimal(row["MonthlyDiscountPercent"]).ToString("0.##", CultureInfo.InvariantCulture)
                    : string.Empty;
                txtPolRegular.Text = row["RegularDiscountPercent"] != DBNull.Value
                    ? Convert.ToDecimal(row["RegularDiscountPercent"]).ToString("0.##", CultureInfo.InvariantCulture)
                    : string.Empty;
                hdnEditingPolicyId.Value = policyId.ToString(CultureInfo.InvariantCulture);
                return;
            }
        }

        protected void grdPolicies_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            SetActiveMainTab(MainTabPolicy);
            int rowIndex = Convert.ToInt32(e.CommandArgument);
            if (rowIndex < 0 || rowIndex >= grdPolicies.Rows.Count)
            {
                DisplayErrorMessage("Invalid policy row.");
                return;
            }

            long policyId = Convert.ToInt64(grdPolicies.DataKeys[rowIndex].Value);

            if (e.CommandName == "EditPolicy")
            {
                ClearPageMessages();
                LoadPolicyIntoForm(policyId);
            }
            else if (e.CommandName == "DeletePolicy")
            {
                ClearPageMessages();
                if (!EnsureAuditUser()) return;
                if (!HasExecutiveModuleBranchContext(Session, ddlExecBranch))
                {
                    DisplayErrorMessage(ApplyBranchRequiredMessage);
                    return;
                }

                branchId = GetExecutiveModuleBranchId(Session, ddlExecBranch);
                try
                {
                    execbl.DeleteDiscountGroup(policyId, branchId, userId);
                    long editing = 0;
                    long.TryParse(hdnEditingPolicyId.Value, out editing);
                    if (editing == policyId)
                        ClearPolicyForm();
                    BindPolicyGrid();
                    DisplaySuccessMessage("Policy deactivated. It will no longer appear in the active list or in new assignments.");
                }
                catch (ApplicationException ex)
                {
                    LogServerError("DeletePolicy", ex);
                    DisplayErrorMessage(ex.Message);
                }
                catch (Exception ex)
                {
                    LogServerError("DeletePolicy", ex);
                    DisplayErrorMessage("Unable to deactivate policy. Please try again.");
                }
            }
        }

        #endregion

        #region Tab 2 - Customers & apply modal

        private void BindCustomers(string search)
        {
            branchId = GetExecutiveModuleBranchId(Session, ddlExecBranch);
            UpdateBranchContextPanels();
            RebuildDiscountGroupLookup();
            if (!HasExecutiveModuleBranchContext(Session, ddlExecBranch))
            {
                grdCustomers.DataSource = null;
                grdCustomers.DataBind();
                return;
            }

            DataTable dt = execbl.SearchExecutiveCustomers(branchId, search);
            grdCustomers.DataSource = dt;
            grdCustomers.DataBind();
        }

        private void RebuildDiscountGroupLookup()
        {
            _discountGroupById = new Dictionary<long, Tuple<string, decimal, decimal>>();
            if (!HasExecutiveModuleBranchContext(Session, ddlExecBranch))
                return;

            try
            {
                branchId = GetExecutiveModuleBranchId(Session, ddlExecBranch);
                DataTable dt = execbl.GetDiscountGroups(false, branchId);
                if (dt == null) return;
                foreach (DataRow r in dt.Rows)
                {
                    if (!dt.Columns.Contains("DiscountGroupId")) break;
                    long id = Convert.ToInt64(r["DiscountGroupId"]);
                    string name = r["GroupName"] != DBNull.Value ? Convert.ToString(r["GroupName"]) : string.Empty;
                    decimal m = r["MonthlyDiscountPercent"] != DBNull.Value ? Convert.ToDecimal(r["MonthlyDiscountPercent"]) : 0m;
                    decimal reg = r["RegularDiscountPercent"] != DBNull.Value ? Convert.ToDecimal(r["RegularDiscountPercent"]) : 0m;
                    _discountGroupById[id] = Tuple.Create(name, m, reg);
                }
            }
            catch { }
        }

        protected void grdCustomers_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
                return;

            var drv = e.Row.DataItem as DataRowView;
            if (drv == null) return;
            DataRow row = drv.Row;

            var hfName = e.Row.FindControl("hdnGridGroupName") as HiddenField;
            var hfMon = e.Row.FindControl("hdnGridGroupMonthly") as HiddenField;
            var hfReg = e.Row.FindControl("hdnGridGroupRegular") as HiddenField;

            void SetHidden(HiddenField hf, string columnName)
            {
                if (hf == null) return;
                if (row.Table.Columns.Contains(columnName) && row[columnName] != DBNull.Value)
                    hf.Value = Convert.ToString(row[columnName], CultureInfo.InvariantCulture);
                else
                    hf.Value = string.Empty;
            }

            SetHidden(hfName, "GroupName");
            SetHidden(hfMon, "GroupMonthlyPercent");
            SetHidden(hfReg, "GroupRegularPercent");

            long groupId = 0;
            if (row.Table.Columns.Contains("DiscountGroupId") && row["DiscountGroupId"] != DBNull.Value)
                long.TryParse(Convert.ToString(row["DiscountGroupId"], CultureInfo.InvariantCulture), out groupId);

            Tuple<string, decimal, decimal> ginfo;
            if (groupId > 0 && _discountGroupById != null && _discountGroupById.TryGetValue(groupId, out ginfo))
            {
                if (hfName != null && string.IsNullOrWhiteSpace(hfName.Value) && !string.IsNullOrWhiteSpace(ginfo.Item1))
                    hfName.Value = ginfo.Item1;
                if (hfMon != null && string.IsNullOrWhiteSpace(hfMon.Value))
                    hfMon.Value = ginfo.Item2.ToString(CultureInfo.InvariantCulture);
                if (hfReg != null && string.IsNullOrWhiteSpace(hfReg.Value))
                    hfReg.Value = ginfo.Item3.ToString(CultureInfo.InvariantCulture);
            }
        }

        protected void btnCustSearch_Click(object sender, EventArgs e)
        {
            SetActiveMainTab(MainTabApply);
            ClearPageMessages();
            branchId = GetExecutiveModuleBranchId(Session, ddlExecBranch);
            BindCustomers(string.IsNullOrWhiteSpace(txtCustSearch.Text) ? null : txtCustSearch.Text.Trim());
        }

        private void BindApplyPolicyDropdown(long? selectPolicyId)
        {
            ddlApplyPolicy.Items.Clear();
            ddlApplyPolicy.Items.Add(new ListItem("-- Select a policy --", "0"));
            if (!HasExecutiveModuleBranchContext(Session, ddlExecBranch))
                return;

            branchId = GetExecutiveModuleBranchId(Session, ddlExecBranch);
            DataTable dt = execbl.GetDiscountGroups(true, branchId);
            if (dt == null) return;
            foreach (DataRow row in dt.Rows)
            {
                long id = Convert.ToInt64(row["DiscountGroupId"]);
                string name = row["GroupName"] != DBNull.Value ? Convert.ToString(row["GroupName"]) : string.Empty;
                decimal m = row["MonthlyDiscountPercent"] != DBNull.Value ? Convert.ToDecimal(row["MonthlyDiscountPercent"]) : 0m;
                decimal r = row["RegularDiscountPercent"] != DBNull.Value ? Convert.ToDecimal(row["RegularDiscountPercent"]) : 0m;
                string text = string.Format(CultureInfo.InvariantCulture, "{0} ({1} / {2})", name, FormatPercentDecimal(m), FormatPercentDecimal(r));
                ddlApplyPolicy.Items.Add(new ListItem(text, id.ToString(CultureInfo.InvariantCulture)));
            }
            if (selectPolicyId.HasValue && selectPolicyId.Value > 0)
            {
                var it = ddlApplyPolicy.Items.FindByValue(selectPolicyId.Value.ToString(CultureInfo.InvariantCulture));
                if (it != null)
                {
                    ddlApplyPolicy.ClearSelection();
                    it.Selected = true;
                }
            }
        }

        private void ShowApplyModal()
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "showApplyDiscountModal",
                "setTimeout(function(){ var el=document.getElementById('applyDiscountModal'); if(el&&window.bootstrap){ bootstrap.Modal.getOrCreateInstance(el).show(); } if(typeof executiveApplyDiscountTabFromHidden==='function') executiveApplyDiscountTabFromHidden(); }, 40);", true);
        }

        private void HideApplyModal()
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "hideApplyDiscountModal",
                "setTimeout(function(){ var el=document.getElementById('applyDiscountModal'); if(el&&window.bootstrap){ bootstrap.Modal.getOrCreateInstance(el).hide(); } }, 20);", true);
        }

        private void PrepareApplyModalShell(string mode, string title, string contextLine, bool showRemarks)
        {
            hdnApplyMode.Value = mode;
            litApplyModalTitle.Text = HttpUtility.HtmlEncode(title);
            litApplyModalContext.Text = HttpUtility.HtmlEncode(contextLine);
            pnlApplyRemarks.Visible = showRemarks;
            ClearModalError();
            txtApplyRemarks.Text = string.Empty;
            BindApplyPolicyDropdown(null);
            hdnApplyDiscountMode.Value = ApplyDiscountModePolicy;
            txtApplyMonthly.Text = string.Empty;
            txtApplyRegular.Text = string.Empty;
        }

        protected void btnApplyAllCustomers_Click(object sender, EventArgs e)
        {
            SetActiveMainTab(MainTabApply);
            ClearPageMessages();
            if (!EnsureAuditUser()) return;
            branchId = GetExecutiveModuleBranchId(Session, ddlExecBranch);
            UpdateBranchContextPanels();
            if (!HasExecutiveModuleBranchContext(Session, ddlExecBranch))
            {
                DisplayErrorMessage(ApplyBranchRequiredMessage);
                return;
            }

            hdnApplyCustomerId.Value = "0";
            hdnSelectedCustomerIdsCsv.Value = string.Empty;
            PrepareApplyModalShell(
                ApplyModeAll,
                "Apply discount",
                "All executive customers in this branch.",
                true);
            ShowApplyModal();
        }

        protected void btnApplySelectedCustomers_Click(object sender, EventArgs e)
        {
            SetActiveMainTab(MainTabApply);
            ClearPageMessages();
            if (!EnsureAuditUser()) return;
            branchId = GetExecutiveModuleBranchId(Session, ddlExecBranch);
            UpdateBranchContextPanels();
            if (!HasExecutiveModuleBranchContext(Session, ddlExecBranch))
            {
                DisplayErrorMessage(ApplyBranchRequiredMessage);
                return;
            }

            string csv;
            int n;
            if (!TryBuildSelectedCustomerCsv(out csv, out n))
            {
                DisplayErrorMessage("Select at least one customer using the checkboxes.");
                return;
            }

            hdnApplyCustomerId.Value = "0";
            hdnSelectedCustomerIdsCsv.Value = csv;
            PrepareApplyModalShell(
                ApplyModeSelected,
                "Apply discount",
                string.Format(CultureInfo.InvariantCulture, "{0} selected executive customer(s).", n),
                true);
            ShowApplyModal();
        }

        private bool TryBuildSelectedCustomerCsv(out string csv, out int count)
        {
            csv = null;
            count = 0;
            var sb = new StringBuilder();
            foreach (GridViewRow row in grdCustomers.Rows)
            {
                if (row.RowType != DataControlRowType.DataRow) continue;
                var chk = row.FindControl(CustSelectCheckboxId) as CheckBox;
                var hdn = row.FindControl("hdnCustId") as HiddenField;
                if (chk == null || !chk.Checked || hdn == null || string.IsNullOrWhiteSpace(hdn.Value))
                    continue;
                if (sb.Length > 0) sb.Append(",");
                sb.Append(hdn.Value.Trim());
                count++;
            }
            if (sb.Length == 0) return false;
            csv = sb.ToString();
            return true;
        }

        protected void grdCustomers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "EditDiscount") return;

            SetActiveMainTab(MainTabApply);
            ClearPageMessages();
            if (!EnsureAuditUser()) return;
            branchId = GetExecutiveModuleBranchId(Session, ddlExecBranch);
            UpdateBranchContextPanels();
            if (!HasExecutiveModuleBranchContext(Session, ddlExecBranch))
            {
                DisplayErrorMessage(ApplyBranchRequiredMessage);
                return;
            }

            int rowIndex = Convert.ToInt32(e.CommandArgument);
            if (rowIndex < 0 || rowIndex >= grdCustomers.Rows.Count) return;

            var row = grdCustomers.Rows[rowIndex];
            var hdn = row.FindControl("hdnCustId") as HiddenField;
            var lblName = row.FindControl("lblGridCustomerName") as Label;
            var hdnG = row.FindControl("hdnGridDiscountGroupId") as HiddenField;
            var hdnM = row.FindControl("hdnGridCustomerMonthly") as HiddenField;
            var hdnR = row.FindControl("hdnGridCustomerRegular") as HiddenField;
            var hdnSrc = row.FindControl("hdnDiscountSource") as HiddenField;
            if (hdn == null) return;

            hdnApplyMode.Value = ApplyModeOne;
            hdnApplyCustomerId.Value = hdn.Value;
            hdnSelectedCustomerIdsCsv.Value = string.Empty;

            string custName = lblName != null ? lblName.Text : "Customer";
            litApplyModalTitle.Text = "Apply discount";
            litApplyModalContext.Text = HttpUtility.HtmlEncode(custName);
            pnlApplyRemarks.Visible = false;
            ClearModalError();
            txtApplyRemarks.Text = string.Empty;

            long gid = 0;
            if (hdnG != null && !string.IsNullOrWhiteSpace(hdnG.Value))
                long.TryParse(hdnG.Value, out gid);

            string src = hdnSrc != null ? (hdnSrc.Value ?? string.Empty) : string.Empty;

            BindApplyPolicyDropdown(gid > 0 ? (long?)gid : null);

            bool isIndividual = string.Equals(src, "Individual", StringComparison.OrdinalIgnoreCase);
            if (isIndividual)
            {
                hdnApplyDiscountMode.Value = ApplyDiscountModeCustom;
                txtApplyMonthly.Text = hdnM != null && !string.IsNullOrWhiteSpace(hdnM.Value) ? hdnM.Value : string.Empty;
                txtApplyRegular.Text = hdnR != null && !string.IsNullOrWhiteSpace(hdnR.Value) ? hdnR.Value : string.Empty;
            }
            else if (gid > 0)
            {
                hdnApplyDiscountMode.Value = ApplyDiscountModePolicy;
                txtApplyMonthly.Text = string.Empty;
                txtApplyRegular.Text = string.Empty;
            }
            else
            {
                hdnApplyDiscountMode.Value = ApplyDiscountModePolicy;
                txtApplyMonthly.Text = string.Empty;
                txtApplyRegular.Text = string.Empty;
            }

            ShowApplyModal();
        }

        protected void btnModalApplySave_Click(object sender, EventArgs e)
        {
            SetActiveMainTab(MainTabApply);
            ClearPageMessages();
            ClearModalError();
            if (!EnsureAuditUser())
            {
                ShowModalError("Your session has expired. Please sign in again.");
                ShowApplyModal();
                return;
            }
            branchId = GetExecutiveModuleBranchId(Session, ddlExecBranch);
            UpdateBranchContextPanels();
            if (!HasExecutiveModuleBranchContext(Session, ddlExecBranch))
            {
                ShowModalError(ApplyBranchRequiredMessage);
                ShowApplyModal();
                return;
            }

            string mode = hdnApplyMode.Value ?? string.Empty;
            string discountMode = hdnApplyDiscountMode.Value ?? ApplyDiscountModePolicy;
            bool usePolicy = string.Equals(discountMode, ApplyDiscountModePolicy, StringComparison.OrdinalIgnoreCase);
            bool useCustom = string.Equals(discountMode, ApplyDiscountModeCustom, StringComparison.OrdinalIgnoreCase);
            if (!usePolicy && !useCustom)
            {
                usePolicy = true;
                useCustom = false;
            }

            long policyId = 0;
            if (usePolicy)
            {
                long.TryParse(ddlApplyPolicy.SelectedValue, out policyId);
                if (policyId <= 0)
                {
                    ShowModalError("Select an active discount policy.");
                    ShowApplyModal();
                    return;
                }
            }

            decimal? customM = null, customR = null;
            if (useCustom)
            {
                decimal m, r;
                if (string.IsNullOrWhiteSpace(txtApplyMonthly.Text) || string.IsNullOrWhiteSpace(txtApplyRegular.Text))
                {
                    ShowModalError("Enter both Monthly % and Regular % for custom discount.");
                    ShowApplyModal();
                    return;
                }
                if (!decimal.TryParse(txtApplyMonthly.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out m)
                    || !decimal.TryParse(txtApplyRegular.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out r))
                {
                    ShowModalError("Monthly % and Regular % must be valid numbers.");
                    ShowApplyModal();
                    return;
                }
                if (m < 0 || m > 100 || r < 0 || r > 100)
                {
                    ShowModalError("Percentages must be between 0 and 100.");
                    ShowApplyModal();
                    return;
                }
                if (m == 0m && r == 0m)
                {
                    ShowModalError("For a custom discount, Monthly % and Regular % cannot both be 0. Enter at least one value greater than 0.");
                    ShowApplyModal();
                    return;
                }
                customM = m;
                customR = r;
            }

            string remarks = txtApplyRemarks.Text == null ? null : txtApplyRemarks.Text.Trim();
            if (!string.IsNullOrWhiteSpace(remarks) && remarks.Length > 200)
            {
                ShowModalError("Remarks cannot exceed 200 characters.");
                ShowApplyModal();
                return;
            }

            try
            {
                if (mode == ApplyModeOne)
                {
                    int customerId = 0;
                    int.TryParse(hdnApplyCustomerId.Value, out customerId);
                    if (customerId <= 0)
                    {
                        ShowModalError("No customer selected. Use Edit on a row.");
                        ShowApplyModal();
                        return;
                    }

                    if (usePolicy)
                    {
                        execbl.SetCustomerDiscount(customerId, policyId, null, null, userId);
                        string pn = FriendlyPolicyNameFromListItem(ddlApplyPolicy.SelectedItem);
                        DisplaySuccessMessage(string.Format(CultureInfo.InvariantCulture, "Saved: policy \"{0}\" applied to this customer.", pn));
                    }
                    else
                    {
                        execbl.SetCustomerDiscount(customerId, 0, customM, customR, userId);
                        DisplaySuccessMessage(string.Format(CultureInfo.InvariantCulture,
                            "Saved: custom discount (Monthly {0}, Regular {1}) applied to this customer.",
                            FormatPercentDecimal(customM.Value), FormatPercentDecimal(customR.Value)));
                    }

                    RefreshCustomerGrid();
                    BindPolicyGrid();
                    HideApplyModal();
                    return;
                }

                if (mode == ApplyModeAll)
                {
                    DataTable dt = execbl.SearchExecutiveCustomers(branchId, null);
                    if (dt == null || dt.Rows.Count == 0)
                    {
                        ShowModalError("No executive customers found for this branch.");
                        ShowApplyModal();
                        return;
                    }

                    if (usePolicy)
                    {
                        var sb = new StringBuilder();
                        foreach (DataRow dr in dt.Rows)
                        {
                            string id = Convert.ToString(dr["Customer_Id"]);
                            if (string.IsNullOrWhiteSpace(id)) continue;
                            if (sb.Length > 0) sb.Append(",");
                            sb.Append(id.Trim());
                        }
                        if (sb.Length == 0)
                        {
                            ShowModalError("No valid customer IDs found.");
                            ShowApplyModal();
                            return;
                        }
                        string polName = FriendlyPolicyNameFromListItem(ddlApplyPolicy.SelectedItem);
                        execbl.MassAssignDiscountGroup(sb.ToString(), policyId, branchId, userId, remarks);
                        int n = dt.Rows.Count;
                        RefreshCustomerGrid();
                        BindPolicyGrid();
                        HideApplyModal();
                        DisplaySuccessMessage(string.Format(CultureInfo.InvariantCulture,
                            "Saved: policy \"{0}\" applied to all {1} executive customer(s) in this branch.", polName, n));
                        return;
                    }

                    int ok = 0;
                    foreach (DataRow dr in dt.Rows)
                    {
                        int cid = Convert.ToInt32(dr["Customer_Id"]);
                        execbl.SetCustomerDiscount(cid, 0, customM, customR, userId);
                        ok++;
                    }
                    RefreshCustomerGrid();
                    BindPolicyGrid();
                    HideApplyModal();
                    DisplaySuccessMessage(string.Format(CultureInfo.InvariantCulture,
                        "Saved: custom discount (Monthly {0}, Regular {1}) applied to {2} executive customer(s).",
                        FormatPercentDecimal(customM.Value), FormatPercentDecimal(customR.Value), ok));
                    return;
                }

                if (mode == ApplyModeSelected)
                {
                    string csvLive;
                    int selCnt;
                    if (!TryBuildSelectedCustomerCsv(out csvLive, out selCnt))
                    {
                        ShowModalError("No customers are selected. Use the checkboxes in the grid and try again.");
                        ShowApplyModal();
                        return;
                    }

                    if (usePolicy)
                    {
                        string polName = FriendlyPolicyNameFromListItem(ddlApplyPolicy.SelectedItem);
                        execbl.MassAssignDiscountGroup(csvLive.Trim(), policyId, branchId, userId, remarks);
                        RefreshCustomerGrid();
                        BindPolicyGrid();
                        HideApplyModal();
                        DisplaySuccessMessage(string.Format(CultureInfo.InvariantCulture,
                            "Saved: policy \"{0}\" applied to {1} selected executive customer(s).", polName, selCnt));
                        return;
                    }

                    var parts = csvLive.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                    int applied = 0;
                    foreach (var part in parts)
                    {
                        int cid;
                        if (!int.TryParse(part.Trim(), out cid)) continue;
                        execbl.SetCustomerDiscount(cid, 0, customM, customR, userId);
                        applied++;
                    }
                    RefreshCustomerGrid();
                    BindPolicyGrid();
                    HideApplyModal();
                    DisplaySuccessMessage(string.Format(CultureInfo.InvariantCulture,
                        "Saved: custom discount (Monthly {0}, Regular {1}) applied to {2} selected customer(s).",
                        FormatPercentDecimal(customM.Value), FormatPercentDecimal(customR.Value), applied));
                    return;
                }

                ShowModalError("Unknown apply mode. Please refresh the page.");
                ShowApplyModal();
            }
            catch (ApplicationException ex)
            {
                LogServerError("ModalApply", ex);
                ShowModalError(ex.Message);
                ShowApplyModal();
            }
            catch (Exception ex)
            {
                LogServerError("ModalApply", ex);
                ShowModalError("Unable to save. Please try again.");
                ShowApplyModal();
            }
        }

        #endregion
    }
}
