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
    public partial class CashPaymentVoucherViewForm : System.Web.UI.Page
    {
        CashPaymentVoucherViewBL CPVbl = new CashPaymentVoucherViewBL();
        private int userId;
        private string BranchId;
        private bool deleteAllowed;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];
                BranchId = (string)Session["UserBranch"];
            }
            
            // Get delete permission from session (MasterPage sets this)
            // If session is null, try to get it again (for deployment reliability)
            if (Session["DeleteForm_Permissions"] == null)
            {
                // Session might not be set yet, wait for MasterPage to set it
                // This ensures session is available even if MasterPage hasn't set it yet
                deleteAllowed = false;
            }
            else
            {
                deleteAllowed = (bool)Session["DeleteForm_Permissions"];
            }

            if (!Page.IsPostBack)
            {
                GetCashPaymentVoucher(Convert.ToInt32(BranchId));
                GetPageNo();
                GetTotalRecords();
            }
        }
        protected string FormatSaleDate(string saleDateString)
        {
            return Cls_Common.formateDate(saleDateString);
        }
        public void GetCashPaymentVoucher(int BranchId)
        {
            grdCPVoucher.DataSource = CPVbl.GetCashPaymentVoucher(BranchId);
            grdCPVoucher.DataBind();
        }
        public void GetPageNo()
        {
            ddlPageNo.Items.Clear();
            DataTable dt = CPVbl.GetCashPaymentVoucher(Convert.ToInt32(BranchId));
            if (dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else
            {
                lblNoRecordsFound.Visible = true;
                grdCPVoucher.DataSource = null;
                grdCPVoucher.DataBind();
            }
        }

        public void GetTotalRecords()
        {
            DataTable dt = CPVbl.GetCashPaymentVoucher(Convert.ToInt32(BranchId));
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
            if (drpSearchby.SelectedValue == "4")
            {
                txtDatePicker.Visible = true;
                txtSearch.Visible = false;
                txtDatePicker.Text = string.Empty;
            }
            else
            {
                txtDatePicker.Visible = false;
                txtSearch.Visible = true;
                txtSearch.Text = string.Empty;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdCPVoucher.DataSource = CPVbl.GetCashPaymentVoucherSearchFilter(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                DataTable dt = (DataTable)grdCPVoucher.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdCPVoucher.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][11].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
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
                    grdCPVoucher.DataSource = null;
                    grdCPVoucher.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdCPVoucher.DataSource = CPVbl.GetCashPaymentVoucherSearchFilter("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                DataTable dt = (DataTable)grdCPVoucher.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdCPVoucher.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][11].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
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
                    grdCPVoucher.DataSource = null;
                    grdCPVoucher.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdCPVoucher.DataSource = CPVbl.GetCashPaymentVoucherSearchFilter("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                DataTable dt = (DataTable)grdCPVoucher.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdCPVoucher.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][11].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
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
                    grdCPVoucher.DataSource = null;
                    grdCPVoucher.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "4")
            {
                grdCPVoucher.DataSource = CPVbl.GetCashPaymentVoucherSearchFilter("", "", "", txtDatePicker.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                DataTable dt = (DataTable)grdCPVoucher.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdCPVoucher.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][11].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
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
                    grdCPVoucher.DataSource = null;
                    grdCPVoucher.DataBind();
                    return;
                }
            }
            else
            {
                grdCPVoucher.DataSource = CPVbl.GetCashPaymentVoucherSearchFilter("", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                DataTable dt = (DataTable)grdCPVoucher.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdCPVoucher.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][11].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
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
                    grdCPVoucher.DataSource = null;
                    grdCPVoucher.DataBind();
                    return;
                }
            }

        }

        public void GetPageNoFilter()
        {
            if (drpSearchby.SelectedValue == "1")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = CPVbl.GetCashPaymentVoucherSearchFilter(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }

            else if (drpSearchby.SelectedValue == "2")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = CPVbl.GetCashPaymentVoucherSearchFilter("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = CPVbl.GetCashPaymentVoucherSearchFilter("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else if (drpSearchby.SelectedValue == "4")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = CPVbl.GetCashPaymentVoucherSearchFilter("", "", "", txtDatePicker.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else
            {
                ddlPageNo.Items.Clear();
                DataTable dt = CPVbl.GetCashPaymentVoucherSearchFilter("", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                int Page = Convert.ToInt32(dt.Rows[0][12].ToString());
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
                grdCPVoucher.DataSource = CPVbl.GetCashPaymentVoucherSearchFilter(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                grdCPVoucher.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdCPVoucher.DataSource = CPVbl.GetCashPaymentVoucherSearchFilter("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                grdCPVoucher.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdCPVoucher.DataSource = CPVbl.GetCashPaymentVoucherSearchFilter("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                grdCPVoucher.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "4")
            {
                grdCPVoucher.DataSource = CPVbl.GetCashPaymentVoucherSearchFilter("", "", "", txtDatePicker.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                grdCPVoucher.DataBind();
                GetPageNoFilter();
            }
            else
            {
                grdCPVoucher.DataSource = CPVbl.GetCashPaymentVoucherSearchFilter("", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                grdCPVoucher.DataBind();
                GetPageNoFilter();
            }
        }

        protected void ddlPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdCPVoucher.DataSource = CPVbl.GetCashPaymentVoucherSearchFilter(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.Text));
                grdCPVoucher.DataBind();
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdCPVoucher.DataSource = CPVbl.GetCashPaymentVoucherSearchFilter("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.Text));
                grdCPVoucher.DataBind();
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdCPVoucher.DataSource = CPVbl.GetCashPaymentVoucherSearchFilter("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.Text));
                grdCPVoucher.DataBind();
            }
            else if (drpSearchby.SelectedValue == "4")
            {
                grdCPVoucher.DataSource = CPVbl.GetCashPaymentVoucherSearchFilter("", "", "", txtDatePicker.Text, Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.Text));
                grdCPVoucher.DataBind();
            }
            else
            {
                grdCPVoucher.DataSource = CPVbl.GetCashPaymentVoucherSearchFilter("", "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.Text)); grdCPVoucher.DataBind();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            drpSearchby.SelectedIndex = 0;
            txtSearch.Text = string.Empty;
            GetCashPaymentVoucher(Convert.ToInt32(BranchId));
            GetPageNo();
            GetTotalRecords();
            ddlPageNo.SelectedIndex = 0;
            drpNoofRecord.SelectedIndex = 0;
            lblNoRecordsFound.Visible = false;
            txtDatePicker.Visible = false;
            txtSearch.Visible = true;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Session.Remove("PageMode");
            Session.Remove("CPVoucherid");
            Session.Remove("CPVoucher");
            Session.Remove("CPVfromdb");
            Response.Redirect("AddCashPaymentVoucher.aspx");
        }

        protected void grdCPVoucher_RowEditing(object sender, GridViewEditEventArgs e)
        {
            Session.Remove("CPVfromdb");
            Session.Remove("CPVoucher");
            grdCPVoucher.EditIndex = e.NewEditIndex;
            Session["CPVoucherid"] = ((HiddenField)grdCPVoucher.Rows[e.NewEditIndex].Cells[0].FindControl("hdnCPVId")).Value;
            //DataTable dtcheck = CPVbl.AdminCheckLoanCPVoucher(Convert.ToInt32(Session["CPVoucherid"].ToString()));
            //if(dtcheck.Rows.Count > 0)
            //{
            //    ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", "swal({ title: 'Unable to Edit', icon: 'warning', button: 'OK'  })", true);   
            //}
            //else
            //{
                Session["PageMode"] = Convert.ToChar("U");
                Response.Redirect("AddCashPaymentVoucher.aspx");
            //}
            

        }

        protected void grdCPVoucher_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int CashPaymentvoucherid = Convert.ToInt32(grdCPVoucher.DataKeys[e.RowIndex].Value);
                
                // Validate if voucher can be deleted (check if linked to loan)
                DataTable dtcheck = CPVbl.AdminCheckLoanCPVoucher(CashPaymentvoucherid);
                if (dtcheck.Rows.Count > 0)
                {
                    ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", 
                        "swal({ title: 'Unable to Delete', text: 'Cannot delete voucher: It is linked to a loan transaction.', icon: 'warning', button: 'OK', className: 'swal-theme' })", true);
                    return;
                }
                
                // Perform deletion
                CPVbl.DeleteCashPaymentVoucher(userId, CashPaymentvoucherid);
                
                // Refresh grid
                GetCashPaymentVoucher(Convert.ToInt32(BranchId));
                GetPageNo();
                GetTotalRecords();
                
                // Show success message
                ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", 
                    "swal({ title: 'Deleted Successfully', text: 'Voucher deleted successfully.', icon: 'success', button: 'OK', className: 'swal-theme' })", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", 
                    $"swal({{ title: 'Error', text: 'Error deleting voucher: {ex.Message}', icon: 'error', button: 'OK', className: 'swal-theme' }})", true);
            }
        }

        protected void grdCPVoucher_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lnkDelete = (LinkButton)e.Row.FindControl("lnkDelete");
                if (lnkDelete == null) return;

                // Re-check session in RowDataBound to ensure we have latest value
                // This handles cases where session might be set after Page_Load
                bool currentDeleteAllowed = Session["DeleteForm_Permissions"] as bool? ?? false;
                
                object rawVoucherDate = DataBinder.Eval(e.Row.DataItem, "VoucherDate");

                bool isWithinLast3Days = false;

                if (rawVoucherDate != DBNull.Value && rawVoucherDate != null)
                {
                    DateTime voucherDate;
                    // Handle both DateTime and Date-only formats
                    if (rawVoucherDate is DateTime)
                    {
                        voucherDate = (DateTime)rawVoucherDate;
                    }
                    else if (DateTime.TryParse(rawVoucherDate.ToString(), System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out voucherDate))
                    {
                        // Date parsed successfully
                    }
                    else
                    {
                        voucherDate = DateTime.MinValue;
                    }

                    if (voucherDate != DateTime.MinValue)
                    {
                        // Get current date in local timezone (date only, no time component)
                        // Use DateTime.Today instead of DateTime.Now.Date for consistency
                        DateTime today = DateTime.Today;
                        // Calculate 3 days ago: today, yesterday, and day before yesterday (3 days total)
                        DateTime threeDaysAgo = today.AddDays(-2);
                        
                        // Compare date-only values (ensuring time component is completely stripped)
                        DateTime voucherDateOnly = voucherDate.Date;
                        
                        // Explicit date comparison: voucher date should be within last 3 days (inclusive)
                        // This ensures same-day vouchers are immediately visible
                        isWithinLast3Days = (voucherDateOnly >= threeDaysAgo && voucherDateOnly <= today);
                    }
                }

                // Use currentDeleteAllowed (from session) instead of deleteAllowed (from Page_Load)
                lnkDelete.Visible = currentDeleteAllowed && isWithinLast3Days;
            }
        }
    }
}