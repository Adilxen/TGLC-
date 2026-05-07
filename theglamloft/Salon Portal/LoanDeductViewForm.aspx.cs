using MiddleLayer;
using Salon_Portal.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Salon_Portal
{
    public partial class LoanDeductViewForm : System.Web.UI.Page
    {
        LoanDeductViewBL Loanbl = new LoanDeductViewBL();
        private string BranchId;
        private int userId;
        DateTime ParsedStartDate;
        string StartMonth;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];
                BranchId = (string)Session["UserBranch"];
            }
            if (!Page.IsPostBack)
            {
                GetLoan(Convert.ToInt32(BranchId));
                GetPageNo();
                GetTotalRecords();
            }
        }
        protected string FormatSaleDate(string saleDateString)
        {
            return Cls_Common.formateDate(saleDateString);
        }
        public void GetLoan(int BranchId)
        {
            grdLoan.DataSource = Loanbl.GetLoanDeduct(BranchId);
            grdLoan.DataBind();
        }

        public void GetPageNo()
        {
            ddlPageNo.Items.Clear();
            DataTable dt = Loanbl.GetLoanDeduct(Convert.ToInt32(BranchId));
            if (dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0][14].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else
            {
                lblNoRecordsFound.Visible = true;
                grdLoan.DataSource = null;
                grdLoan.DataBind();
            }
        }

        public void GetTotalRecords()
        {
            DataTable dt = Loanbl.GetLoanDeduct(Convert.ToInt32(BranchId));
            if (dt.Rows.Count > 0)
            {
                lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][13].ToString();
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
                txtSearch.Text = string.Empty;
            }
            else
            {
                txtDatePicker.Visible = false;
                txtSearch.Visible = true;
                txtDatePicker.Text = string.Empty;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {

            if (drpSearchby.SelectedValue == "1")
            {
                grdLoan.DataSource = Loanbl.LoanDeductSearchFilter(txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdLoan.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdLoan.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][13].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][14].ToString());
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
                    grdLoan.DataSource = null;
                    grdLoan.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdLoan.DataSource = Loanbl.LoanDeductSearchFilter("", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdLoan.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdLoan.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][13].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][14].ToString());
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
                    grdLoan.DataSource = null;
                    grdLoan.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                if (txtDatePicker.Text != "")
                {
                    DateTime.TryParseExact(txtDatePicker.Text, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedStartDate);
                    StartMonth = ParsedStartDate.ToString("yyyy-MM-dd");
                }
                else
                {
                    StartMonth = string.Empty;
                }

                grdLoan.DataSource = Loanbl.LoanDeductSearchFilter("", "",  StartMonth, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdLoan.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdLoan.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][13].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][14].ToString());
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
                    grdLoan.DataSource = null;
                    grdLoan.DataBind();
                    return;
                }
            }
            else
            {
                grdLoan.DataSource = Loanbl.LoanDeductSearchFilter("", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdLoan.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdLoan.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][13].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][14].ToString());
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
                    grdLoan.DataSource = null;
                    grdLoan.DataBind();
                    return;
                }
            }
        }

        public void GetPageNoFilter()
        {
            if (drpSearchby.SelectedValue == "1")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = Loanbl.LoanDeductSearchFilter(txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][14].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = Loanbl.LoanDeductSearchFilter("", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][14].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                if (txtDatePicker.Text != "")
                {
                    DateTime.TryParseExact(txtDatePicker.Text, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedStartDate);
                    StartMonth = ParsedStartDate.ToString("yyyy-MM-dd");
                }
                else
                {
                    StartMonth = string.Empty;
                }
                ddlPageNo.Items.Clear();
                DataTable dt = Loanbl.LoanDeductSearchFilter("", "", StartMonth, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][14].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else
            {
                ddlPageNo.Items.Clear();
                DataTable dt = Loanbl.LoanDeductSearchFilter("", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][14].ToString());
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
                grdLoan.DataSource = Loanbl.LoanDeductSearchFilter(txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdLoan.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdLoan.DataSource = Loanbl.LoanDeductSearchFilter("", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdLoan.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                if (txtDatePicker.Text != "")
                {
                    DateTime.TryParseExact(txtDatePicker.Text, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedStartDate);
                    StartMonth = ParsedStartDate.ToString("yyyy-MM-dd");
                }
                else
                {
                    StartMonth = string.Empty;
                }
                grdLoan.DataSource = Loanbl.LoanDeductSearchFilter("", "", StartMonth, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdLoan.DataBind();
                GetPageNoFilter();
            }
            else
            {
                grdLoan.DataSource = Loanbl.LoanDeductSearchFilter("", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdLoan.DataBind();
                GetPageNoFilter();
            }
        }

        protected void ddlPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdLoan.DataSource = Loanbl.LoanDeductSearchFilter(txtSearch.Text, "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdLoan.DataBind();
            }
            if (drpSearchby.SelectedValue == "2")
            {
                grdLoan.DataSource = Loanbl.LoanDeductSearchFilter("", txtSearch.Text, "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdLoan.DataBind();
            }
            if (drpSearchby.SelectedValue == "3")
            {
                if (txtDatePicker.Text != "")
                {
                    DateTime.TryParseExact(txtDatePicker.Text, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedStartDate);
                    StartMonth = ParsedStartDate.ToString("yyyy-MM-dd");
                }
                else
                {
                    StartMonth = string.Empty;
                }
                grdLoan.DataSource = Loanbl.LoanDeductSearchFilter("", "", StartMonth, Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdLoan.DataBind();
            }
            else
            {
                grdLoan.DataSource = Loanbl.LoanDeductSearchFilter("", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdLoan.DataBind();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            drpSearchby.SelectedIndex = 0;
            txtDatePicker.Visible = false;
            txtSearch.Visible = true;
            txtSearch.Text = string.Empty;
            GetLoan(Convert.ToInt32(BranchId));
            GetPageNo();
            GetTotalRecords();
            drpNoofRecord.SelectedIndex = 0;
            ddlPageNo.SelectedIndex = 0;
            lblNoRecordsFound.Visible = false;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Session.Remove("dtInstallment");
            Session.Remove("PageMode");
            Response.Redirect("LoanDeductForm.aspx");
        }

        protected void grdLoan_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Edit")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);

                HiddenField hdnLoanDeductid = grdLoan.Rows[rowIndex].FindControl("hdnLoanDeductid") as HiddenField;

                if (hdnLoanDeductid != null)
                {
                    int LoanDeductid = Convert.ToInt32(hdnLoanDeductid.Value);
                    DataTable dtcheck = Loanbl.CheckLoanSalaryProcess(Convert.ToInt32(LoanDeductid));
                    if (dtcheck.Rows.Count > 0)
                    {
                        //ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", "swal({ title: 'Unable to Edit', icon: 'warning', button: 'OK'  })", true);
                        ScriptManager.RegisterStartupScript(this, this.GetType(), "alert", "swal({ title: 'Unable to Edit', icon: 'warning', button: 'OK'  });", true);

                    }
                    else
                    {
                        Session["PageMode"] = Convert.ToChar("U");
                        Session["LoanDeductid"] = LoanDeductid;
                        Response.Redirect("~/LoanDeductForm.aspx");
                    }
                        
                }                
            }
        }

        protected void grdLoan_RowEditing(object sender, GridViewEditEventArgs e)
        {
            e.Cancel = true;
        }
    }
}