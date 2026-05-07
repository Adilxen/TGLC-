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

namespace Salon_Portal
{
    public partial class LoanReport : System.Web.UI.Page
    {
        LoanReportBL loanRprtbl = new LoanReportBL();
        MonthlyTargetReportBL mtrbl = new MonthlyTargetReportBL();
        AddServiceSaleBL getEmpbranchwise = new AddServiceSaleBL();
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
                string reportPath = Server.MapPath("~/Reports/LoanReport.rdlc");
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                ReportViewer1.LocalReport.ReportPath = reportPath;


                string dateFormat = Cls_Common.GetDateFormat();
                ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                DataTable dtrep = loanRprtbl.GetLoanReport(Convert.ToInt32(ddlbranch.SelectedValue));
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

                ReportViewer1.LocalReport.DataSources.Clear();
                ReportDataSource rptdatasource = new ReportDataSource("LoanReportDS", loanRprtbl.GetLoanReport(Convert.ToInt32(ddlbranch.SelectedValue)));
                ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", loanRprtbl.GetReportSetup());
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
            if (txtEmployeeCode.Text == "" && ddlEmployees.SelectedValue == "0")
            {
                string reportPath = Server.MapPath("~/Reports/LoanReport.rdlc");
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                ReportViewer1.LocalReport.ReportPath = reportPath;

                string dateFormat = Cls_Common.GetDateFormat();
                ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                DataTable dtrep = loanRprtbl.GetLoanReport(txtEmployeeCode.Text, Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue));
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

                ReportDataSource rptdatasource = new ReportDataSource("LoanReportDS", loanRprtbl.GetLoanReport(txtEmployeeCode.Text, Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue)));
                ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", loanRprtbl.GetReportSetup());
                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource);
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource1);
                ReportViewer1.LocalReport.Refresh();
            }
            else if (txtEmployeeCode.Text != "" && ddlEmployees.SelectedValue == "0" && ddlbranch.SelectedValue != "0")
            {
                string reportPath = Server.MapPath("~/Reports/LoanReport.rdlc");
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                ReportViewer1.LocalReport.ReportPath = reportPath;

                string dateFormat = Cls_Common.GetDateFormat();
                ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                DataTable dtrep = loanRprtbl.GetLoanReport(txtEmployeeCode.Text, Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue));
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

                ReportDataSource rptdatasource = new ReportDataSource("LoanReportDS", loanRprtbl.GetLoanReport(txtEmployeeCode.Text, Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue)));
                ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", loanRprtbl.GetReportSetup());
                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource);
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource1);
                ReportViewer1.LocalReport.Refresh();
            }            
            else
            {
                string reportPath = Server.MapPath("~/Reports/LoanReport.rdlc");
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                ReportViewer1.LocalReport.ReportPath = reportPath;

                string dateFormat = Cls_Common.GetDateFormat();
                ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                DataTable dtrep = loanRprtbl.GetLoanReport(txtEmployeeCode.Text, Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue));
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

                ReportDataSource rptdatasource = new ReportDataSource("LoanReportDS", loanRprtbl.GetLoanReport(txtEmployeeCode.Text, Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue)));
                ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", loanRprtbl.GetReportSetup());
                ReportViewer1.LocalReport.DataSources.Clear();
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource);
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource1);
                ReportViewer1.LocalReport.Refresh();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtEmployeeCode.Text = string.Empty;
            ddlEmployees.SelectedValue = "0";

            string reportPath = Server.MapPath("~/Reports/LoanReport.rdlc");
            ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
            ReportViewer1.LocalReport.ReportPath = reportPath;
            ReportViewer1.LocalReport.DataSources.Clear();

            DataTable dtrep = loanRprtbl.GetLoanReport(txtEmployeeCode.Text, Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue));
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

            ReportDataSource rptdatasource = new ReportDataSource("LoanReportDS", loanRprtbl.GetLoanReport(txtEmployeeCode.Text, Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue)));
            ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", loanRprtbl.GetReportSetup());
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