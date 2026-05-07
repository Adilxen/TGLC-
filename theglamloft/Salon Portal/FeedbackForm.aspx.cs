using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccessLayer;
using MiddleLayer;

namespace Salon_Portal
{
    public partial class FeedbackForm : System.Web.UI.Page
    {
        FeedbackAddBL feedbackaddbl = new FeedbackAddBL();
        FeedbackAddDAL FeedbackAddDAL = new FeedbackAddDAL();
        AddServiceSaleBL servicesalebl = new AddServiceSaleBL();
        private int userId;
        private string BranchId;
        private int CustomerId;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];

                if (Session["UserBranch"].ToString() == "0")
                {
                    ddlbranch.Enabled = true;
                }
                else
                {
                    BranchId = (string)Session["UserBranch"];
                    ddlbranch.SelectedValue = Convert.ToString(BranchId);
                }
                if (!Page.IsPostBack)
                {
                    GetBranch();
                }
            }

            if (!Page.IsPostBack)
            {
                GetCustomerLookup();
            }
        }



        public void GetBranch()
        {
            try
            {
                DataTable dt = feedbackaddbl.GetBranch();
                // Create a new row for the "Please select" option
                DataRow dr = dt.NewRow();
                dr["Branch_Name"] = "Please Select An Option";
                dr["Id"] = 0;

                // Insert the new row at the top of the DataTable
                dt.Rows.InsertAt(dr, 0);

                ddlbranch.DataSource = dt;
                ddlbranch.DataTextField = "Branch_Name";
                ddlbranch.DataValueField = "Id";
                ddlbranch.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void GetCustomerLookup()
        {
            DataTable dt = feedbackaddbl.AdminGetCustomers(Convert.ToInt32(ddlbranch.SelectedValue));
            if (dt != null && dt.Rows.Count > 0)
            {
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
                //UpdatePanel1.Update();
            }
            else
            {
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
                //UpdatePanel1.Update();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (drpsearchby.SelectedValue == "0")
            {
                dt = feedbackaddbl.FilterCustomer("", "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(10));
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
            }
            if (drpsearchby.SelectedValue == "1")
            {
                dt = feedbackaddbl.FilterCustomer(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
            }
            else if (drpsearchby.SelectedValue == "2")
            {
                dt = feedbackaddbl.FilterCustomer("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
            }
            else if (drpsearchby.SelectedValue == "3")
            {
                dt = feedbackaddbl.FilterCustomer("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
            }
            else if (drpsearchby.SelectedValue == "4")
            {
                dt = feedbackaddbl.FilterCustomer("", "", "", txtSearch.Text, Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
            }
            if (grdCustomer.Rows.Count == 0)
            {

                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
            }
            else
            {
                lblNoRecordsFound.Visible = false;
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            lblNoRecordsFound.Visible = false;
            GetCustomerLookup();
            drpsearchby.SelectedIndex = 0;
        }

        protected void chkSelect_CheckedChanged(object sender, EventArgs e)
        {
            lblPhoneMsg.Text = string.Empty;
            lblCustomerNameMsg.Text = string.Empty;
            RadioButton chkSelect = (RadioButton)sender;
            GridViewRow row = (GridViewRow)chkSelect.NamingContainer;
            Label lblCustCode = (Label)row.FindControl("lblCustCode");
            Label lblCustName = (Label)row.FindControl("lblCustName");
            Label lblCustPhoneNo = (Label)row.FindControl("lblCustPhoneNo");
            HiddenField hdnCustomerId = (HiddenField)row.FindControl("hdnCustomerId");
            Session["hdnCustomerId"] = Convert.ToInt32(hdnCustomerId.Value);
            if (chkSelect.Checked)
            {

                txtCustomerName.Text = lblCustName.Text;
                txtPhone.Text = lblCustPhoneNo.Text;

                // Uncheck all other RadioButtons in the GridView
                foreach (GridViewRow gridViewRow in grdCustomer.Rows)
                {
                    if (gridViewRow != row)
                    {
                        RadioButton otherCheckbox = (RadioButton)gridViewRow.FindControl("chkSelect");
                        otherCheckbox.Checked = false;
                    }
                }
            }
            txtCustomerName.Enabled = false;
            txtPhone.Enabled = false;
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ddlans1.SelectedIndex = 0;
            ddlans2.SelectedIndex = 0;
            ddlans4.SelectedIndex = 0;
            txtans3.Text = "";
            txtLongText.Text = "";
            txtPhone.Text = "";
            txtCustomerName.Text = "";
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (ddlbranch.SelectedIndex != 0 && txtPhone.Text != "" && txtCustomerName.Text != "" && ddlans1.SelectedIndex != 0 && ddlans2.SelectedIndex != 0 && txtans3.Text != "" /*&& ddlans4.SelectedIndex != 0*/ && txtLongText.Text != "")
            {
                lblBranchErrMsg.Text = "";
                lblPhoneMsg.Text = "";
                lblCustomerNameMsg.Text = "";
                lblans1Msg.Text = "";
                lblans2Msg.Text = "";
                lblans3Msg.Text = "";
                lblans4Msg.Text = "";
                lbldetailmsg.Text = "";


                DataTable dt = servicesalebl.GetCustomer(txtPhone.Text);
                if (dt.Rows.Count > 0)
                {
                    CustomerId = Convert.ToInt32(dt.Rows[0]["Customer_Id"].ToString());
                }


                    feedbackaddbl.Insert_feedback(CustomerId, txtPhone.Text, txtCustomerName.Text, txtquestion1.Text, Convert.ToInt32(ddlans1.SelectedValue), txtquestion2.Text, Convert.ToInt32(ddlans2.SelectedValue), txtquestion3.Text, txtans3.Text, txtquestion4.Text, Convert.ToInt32(2), txtLongText.Text, Convert.ToInt32(ddlbranch.SelectedValue), userId);

                ddlans1.SelectedIndex = 0;
                ddlans2.SelectedIndex = 0;
                ddlans4.SelectedIndex = 0;
                txtans3.Text = "";
                txtLongText.Text = "";
                txtPhone.Text = "";
                txtCustomerName.Text = "";

                lblmsg.Text = "Record Save";
            }
            else
            {
                if (ddlbranch.SelectedIndex == 0)
                {
                    lblBranchErrMsg.Text = "Please Select Branch";
                }
                if (txtPhone.Text == "")
                {
                    lblPhoneMsg.Text = "Please Enter Mobile No";
                }
                if (txtCustomerName.Text == "")
                {
                    lblCustomerNameMsg.Text = "Please Insert Customer Name";
                }
                if (ddlans1.SelectedIndex == 0)
                {
                    lblans1Msg.Text = "Please Select Between 1 and 5";
                }
                if (ddlans2.SelectedIndex == 0)
                {
                    lblans2Msg.Text = "Please Select Between 1 and 5";
                }
                if (txtans3.Text == "")
                {
                    lblans3Msg.Text = "Please Enter Answer";
                }
                //if (ddlans4.SelectedIndex == 0)
                //{
                //    lblans4Msg.Text = "Please Select Between 1 and 5";
                //}
                if (txtLongText.Text == "")
                {
                    lbldetailmsg.Text = "Please Insert Detail Feedback";
                }
            }
        }
    }
}