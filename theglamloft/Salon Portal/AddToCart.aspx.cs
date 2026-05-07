using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using MiddleLayer;
using Salon_Portal.Common;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace Salon_Portal
{
    public partial class AddToCart : System.Web.UI.Page
    {
        AddToCartBL addtocartbl = new AddToCartBL();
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
                GetAddToCart();
                GetPageNo();
                GetTotalRecords();
            }
        }

        protected string FormatSaleDate(string saleDateString)
        {
            return Cls_Common.formateDate(saleDateString);
        }

        public void GetAddToCart()
        {
            grdAddToCart.DataSource = addtocartbl.GetAddToCart();
            grdAddToCart.DataBind();
        }

        public void GetPageNo()
        {
            ddlPageNo.Items.Clear();
            DataTable dt = addtocartbl.GetAddToCart();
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
                grdAddToCart.DataSource = null;
                grdAddToCart.DataBind();
            }
        }

        public void GetTotalRecords()
        {
            DataTable dt = addtocartbl.GetAddToCart();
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
            if (drpSearchby.SelectedValue == "3")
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
                grdAddToCart.DataSource = addtocartbl.GetAddToCartFilter(txtSearch.Text, "", "", 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdAddToCart.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdAddToCart.DataBind();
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
                    grdAddToCart.DataSource = null;
                    grdAddToCart.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdAddToCart.DataSource = addtocartbl.GetAddToCartFilter("", txtSearch.Text, "", 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdAddToCart.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdAddToCart.DataBind();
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
                    grdAddToCart.DataSource = null;
                    grdAddToCart.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdAddToCart.DataSource = addtocartbl.GetAddToCartFilter("", "", txtDatePicker.Text, 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdAddToCart.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdAddToCart.DataBind();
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
                    grdAddToCart.DataSource = null;
                    grdAddToCart.DataBind();
                    return;
                }
            }
            else
            {
                grdAddToCart.DataSource = addtocartbl.GetAddToCartFilter("", "", "", 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdAddToCart.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdAddToCart.DataBind();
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
                    grdAddToCart.DataSource = null;
                    grdAddToCart.DataBind();
                    return;
                }
            }
        }

        public void GetPageNoFilter()
        {
            if (drpSearchby.SelectedValue == "1")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = addtocartbl.GetAddToCartFilter(txtSearch.Text, "", "", 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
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
                DataTable dt = addtocartbl.GetAddToCartFilter("", txtSearch.Text, "", 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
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
                DataTable dt = addtocartbl.GetAddToCartFilter("", "", txtDatePicker.Text, 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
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
                DataTable dt = addtocartbl.GetAddToCartFilter("", "", "", 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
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
                grdAddToCart.DataSource = addtocartbl.GetAddToCartFilter(txtSearch.Text, "", "", 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAddToCart.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdAddToCart.DataSource = addtocartbl.GetAddToCartFilter("", txtSearch.Text, "", 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAddToCart.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdAddToCart.DataSource = addtocartbl.GetAddToCartFilter("", "", txtDatePicker.Text, 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAddToCart.DataBind();
                GetPageNoFilter();
            }
            else
            {
                grdAddToCart.DataSource = addtocartbl.GetAddToCartFilter("", "", "", 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAddToCart.DataBind();
                GetPageNoFilter();
            }
        }

        protected void ddlPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdAddToCart.DataSource = addtocartbl.GetAddToCartFilter(txtSearch.Text, "", "", Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAddToCart.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdAddToCart.DataSource = addtocartbl.GetAddToCartFilter("", txtSearch.Text, "", Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAddToCart.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdAddToCart.DataSource = addtocartbl.GetAddToCartFilter("", "", txtDatePicker.Text, Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAddToCart.DataBind();
                GetPageNoFilter();
            }
            else
            {
                grdAddToCart.DataSource = addtocartbl.GetAddToCartFilter("", "", "", Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAddToCart.DataBind();
                GetPageNoFilter();
            }

        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            drpSearchby.SelectedIndex = 0;
            txtDatePicker.Visible = false;
            txtSearch.Visible = true;
            txtSearch.Text = string.Empty;
            GetAddToCart();
            GetPageNo();
            GetTotalRecords();
            drpNoofRecord.SelectedIndex = 0;
            ddlPageNo.SelectedIndex = 0;
            lblNoRecordsFound.Visible = false;
        }
    }
}