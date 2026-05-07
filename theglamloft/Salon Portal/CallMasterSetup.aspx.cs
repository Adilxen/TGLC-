using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using MiddleLayer;

namespace Salon_Portal
{
    public partial class CallMasterSetup : Page
    {
        private readonly CallLogsBL callLogsBl = new CallLogsBL();
        private bool deleteAllowed;

        protected void Page_Load(object sender, EventArgs e)
        {
            deleteAllowed = Session["DeleteForm_Permissions"] as bool? ?? false;

            if (!IsPostBack)
            {
                BindAll();
                ResetMasterForm();
                ResetExtensionForm();
                ResetStakeholderForm();
            }
        }

        private int GetUserId()
        {
            if (Session["User_Id"] == null)
            {
                return 1;
            }

            return Convert.ToInt32(Session["User_Id"]);
        }

        private void BindAll()
        {
            BindMasterNumbers();
            BindResponsiblePersonDropdown();
            BindExtensions();
            BindStakeholders();
            BindMasterDropdown();
        }

        private void BindMasterNumbers()
        {
            grdMasterNumbers.DataSource = callLogsBl.GetMasterNumbers();
            grdMasterNumbers.DataBind();
        }

        private void BindMasterDropdown()
        {
            DataTable dt = callLogsBl.GetMasterNumbers();
            DataRow dr = dt.NewRow();
            dr["Id"] = 0;
            dr["MasterNumber"] = "Select Master Number";
            dt.Rows.InsertAt(dr, 0);

            ddlMasterNumbers.DataSource = dt;
            ddlMasterNumbers.DataValueField = "Id";
            ddlMasterNumbers.DataTextField = "MasterNumber";
            ddlMasterNumbers.DataBind();
        }

        private void BindExtensions()
        {
            grdExtensions.DataSource = callLogsBl.GetExtensions();
            grdExtensions.DataBind();
        }

        private void BindResponsiblePersonDropdown()
        {
            DataTable dt = callLogsBl.GetExtensionResponsiblePersons();
            DataRow dr = dt.NewRow();
            dr["User_Name"] = "Select Responsible Person";
            dt.Rows.InsertAt(dr, 0);

            ddlResponsiblePerson.DataSource = dt;
            ddlResponsiblePerson.DataValueField = "User_Name";
            ddlResponsiblePerson.DataTextField = "User_Name";
            ddlResponsiblePerson.DataBind();
            ddlResponsiblePerson.Items[0].Value = "0";
            ddlResponsiblePerson.SelectedValue = "0";
        }

        private void BindStakeholders()
        {
            grdStakeholders.DataSource = callLogsBl.GetStakeholders();
            grdStakeholders.DataBind();
        }

        protected void btnSaveMaster_Click(object sender, EventArgs e)
        {
            SetActiveTab("master-tab-pane");

            if (!Page.IsValid)
            {
                return;
            }

            string masterNumberDigits = (txtMasterNumber.Text ?? string.Empty).Trim();
            if (!Regex.IsMatch(masterNumberDigits, @"^\d{10}$"))
            {
                lblMessage.Text = "Master number must be exactly 10 digits after +92.";
                return;
            }

            try
            {
                string masterNumber = "+92" + masterNumberDigits;
                int masterId = Convert.ToInt32(hfMasterId.Value);
                if (masterId <= 0)
                {
                    callLogsBl.CreateCallMasterNumber(
                        masterNumber,
                        GetUserId());
                }
                else
                {
                    callLogsBl.UpdateCallMasterNumber(
                        masterId,
                        masterNumber,
                        GetUserId());
                }

                ResetMasterForm();
                lblMessage.Text = "Master number saved successfully.";
                BindMasterNumbers();
                BindMasterDropdown();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
            }
        }

        protected void btnClearMaster_Click(object sender, EventArgs e)
        {
            ResetMasterForm();
            SetActiveTab("master-tab-pane");
        }

        protected void btnSaveExtension_Click(object sender, EventArgs e)
        {
            SetActiveTab("extension-tab-pane");

            Page.Validate("ExtensionGroup");
            if (!Page.IsValid)
            {
                return;
            }

            string extensionDigits = (txtExtensionNo.Text ?? string.Empty).Trim();
            if (!Regex.IsMatch(extensionDigits, @"^\d{10}$"))
            {
                lblMessage.Text = "Extension number must be exactly 10 digits after +92.";
                return;
            }

            try
            {
                string extensionNo = "+92" + extensionDigits;
                int extensionId = Convert.ToInt32(hfExtensionId.Value);
                if (extensionId <= 0)
                {
                    callLogsBl.CreateCallExtensionMap(
                        extensionNo,
                        ddlResponsiblePerson.SelectedValue,
                        Convert.ToInt32(ddlMasterNumbers.SelectedValue),
                        GetUserId());
                }
                else
                {
                    callLogsBl.UpdateCallExtensionMap(
                        extensionId,
                        extensionNo,
                        ddlResponsiblePerson.SelectedValue,
                        Convert.ToInt32(ddlMasterNumbers.SelectedValue),
                        GetUserId());
                }

                ResetExtensionForm();
                lblMessage.Text = "Extension mapping saved successfully.";
                BindExtensions();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
            }
        }

