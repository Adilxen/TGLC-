using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MiddleLayer;
using System.Globalization;
using System.Data;
using Salon_Portal.Common;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{

    public partial class DailySaleReport : System.Web.UI.Page
    {
        DailySaleReportBL dslbl = new DailySaleReportBL();
        MonthlyTargetReportBL mtrbl = new MonthlyTargetReportBL();
        AddServiceSaleBL getEmpbranchwise = new AddServiceSaleBL();
        //Cls_Common comm = new Cls_Common();
        string Date;
        private string BranchId;
        private int userId;
        private bool canViewPreviousDaySales;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Get user ID and check permission
            if (Session["User_Id"] != null)
            {
                userId = (int)Session["User_Id"];
                canViewPreviousDaySales = Cls_Common.CanViewPreviousDaySales(userId);
            }

            if (!Page.IsPostBack)
            {
                GetBranch();
                GetEmployeesBranchWise();
                
                // Set default dates to current date
                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                txtStartDate.Text = userTime.ToString("yyyy-MM-dd");
                txtEndDate.Text = userTime.ToString("yyyy-MM-dd");

                // Set minimum date restrictions
                if (!canViewPreviousDaySales)
                {
                    txtStartDate.Attributes.Add("min", userTime.ToString("yyyy-MM-dd"));
                    txtEndDate.Attributes.Add("min", userTime.ToString("yyyy-MM-dd"));
                }
            }

            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                if (Session["UserBranch"].ToString() == "0")
                {
                    ddlbranch.Enabled = true;
                }
                else
                {
                    BranchId = (string)Session["UserBranch"];
                    ddlbranch.SelectedValue = Convert.ToString(BranchId);

                }
            }

            if (!IsPostBack)
            {
                GetEmployeesBranchWise();
                //if (txtDate.Text == "")
                //{
                //     Date = DateTime.Today.ToString("yyyy-MM-dd");
                //}
                
                // Always fetch data - current date ka data show hoga
                string reportPath = Server.MapPath("~/Reports/SalesReport.rdlc");
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                ReportViewer1.LocalReport.ReportPath = reportPath;

                string dateFormat = Cls_Common.GetDateFormat();
                ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);

                DataTable dtrep = dslbl.DailySaleData1(txtServiceNo.Text, userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd"), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue));

                // Filter previous day sales if user is restricted (current date ka data show hoga)
                if (!canViewPreviousDaySales)
                {
                    dtrep = FilterPreviousDaySales(dtrep);
                }

                AddDateColumnsToDataTable(dtrep, userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd"));
                
                if (dtrep.Rows.Count > 0)
                {
                    lblNoRecordsFound.Visible = false;
                    ReportViewer1.Visible = true;
                    //return;
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    ReportViewer1.Visible = false;
                }

                ReportDataSource rptdatasource = new ReportDataSource("DailySale", dtrep);
                ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", dslbl.GetReportSetup());
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource);
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource1);
                ReportViewer1.LocalReport.Refresh();
            }
        }

        // Method to filter previous day sales
        private DataTable FilterPreviousDaySales(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0) return dt;

            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            DateTime currentDate = userTime.Date;

            DataTable filteredDt = dt.Clone();

            foreach (DataRow row in dt.Rows)
            {
                // Check Sale_Date column (adjust column name as per your DataTable structure)
                if (dt.Columns.Contains("Sale_Date"))
                {
                    object saleDateObj = row["Sale_Date"];
                    if (saleDateObj != DBNull.Value && saleDateObj != null)
                    {
                        DateTime saleDate;
                        if (saleDateObj is DateTime)
                        {
                            saleDate = (DateTime)saleDateObj;
                        }
                        else if (DateTime.TryParse(saleDateObj.ToString(), out saleDate))
                        {
                            // Parsed
                        }
                        else
                        {
                            continue;
                        }

                        if (saleDate.Date >= currentDate)
                        {
                            filteredDt.ImportRow(row);
                        }
                    }
                }
                else
                {
                    // If no date column, include all rows (or adjust based on your structure)
                    filteredDt.ImportRow(row);
                }
            }

            return filteredDt;
        }

        public void GetBranch()
        {
            DataTable dt = getEmpbranchwise.GetBranch();
            DataRow dr = dt.NewRow();
            dr["Branch_Name"] = "Please Select An Option";
            dr["Id"] = 0;
            dt.Rows.InsertAt(dr, 0);
            ddlbranch.DataSource = dt;
            ddlbranch.DataTextField = "Branch_Name";
            ddlbranch.DataValueField = "Id";
            ddlbranch.DataBind();
        }
        public void GetEmployeesBranchWise()
        {
            DataTable dt = mtrbl.GetEmployees(Convert.ToInt32(ddlbranch.SelectedValue));
            DataRow dr = dt.NewRow();
            dr["Employee_Name"] = "Please Select Person";
            dr["Employee_Id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            ddlEmployees.DataSource = dt;
            ddlEmployees.DataTextField = "Employee_Name";
            ddlEmployees.DataValueField = "Employee_Id";
            ddlEmployees.DataBind();
        }

        private void AddDateColumnsToDataTable(DataTable dt, string startDate, string endDate)
        {
            if (dt == null) return;

            // Add StartDate column if it doesn't exist
            if (!dt.Columns.Contains("StartDate"))
            {
                dt.Columns.Add("StartDate", typeof(DateTime));
            }

            // Add EndDate column if it doesn't exist
            if (!dt.Columns.Contains("EndDate"))
            {
                dt.Columns.Add("EndDate", typeof(DateTime));
            }

            // Parse dates - handle empty strings by using current date
            DateTime startDateTime;
            DateTime endDateTime;

            if (string.IsNullOrEmpty(startDate))
            {
                DateTime serverTime = DateTime.Now;
                startDateTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            }
            else
            {
                if (!DateTime.TryParseExact(startDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out startDateTime))
                {
                    DateTime serverTime = DateTime.Now;
                    startDateTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                }
            }

            if (string.IsNullOrEmpty(endDate))
            {
                DateTime serverTime = DateTime.Now;
                endDateTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            }
            else
            {
                if (!DateTime.TryParseExact(endDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out endDateTime))
                {
                    DateTime serverTime = DateTime.Now;
                    endDateTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                }
            }

            // Populate all rows with the date values
            foreach (DataRow row in dt.Rows)
            {
                row["StartDate"] = startDateTime;
                row["EndDate"] = endDateTime;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            // Validate dates before processing if user is restricted
            if (!canViewPreviousDaySales)
            {
                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                DateTime currentDate = userTime.Date;

                // Validate dates before processing
                if (!string.IsNullOrEmpty(txtStartDate.Text))
                {
                    DateTime startDate;
                    if (DateTime.TryParseExact(txtStartDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate))
                    {
                        if (startDate.Date < currentDate)
                        {
                            lblNoRecordsFound.Text = Cls_Common.GetPreviousDaySalesRestrictionMessage();
                            lblNoRecordsFound.Visible = true;
                            lblNoRecordsFound.CssClass = "error-message";
                            ReportViewer1.Visible = false;
                            return;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(txtEndDate.Text))
                {
                    DateTime endDate;
                    if (DateTime.TryParseExact(txtEndDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out endDate))
                    {
                        if (endDate.Date < currentDate)
                        {
                            lblNoRecordsFound.Text = Cls_Common.GetPreviousDaySalesRestrictionMessage();
                            lblNoRecordsFound.Visible = true;
                            lblNoRecordsFound.CssClass = "error-message";
                            ReportViewer1.Visible = false;
                            return;
                        }
                    }
                }
            }

            // Always fetch data - current date ka data show hoga

            if (txtStartDate.Text == "" && txtEndDate.Text == "" && txtServiceNo.Text == "" && ddlEmployees.SelectedValue == "0")
            {
                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                Date = userTime.ToString("yyyy-MM-dd");
                string reportPath = Server.MapPath("~/Reports/SalesReport.rdlc");
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                ReportViewer1.LocalReport.ReportPath = reportPath;

                string dateFormat = Cls_Common.GetDateFormat();
                ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                DataTable dtrep = dslbl.DailySaleData1(txtServiceNo.Text, userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd"), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue));

                // Filter previous day sales if user is restricted (current date ka data show hoga)
                if (!canViewPreviousDaySales)
                {
                    dtrep = FilterPreviousDaySales(dtrep);
                }

                AddDateColumnsToDataTable(dtrep, userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd"));
                
                if (dtrep.Rows.Count == 0)
                {
                    lblNoRecordsFound.Visible = true;
                    ReportViewer1.Visible = false;

                }
                else
                {
                    lblNoRecordsFound.Visible = false;
                    ReportViewer1.Visible = true;
                }

                ReportDataSource rptdatasource = new ReportDataSource("DailySale", dtrep);
                ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", dslbl.GetReportSetup());
                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource);
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource1);
                ReportViewer1.LocalReport.Refresh();
            }
            else if (txtStartDate.Text != "" && txtEndDate.Text != "" && txtServiceNo.Text == "")
            {
                DateTime ParsedDate;
                DateTime ParsedDateEnd;
                DateTime.TryParseExact(txtStartDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedDate);
                DateTime.TryParseExact(txtEndDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedDateEnd);
                string reportPath = Server.MapPath("~/Reports/SalesReport.rdlc");
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                ReportViewer1.LocalReport.ReportPath = reportPath;

                string dateFormat = Cls_Common.GetDateFormat();
                ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                DataTable dtrep = dslbl.DailySaleData1(txtServiceNo.Text, Convert.ToString(ParsedDate.ToString("yyyy-MM-dd")), Convert.ToString(ParsedDateEnd.ToString("yyyy-MM-dd")), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue));

                // Filter previous day sales if user is restricted (current date ka data show hoga)
                if (!canViewPreviousDaySales)
                {
                    dtrep = FilterPreviousDaySales(dtrep);
                }

                AddDateColumnsToDataTable(dtrep, Convert.ToString(ParsedDate.ToString("yyyy-MM-dd")), Convert.ToString(ParsedDateEnd.ToString("yyyy-MM-dd")));
                
                if (dtrep.Rows.Count > 0)
                {
                    lblNoRecordsFound.Visible = false;
                    ReportViewer1.Visible = true;
                    //return;
                }
                else
                {
                    ReportViewer1.Visible = false;
                    lblNoRecordsFound.Visible = true;
                }

                ReportDataSource rptdatasource = new ReportDataSource("DailySale", dtrep);
                ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", dslbl.GetReportSetup());
                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource);
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource1);
                ReportViewer1.LocalReport.Refresh();
            }
            else if (txtStartDate.Text == "" && txtEndDate.Text == "" && txtServiceNo.Text != "")
            {

                string reportPath = Server.MapPath("~/Reports/SalesReport.rdlc");
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                ReportViewer1.LocalReport.ReportPath = reportPath;

                string dateFormat = Cls_Common.GetDateFormat();
                ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                DataTable dtrep = dslbl.DailySaleData1(txtServiceNo.Text, "", "", Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue));

                // Filter previous day sales if user is restricted (current date ka data show hoga)
                if (!canViewPreviousDaySales)
                {
                    dtrep = FilterPreviousDaySales(dtrep);
                }

                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                AddDateColumnsToDataTable(dtrep, "", "");
                
                if (dtrep.Rows.Count > 0)
                {
                    lblNoRecordsFound.Visible = false;
                    ReportViewer1.Visible = true;
                    //return;
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    ReportViewer1.Visible = false;
                }

                ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", dslbl.GetReportSetup());
                ReportDataSource rptdatasource = new ReportDataSource("DailySale", dtrep);
                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource);
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource1);
                ReportViewer1.LocalReport.Refresh();
            }
            else if (txtStartDate.Text == "" && txtEndDate.Text == "" && ddlEmployees.SelectedValue != "0")
            {
                string reportPath = Server.MapPath("~/Reports/SalesReport.rdlc");
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                ReportViewer1.LocalReport.ReportPath = reportPath;

                string dateFormat = Cls_Common.GetDateFormat();
                ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                DataTable dtrep = dslbl.DailySaleData1(txtServiceNo.Text, "", "", Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue));

                AddDateColumnsToDataTable(dtrep, "", "");
                
                if (dtrep.Rows.Count > 0)
                {
                    lblNoRecordsFound.Visible = false;
                    ReportViewer1.Visible = true;
                    //return;
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    ReportViewer1.Visible = false;
                }


                ReportDataSource rptdatasource = new ReportDataSource("DailySale", dtrep);
                ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", dslbl.GetReportSetup());
                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource);
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource1);
                ReportViewer1.LocalReport.Refresh();
            }
            else
            {
                DateTime ParsedDate;
                DateTime ParsedDateEnd;
                DateTime.TryParseExact(txtStartDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedDate);
                DateTime.TryParseExact(txtEndDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedDateEnd);
                string reportPath = Server.MapPath("~/Reports/SalesReport.rdlc");
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                ReportViewer1.LocalReport.ReportPath = reportPath;

                string dateFormat = Cls_Common.GetDateFormat();
                ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                DataTable dtrep = dslbl.DailySaleData1(txtServiceNo.Text, Convert.ToString(ParsedDate.ToString("yyyy-MM-dd")), Convert.ToString(ParsedDateEnd.ToString("yyyy-MM-dd")), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue));

                // Filter previous day sales if user is restricted (current date ka data show hoga)
                if (!canViewPreviousDaySales)
                {
                    dtrep = FilterPreviousDaySales(dtrep);
                }

                AddDateColumnsToDataTable(dtrep, Convert.ToString(ParsedDate.ToString("yyyy-MM-dd")), Convert.ToString(ParsedDateEnd.ToString("yyyy-MM-dd")));
                
                if (dtrep.Rows.Count > 0)
                {
                    lblNoRecordsFound.Visible = false;
                    ReportViewer1.Visible = true;

                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    ReportViewer1.Visible = false;
                }

                ReportDataSource rptdatasource = new ReportDataSource("DailySale", dtrep);
                ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", dslbl.GetReportSetup());
                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource);
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource1);
                ReportViewer1.LocalReport.Refresh();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            txtStartDate.Text = string.Empty;
            txtEndDate.Text = string.Empty;
            txtServiceNo.Text = string.Empty;
            ddlEmployees.SelectedValue = "0";

            // Reset to current date and set restrictions
            txtStartDate.Text = userTime.ToString("yyyy-MM-dd");
            txtEndDate.Text = userTime.ToString("yyyy-MM-dd");

            if (!canViewPreviousDaySales)
            {
                txtStartDate.Attributes.Add("min", userTime.ToString("yyyy-MM-dd"));
                txtEndDate.Attributes.Add("min", userTime.ToString("yyyy-MM-dd"));
            }

            string reportPath = Server.MapPath("~/Reports/SalesReport.rdlc");
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
            ReportViewer1.LocalReport.ReportPath = reportPath;
            ReportViewer1.LocalReport.DataSources.Clear();

            string dateFormat = Cls_Common.GetDateFormat();
            ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
            ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

            DataTable dtrep = dslbl.DailySaleData1(txtServiceNo.Text, userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd"), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue));

            // Filter previous day sales if user is restricted (current date ka data show hoga)
            if (!canViewPreviousDaySales)
            {
                dtrep = FilterPreviousDaySales(dtrep);
            }

            AddDateColumnsToDataTable(dtrep, userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd"));
            
            if (dtrep.Rows.Count > 0)
            {
                lblNoRecordsFound.Visible = false;
                ReportViewer1.Visible = true;
                //return;
            }
            else
            {
                lblNoRecordsFound.Visible = false;
            }

            ReportDataSource rptdatasource = new ReportDataSource("DailySale", dtrep);
            ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", dslbl.GetReportSetup());
            ReportViewer1.LocalReport.DataSources.Add(rptdatasource);
            ReportViewer1.LocalReport.DataSources.Add(rptdatasource1);
            ReportViewer1.LocalReport.Refresh();
        }

        protected void ddlbranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlbranch.SelectedValue == "1")
            {
                GetEmployeesBranchWise();
            }
            else if (ddlbranch.SelectedValue == "2")
            {
                GetEmployeesBranchWise();
            }
            else
            {
                GetEmployeesBranchWise();
            }
        }
    }
}