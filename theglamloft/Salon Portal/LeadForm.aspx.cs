using MiddleLayer;
using System;
using System.Web.UI;
using static LeadDAL;

namespace Salon_Portal
{
    public partial class LeadForm : System.Web.UI.Page
    {
        public string BranchId;
        public int userId;
        protected void Page_Load(object sender, EventArgs e)
        {

            userId = (int)Session["User_Id"];
            BranchId = (string)Session["UserBranch"];

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            var lead = new Lead
            {
                Customer_Name = txtName.Text.Trim(),
                Phone_No = txtMobNo.Text.Trim(),
                Description = txtMessage.Text.Trim(),
                Medium = int.Parse(ddlMedium.SelectedValue),
                Branch = BranchId,
                Insert_User = userId
            };

            var bl = new LeadBL();
            string msg = bl.SaveLead(lead);
            statusLabel.Text = msg;
            statusLabel.CssClass = msg.Contains("success") ? "success" : "error";
            if (msg.Contains("success")) ClearForm();
        }
        // ✅ Reusable method to reset form
        private void ClearForm()
        {
            txtName.Text = "";
            txtMobNo.Text = "+92";
            txtMessage.Text = "";
            ddlMedium.SelectedIndex = 0;
            statusLabel.Text = "";
        }

        // ✅ Clear button click event
        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }
    }
}