        protected void btnClearExtension_Click(object sender, EventArgs e)
        {
            ResetExtensionForm();
            SetActiveTab("extension-tab-pane");
        }

        protected void btnSaveStakeholder_Click(object sender, EventArgs e)
        {
            SetActiveTab("stakeholder-tab-pane");

            Page.Validate("StakeholderGroup");
            if (!Page.IsValid)
            {
                return;
            }

            string stakeholderPhoneDigits = (txtStakeholderPhone.Text ?? string.Empty).Trim();
            if (!Regex.IsMatch(stakeholderPhoneDigits, @"^\d{10}$"))
            {
                lblMessage.Text = "Phone number must be exactly 10 digits after +92.";
                return;
            }

            try
            {
                string stakeholderPhone = "+92" + stakeholderPhoneDigits;
                int stakeholderId = Convert.ToInt32(hfStakeholderId.Value);
                if (stakeholderId <= 0)
                {
                    callLogsBl.CreateCallStakeholder(
                        txtStakeholderName.Text.Trim(),
                        stakeholderPhone,
                        GetUserId());
                }
                else
                {
                    callLogsBl.UpdateCallStakeholder(
                        stakeholderId,
                        txtStakeholderName.Text.Trim(),
                        stakeholderPhone,
                        GetUserId());
                }

                ResetStakeholderForm();
                lblMessage.Text = "WhatsApp delivery recipient saved successfully.";
                BindStakeholders();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
            }
        }

        protected void btnClearStakeholder_Click(object sender, EventArgs e)
        {
            ResetStakeholderForm();
            SetActiveTab("stakeholder-tab-pane");
        }

        protected void grdMasterNumbers_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            SetActiveTab("master-tab-pane");

