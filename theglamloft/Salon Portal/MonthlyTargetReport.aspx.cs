using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using MiddleLayer;
using Salon_Portal.Common;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace Salon_Portal
{
    public partial class MonthlyTargetReport1 : System.Web.UI.Page
    {
        MonthlyTargetReportBL mtrbl = new MonthlyTargetReportBL();
        AddServiceSaleBL getEmpbranchwise = new AddServiceSaleBL();
        DateTime ParsedStartDate;
        DateTime ParsedEndDate;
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
                    if (!Page.IsPostBack)
                    {
                        GetEmployeesBranchWise();
                    }
                }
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

        protected void btnSaerch_Click(object sender, EventArgs e)
        {
            lblBranchErr.Text = string.Empty;
            if (ddlbranch.SelectedValue != "0")
            {
                if (txtStartDate.Text != "")
                {
                    DateTime.TryParseExact(txtStartDate.Text, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedStartDate);
                }
                else
                {
                    //string ParsedStartDate = "NULL";
                    lblmsg.Text = "Please Select Month";
                    return;
                }

                //if (txtEndDate.Text != "")
                //{
                //    DateTime.TryParseExact(txtEndDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedEndDate);
                //}
                //else
                //{
                //    string ParsedEndDate = "";
                //}

                {
                    lblmsg.Text = "";
                    string reportPath = Server.MapPath("~/Reports/MonthlyTargetReport.rdlc");
                    ReportViewer4.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                    ReportViewer4.LocalReport.ReportPath = reportPath;

                    string dateFormat = Cls_Common.GetDateFormat();
                    ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                    ReportViewer4.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                    DataTable dtrep = mtrbl.GetMonthlyReport(txtStartDate.Text, /*txtEndDate.Text,*/ Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue));
                    if (dtrep.Rows.Count > 0)
                    {
                        lblNoRecordsFound.Visible = false;
                        ReportViewer4.Visible = true;
                    }
                    else
                    {
                        lblNoRecordsFound.Visible = true;
                        ReportViewer4.Visible = false;
                    }

                    ReportViewer4.LocalReport.DataSources.Clear();
                    ReportDataSource rptdatasource = new ReportDataSource("MonthlyTargetReport", mtrbl.GetMonthlyReport(txtStartDate.Text, /*txtEndDate.Text,*/ Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlEmployees.SelectedValue)));
                    ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", mtrbl.GetReportSetup());
                    ReportViewer4.LocalReport.DataSources.Add(rptdatasource);
                    ReportViewer4.LocalReport.DataSources.Add(rptdatasource1);
                    ReportViewer4.LocalReport.Refresh();
                }
            }
            else
            {
                if(ddlbranch.SelectedValue == "0")
                {
                    lblBranchErr.Text = "Please Select Branch";
                    return;
                }
            }            
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtStartDate.Text = string.Empty;
            ddlEmployees.SelectedValue = "0";
            Response.Redirect("MonthlyTargetReport.aspx");
        }
        protected void ddlbranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(ddlbranch.SelectedValue == "1")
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