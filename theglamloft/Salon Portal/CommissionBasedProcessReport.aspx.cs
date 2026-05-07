using Microsoft.Reporting.WebForms;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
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
    public partial class CommissionBasedProcessReport : System.Web.UI.Page
    {
        CommissionBasedProcessReportBL CommissionReport = new CommissionBasedProcessReportBL();
        AddServiceSaleBL getEmpbranchwise = new AddServiceSaleBL();
        DateTime ParsedStartDate;
        DateTime ParsedEndDate;
        private string BranchId;
        private int userId;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];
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

            if (!Page.IsPostBack)
            {
                GetBranch();
            }
            if (!IsPostBack)
            {
                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                string reportPath = Server.MapPath("~/Reports/CommissionBasedProcessReport.rdlc");
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                ReportViewer1.LocalReport.ReportPath = reportPath;

                DataTable dtrep = CommissionReport.GetCommissionReport(Convert.ToInt32(ddlbranch.SelectedValue), userTime.ToString("yyyy-MM-dd"));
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
                ReportDataSource rptdatasource = new ReportDataSource("CommissionBasedProcessReport", CommissionReport.GetCommissionReport(Convert.ToInt32(ddlbranch.SelectedValue), userTime.ToString("yyyy-MM-dd")));
                ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", CommissionReport.GetReportSetup());
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource);
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource1);
                ReportViewer1.LocalReport.Refresh();
            }
        }
        public void GetBranch()
        {
            try
            {
                DataTable dt = CommissionReport.GetBranch();
                DataRow dr = dt.NewRow();
                dr["Branch_Name"] = "Please Select An Option";
                dr["Id"] = 0;
                dt.Rows.InsertAt(dr, 0);
                ddlbranch.DataSource = dt;
                ddlbranch.DataTextField = "Branch_Name";
                ddlbranch.DataValueField = "Id";
                ddlbranch.DataBind();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        protected void btnSearch_Click(object sender, EventArgs e)
        {
            lblBranchErr.Text = string.Empty;
           
                lblErrorMsg.Text = "";
                if (ddlbranch.SelectedValue == "0")
                {
                    lblErrorMsg.Text = "Please Select Branch";
                    return;
                }

                if (txtStartDate.Text == "")
                {
                    lblErrorMsg.Text = "Please Select Month";
                    return;
                }

                if (txtStartDate.Text != "")
                {
                    DateTime.TryParseExact(txtStartDate.Text, "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedStartDate);
                }



            {
                lblErrorMsg.Text = "";
                string reportPath = Server.MapPath("~/Reports/CommissionBasedProcessReport.rdlc");
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                ReportViewer1.LocalReport.ReportPath = reportPath;

                DataTable dtrep = CommissionReport.GetCommissionReport(Convert.ToInt32(ddlbranch.SelectedValue), txtStartDate.Text + "- 01");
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
                ReportDataSource rptdatasource = new ReportDataSource("CommissionBasedProcessReport", CommissionReport.GetCommissionReport(Convert.ToInt32(ddlbranch.SelectedValue), txtStartDate.Text + "- 01"));
                ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", CommissionReport.GetReportSetup());
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource);
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource1);
                ReportViewer1.LocalReport.Refresh();
            }



        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtStartDate.Text = string.Empty;
            //ddlEmployees.SelectedValue = "0";
            Response.Redirect("CommissionBasedProcessReport.aspx");
        }

        protected void ddlbranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

    }
    }
