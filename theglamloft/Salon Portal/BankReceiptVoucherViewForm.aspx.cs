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
    public partial class BankReceiptVoucherViewForm : System.Web.UI.Page
    {
        BankReceiptVoucherViewBL BRVbl = new BankReceiptVoucherViewBL();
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
                GetBankReceiptVoucher(Convert.ToInt32(BranchId));
                GetPageNo();
                GetTotalRecords();
            }
        }
        protected string FormatSaleDate(string saleDateString)
        {
            return Cls_Common.formateDate(saleDateString);
        }
        public void GetBankReceiptVoucher(int BranchId)
        {
            grdBRVoucher.DataSource = BRVbl.GetBankReceiptVoucher(BranchId);
            grdBRVoucher.DataBind();
        }
        public void GetPageNo()
        {
            ddlPageNo.Items.Clear();
            DataTable dt = BRVbl.GetBankReceiptVoucher(Convert.ToInt32(BranchId));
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
                grdBRVoucher.DataSource = null;
                grdBRVoucher.DataBind();
            }
        }

        public void GetTotalRecords()
        {
            DataTable dt = BRVbl.GetBankReceiptVoucher(Convert.ToInt32(BranchId));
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
                grdBRVoucher.DataSource = BRVbl.GetBankReceiptVoucherSearchFilter(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                DataTable dt = (DataTable)grdBRVoucher.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdBRVoucher.DataBind();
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
                    grdBRVoucher.DataSource = null;
                    grdBRVoucher.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdBRVoucher.DataSource = BRVbl.GetBankReceiptVoucherSearchFilter("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                DataTable dt = (DataTable)grdBRVoucher.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdBRVoucher.DataBind();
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
                    grdBRVoucher.DataSource = null;
                    grdBRVoucher.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdBRVoucher.DataSource = BRVbl.GetBankReceiptVoucherSearchFilter("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                DataTable dt = (DataTable)grdBRVoucher.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdBRVoucher.DataBind();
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
                    grdBRVoucher.DataSource = null;
                    grdBRVoucher.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "4")
            {
                grdBRVoucher.DataSource = BRVbl.GetBankReceiptVoucherSearchFilter("", "", "", txtDatePicker.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                DataTable dt = (DataTable)grdBRVoucher.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdBRVoucher.DataBind();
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
                    grdBRVoucher.DataSource = null;
                    grdBRVoucher.DataBind();
                    return;
                }
            }
            else
            {
                grdBRVoucher.DataSource = BRVbl.GetBankReceiptVoucherSearchFilter("", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                DataTable dt = (DataTable)grdBRVoucher.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdBRVoucher.DataBind();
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
                    grdBRVoucher.DataSource = null;
                    grdBRVoucher.DataBind();
                    return;
                }
            }

        }

        public void GetPageNoFilter()
        {
            if (drpSearchby.SelectedValue == "1")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = BRVbl.GetBankReceiptVoucherSearchFilter(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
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
                DataTable dt = BRVbl.GetBankReceiptVoucherSearchFilter("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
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
                DataTable dt = BRVbl.GetBankReceiptVoucherSearchFilter("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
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
                DataTable dt = BRVbl.GetBankReceiptVoucherSearchFilter("", "", "", txtDatePicker.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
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
                DataTable dt = BRVbl.GetBankReceiptVoucherSearchFilter("", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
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
                grdBRVoucher.DataSource = BRVbl.GetBankReceiptVoucherSearchFilter(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                grdBRVoucher.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdBRVoucher.DataSource = BRVbl.GetBankReceiptVoucherSearchFilter("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                grdBRVoucher.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdBRVoucher.DataSource = BRVbl.GetBankReceiptVoucherSearchFilter("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                grdBRVoucher.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "4")
            {
                grdBRVoucher.DataSource = BRVbl.GetBankReceiptVoucherSearchFilter("", "", "", txtDatePicker.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                grdBRVoucher.DataBind();
                GetPageNoFilter();
            }
            else
            {
                grdBRVoucher.DataSource = BRVbl.GetBankReceiptVoucherSearchFilter("", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.Text));
                grdBRVoucher.DataBind();
                GetPageNoFilter();
            }
        }

        protected void ddlPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdBRVoucher.DataSource = BRVbl.GetBankReceiptVoucherSearchFilter(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.Text));
                grdBRVoucher.DataBind();
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdBRVoucher.DataSource = BRVbl.GetBankReceiptVoucherSearchFilter("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.Text));
                grdBRVoucher.DataBind();
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdBRVoucher.DataSource = BRVbl.GetBankReceiptVoucherSearchFilter("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.Text));
                grdBRVoucher.DataBind();
            }
            else if (drpSearchby.SelectedValue == "4")
            {
                grdBRVoucher.DataSource = BRVbl.GetBankReceiptVoucherSearchFilter("", "", "", txtDatePicker.Text, Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.Text));
                grdBRVoucher.DataBind();
            }
            else
            {
                grdBRVoucher.DataSource = BRVbl.GetBankReceiptVoucherSearchFilter("", "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.Text)); grdBRVoucher.DataBind();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            drpSearchby.SelectedIndex = 0;
            txtSearch.Text = string.Empty;
            GetBankReceiptVoucher(Convert.ToInt32(BranchId));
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
            Session.Remove("BRVoucherid");
            Session.Remove("BRVoucher");
            Session.Remove("BRVfromdb");
            Response.Redirect("AddBankReceiptVoucher.aspx");
        }

        protected void grdBRVoucher_RowEditing(object sender, GridViewEditEventArgs e)
        {
            e.Cancel = true;
            //Session.Remove("BRVfromdb");
            //Session.Remove("BRVoucher");
            //grdBRVoucher.EditIndex = e.NewEditIndex;
            //Session["PageMode"] = Convert.ToChar("U");
            //Session["BRVoucherid"] = ((HiddenField)grdBRVoucher.Rows[e.NewEditIndex].Cells[0].FindControl("hdnBRVId")).Value;
            //Response.Redirect("AddBankReceiptVoucher.aspx");
        }

        protected void grdBRVoucher_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int BankReceiptvoucherid = Convert.ToInt32(grdBRVoucher.DataKeys[e.RowIndex].Value);
                
                // Validate if voucher can be deleted (check if linked to loan)
                DataTable dtcheck = BRVbl.CheckEditLoanReceivable(BankReceiptvoucherid);
                if (dtcheck.Rows.Count > 0)
                {
                    ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", 
                        "swal({ title: 'Unable to Delete', text: 'Cannot delete voucher: It is linked to a loan transaction.', icon: 'warning', button: 'OK', className: 'swal-theme' })", true);
                    return;
                }
                
                // Perform deletion
                BRVbl.DeleteBankReceiptVoucher(userId, BankReceiptvoucherid);
                
                // Refresh grid
                GetBankReceiptVoucher(Convert.ToInt32(BranchId));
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

        protected void grdBRVoucher_RowDataBound(object sender, GridViewRowEventArgs e)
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

        protected void grdBRVoucher_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Edit")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);

                HiddenField hdnBRVId = grdBRVoucher.Rows[rowIndex].FindControl("hdnBRVId") as HiddenField;

                if (hdnBRVId != null)
                {
                    int BRVId = Convert.ToInt32(hdnBRVId.Value);
                    DataTable dtcheck = BRVbl.CheckEditLoanReceivable(Convert.ToInt32(BRVId));
                    if (dtcheck.Rows.Count > 0)
                    {
                        ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", "swal({ title: 'Unable to Edit', icon: 'warning', button: 'OK'  })", true);

                    }
                    else
                    {
                        Session.Remove("BRVfromdb");
                        Session.Remove("BRVoucher");
                        Session["PageMode"] = Convert.ToChar("U");
                        Session["BRVoucherid"] = BRVId;
                        Response.Redirect("~/AddBankReceiptVoucher.aspx");
                    }

                }
            }
        }
    }
}