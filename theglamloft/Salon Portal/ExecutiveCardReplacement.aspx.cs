using MiddleLayer;
using System;
using System.Data;
using System.Data.SqlClient;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class ExecutiveCardReplacement : System.Web.UI.Page
    {
        private readonly ExecutiveCustomerBL execbl = new ExecutiveCustomerBL();
        private int userId;
        private int branchId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null) userId = Convert.ToInt32(Session["User_Id"]);
            branchId = GetEffectiveBranchId(Session);
        }

        private void ClearMessage()
        {
            lblMsg.Visible = false;
            lblMsg.Text = string.Empty;
        }

        private void ShowAlert(string message, bool success)
        {
            lblMsg.Visible = true;
            lblMsg.Text = message;
            lblMsg.CssClass = success
                ? "alert alert-success py-2 px-3 mb-3"
                : "alert alert-danger py-2 px-3 mb-3";
        }

        protected void btnFind_Click(object sender, EventArgs e)
        {
            ClearMessage();
            pnlDetails.Visible = false;

            branchId = GetEffectiveBranchId(Session);

            DataTable dt = execbl.SearchExecutiveCustomers(branchId, txtMobile.Text);
            if (dt == null || dt.Rows.Count == 0)
            {
                ShowAlert("No executive customer found.", false);
                return;
            }

            DataRow r = dt.Rows[0];
            int customerId = Convert.ToInt32(r["Customer_Id"]);
            string customerName = Convert.ToString(r["Customer_Name"]);
            string currentQr = Convert.ToString(r["CurrentQrCode"]);

            DataTable dtQr = execbl.GetExecutiveByQr(currentQr, branchId, DateTime.Now);
            if (dtQr == null || dtQr.Rows.Count == 0)
            {
                ShowAlert("Current QR not resolved.", false);
                return;
            }

            long oldQrId = Convert.ToInt64(dtQr.Rows[0]["QrId"]);

            hdnCustomerId.Value = customerId.ToString();
            hdnOldQrId.Value = oldQrId.ToString();
            lblCustomerValue.Text = customerName + " (" + Convert.ToString(r["Mobile_No"]) + ")";
            lblOldQrValue.Text = MaskExecutiveQrForDisplay(currentQr);

            BindUnusedQrs();
            pnlDetails.Visible = true;
        }

        private void BindUnusedQrs()
        {
            DataTable dt = execbl.GetUnusedExecutiveQrs(branchId, 1000);
            DataRow dr = dt.NewRow();
            dr["QrCode"] = "Please Select";
            dr["QrId"] = 0;
            dt.Rows.InsertAt(dr, 0);

            EnsureExecutiveQrDropDownDisplayColumn(dt);
            ddlNewQr.DataSource = dt;
            ddlNewQr.DataTextField = "QrDisplay";
            ddlNewQr.DataValueField = "QrId";
            ddlNewQr.DataBind();
        }

        protected void btnReplace_Click(object sender, EventArgs e)
        {
            ClearMessage();

            int customerId = Convert.ToInt32(hdnCustomerId.Value);
            long oldQrId = Convert.ToInt64(hdnOldQrId.Value);
            long newQrId = 0;
            long.TryParse(ddlNewQr.SelectedValue, out newQrId);

            if (newQrId <= 0)
            {
                ShowAlert("Please select a new QR.", false);
                return;
            }

            try
            {
                execbl.ReplaceCard(customerId, oldQrId, newQrId, txtReason.Text, userId, ddlOldStatus.SelectedValue);
            }
            catch (ApplicationException ex)
            {
                ShowAlert(ex.Message, false);
                return;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 50000)
                {
                    ShowAlert(ex.Message, false);
                    return;
                }
                throw;
            }

            ShowAlert("Card replaced successfully.", true);
            pnlDetails.Visible = false;
            txtMobile.Text = string.Empty;
        }
    }
}
