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
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class EmployeeViewForm : System.Web.UI.Page
    {
        EmployeeViewBL EmployeeBLobj = new EmployeeViewBL();
        DeleteEmloyeeBL DelEmloyeeBLobj = new DeleteEmloyeeBL();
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
                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                this.dtJoinDate.Text = userTime.Date.ToString("yyyy-MM-dd");
                GetEmployees(Convert.ToInt32(BranchId));
            }            
            if (!IsPostBack)
            {
                // Set the initial selected value of the ddlPageNo control to "1"
                GetPageNo();
            }
        }
        protected string FormatSaleDate(string saleDateString)
        {
            return Cls_Common.formateDate(saleDateString);
        }
        public void GetEmployees(int BranchId)
        {
            DataTable dt = EmployeeBLobj.AdminGetEmployees(BranchId);
            if (dt != null && dt.Rows.Count > 0)
            {
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
            }
            else
            {
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Session.Remove("dtinsertBenefit");
            Session["PageMode"] = "A";
            Response.Redirect("AddEmployeeForm.aspx");
        }

        protected void grdEmployee_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Edit")
            {
                // Get the index of the selected row
                int rowIndex = Convert.ToInt32(e.CommandArgument);

                // Get the HiddenField control in the selected row
                HiddenField hdnEmployeeId = grdEmployee.Rows[rowIndex].FindControl("hdnEmployeeId") as HiddenField;

                if (hdnEmployeeId != null)
                {
                    // Get the value of the HiddenField
                    int employeeId = Convert.ToInt32(hdnEmployeeId.Value);

                    // Redirect to the AddEmployee.aspx page with the Employee_Id as a query string parameter
                    Session["PageMode"] = "U";
                    Session.Remove("dtinsertBenefit");
                    Response.Redirect("~/AddEmployeeForm.aspx?EmpId=" + employeeId);                    
                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (drpsearchby.SelectedValue == "0")
            {
                dt = EmployeeBLobj.FilterEmployee("", "", "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(10));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
                GetPageNo();
            }
            if (drpsearchby.SelectedValue == "1")
            {
                dt = EmployeeBLobj.FilterEmployee(txtSearch.Text, "", "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
                ResetPagination();
                GetPageNoOnSearch(dt);
            }
            else if (drpsearchby.SelectedValue == "2")
            {
                dt = EmployeeBLobj.FilterEmployee("", txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
                ResetPagination();
                GetPageNoOnSearch(dt);
            }
            else if (drpsearchby.SelectedValue == "3")
            {
                dt = EmployeeBLobj.FilterEmployee("", "", txtSearch.Text, "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
                ResetPagination();
                GetPageNoOnSearch(dt);
            }
            else if (drpsearchby.SelectedValue == "4")
            {
                DateTime EmpJoindt = DateTime.Parse(dtJoinDate.Text);
                string JoinDate = EmpJoindt.ToString("dd/MM/yyyy");
                dt = EmployeeBLobj.FilterEmployee("", "", "", JoinDate, "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
                ResetPagination();
                GetPageNoOnSearch(dt);
            }
            else if (drpsearchby.SelectedValue == "5")
            {
                dt = EmployeeBLobj.FilterEmployee("", "", "", "", txtSearch.Text, Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
                ResetPagination();
                GetPageNoOnSearch(dt);
            }
            if (grdEmployee.Rows.Count == 0)
            {
                ResetPagination();
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
                lblRecordCount.Text = "Record Count: ";

            }
            else
            {
                lblNoRecordsFound.Visible = false;
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ResetPagination();
            ResetSearch();
            GetPageNo();
            dtJoinDate.Visible = false;
            txtSearch.Visible = true;
        }
        protected void ddlPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (drpsearchby.SelectedValue == "1")
            {
                dt = EmployeeBLobj.FilterEmployee(txtSearch.Text, "", "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
            }
            else if(drpsearchby.SelectedValue == "2")
            {
                dt = EmployeeBLobj.FilterEmployee("", txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
            }
            else if (drpsearchby.SelectedValue == "3")
            {
                dt = EmployeeBLobj.FilterEmployee("", "", txtSearch.Text, "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
            }
            else if (drpsearchby.SelectedValue == "4")
            {
                DateTime EmpJoindt = DateTime.Parse(dtJoinDate.Text);
                string JoinDate = EmpJoindt.ToString("dd/MM/yyyy");
                dt = EmployeeBLobj.FilterEmployee("", "", "", JoinDate, "",  Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
            }
            else if (drpsearchby.SelectedValue == "5")
            {
                dt = EmployeeBLobj.FilterEmployee("", "", "", "", txtSearch.Text, Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
            }
            else if (drpsearchby.SelectedValue == "0")
            {
                //ResetSearch();
                drpsearchby.SelectedIndex = 0;
                txtSearch.Text = "";
                lblNoRecordsFound.Visible = false;

                grdEmployee.DataSource = GetPageNoFilter();
                grdEmployee.DataBind();
            }
        }
        protected void drpNoofRecord_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (drpsearchby.SelectedValue == "1")
            {
                dt = EmployeeBLobj.FilterEmployee(txtSearch.Text, "", "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
                GetPageNoOnSearch(dt);
            }
            else if (drpsearchby.SelectedValue == "2")
            {
                dt = EmployeeBLobj.FilterEmployee("", txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
                GetPageNoOnSearch(dt);
            }
            else if (drpsearchby.SelectedValue == "3")
            {
                dt = EmployeeBLobj.FilterEmployee("", "", txtSearch.Text, "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
                GetPageNoOnSearch(dt);
            }
            else if (drpsearchby.SelectedValue == "4")
            {
                DateTime EmpJoindt = DateTime.Parse(dtJoinDate.Text);
                string JoinDate = EmpJoindt.ToString("dd/MM/yyyy");
                dt = EmployeeBLobj.FilterEmployee("", "", "", JoinDate, "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
                GetPageNoOnSearch(dt);
            }
            else if (drpsearchby.SelectedValue == "5")
            {
                dt = EmployeeBLobj.FilterEmployee("", "", "", "", txtSearch.Text, Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
                GetPageNoOnSearch(dt);
            }
            else if (drpsearchby.SelectedValue == "0")
            {
                ResetSearch();
                ddlPageNo.SelectedValue = "1";
                grdEmployee.DataSource = GetPageNoFilter();
                grdEmployee.DataBind();
            }
        }

        protected void grdEmployee_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int employeeId = Convert.ToInt32(grdEmployee.DataKeys[e.RowIndex].Value);

                // Delete the record with the specified employeeId
                DelEmloyeeBLobj.DeleteEmployee(employeeId, userId);

                // Reload the GridView
                //GetEmployees();

                //it will reload this current page.
                //Response.Redirect(Request.RawUrl);
                GetPageNo();
                ResetSearch();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void GetPageNo()
        {
            ddlPageNo.Items.Clear();
            lblRecordCount.Text = "Record Count: ";
            DataTable dt = EmployeeBLobj.AdminGetEmployees(Convert.ToInt32(BranchId));
            if (dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0][10].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    // Create a new ListItem object with the page number as the text and value
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    // Add the new ListItem object to the DropDownList
                    ddlPageNo.Items.Add(item);
                }
                int RecordCount = Convert.ToInt32(dt.Rows[0][9].ToString());
                lblRecordCount.Text += " " + RecordCount.ToString();
            }
            else
            {//this condition added later need to unit test
                ListItem item = new ListItem("1", "1");
                ddlPageNo.Items.Add(item);
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
            }
        }
        public DataTable GetPageNoFilter()
        {
            string PageNo = ddlPageNo.SelectedValue;
            ddlPageNo.Items.Clear();
            lblRecordCount.Text = "Record Count: ";
            string NoofRecord = drpNoofRecord.SelectedValue;
            DataTable dt = EmployeeBLobj.FilterEmployee1(Convert.ToInt32(BranchId), Convert.ToInt32(PageNo), Convert.ToInt32(NoofRecord));
            if (dt != null && dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0][10].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    // Create a new ListItem object with the page number as the text and value
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    // Add the new ListItem object to the DropDownList
                    ddlPageNo.Items.Add(item);
                }
                // Restore the selected value
                ddlPageNo.SelectedValue = PageNo;

                int RecordCount = Convert.ToInt32(dt.Rows[0][9].ToString());
                lblRecordCount.Text += " " + RecordCount.ToString();
                return dt;
            }
            else
            {
                ListItem item = new ListItem("1", "1");
                ddlPageNo.Items.Add(item);
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
                return dt;
            }
        }
        public void ResetSearch()
        {
            drpsearchby.SelectedIndex = 0;
            txtSearch.Text = "";
            lblNoRecordsFound.Visible = false;
            GetEmployees(Convert.ToInt32(BranchId));
        }
        public void ResetPagination()
        {
            ddlPageNo.SelectedValue = "1";
            drpNoofRecord.SelectedValue = "10";
        }
        public void GetPageNoOnSearch(DataTable dt)
        {
            ddlPageNo.Items.Clear();
            lblRecordCount.Text = "Record Count: ";
            if (dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0][10].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
                int RecordCount = Convert.ToInt32(dt.Rows[0][9].ToString());
                lblRecordCount.Text += " " + RecordCount.ToString();
            }
            else
            {//this condition added later need to unit test
                ListItem item = new ListItem("1", "1");
                ddlPageNo.Items.Add(item);
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
            }
        }

        protected void drpsearchby_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(drpsearchby.SelectedValue == "4")
            {
                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                txtSearch.Visible = false;
                this.dtJoinDate.Text = userTime.Date.ToString("yyyy-MM-dd");
                dtJoinDate.Visible = true;
            }
            else
            {
                txtSearch.Visible = true;
                dtJoinDate.Visible = false;
            }
        }
    }
}