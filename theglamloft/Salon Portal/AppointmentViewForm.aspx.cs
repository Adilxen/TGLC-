using MiddleLayer;
using Salon_Portal.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Salon_Portal
{
    public partial class AppointmentViewForm : System.Web.UI.Page
    {
        AppointmentViewBL Appointmentbl = new AppointmentViewBL();
        AppointmentAddBL checkappoint = new AppointmentAddBL();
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
                GetAppointment(Convert.ToInt32(BranchId));
                GetPageNo();
                GetTotalRecords();
            }
        }
        protected string FormatSaleDate(string saleDateString)
        {
            return Cls_Common.formateDate(saleDateString);
        }
        public void GetAppointment(int BranchId)
        {
            grdAppointment.DataSource = Appointmentbl.GetAppointment(BranchId);
            grdAppointment.DataBind();
        }

        public void GetPageNo()
        {
            ddlPageNo.Items.Clear();
            DataTable dt = Appointmentbl.GetAppointment(Convert.ToInt32(BranchId));
            if (dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else
            {
                lblNoRecordsFound.Visible = true;
                grdAppointment.DataSource = null;
                grdAppointment.DataBind();
            }
        }

        public void GetTotalRecords()
        {
            DataTable dt = Appointmentbl.GetAppointment(Convert.ToInt32(BranchId));
            if (dt.Rows.Count > 0)
            {
                lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][10].ToString();
            }
            else
            {
                return;
            }

        }

        protected void drpSearchby_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "5")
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
                grdAppointment.DataSource = Appointmentbl.AppointmentSearchFilter(txtSearch.Text, "", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdAppointment.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdAppointment.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][10].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                    for (int i = 1; i <= Page; i++)
                    {
                        ListItem item = new ListItem(i.ToString(), i.ToString());
                        ddlPageNo.Items.Add(item);
                        lblNoRecordsFound.Visible = false;
                    }
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    grdAppointment.DataSource = null;
                    grdAppointment.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdAppointment.DataSource = Appointmentbl.AppointmentSearchFilter("", txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdAppointment.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdAppointment.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][10].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                    for (int i = 1; i <= Page; i++)
                    {
                        ListItem item = new ListItem(i.ToString(), i.ToString());
                        ddlPageNo.Items.Add(item);
                        lblNoRecordsFound.Visible = false;
                    }
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    grdAppointment.DataSource = null;
                    grdAppointment.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdAppointment.DataSource = Appointmentbl.AppointmentSearchFilter("", "", txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdAppointment.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdAppointment.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][10].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                    for (int i = 1; i <= Page; i++)
                    {
                        ListItem item = new ListItem(i.ToString(), i.ToString());
                        ddlPageNo.Items.Add(item);
                        lblNoRecordsFound.Visible = false;
                    }
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    grdAppointment.DataSource = null;
                    grdAppointment.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "4")
            {
                grdAppointment.DataSource = Appointmentbl.AppointmentSearchFilter("", "", "", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdAppointment.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdAppointment.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][10].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                    for (int i = 1; i <= Page; i++)
                    {
                        ListItem item = new ListItem(i.ToString(), i.ToString());
                        ddlPageNo.Items.Add(item);
                        lblNoRecordsFound.Visible = false;
                    }
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    grdAppointment.DataSource = null;
                    grdAppointment.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "5")
            {
                grdAppointment.DataSource = Appointmentbl.AppointmentSearchFilter("", "", "", "", txtDatePicker.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdAppointment.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdAppointment.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][10].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                    for (int i = 1; i <= Page; i++)
                    {
                        ListItem item = new ListItem(i.ToString(), i.ToString());
                        ddlPageNo.Items.Add(item);
                        lblNoRecordsFound.Visible = false;
                    }
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    grdAppointment.DataSource = null;
                    grdAppointment.DataBind();
                    return;
                }
            }
            else
            {
                grdAppointment.DataSource = Appointmentbl.AppointmentSearchFilter("", "", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdAppointment.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdAppointment.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][10].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                    for (int i = 1; i <= Page; i++)
                    {
                        ListItem item = new ListItem(i.ToString(), i.ToString());
                        ddlPageNo.Items.Add(item);
                        lblNoRecordsFound.Visible = false;
                    }
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    grdAppointment.DataSource = null;
                    grdAppointment.DataBind();
                    return;
                }
            }
        }

        public void GetPageNoFilter()
        {
            if (drpSearchby.SelectedValue == "1")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = Appointmentbl.AppointmentSearchFilter(txtSearch.Text, "", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = Appointmentbl.AppointmentSearchFilter("", txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = Appointmentbl.AppointmentSearchFilter("", "", txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else if (drpSearchby.SelectedValue == "4")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = Appointmentbl.AppointmentSearchFilter("", "", "", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else if (drpSearchby.SelectedValue == "5")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = Appointmentbl.AppointmentSearchFilter("", "", "", "", txtDatePicker.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else
            {
                ddlPageNo.Items.Clear();
                DataTable dt = Appointmentbl.AppointmentSearchFilter("", "", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
        }

        protected void drpNoofRecord_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdAppointment.DataSource = Appointmentbl.AppointmentSearchFilter(txtSearch.Text, "", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAppointment.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdAppointment.DataSource = Appointmentbl.AppointmentSearchFilter("", txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAppointment.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdAppointment.DataSource = Appointmentbl.AppointmentSearchFilter("", "", txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAppointment.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "4")
            {
                grdAppointment.DataSource = Appointmentbl.AppointmentSearchFilter("", "", "", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAppointment.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "5")
            {
                grdAppointment.DataSource = Appointmentbl.AppointmentSearchFilter("", "", "", "", txtDatePicker.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAppointment.DataBind();
                GetPageNoFilter();
            }
            else
            {
                grdAppointment.DataSource = Appointmentbl.AppointmentSearchFilter("", "", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAppointment.DataBind();
                GetPageNoFilter();
            }
        }

        protected void ddlPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdAppointment.DataSource = Appointmentbl.AppointmentSearchFilter(txtSearch.Text, "", "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAppointment.DataBind();
            }
            if (drpSearchby.SelectedValue == "2")
            {
                grdAppointment.DataSource = Appointmentbl.AppointmentSearchFilter("", txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAppointment.DataBind();
            }
            if (drpSearchby.SelectedValue == "3")
            {
                grdAppointment.DataSource = Appointmentbl.AppointmentSearchFilter("", "", txtSearch.Text, "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAppointment.DataBind();
            }
            if (drpSearchby.SelectedValue == "4")
            {
                grdAppointment.DataSource = Appointmentbl.AppointmentSearchFilter("", "", "", txtSearch.Text, "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAppointment.DataBind();
            }
            if (drpSearchby.SelectedValue == "5")
            {
                grdAppointment.DataSource = Appointmentbl.AppointmentSearchFilter("", "", "", "", txtDatePicker.Text, Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAppointment.DataBind();
            }
            else
            {
                grdAppointment.DataSource = Appointmentbl.AppointmentSearchFilter("", txtDatePicker.Text, "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAppointment.DataBind();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            drpSearchby.SelectedIndex = 0;
            txtDatePicker.Visible = false;
            txtSearch.Visible = true;
            txtSearch.Text = string.Empty;
            GetAppointment(Convert.ToInt32(BranchId));
            GetPageNo();
            GetTotalRecords();
            drpNoofRecord.SelectedIndex = 0;
            ddlPageNo.SelectedIndex = 0;
            lblNoRecordsFound.Visible = false;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Session.Remove("dtinsertAppointment");
            Session.Remove("PageMode");
            Response.Redirect("AddAppointmentForm.aspx");
        }

        protected void grdAppointment_RowEditing(object sender, GridViewEditEventArgs e)
        {
            Session.Remove("dtinsertAppointment");
            grdAppointment.EditIndex = e.NewEditIndex;
            Session["PageMode"] = Convert.ToChar("U");
            Session["appointmentid"] = ((HiddenField)grdAppointment.Rows[e.NewEditIndex].Cells[0].FindControl("hdnAppointmentid")).Value;
            Response.Redirect("AddAppointmentForm.aspx");
        }

        protected void grdAppointment_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int AppointmentId = Convert.ToInt32(grdAppointment.DataKeys[e.RowIndex].Value);
            string serviceId = Convert.ToString(grdAppointment.DataKeys[e.RowIndex].Values["Service_Id"]);
            DataTable dtcheck = checkappoint.CheckAppointmentSale(AppointmentId);
            if(dtcheck.Rows.Count > 0)
            {
                ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", "swal({ title: 'Unable to Delete', icon: 'warning', button: 'OK'  })", true);
                return;
            }
            else
            {
                //Appointmentbl.DeleteAppointmentDetail(AppointmentId, userId, serviceId);
                Appointmentbl.DeleteAppointmentMaster(AppointmentId, userId);
            }            
            GetAppointment(Convert.ToInt32(BranchId));
            GetPageNo();
            GetTotalRecords();
        }
    }
}