            int masterId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out masterId))
            {
                return;
            }

            if (e.CommandName == "EditMaster")
            {
                DataTable dt = callLogsBl.GetMasterNumbers();
                DataRow[] selectedRows = dt.Select("Id = " + masterId);
                if (selectedRows.Length == 0)
                {
                    lblMessage.Text = "Selected master number not found.";
                    return;
                }

                hfMasterId.Value = masterId.ToString();
                txtMasterNumber.Text = GetDigitsAfterPrefix(Convert.ToString(selectedRows[0]["MasterNumber"]));
                btnSaveMaster.Text = "Update";
                return;
            }

            if (e.CommandName == "DeleteMaster")
            {
                if (!deleteAllowed)
                {
                    lblMessage.Text = "You do not have delete permission.";
                    return;
                }

                try
                {
                    callLogsBl.DeleteCallMasterNumber(masterId, GetUserId());
                    ResetMasterForm();
                    lblMessage.Text = "Master number deleted successfully.";
                    BindMasterNumbers();
                    BindMasterDropdown();
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error: " + ex.Message;
                }
            }
        }

        protected void grdMasterNumbers_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
            {
                return;
            }

            LinkButton lnkDeleteMaster = e.Row.FindControl("lnkDeleteMaster") as LinkButton;
            if (lnkDeleteMaster != null)
            {
                lnkDeleteMaster.Visible = deleteAllowed;
            }
        }

        protected void grdExtensions_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            SetActiveTab("extension-tab-pane");
            int extensionId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out extensionId))
            {
                return;
            }

            if (e.CommandName == "EditExtension")
            {
                DataTable dt = callLogsBl.GetExtensions();
                DataRow[] selectedRows = dt.Select("Id = " + extensionId);
                if (selectedRows.Length == 0)
                {
                    lblMessage.Text = "Selected extension mapping not found.";
                    return;
                }

                hfExtensionId.Value = extensionId.ToString();
                txtExtensionNo.Text = GetDigitsAfterPrefix(Convert.ToString(selectedRows[0]["ExtensionNo"]));
                string personName = Convert.ToString(selectedRows[0]["PersonName"]);
                if (!string.IsNullOrWhiteSpace(personName) && ddlResponsiblePerson.Items.FindByValue(personName) != null)
                {
                    ddlResponsiblePerson.SelectedValue = personName;
                }
                else
                {
                    ddlResponsiblePerson.SelectedValue = "0";
                }
                string masterId = Convert.ToString(selectedRows[0]["MasterNumberId"]);
                if (!string.IsNullOrWhiteSpace(masterId) && ddlMasterNumbers.Items.FindByValue(masterId) != null)
                {
                    ddlMasterNumbers.SelectedValue = masterId;
                }
                else
                {
                    ddlMasterNumbers.SelectedValue = "0";
                }

                btnSaveExtension.Text = "Update";
                return;
            }

            if (e.CommandName == "DeleteExtension")
            {
                if (!deleteAllowed)
                {
                    lblMessage.Text = "You do not have delete permission.";
                    return;
                }

                try
                {
                    callLogsBl.DeleteCallExtensionMap(extensionId, GetUserId());
                    ResetExtensionForm();
                    lblMessage.Text = "Extension mapping deleted successfully.";
                    BindExtensions();
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error: " + ex.Message;
                }
            }
        }

        protected void grdExtensions_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
            {
                return;
            }

            LinkButton lnkDeleteExtension = e.Row.FindControl("lnkDeleteExtension") as LinkButton;
            if (lnkDeleteExtension != null)
            {
                lnkDeleteExtension.Visible = deleteAllowed;
            }
        }

        protected void grdStakeholders_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            SetActiveTab("stakeholder-tab-pane");
            int stakeholderId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out stakeholderId))
            {
                return;
            }

            if (e.CommandName == "EditStakeholder")
            {
                DataTable dt = callLogsBl.GetStakeholders();
                DataRow[] selectedRows = dt.Select("Id = " + stakeholderId);
                if (selectedRows.Length == 0)
                {
                    lblMessage.Text = "Selected WhatsApp delivery recipient not found.";
                    return;
                }

                hfStakeholderId.Value = stakeholderId.ToString();
                txtStakeholderName.Text = Convert.ToString(selectedRows[0]["PersonName"]);
                txtStakeholderPhone.Text = GetDigitsAfterPrefix(Convert.ToString(selectedRows[0]["PhoneNumber"]));
                btnSaveStakeholder.Text = "Update";
                return;
            }

            if (e.CommandName == "DeleteStakeholder")
            {
                if (!deleteAllowed)
                {
                    lblMessage.Text = "You do not have delete permission.";
                    return;
                }

                try
                {
                    callLogsBl.DeleteCallStakeholder(stakeholderId, GetUserId());
                    ResetStakeholderForm();
                    lblMessage.Text = "WhatsApp delivery recipient deleted successfully.";
                    BindStakeholders();
                }
                catch (Exception ex)
                {
                    lblMessage.Text = "Error: " + ex.Message;
                }
            }
        }

        protected void grdStakeholders_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow)
            {
                return;
            }

            LinkButton lnkDeleteStakeholder = e.Row.FindControl("lnkDeleteStakeholder") as LinkButton;
            if (lnkDeleteStakeholder != null)
            {
                lnkDeleteStakeholder.Visible = deleteAllowed;
            }
        }

        private void ResetMasterForm()
        {
            hfMasterId.Value = "0";
            txtMasterNumber.Text = string.Empty;
            btnSaveMaster.Text = "Save";
        }

        private string GetDigitsAfterPrefix(string masterNumber)
        {
            if (string.IsNullOrWhiteSpace(masterNumber))
            {
                return string.Empty;
            }

            string normalized = masterNumber.Trim();
            if (normalized.StartsWith("+92"))
            {
                normalized = normalized.Substring(3);
            }

            normalized = Regex.Replace(normalized, @"\D", string.Empty);
            if (normalized.Length > 10)
            {
                normalized = normalized.Substring(normalized.Length - 10);
            }

            return normalized;
        }

        private void ResetExtensionForm()
        {
            hfExtensionId.Value = "0";
            txtExtensionNo.Text = string.Empty;
            ddlResponsiblePerson.SelectedValue = "0";
            ddlMasterNumbers.SelectedValue = "0";
            btnSaveExtension.Text = "Save";
        }

        private void ResetStakeholderForm()
        {
            hfStakeholderId.Value = "0";
            txtStakeholderName.Text = string.Empty;
            txtStakeholderPhone.Text = string.Empty;
            btnSaveStakeholder.Text = "Save";
        }

        private void SetActiveTab(string tabPaneId)
        {
            hfActiveTab.Value = tabPaneId;
        }
    }
}
