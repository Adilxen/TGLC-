using MiddleLayer;
using Salon_Portal.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Windows;

namespace Salon_Portal
{
    public partial class IssuanceViewForm : System.Web.UI.Page
    {
        IssuanceViewBL issuebl = new IssuanceViewBL();
        private string BranchId;
        private int userId;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];
                BranchId = (string)Session["UserBranch"];
            }
            if (!Page.IsPostBack)
            {
                GetIssuance(Convert.ToInt32(BranchId));
                GetPageNo();
                GetTotalRecords();
            }
        }
        protected string FormatSaleDate(string saleDateString)
        {
            return Cls_Common.formateDate(saleDateString);
        }
        public void GetIssuance(int BranchId)
        {
            grdIssue.DataSource = issuebl.GetIssuance(BranchId);
            grdIssue.DataBind();
        }

        public void GetPageNo()
        {
            ddlPageNo.Items.Clear();
            DataTable dt = issuebl.GetIssuance(Convert.ToInt32(BranchId));
            if (dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    // Create a new ListItem object with the page number as the text and value
                    ListItem item = new ListItem(i.ToString(), i.ToString());

                    // Add the new ListItem object to the DropDownList
                    ddlPageNo.Items.Add(item);
                }
            }
            else
            {
                lblNoRecordsFound.Visible = true;
                grdIssue.DataSource = null;
                grdIssue.DataBind();
            }
        }

        public void GetTotalRecords()
        {
            DataTable dt = issuebl.GetIssuance(Convert.ToInt32(BranchId));
            if (dt.Rows.Count > 0)
            {
                lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][11].ToString();
            }
            else
            {
                return;
            }

        }

        protected void drpSearchby_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "2")
            {
                txtDatePicker.Visible = true;
                txtSearch.Visible = false;
            }
            else
            {
                txtDatePicker.Visible = false;
                txtSearch.Visible = true;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdIssue.DataSource = issuebl.IssuanceSearchFilter(txtSearch.Text, "", "", "",  Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdIssue.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdIssue.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][11].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
                    for (int i = 1; i <= Page; i++)
                    {
                        // Create a new ListItem object with the page number as the text and value
                        ListItem item = new ListItem(i.ToString(), i.ToString());

                        // Add the new ListItem object to the DropDownList
                        ddlPageNo.Items.Add(item);
                        lblNoRecordsFound.Visible = false;
                    }
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    grdIssue.DataSource = null;
                    grdIssue.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdIssue.DataSource = issuebl.IssuanceSearchFilter("", txtDatePicker.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdIssue.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdIssue.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][11].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
                    for (int i = 1; i <= Page; i++)
                    {
                        // Create a new ListItem object with the page number as the text and value
                        ListItem item = new ListItem(i.ToString(), i.ToString());

                        // Add the new ListItem object to the DropDownList
                        ddlPageNo.Items.Add(item);
                        lblNoRecordsFound.Visible = false;
                    }
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    grdIssue.DataSource = null;
                    grdIssue.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdIssue.DataSource = issuebl.IssuanceSearchFilter("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdIssue.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdIssue.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][11].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
                    for (int i = 1; i <= Page; i++)
                    {
                        // Create a new ListItem object with the page number as the text and value
                        ListItem item = new ListItem(i.ToString(), i.ToString());

                        // Add the new ListItem object to the DropDownList
                        ddlPageNo.Items.Add(item);
                        lblNoRecordsFound.Visible = false;
                    }
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    grdIssue.DataSource = null;
                    grdIssue.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "4")
            {
                grdIssue.DataSource = issuebl.IssuanceSearchFilter("", "", "", txtSearch.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdIssue.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdIssue.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][11].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
                    for (int i = 1; i <= Page; i++)
                    {
                        // Create a new ListItem object with the page number as the text and value
                        ListItem item = new ListItem(i.ToString(), i.ToString());

                        // Add the new ListItem object to the DropDownList
                        ddlPageNo.Items.Add(item);
                        lblNoRecordsFound.Visible = false;
                    }
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    grdIssue.DataSource = null;
                    grdIssue.DataBind();
                    return;
                }
            }
            
            else
            {
                grdIssue.DataSource = issuebl.IssuanceSearchFilter("", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdIssue.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdIssue.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][11].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
                    for (int i = 1; i <= Page; i++)
                    {
                        // Create a new ListItem object with the page number as the text and value
                        ListItem item = new ListItem(i.ToString(), i.ToString());

                        // Add the new ListItem object to the DropDownList
                        ddlPageNo.Items.Add(item);
                        lblNoRecordsFound.Visible = false;
                    }
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    grdIssue.DataSource = null;
                    grdIssue.DataBind();
                    return;
                }
            }
        }

        public void GetPageNoFilter()
        {
            if (drpSearchby.SelectedValue == "1")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = issuebl.IssuanceSearchFilter(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    // Create a new ListItem object with the page number as the text and value
                    ListItem item = new ListItem(i.ToString(), i.ToString());

                    // Add the new ListItem object to the DropDownList
                    ddlPageNo.Items.Add(item);
                }
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = issuebl.IssuanceSearchFilter("", "", txtDatePicker.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    // Create a new ListItem object with the page number as the text and value
                    ListItem item = new ListItem(i.ToString(), i.ToString());

                    // Add the new ListItem object to the DropDownList
                    ddlPageNo.Items.Add(item);
                }
            }
            else if (drpSearchby.SelectedValue == "4")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = issuebl.IssuanceSearchFilter("", "", "", txtSearch.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    // Create a new ListItem object with the page number as the text and value
                    ListItem item = new ListItem(i.ToString(), i.ToString());

                    // Add the new ListItem object to the DropDownList
                    ddlPageNo.Items.Add(item);
                }
            }                       
            else
            {
                ddlPageNo.Items.Clear();
                DataTable dt = issuebl.IssuanceSearchFilter("", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    // Create a new ListItem object with the page number as the text and value
                    ListItem item = new ListItem(i.ToString(), i.ToString());

                    // Add the new ListItem object to the DropDownList
                    ddlPageNo.Items.Add(item);
                }
            }
        }

        protected void drpNoofRecord_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdIssue.DataSource = issuebl.IssuanceSearchFilter(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdIssue.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdIssue.DataSource = issuebl.IssuanceSearchFilter("", txtDatePicker.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdIssue.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdIssue.DataSource = issuebl.IssuanceSearchFilter("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdIssue.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "4")
            {
                grdIssue.DataSource = issuebl.IssuanceSearchFilter("", "", "", txtSearch.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdIssue.DataBind();
                GetPageNoFilter();
            }
            else
            {
                grdIssue.DataSource = issuebl.IssuanceSearchFilter("", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdIssue.DataBind();
                GetPageNoFilter();
            }
        }

        protected void ddlPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdIssue.DataSource = issuebl.IssuanceSearchFilter(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdIssue.DataBind();
            }
            if (drpSearchby.SelectedValue == "2")
            {
                grdIssue.DataSource = issuebl.IssuanceSearchFilter("", txtDatePicker.Text, "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdIssue.DataBind();
            }
            if (drpSearchby.SelectedValue == "3")
            {
                grdIssue.DataSource = issuebl.IssuanceSearchFilter("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdIssue.DataBind();
            }
            if (drpSearchby.SelectedValue == "4")
            {
                grdIssue.DataSource = issuebl.IssuanceSearchFilter("", "", "", txtSearch.Text, Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdIssue.DataBind();
            }
            else
            {
                grdIssue.DataSource = issuebl.IssuanceSearchFilter("", txtDatePicker.Text, "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdIssue.DataBind();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            drpSearchby.SelectedIndex = 0;
            txtDatePicker.Visible = false;
            txtSearch.Visible = true;
            txtSearch.Text = string.Empty;
            GetIssuance(Convert.ToInt32(BranchId));
            GetPageNo();
            GetTotalRecords();
            drpNoofRecord.SelectedIndex = 0;
            ddlPageNo.SelectedIndex = 0;
            lblNoRecordsFound.Visible = false;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            //Session.Remove("dtinsertproduct");
            Session.Remove("PageMode");
            Response.Redirect("AddIssuanceForm.aspx");
        }

        protected void grdIssue_RowEditing(object sender, GridViewEditEventArgs e)
        {
            grdIssue.EditIndex = e.NewEditIndex;
            Session["PageMode"] = Convert.ToChar("U");
            Session["Issuanceid"] = ((HiddenField)grdIssue.Rows[e.NewEditIndex].Cells[0].FindControl("hdnIssueid")).Value;
            Response.Redirect("AddProductIssuance.aspx");
        }

        protected void grdIssue_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int issueId = Convert.ToInt32(grdIssue.DataKeys[e.RowIndex].Value);
            string productcode = Convert.ToString(grdIssue.DataKeys[e.RowIndex].Values["Product_Code"]);
            issuebl.DeleteIssueDetail(issueId, userId,productcode);
            issuebl.DeleteStock(issueId, productcode);
            issuebl.DeleteIssueMaster(issueId, userId);
            GetIssuance(Convert.ToInt32(BranchId));
            GetPageNo();
            GetTotalRecords();


        }

    }
}