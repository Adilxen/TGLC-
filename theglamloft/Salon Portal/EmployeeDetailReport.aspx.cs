using Microsoft.Reporting.WebForms;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace Salon_Portal
{
    public partial class EmployeeDetailReport : System.Web.UI.Page
    {
        EmployeeDetailReportBL eddal = new EmployeeDetailReportBL();
        MonthlyTargetReportBL mtrbl = new MonthlyTargetReportBL();
        AddServiceSaleBL getEmpbranchwise = new AddServiceSaleBL();
        DateTime ParsedStartDate;
        DateTime ParsedEndDate;
        string Date;
        private string BranchId;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                GetBranch();
                GetEmployeesBranchWise();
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
                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                string reportPath = Server.MapPath("~/Reports/EmployeeWiseReport.rdlc");
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                ReportViewer1.LocalReport.ReportPath = reportPath;


                string dateFormat = Cls_Common.GetDateFormat();
                ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });
                ReportViewer1.LocalReport.DataSources.Clear();

                DataTable dtrep = eddal.EmployeeDetail1(userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd"), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue));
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

                ReportDataSource rptdatasource = new ReportDataSource("EmployeeWiseDetailReport", eddal.EmployeeDetail1(userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd"), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue)));
                ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", eddal.GetReportSetup());
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource);
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource1);
                ReportViewer1.LocalReport.Refresh();
            }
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

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtStartDate.Text != "")
            {
                DateTime.TryParseExact(txtStartDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedStartDate);
            }
            else
            {
                string ParsedStartDate = "";
            }

            if (txtEndDate.Text != "")
            {
                DateTime.TryParseExact(txtEndDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedEndDate);
            }
            else
            {
                string ParsedEndDate = "";
            }
            {
                string reportPath = Server.MapPath("~/Reports/EmployeeWiseReport.rdlc");
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                ReportViewer1.LocalReport.ReportPath = reportPath;

                string dateFormat = Cls_Common.GetDateFormat();
                ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                DataTable dtrep = eddal.EmployeeDetail1(Convert.ToString(ParsedStartDate.ToString("yyyy-MM-dd")), Convert.ToString(ParsedEndDate.ToString("yyyy-MM-dd")), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue));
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

                ReportDataSource rptdatasource = new ReportDataSource("EmployeeWiseDetailReport", eddal.EmployeeDetail1(Convert.ToString(ParsedStartDate.ToString("yyyy-MM-dd")), Convert.ToString(ParsedEndDate.ToString("yyyy-MM-dd")), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue)));
                ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", eddal.GetReportSetup());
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
            ddlEmployees.SelectedValue = "0";

            string reportPath = Server.MapPath("~/Reports/EmployeeWiseReport.rdlc");
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
            ReportViewer1.LocalReport.ReportPath = reportPath;
            ReportViewer1.LocalReport.DataSources.Clear();

            string dateFormat = Cls_Common.GetDateFormat();
            ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
            ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

            DataTable dtrep = eddal.EmployeeDetail1(userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd"), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue));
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

            ReportDataSource rptdatasource = new ReportDataSource("EmployeeWiseDetailReport", eddal.EmployeeDetail1(userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd"), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue)));
            ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", eddal.GetReportSetup());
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
