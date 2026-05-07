using MiddleLayer;
using Salon_Portal.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace Salon_Portal
{
    public partial class CashReceiptVoucherViewForm : System.Web.UI.Page
    {
        CashReceiptVoucherViewBL CRVbl = new CashReceiptVoucherViewBL();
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
            deleteAllowed = Session["DeleteForm_Permissions"] as bool? ?? false;
            if (!Page.IsPostBack)
            {
                GetCashReceiptVoucher(Convert.ToInt32(BranchId));
                GetPageNo();
                GetTotalRecords();
            }
        }
        protected string FormatSaleDate(string saleDateString)
        {
            return Cls_Common.formateDate(saleDateString);
        }
        public void GetCashReceiptVoucher(int BranchId)
        {
            grdCRVoucher.DataSource = CRVbl.GetCashReceiptVoucher(BranchId);
            grdCRVoucher.DataBind();
        }
        public void GetPageNo()
        {
            ddlPageNo.Items.Clear();
            DataTable dt = CRVbl.GetCashReceiptVoucher(Convert.ToInt32(BranchId));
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
                grdCRVoucher.DataSource = null;
                grdCRVoucher.DataBind();
            }
        }

        public void GetTotalRecords()
        {
            DataTable dt = CRVbl.GetCashReceiptVoucher(Convert.ToInt32(BranchId));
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
                grdCRVoucher.DataSource = CRVbl.GetCashReceiptVoucherSearchFilter(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                DataTable dt = (DataTable)grdCRVoucher.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdCRVoucher.DataBind();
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
                    grdCRVoucher.DataSource = null;
                    grdCRVoucher.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdCRVoucher.DataSource = CRVbl.GetCashReceiptVoucherSearchFilter("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                DataTable dt = (DataTable)grdCRVoucher.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdCRVoucher.DataBind();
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
                    grdCRVoucher.DataSource = null;
                    grdCRVoucher.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdCRVoucher.DataSource = CRVbl.GetCashReceiptVoucherSearchFilter("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                DataTable dt = (DataTable)grdCRVoucher.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdCRVoucher.DataBind();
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
                    grdCRVoucher.DataSource = null;
                    grdCRVoucher.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "4")
            {
                grdCRVoucher.DataSource = CRVbl.GetCashReceiptVoucherSearchFilter("", "", "", txtDatePicker.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                DataTable dt = (DataTable)grdCRVoucher.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdCRVoucher.DataBind();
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
                    grdCRVoucher.DataSource = null;
                    grdCRVoucher.DataBind();
                    return;
                }
            }
            else
            {
                grdCRVoucher.DataSource = CRVbl.GetCashReceiptVoucherSearchFilter("", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                DataTable dt = (DataTable)grdCRVoucher.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdCRVoucher.DataBind();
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
                    grdCRVoucher.DataSource = null;
                    grdCRVoucher.DataBind();
                    return;
                }
            }

        }

        public void GetPageNoFilter()
        {
            if (drpSearchby.SelectedValue == "1")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = CRVbl.GetCashReceiptVoucherSearchFilter(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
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
                DataTable dt = CRVbl.GetCashReceiptVoucherSearchFilter("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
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
                DataTable dt = CRVbl.GetCashReceiptVoucherSearchFilter("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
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
                DataTable dt = CRVbl.GetCashReceiptVoucherSearchFilter("", "", "", txtDatePicker.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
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
                DataTable dt = CRVbl.GetCashReceiptVoucherSearchFilter("", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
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
                grdCRVoucher.DataSource = CRVbl.GetCashReceiptVoucherSearchFilter(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                grdCRVoucher.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdCRVoucher.DataSource = CRVbl.GetCashReceiptVoucherSearchFilter("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                grdCRVoucher.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdCRVoucher.DataSource = CRVbl.GetCashReceiptVoucherSearchFilter("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                grdCRVoucher.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "4")
            {
                grdCRVoucher.DataSource = CRVbl.GetCashReceiptVoucherSearchFilter("", "", "", txtDatePicker.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                grdCRVoucher.DataBind();
                GetPageNoFilter();
            }
            else
            {
                grdCRVoucher.DataSource = CRVbl.GetCashReceiptVoucherSearchFilter("", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                grdCRVoucher.DataBind();
                GetPageNoFilter();
            }
        }

        protected void ddlPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdCRVoucher.DataSource = CRVbl.GetCashReceiptVoucherSearchFilter(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.Text));
                grdCRVoucher.DataBind();
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdCRVoucher.DataSource = CRVbl.GetCashReceiptVoucherSearchFilter("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.Text));
                grdCRVoucher.DataBind();
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdCRVoucher.DataSource = CRVbl.GetCashReceiptVoucherSearchFilter("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.Text));
                grdCRVoucher.DataBind();
            }
            else if (drpSearchby.SelectedValue == "4")
            {
                grdCRVoucher.DataSource = CRVbl.GetCashReceiptVoucherSearchFilter("", "", "", txtDatePicker.Text, Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.Text));
                grdCRVoucher.DataBind();
            }
            else
            {
                grdCRVoucher.DataSource = CRVbl.GetCashReceiptVoucherSearchFilter("", "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.Text)); grdCRVoucher.DataBind();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            drpSearchby.SelectedIndex = 0;
            txtSearch.Text = string.Empty;
            GetCashReceiptVoucher(Convert.ToInt32(BranchId));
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
            Session.Remove("CRvoucherid");
            Session.Remove("CRvoucher");
            Session.Remove("CRVfromdb");
            Response.Redirect("AddCashReceiptVoucher.aspx");
        }

        protected void grdCRVoucher_RowEditing(object sender, GridViewEditEventArgs e)
        {
            e.Cancel = true;
            //Session.Remove("CRVfromdb");
            //Session.Remove("CRvoucher");
            //grdCRVoucher.EditIndex = e.NewEditIndex;
            //Session["PageMode"] = Convert.ToChar("U");
            //Session["CRvoucherid"] = ((HiddenField)grdCRVoucher.Rows[e.NewEditIndex].Cells[0].FindControl("hdnCRVId")).Value;
            //Response.Redirect("AddCashReceiptVoucher.aspx");
        }

        protected void grdCRVoucher_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int CashReceiptvoucherid = Convert.ToInt32(grdCRVoucher.DataKeys[e.RowIndex].Value);
                
                // Validate if voucher can be deleted (check if linked to loan)
                DataTable dtcheck = CRVbl.CheckEditLoanReceivable(CashReceiptvoucherid);
                if (dtcheck.Rows.Count > 0)
                {
                    ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", 
                        "swal({ title: 'Unable to Delete', text: 'Cannot delete voucher: It is linked to a loan transaction.', icon: 'warning', button: 'OK', className: 'swal-theme' })", true);
                    return;
                }
                
                // Perform deletion
                CRVbl.DeleteCashReceiptVoucher(userId, CashReceiptvoucherid);
                
                // Refresh grid
                GetCashReceiptVoucher(Convert.ToInt32(BranchId));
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

        protected void grdCRVoucher_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                LinkButton lnkDelete = (LinkButton)e.Row.FindControl("lnkDelete");
                if (lnkDelete == null) return;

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

                lnkDelete.Visible = deleteAllowed && isWithinLast3Days;
            }
        }

        protected void grdCRVoucher_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Edit")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);

                HiddenField hdnCrvId = grdCRVoucher.Rows[rowIndex].FindControl("hdnCrvId") as HiddenField;

                if (hdnCrvId != null)
                {
                    int CrvId = Convert.ToInt32(hdnCrvId.Value);
                    DataTable dtcheck = CRVbl.CheckEditLoanReceivable(Convert.ToInt32(CrvId));
                    if (dtcheck.Rows.Count > 0)
                    {
                        ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", "swal({ title: 'Unable to Edit', icon: 'warning', button: 'OK'  })", true);

                    }
                    else
                    {
                        Session.Remove("CRVfromdb");
                        Session.Remove("CRvoucher");
                        Session["PageMode"] = Convert.ToChar("U");
                        Session["CRvoucherid"] = CrvId;
                        Response.Redirect("~/AddCashReceiptVoucher.aspx");
                    }

                }
            }
        }
    }
}