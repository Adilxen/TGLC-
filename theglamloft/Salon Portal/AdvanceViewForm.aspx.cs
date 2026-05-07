using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MiddleLayer;
using Salon_Portal.Common;

namespace Salon_Portal
{
    public partial class AdvanceViewForm : System.Web.UI.Page
    {
        private string BranchId;
        private int userId;
        AdvanceViewFormBLcs avfbl = new AdvanceViewFormBLcs();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];
                BranchId = (string)Session["UserBranch"];
            }

            if (!Page.IsPostBack)
            {
                GetAdvance();
                GetPageNo();
                GetTotalRecords();
            }
        }
        protected string FormatSaleDate(string saleDateString)
        {
            return Cls_Common.formateDate(saleDateString);
        }
        public void GetAdvance()
        {
            DataTable dt = avfbl.GetAdvance(Convert.ToInt32(BranchId));
            grdAdvance.DataSource = dt;
            grdAdvance.DataBind();
        }

        public void GetPageNo()
        {
            ddlPageNo.Items.Clear();
            DataTable dt = avfbl.GetAdvance(Convert.ToInt32(BranchId));
            if (dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0][9].ToString());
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
                grdAdvance.DataSource = null;
                grdAdvance.DataBind();
            }
        }

        public void GetTotalRecords()
        {
            DataTable dt = avfbl.GetAdvance(Convert.ToInt32(BranchId));
            if (dt.Rows.Count > 0)
            {
                lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][8].ToString();
            }
            else
            {
                return;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdAdvance.DataSource = avfbl.GetAdvanceFilter(0, txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdAdvance.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdAdvance.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][8].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][9].ToString());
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
                    grdAdvance.DataSource = null;
                    grdAdvance.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdAdvance.DataSource = avfbl.GetAdvanceFilter(0, "", txtSearch.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdAdvance.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdAdvance.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][8].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][9].ToString());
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
                    grdAdvance.DataSource = null;
                    grdAdvance.DataBind();
                    return;
                }
            }
            else
            {
                grdAdvance.DataSource = avfbl.GetAdvanceFilter(0, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdAdvance.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdAdvance.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][8].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][9].ToString());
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
                    grdAdvance.DataSource = null;
                    grdAdvance.DataBind();
                    return;
                }
            }
        }

        public void GetPageNoFilter()
        {
            if (drpSearchby.SelectedValue == "1")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = avfbl.GetAdvanceFilter(0, txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][9].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    // Create a new ListItem object with the page number as the text and value
                    ListItem item = new ListItem(i.ToString(), i.ToString());

                    // Add the new ListItem object to the DropDownList
                    ddlPageNo.Items.Add(item);
                }
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = avfbl.GetAdvanceFilter(0, "", txtSearch.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][9].ToString());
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
                DataTable dt = avfbl.GetAdvanceFilter(0, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][9].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    // Create a new ListItem object with the page number as the text and value
                    ListItem item = new ListItem(i.ToString(), i.ToString());

                    // Add the new ListItem object to the DropDownList
                    ddlPageNo.Items.Add(item);
                }
            }
        }

        protected void ddlPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdAdvance.DataSource = avfbl.GetAdvanceFilter(0, txtSearch.Text, "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAdvance.DataBind();
                
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdAdvance.DataSource = avfbl.GetAdvanceFilter(0, "", txtSearch.Text, Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAdvance.DataBind();
              
            }
            else
            {
                grdAdvance.DataSource = avfbl.GetAdvanceFilter(0, "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAdvance.DataBind();
               
            }
        }

        protected void drpNoofRecord_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdAdvance.DataSource = avfbl.GetAdvanceFilter(0, txtSearch.Text, "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAdvance.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdAdvance.DataSource = avfbl.GetAdvanceFilter(0, "", txtSearch.Text, Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAdvance.DataBind();
                GetPageNoFilter();
            }
            else
            {
                grdAdvance.DataSource = avfbl.GetAdvanceFilter(0, "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAdvance.DataBind();
                GetPageNoFilter();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            drpSearchby.SelectedIndex = 0;
            txtSearch.Text = "";
            GetAdvance();
            GetPageNo();
            GetTotalRecords();
            drpNoofRecord.SelectedIndex = 0;
            ddlPageNo.SelectedIndex = 0;
            lblNoRecordsFound.Visible = false;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Session.Remove("PageMode");
            Response.Redirect("AddAdvanceForm.aspx");
        }

        protected void grdAdvance_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Edit")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                HiddenField hdnAdvanceid = grdAdvance.Rows[rowIndex].FindControl("hdnAdvanceid") as HiddenField;

                if (hdnAdvanceid != null)
                {
                    int Advanceid = Convert.ToInt32(hdnAdvanceid.Value);
                    Session["PageMode"] = "U";
                    Session["Advanceid"] = Advanceid;
                    Response.Redirect("~/AddAdvanceForm.aspx");
                }
            }
        }
    }
}