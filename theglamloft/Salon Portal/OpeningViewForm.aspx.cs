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
    public partial class OpeningViewForm : System.Web.UI.Page
    {
        OpeningViewFormBL openbl = new OpeningViewFormBL();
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
                GetOpening();
                GetPageNo();
                GetTotalRecords();
            }
        }
        protected string FormatSaleDate(string saleDateString)
        {
            return Cls_Common.formateDate(saleDateString);
        }
        public void GetOpening()
        {
            DataTable dtopening = openbl.GetOpening(Convert.ToInt32(BranchId));
            if (dtopening.Rows.Count > 0)
            {
                grdOpening.DataSource = dtopening;
                grdOpening.DataBind();
            }
            else
            {
                grdOpening.DataSource = dtopening;
                grdOpening.DataBind();
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
            }
        }

        public void GetPageNo()
        {
            ddlPageNo.Items.Clear();
            DataTable dt = openbl.GetOpening(Convert.ToInt32(BranchId));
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
                grdOpening.DataSource = null;
                grdOpening.DataBind();
            }
        }

        public void GetTotalRecords()
        {
            DataTable dt = openbl.GetOpening(Convert.ToInt32(BranchId));
            if (dt.Rows.Count > 0)
            {
                lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][11].ToString();
            }
            else
            {
                return;
            }

        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (drpsearchby.SelectedValue == "1")
            {
                grdOpening.DataSource = openbl.GetOpeningsearch(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                DataTable dt = (DataTable)grdOpening.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdOpening.DataBind();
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
                    grdOpening.DataSource = null;
                    grdOpening.DataBind();
                    return;
                }
            }
            else if (drpsearchby.SelectedValue == "2")
            {
                grdOpening.DataSource = openbl.GetOpeningsearch("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                DataTable dt = (DataTable)grdOpening.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdOpening.DataBind();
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
                    grdOpening.DataSource = null;
                    grdOpening.DataBind();
                    return;
                }
            }
            else if (drpsearchby.SelectedValue == "3")
            {
                grdOpening.DataSource = openbl.GetOpeningsearch("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                DataTable dt = (DataTable)grdOpening.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdOpening.DataBind();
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
                    grdOpening.DataSource = null;
                    grdOpening.DataBind();
                    return;
                }
            }
            else if (drpsearchby.SelectedValue == "4")
            {
                grdOpening.DataSource = openbl.GetOpeningsearch("", "", "", txtSearch.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                DataTable dt = (DataTable)grdOpening.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdOpening.DataBind();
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
                    grdOpening.DataSource = null;
                    grdOpening.DataBind();
                    return;
                }
            }
            else
            {
                grdOpening.DataSource = openbl.GetOpeningsearch("", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                DataTable dt = (DataTable)grdOpening.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdOpening.DataBind();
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
                    grdOpening.DataSource = null;
                    grdOpening.DataBind();
                    return;
                }
            }
        }

        public void GetPageNoFilter()
        {
            if (drpsearchby.SelectedValue == "1")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = openbl.GetOpeningsearch(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    // Create a new ListItem object with the page number as the text and value
                    ListItem item = new ListItem(i.ToString(), i.ToString());

                    // Add the new ListItem object to the DropDownList
                    ddlPageNo.Items.Add(item);
                }
            }

            else if (drpsearchby.SelectedValue == "2")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = openbl.GetOpeningsearch("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    // Create a new ListItem object with the page number as the text and value
                    ListItem item = new ListItem(i.ToString(), i.ToString());

                    // Add the new ListItem object to the DropDownList
                    ddlPageNo.Items.Add(item);
                }
            }

            else if (ddlPageNo.SelectedValue == "3")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = openbl.GetOpeningsearch("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    // Create a new ListItem object with the page number as the text and value
                    ListItem item = new ListItem(i.ToString(), i.ToString());

                    // Add the new ListItem object to the DropDownList
                    ddlPageNo.Items.Add(item);
                }
            }

            else if (ddlPageNo.SelectedValue == "4")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = openbl.GetOpeningsearch("", "", "", txtSearch.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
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
                DataTable dt = openbl.GetOpeningsearch("", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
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
            if (drpsearchby.SelectedValue == "1")
            {
                grdOpening.DataSource = openbl.GetOpeningsearch(txtSearch.Text,"","","",Convert.ToInt32(BranchId),1,Convert.ToInt32(drpNoofRecord.Text));
                grdOpening.DataBind();
                GetPageNoFilter();
            }

            else if (drpsearchby.SelectedValue == "2")
            {
                grdOpening.DataSource = openbl.GetOpeningsearch("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                grdOpening.DataBind();
                GetPageNoFilter();
            }
            
            else if (drpsearchby.SelectedValue == "3")
            {
                grdOpening.DataSource = openbl.GetOpeningsearch("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                grdOpening.DataBind();
                GetPageNoFilter();
            }

            else if (drpsearchby.SelectedValue == "4")
            {
                grdOpening.DataSource = openbl.GetOpeningsearch("", "", "", txtSearch.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                grdOpening.DataBind();
                GetPageNoFilter();
            }
            
            else
            {
                grdOpening.DataSource = openbl.GetOpeningsearch("", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                grdOpening.DataBind();
                GetPageNoFilter();
            }
        }

        protected void ddlPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpsearchby.SelectedValue == "1")
            {
                grdOpening.DataSource = openbl.GetOpeningsearch(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.Text));
                grdOpening.DataBind();
            }
            else if (drpsearchby.SelectedValue == "2")
            {
                grdOpening.DataSource = openbl.GetOpeningsearch("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.Text));
                grdOpening.DataBind();
            }
            else if (ddlPageNo.SelectedValue == "3")
            {
                grdOpening.DataSource = openbl.GetOpeningsearch("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.Text));
                grdOpening.DataBind();
            }
            else if (ddlPageNo.SelectedValue == "4")
            {
                grdOpening.DataSource = openbl.GetOpeningsearch("", "", "", txtSearch.Text, Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.Text));
                grdOpening.DataBind();
            }
            else
            {
                grdOpening.DataSource = openbl.GetOpeningsearch("", "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.Text));
                grdOpening.DataBind();
            }
        }


        protected void btnReset_Click(object sender, EventArgs e)
        {
            drpsearchby.SelectedIndex = 0;
            txtSearch.Text = "";
            GetOpening();
            GetPageNo();
            GetTotalRecords();
            ddlPageNo.SelectedIndex = 0;
            drpNoofRecord.SelectedIndex = 0;
            lblNoofRecord.Visible = false;


        }

        protected void grdOpening_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int openingid = Convert.ToInt32(grdOpening.DataKeys[e.RowIndex].Value);
            openbl.DeleteOpening(openingid);
            openbl.DeleteFromStock(openingid);
            GetOpening();
            GetPageNo();
            GetTotalRecords();
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Response.Redirect("AddOpeningForm.aspx");
        }

        protected void grdOpening_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Edit")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                HiddenField hdnopenId = grdOpening.Rows[rowIndex].FindControl("hdnOpenId") as HiddenField;

                if (hdnopenId != null)
                {
                    int OpenId = Convert.ToInt32(hdnopenId.Value);
                    Session["PageMode"] = "U";
                    Session["OpenId"] = OpenId;
                    Response.Redirect("~/AddOpeningForm.aspx");
                }
            }
        }
    }
}