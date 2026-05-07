using ClosedXML.Excel;
using DataAccessLayer;
using MiddleLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Salon_Portal
{
    public partial class CustomerViewForm : System.Web.UI.Page
    {
        CustomerViewBL CustomerBLobj = new CustomerViewBL();
        CustomerDeleteBL CustDelBLobj = new CustomerDeleteBL();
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
                LoadSourceFilter();
                GetCustomers(Convert.ToInt32(BranchId));
                GetPageNo();
            }
        }

        /// <summary>
        /// Load Customer Source options for filter (including "No Source" option)
        /// </summary>
        private void LoadSourceFilter()
        {
            try
            {
                CommonDAL commonDal = new CommonDAL();
                DataTable dt = commonDal.GetCustomerSource();

                cblSourceFilter.Items.Clear();

                // Add "No Source" option first (value = 0 for NULL sources)
                cblSourceFilter.Items.Add(new ListItem("No Source", "0"));

                // Add all active sources
                foreach (DataRow row in dt.Rows)
                {
                    cblSourceFilter.Items.Add(new ListItem(row["Source_Name"].ToString(), row["Source_Id"].ToString()));
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Get comma-separated selected source IDs from CheckBoxList
        /// </summary>
        private string GetSelectedSourceIds()
        {
            var selectedIds = new List<string>();
            foreach (ListItem item in cblSourceFilter.Items)
            {
                if (item.Selected)
                {
                    selectedIds.Add(item.Value);
                }
            }
            return string.Join(",", selectedIds);
        }

        /// <summary>
        /// Get current filter values from UI
        /// </summary>
        private (string CustomerCode, string CustomerName, string MobileNo, DateTime? DateFrom, DateTime? DateTo, int IsApp, string SourceIds) GetFilterValues()
        {
            string customerCode = "";
            string customerName = "";
            string mobileNo = "";
            DateTime? dateFrom = null;
            DateTime? dateTo = null;
            int isApp = -1;
            string sourceIds = "";

            switch (drpSearchby.SelectedValue)
            {
                case "1": // Customer Code
                    customerCode = txtSearch.Text.Trim();
                    break;
                case "2": // Customer Name
                    customerName = txtSearch.Text.Trim();
                    break;
                case "3": // Mobile No
                    mobileNo = txtSearch.Text.Trim();
                    break;
                case "4": // Registration Date
                    if (!string.IsNullOrEmpty(txtDateFrom.Text))
                        dateFrom = DateTime.Parse(txtDateFrom.Text);
                    if (!string.IsNullOrEmpty(txtDateTo.Text))
                        dateTo = DateTime.Parse(txtDateTo.Text).AddDays(1).AddSeconds(-1); // End of day
                    break;
                case "5": // IsApp
                    isApp = Convert.ToInt32(ddlIsApp.SelectedValue);
                    break;
                case "6": // Source
                    sourceIds = GetSelectedSourceIds();
                    break;
            }

            return (customerCode, customerName, mobileNo, dateFrom, dateTo, isApp, sourceIds);
        }

        public void GetCustomers(int BranchId)
        {
            DataTable dt = CustomerBLobj.AdminGetCustomers(BranchId);
            if (dt != null && dt.Rows.Count > 0)
            {
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
                lblNoRecordsFound.Visible = false;
            }
            else
            {
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
            }
        }

        public void GetPageNo()
        {
            ddlPageNo.Items.Clear();
            lblRecordCount.Text = "Record Count: ";
            DataTable dt = CustomerBLobj.AdminGetCustomers(Convert.ToInt32(BranchId));
            if (dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0]["Page_Count"].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
                int RecordCount = Convert.ToInt32(dt.Rows[0]["Record_Count"].ToString());
                lblRecordCount.Text += " " + RecordCount.ToString();
            }
            else
            {
                ListItem item = new ListItem("1", "1");
                ddlPageNo.Items.Add(item);
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
            }
        }

        public void GetPageNoOnSearch(DataTable dt)
        {
            ddlPageNo.Items.Clear();
            lblRecordCount.Text = "Record Count: ";
            if (dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0]["Page_Count"].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
                int RecordCount = Convert.ToInt32(dt.Rows[0]["Record_Count"].ToString());
                lblRecordCount.Text += " " + RecordCount.ToString();
            }
            else
            {
                ListItem item = new ListItem("1", "1");
                ddlPageNo.Items.Add(item);
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
            }
        }

        public void ResetSearch()
        {
            drpSearchby.SelectedIndex = 0;
            txtSearch.Text = "";
            txtDateFrom.Text = "";
            txtDateTo.Text = "";
            ddlIsApp.SelectedValue = "-1";
            foreach (ListItem item in cblSourceFilter.Items)
            {
                item.Selected = false;
            }
            lblNoRecordsFound.Visible = false;

            // Reset filter visibility
            divTextSearch.Visible = true;
            divDateFilter.Visible = false;
            divIsAppFilter.Visible = false;
            divSourceFilter.Visible = false;

            GetCustomers(Convert.ToInt32(BranchId));
        }

        public void ResetPagination()
        {
            ddlPageNo.SelectedValue = "1";
            drpNoofRecord.SelectedValue = "10";
        }

        /// <summary>
        /// Handle Search By dropdown change - show/hide appropriate filter controls
        /// </summary>
        protected void drpSearchby_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Hide all filter controls first
            divTextSearch.Visible = false;
            divDateFilter.Visible = false;
            divIsAppFilter.Visible = false;
            divSourceFilter.Visible = false;

            switch (drpSearchby.SelectedValue)
            {
                case "0": // Please Select
                case "1": // Customer Code
                case "2": // Customer Name
                case "3": // Mobile No
                    divTextSearch.Visible = true;
                    break;
                case "4": // Registration Date
                    divDateFilter.Visible = true;
                    break;
                case "5": // IsApp
                    divIsAppFilter.Visible = true;
                    break;
                case "6": // Customer Source
                    divSourceFilter.Visible = true;
                    break;
            }
        }

        protected void grdCustomer_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Edit")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                HiddenField hdnCustomerId = grdCustomer.Rows[rowIndex].FindControl("hdnCustomerId") as HiddenField;

                if (hdnCustomerId != null)
                {
                    int customerId = Convert.ToInt32(hdnCustomerId.Value);
                    Session["PageMode"] = "U";
                    Session["CustId"] = customerId;
                    Response.Redirect("~/AddCustomerForm.aspx");
                }
            }
        }

        protected void ddlPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            var filters = GetFilterValues();
            DataTable dt = CustomerBLobj.FilterCustomerAdvanced(
                filters.CustomerCode,
                filters.CustomerName,
                filters.MobileNo,
                filters.DateFrom,
                filters.DateTo,
                filters.IsApp,
                filters.SourceIds,
                Convert.ToInt32(BranchId),
                Convert.ToInt32(ddlPageNo.SelectedValue),
                Convert.ToInt32(drpNoofRecord.SelectedValue)
            );
            grdCustomer.DataSource = dt;
            grdCustomer.DataBind();

            if (dt.Rows.Count == 0)
            {
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
            }
            else
            {
                lblNoRecordsFound.Visible = false;
            }
        }

        protected void drpNoofRecord_SelectedIndexChanged(object sender, EventArgs e)
        {
            var filters = GetFilterValues();
            DataTable dt = CustomerBLobj.FilterCustomerAdvanced(
                filters.CustomerCode,
                filters.CustomerName,
                filters.MobileNo,
                filters.DateFrom,
                filters.DateTo,
                filters.IsApp,
                filters.SourceIds,
                Convert.ToInt32(BranchId),
                1, // Reset to page 1
                Convert.ToInt32(drpNoofRecord.SelectedValue)
            );
            grdCustomer.DataSource = dt;
            grdCustomer.DataBind();
            GetPageNoOnSearch(dt);

            if (dt.Rows.Count == 0)
            {
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
            }
            else
            {
                lblNoRecordsFound.Visible = false;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            var filters = GetFilterValues();
            DataTable dt = CustomerBLobj.FilterCustomerAdvanced(
                filters.CustomerCode,
                filters.CustomerName,
                filters.MobileNo,
                filters.DateFrom,
                filters.DateTo,
                filters.IsApp,
                filters.SourceIds,
                Convert.ToInt32(BranchId),
                1, // Start from page 1
                Convert.ToInt32(drpNoofRecord.SelectedValue)
            );

            grdCustomer.DataSource = dt;
            grdCustomer.DataBind();
            ResetPagination();
            GetPageNoOnSearch(dt);

            if (grdCustomer.Rows.Count == 0)
            {
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
                lblRecordCount.Text = "Record Count: 0";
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
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Session["CustId"] = "";
            Session["PageMode"] = "A";
            Response.Redirect("AddCustomerForm.aspx");
        }

        /// <summary>
        /// Export filtered data to Excel using ClosedXML
        /// </summary>
        protected void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                var filters = GetFilterValues();

                // Get ALL filtered data (no pagination - Page_Size = 0)
                DataTable dt = CustomerBLobj.FilterCustomerAdvanced(
                    filters.CustomerCode,
                    filters.CustomerName,
                    filters.MobileNo,
                    filters.DateFrom,
                    filters.DateTo,
                    filters.IsApp,
                    filters.SourceIds,
                    Convert.ToInt32(BranchId),
                    1,
                    0 // 0 = All records
                );

                if (dt == null || dt.Rows.Count == 0)
                {
                    lblNoRecordsFound.Visible = true;
                    lblNoRecordsFound.Text = "No data to export.";
                    return;
                }

                // Create Excel workbook using ClosedXML
                using (XLWorkbook wb = new XLWorkbook())
                {
                    var ws = wb.Worksheets.Add("Customers");

                    // Add headers
                    ws.Cell(1, 1).Value = "Customer Code";
                    ws.Cell(1, 2).Value = "Customer Name";
                    ws.Cell(1, 3).Value = "Mobile No";
                    ws.Cell(1, 4).Value = "Registration Date";
                    ws.Cell(1, 5).Value = "IsApp";
                    ws.Cell(1, 6).Value = "Customer Source";

                    // Style headers
                    var headerRange = ws.Range(1, 1, 1, 6);
                    headerRange.Style.Font.Bold = true;
                    headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                    headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                    // Add data rows
                    int row = 2;
                    foreach (DataRow dr in dt.Rows)
                    {
                        ws.Cell(row, 1).Value = dr["Customer_Code"].ToString();
                        ws.Cell(row, 2).Value = dr["Customer_Name"].ToString();
                        ws.Cell(row, 3).Value = dr["Mobile_No"].ToString();

                        if (dr["Registration_Date"] != DBNull.Value)
                        {
                            ws.Cell(row, 4).Value = Convert.ToDateTime(dr["Registration_Date"]).ToString("dd-MMM-yyyy");
                        }

                        ws.Cell(row, 5).Value = Convert.ToInt32(dr["IsApp"]) == 1 ? "Yes" : "No";
                        ws.Cell(row, 6).Value = dr["Source_Name"].ToString();

                        row++;
                    }

                    // Auto-fit columns
                    ws.Columns().AdjustToContents();

                    // Send file to browser
                    string fileName = $"Customers_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";

                    Response.Clear();
                    Response.Buffer = true;
                    Response.ClearHeaders();
                    Response.ClearContent();
                    Response.Charset = "";
                    Response.ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    Response.AddHeader("content-disposition", $"attachment;filename={fileName}");

                    using (MemoryStream ms = new MemoryStream())
                    {
                        wb.SaveAs(ms);
                        ms.Position = 0;
                        ms.WriteTo(Response.OutputStream);
                    }

                    Response.Flush();
                    HttpContext.Current.ApplicationInstance.CompleteRequest();
                }
            }
            catch (System.Threading.ThreadAbortException)
            {
                // Ignore ThreadAbortException caused by Response.End()
            }
            catch (Exception ex)
            {
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Error exporting data: " + ex.Message;
            }
        }
    }
}
