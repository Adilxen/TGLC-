using MiddleLayer;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class ExecutiveQrGenerate : System.Web.UI.Page
    {
        private readonly ExecutiveCustomerBL execbl = new ExecutiveCustomerBL();
        private readonly CustomerInsertBL insertcustomer = new CustomerInsertBL();

        private void ResetGenerateButtonClientState()
        {
            // OnClientClick disables the button; when server-side validation fails or an error occurs
            // we must re-enable it, otherwise the user gets stuck on "Generating...".
            string script = @"
(function(){
  try{
    var b = document.getElementById('" + btnGenerate.ClientID + @"');
    if(b){ b.disabled = false; b.value = 'Generate'; }
  }catch(e){}
})();";
            ScriptManager.RegisterStartupScript(this, GetType(), "ExecQrGen_ResetBtn", script, true);
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    DataTable branches = insertcustomer.GetBranch();
                    BindExecutiveBranchDropDown(ddlBranch, Session, branches);
                }
                catch
                {
                    // keep empty dropdown
                }

                txtQty.Text = "100";
            }

            RefreshBranchHintUi(showBranchRequiredIfMissing: false);
        }

        protected void ddlBranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshBranchHintUi(showBranchRequiredIfMissing: false);
        }

        /// <param name="showBranchRequiredIfMissing">Show inline error only when user triggers validation (e.g. Generate).</param>
        private void RefreshBranchHintUi(bool showBranchRequiredIfMissing = false)
        {
            if (litBranchHint == null) return;

            int bid = GetExecutiveModuleBranchId(Session, ddlBranch);
            string msg = IsSuperAdminUserSession(Session) ? BranchDropdownRequiredMessage : BranchSelectionRequiredMessage;

            if (bid <= 0)
            {
                if (showBranchRequiredIfMissing)
                {
                    litBranchHint.Visible = true;
                    litBranchHint.Text = "<span class=\"text-danger small\">" + Server.HtmlEncode(msg) + "</span>";
                }
                else
                {
                    litBranchHint.Visible = false;
                    litBranchHint.Text = string.Empty;
                }
                return;
            }

            litBranchHint.Visible = false;
            litBranchHint.Text = string.Empty;
        }

        protected void btnGenerate_Click(object sender, EventArgs e)
        {
            lblMsg.Visible = false;
            lblMsg.Text = string.Empty;

            int userId = 0;
            if (Session["User_Id"] != null)
                int.TryParse(Convert.ToString(Session["User_Id"]), out userId);

            int qty = 0;
            int.TryParse(txtQty.Text, out qty);

            if (qty <= 0)
            {
                lblMsg.Visible = true;
                lblMsg.Text = "Please enter a valid quantity.";
                ResetGenerateButtonClientState();
                return;
            }

            if (qty > 5000)
            {
                lblMsg.Visible = true;
                lblMsg.Text = "Quantity cannot exceed 5000.";
                ResetGenerateButtonClientState();
                return;
            }

            // Double-click / duplicate post protection (server-side)
            DateTime now = DateTime.UtcNow;
            if (Session["ExecQrGen_LastClickUtc"] != null)
            {
                DateTime last = (DateTime)Session["ExecQrGen_LastClickUtc"];
                if ((now - last).TotalSeconds < 3)
                {
                    lblMsg.Visible = true;
                    lblMsg.Text = "Please wait… generation is already in progress.";
                    ResetGenerateButtonClientState();
                    return;
                }
            }
            Session["ExecQrGen_LastClickUtc"] = now;

            int branchId = GetExecutiveModuleBranchId(Session, ddlBranch);
            if (branchId <= 0)
            {
                Session.Remove("ExecQrGen_LastClickUtc");
                RefreshBranchHintUi(showBranchRequiredIfMissing: true);
                ResetGenerateButtonClientState();
                return;
            }

            RefreshBranchHintUi(showBranchRequiredIfMissing: false);
            string redirectUrl = null;

            try
            {
                DataTable dt = execbl.GenerateQrBatch(qty, branchId, userId);

                if (dt == null || dt.Rows.Count == 0 || !dt.Columns.Contains("BatchId"))
                {
                    Session.Remove("ExecQrGen_LastClickUtc");
                    lblMsg.Visible = true;
                    lblMsg.Text = "QR generation failed. No batch was created.";
                    ResetGenerateButtonClientState();
                    return;
                }

                long batchId = Convert.ToInt64(dt.Rows[0]["BatchId"]);
                if (batchId <= 0)
                {
                    Session.Remove("ExecQrGen_LastClickUtc");
                    lblMsg.Visible = true;
                    lblMsg.Text = "QR generation failed. Invalid batch returned.";
                    ResetGenerateButtonClientState();
                    return;
                }

                Session["ExecutiveQrBatchId"] = batchId;
                Session["ExecutiveQrLastBranchId"] = branchId;

                redirectUrl = string.Format(
                    CultureInfo.InvariantCulture,
                    "ExecutiveQrReport.aspx?BatchId={0}&BranchId={1}",
                    batchId,
                    branchId);
            }
            catch (SqlException ex)
            {
                Session.Remove("ExecQrGen_LastClickUtc");
                lblMsg.Visible = true;
                lblMsg.Text = ex.Number == 50000 && !string.IsNullOrWhiteSpace(ex.Message)
                    ? "QR generation failed: " + ex.Message
                    : "QR generation failed. Please try again or contact admin.";
                ResetGenerateButtonClientState();
                return;
            }
            catch (Exception ex)
            {
                Session.Remove("ExecQrGen_LastClickUtc");
                lblMsg.Visible = true;
                lblMsg.Text = ex is ApplicationException && !string.IsNullOrWhiteSpace(ex.Message)
                    ? "QR generation failed: " + ex.Message
                    : "QR generation failed. Please try again or contact admin.";
                ResetGenerateButtonClientState();
                return;
            }

            if (!string.IsNullOrEmpty(redirectUrl))
            {
                Response.Redirect(redirectUrl, false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            Response.Redirect("Home.aspx");
        }
    }
}

