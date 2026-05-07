using System;
using System.Data;
using System.Web.UI.WebControls;
using MiddleLayer;

namespace Salon_Portal
{
    public partial class CustomerFeedbackQueue : System.Web.UI.Page
    {
        private readonly CustomerFeedbackBL customerFeedbackBL = new CustomerFeedbackBL();
        private readonly AddServiceSaleBL addServiceSaleBL = new AddServiceSaleBL();
        private readonly MasterPageBL masterPageBL = new MasterPageBL();

        private int userId;
        private string branchId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] == null || Session["UserBranch"] == null)
            {
                Response.Redirect("~/Default.aspx", true);
                return;
            }

            userId = Convert.ToInt32(Session["User_Id"]);
            branchId = Session["UserBranch"].ToString();

            if (!IsPostBack)
            {
                BindBranch();
                BindReceptionistsToViewState();
                ApplyPermissionVisibility();
                RefreshQueue();
            }
        }

        private void ApplyPermissionVisibility()
        {
            DataTable dtPermissions = masterPageBL.GetUserRoleandPermission(userId);
            bool canOpenSummaryReport = false;

            foreach (DataRow row in dtPermissions.Rows)
            {
                string formLinkId = row["FormLinkid"] == DBNull.Value ? string.Empty : row["FormLinkid"].ToString().Trim();
                if (formLinkId.Equals("CustomerFeedbackSummaryLink", StringComparison.OrdinalIgnoreCase))
                {
                    canOpenSummaryReport = true;
                    break;
                }
            }

            btnOpenSummary.Visible = canOpenSummaryReport;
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

        private void BindReceptionistsToViewState()
        {
            DataTable receptionists = customerFeedbackBL.GetFeedbackReceptionists(GetSelectedBranchId());
            ViewState["Receptionists"] = receptionists;
        }

        private void RefreshQueue()
        {
            lblBranchMsg.Text = string.Empty;
            lblMessage.Text = string.Empty;

            int? selectedBranch = GetSelectedBranchId();
            if (branchId == "0" && !selectedBranch.HasValue)
            {
                lblBranchMsg.Text = "Please Select Branch";
                grdFeedbackQueue.DataSource = null;
                grdFeedbackQueue.DataBind();
                lblNoRecords.Visible = true;
                return;
            }

            customerFeedbackBL.SyncCustomerFeedbackQueue(userId, selectedBranch);
            DataTable pendingGrid = customerFeedbackBL.GetPendingCustomerFeedbackGrid(selectedBranch);

            grdFeedbackQueue.DataSource = pendingGrid;
            grdFeedbackQueue.DataBind();
            lblNoRecords.Visible = pendingGrid.Rows.Count == 0;
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            BindReceptionistsToViewState();
            RefreshQueue();
            lblMessage.CssClass = "text-success";
            lblMessage.Text = "Queue refreshed at " + DateTime.Now.ToString("hh:mm:ss tt") + ". Pending rows: " + grdFeedbackQueue.Rows.Count;
        }

        protected void grdFeedbackQueue_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
            {
                return;
            }

            DropDownList ddlReceptionist = (DropDownList)e.Row.FindControl("ddlReceptionist");
            DataTable receptionists = ViewState["Receptionists"] as DataTable;

            if (ddlReceptionist != null && receptionists != null)
            {
                ddlReceptionist.DataSource = receptionists;
                ddlReceptionist.DataTextField = "User_Name";
                ddlReceptionist.DataValueField = "User_Id";
                ddlReceptionist.DataBind();
                ddlReceptionist.Items.Insert(0, new ListItem("Please Select", "0"));
            }
        }

        protected void grdFeedbackQueue_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "SubmitFeedback")
            {
                return;
            }

            int rowIndex = Convert.ToInt32(e.CommandArgument);
            GridViewRow row = grdFeedbackQueue.Rows[rowIndex];
            int customerFeedbackId = Convert.ToInt32(grdFeedbackQueue.DataKeys[rowIndex].Value);

            DropDownList ddlReceptionist = (DropDownList)row.FindControl("ddlReceptionist");
            TextBox txtFeedback = (TextBox)row.FindControl("txtFeedback");
            Label lblRowError = (Label)row.FindControl("lblRowError");

            lblRowError.Text = string.Empty;

            string feedbackText = txtFeedback.Text.Trim();
            if (ddlReceptionist.SelectedValue == "0")
            {
                lblRowError.Text = "Please select feedback collected person.";
                return;
            }

            if (string.IsNullOrWhiteSpace(feedbackText))
            {
                lblRowError.Text = "Please enter feedback.";
                return;
            }

            customerFeedbackBL.SubmitCustomerFeedback(
                customerFeedbackId,
                feedbackText,
                Convert.ToInt32(ddlReceptionist.SelectedValue),
                userId
            );

            lblMessage.CssClass = "text-success";
            lblMessage.Text = "Feedback submitted successfully.";
            RefreshQueue();
        }

        protected void btnOpenSummary_Click(object sender, EventArgs e)
        {
            int? selectedBranch = GetSelectedBranchId();
            if (branchId == "0" && !selectedBranch.HasValue)
            {
                lblBranchMsg.Text = "Please Select Branch";
                return;
            }

            string queryBranch = selectedBranch.HasValue ? selectedBranch.Value.ToString() : "0";
            Response.Redirect("CustomerFeedbackSummaryReport.aspx?BranchId=" + queryBranch, false);
        }
    }
}
