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
    public partial class LoanViewForm : System.Web.UI.Page
    {
        LoanViewBL Loanbl = new LoanViewBL();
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
            grdLoan.DataSource = Loanbl.GetLoan(BranchId);
            grdLoan.DataBind();
        }

        public void GetPageNo()
        {
            ddlPageNo.Items.Clear();
            DataTable dt = Loanbl.GetLoan(Convert.ToInt32(BranchId));
            if (dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0][13].ToString());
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
            DataTable dt = Loanbl.GetLoan(Convert.ToInt32(BranchId));
            if (dt.Rows.Count > 0)
            {
                lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][12].ToString();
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
                grdLoan.DataSource = Loanbl.LoanSearchFilter(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdLoan.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdLoan.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][12].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][13].ToString());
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
                grdLoan.DataSource = Loanbl.LoanSearchFilter("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdLoan.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdLoan.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][12].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][13].ToString());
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
                grdLoan.DataSource = Loanbl.LoanSearchFilter("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdLoan.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdLoan.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][12].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][13].ToString());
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
            else if (drpSearchby.SelectedValue == "4")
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

                grdLoan.DataSource = Loanbl.LoanSearchFilter("", "", "", StartMonth, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdLoan.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdLoan.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][12].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][13].ToString());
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
                grdLoan.DataSource = Loanbl.LoanSearchFilter("", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdLoan.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdLoan.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][12].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][13].ToString());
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
                DataTable dt = Loanbl.LoanSearchFilter(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][13].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = Loanbl.LoanSearchFilter("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][13].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = Loanbl.LoanSearchFilter("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][13].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else if (drpSearchby.SelectedValue == "4")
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
                DataTable dt = Loanbl.LoanSearchFilter("", "", "", StartMonth, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][13].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else
            {
                ddlPageNo.Items.Clear();
                DataTable dt = Loanbl.LoanSearchFilter("", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][13].ToString());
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
                grdLoan.DataSource = Loanbl.LoanSearchFilter(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdLoan.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdLoan.DataSource = Loanbl.LoanSearchFilter("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdLoan.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdLoan.DataSource = Loanbl.LoanSearchFilter("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdLoan.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "4")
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
                grdLoan.DataSource = Loanbl.LoanSearchFilter("", "", "", StartMonth, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdLoan.DataBind();
                GetPageNoFilter();
            }
            else
            {
                grdLoan.DataSource = Loanbl.LoanSearchFilter("", "", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdLoan.DataBind();
                GetPageNoFilter();
            }
        }

        protected void ddlPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdLoan.DataSource = Loanbl.LoanSearchFilter(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdLoan.DataBind();
            }
            if (drpSearchby.SelectedValue == "2")
            {
                grdLoan.DataSource = Loanbl.LoanSearchFilter("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdLoan.DataBind();
            }
            if (drpSearchby.SelectedValue == "3")
            {
                grdLoan.DataSource = Loanbl.LoanSearchFilter("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdLoan.DataBind();
            }
            if (drpSearchby.SelectedValue == "4")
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
                grdLoan.DataSource = Loanbl.LoanSearchFilter("", "", "", StartMonth, Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdLoan.DataBind();
            }
            else
            {
                grdLoan.DataSource = Loanbl.LoanSearchFilter("", "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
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
            Session.Remove("ImagePath");
            Session.Remove("uploadedImageName1");
            Session.Remove("isImageUploaded1");
            Session.Remove("uploadedImageEx1");
            Session.Remove("Base64String1");
            Session.Remove("PageMode");
            Response.Redirect("AddLoanForm.aspx");
        }

        protected string GetImageUrl(object approvalDocImage)
        {
            string imageUrl = approvalDocImage.ToString();

            // Check if the URL ends with ".pdf" to identify PDF files
            if (imageUrl.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) || 
                imageUrl.EndsWith(".doc", StringComparison.OrdinalIgnoreCase) ||
                imageUrl.EndsWith(".docx", StringComparison.OrdinalIgnoreCase))
            {
                // If it's a PDF, set the image URL to a PDF icon URL
                return "/Documents_Server/doc.png"; // Replace with the actual path to your PDF icon image
            }

            // If it's not a PDF, use the original URL
            return imageUrl;
        }


        protected void grdLoan_RowEditing(object sender, GridViewEditEventArgs e)
        {
            Session.Remove("dtInstallment");
            Session.Remove("ImagePath");
            Session.Remove("uploadedImageName1");
            Session.Remove("isImageUploaded1");
            Session.Remove("uploadedImageEx1");
            Session.Remove("Base64String1");
            grdLoan.EditIndex = e.NewEditIndex;
            Session["PageMode"] = Convert.ToChar("U");
            Session["Loanid"] = ((HiddenField)grdLoan.Rows[e.NewEditIndex].Cells[0].FindControl("hdnLoanid")).Value;
            Response.Redirect("AddLoanForm.aspx");
        }
    }
}