using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MiddleLayer;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace Salon_Portal
{
    public partial class MasterAccountView : System.Web.UI.Page
    {
        ControlAccountViewBL controlaccountbl = new ControlAccountViewBL();
        private int userId;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null)
            {
                userId = (int)Session["User_Id"];
            }
            if (!Page.IsPostBack)
            {
                GetControlAccount();
                GetPageNo();
                GetTotalRecords();
            }

        }

        public void GetControlAccount()
        {
            grdcontrol.DataSource = controlaccountbl.GetControlAccount();
            grdcontrol.DataBind();
        }
        public void GetPageNo()
        {
            ddlPageNo.Items.Clear();
            DataTable dt = controlaccountbl.GetControlAccount();
            if (dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0][7].ToString());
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
                grdcontrol.DataSource = null;
                grdcontrol.DataBind();
            }
        }

        public void GetTotalRecords()
        {
            DataTable dt = controlaccountbl.GetControlAccount();
            if (dt.Rows.Count > 0)
            {
                lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][6].ToString();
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
                grdcontrol.DataSource = controlaccountbl.ControlAccountFilterSearch(txtSearch.Text, "", "", 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdcontrol.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdcontrol.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][6].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][7].ToString());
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
                    grdcontrol.DataSource = null;
                    grdcontrol.DataBind();
                    return;
                }
            }

            else if (drpSearchby.SelectedValue == "2")
            {
                grdcontrol.DataSource = controlaccountbl.ControlAccountFilterSearch("", txtSearch.Text, "", 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdcontrol.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdcontrol.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][6].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][7].ToString());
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
                    grdcontrol.DataSource = null;
                    grdcontrol.DataBind();
                    return;
                }
            }

            else if (drpSearchby.SelectedValue == "3")
            {
                grdcontrol.DataSource = controlaccountbl.ControlAccountFilterSearch("", "", txtSearch.Text, 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdcontrol.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdcontrol.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][6].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][7].ToString());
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
                    grdcontrol.DataSource = null;
                    grdcontrol.DataBind();
                    return;
                }
            }
            else
            {
                grdcontrol.DataSource = controlaccountbl.ControlAccountFilterSearch("", "", "", 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdcontrol.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdcontrol.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][6].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][7].ToString());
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
                    grdcontrol.DataSource = null;
                    grdcontrol.DataBind();

                }
            }
        }


        public void GetPageNoFilter()
        {
            if (drpSearchby.SelectedValue == "1")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = controlaccountbl.ControlAccountFilterSearch(txtSearch.Text, "", "", 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][7].ToString());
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
                DataTable dt = controlaccountbl.ControlAccountFilterSearch("", txtSearch.Text, "", 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][7].ToString());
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
                DataTable dt = controlaccountbl.ControlAccountFilterSearch("", "", txtSearch.Text, 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][7].ToString());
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
                DataTable dt = controlaccountbl.ControlAccountFilterSearch("", "", "", 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][7].ToString());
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
                grdcontrol.DataSource = controlaccountbl.ControlAccountFilterSearch(txtSearch.Text, "", "", 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdcontrol.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdcontrol.DataSource = controlaccountbl.ControlAccountFilterSearch("", txtSearch.Text, "", 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdcontrol.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdcontrol.DataSource = controlaccountbl.ControlAccountFilterSearch("", "", txtSearch.Text, 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdcontrol.DataBind();
                GetPageNoFilter();
            }
            else
            {
                grdcontrol.DataSource = controlaccountbl.ControlAccountFilterSearch("", "", "", 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdcontrol.DataBind();
                GetPageNoFilter();
            }
        }

        protected void ddlPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdcontrol.DataSource = controlaccountbl.ControlAccountFilterSearch(txtSearch.Text, "", "", Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdcontrol.DataBind();
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdcontrol.DataSource = controlaccountbl.ControlAccountFilterSearch("", txtSearch.Text, "", Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdcontrol.DataBind();
            }
            else if (drpSearchby.SelectedValue == "3")
            {

                grdcontrol.DataSource = controlaccountbl.ControlAccountFilterSearch("", "", txtSearch.Text, Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdcontrol.DataBind();
            }
            else
            {
                grdcontrol.DataSource = controlaccountbl.ControlAccountFilterSearch("", "", "", Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdcontrol.DataBind();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            drpSearchby.SelectedIndex = 0;
            txtSearch.Text = string.Empty;
            GetControlAccount();
            GetPageNo();
            GetTotalRecords();
            drpNoofRecord.SelectedIndex = 0;
            ddlPageNo.SelectedIndex = 0;
            lblNoRecordsFound.Visible = false;

        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Session.Remove("PageMode");
            Response.Redirect("AddControlForm.aspx");
        }

        protected void grdcontrol_RowEditing(object sender, GridViewEditEventArgs e)
        {
            grdcontrol.EditIndex = e.NewEditIndex;
            Session["PageMode"] = Convert.ToChar("U");
            Session["accountid"] = ((HiddenField)grdcontrol.Rows[e.NewEditIndex].Cells[0].FindControl("hdnAccountid")).Value;
            Response.Redirect("AddControlForm.aspx");
        }

        protected void grdcontrol_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int id = Convert.ToInt32(grdcontrol.DataKeys[e.RowIndex].Value);

            // Delete the record with the specified employeeId
            DataTable dt = controlaccountbl.CheckDelete(id);
            if (dt.Rows.Count > 0)
            {
                //string script = "window.onload = function() {showAlert();}";
                //ClientScript.RegisterStartupScript(this.GetType(), "alert", script, true);

                //Trying this on Local on 22/06/2023 5:07 PM
                //ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", "swal('Unable to Delete','', 'warning')", true);
                ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", "swal({ title: 'Unable to Delete', icon: 'warning', button: 'OK', className: 'swal-theme' })", true);
            }
            else
            {
                controlaccountbl.DeleteControlAccount(id, userId);
                GetControlAccount();
                GetPageNo();
                GetPageNoFilter();
            }


        }
    }
    
}