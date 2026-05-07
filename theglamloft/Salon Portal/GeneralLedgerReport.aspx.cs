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
    public partial class GeneralLedgerReport : System.Web.UI.Page
    {
        GeneralLedgerReportBL GLRBL = new GeneralLedgerReportBL();
        private string BranchId;
        DateTime ParsedStartDate;
        DateTime ParsedEndDate;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                BranchId = Session["UserBranch"].ToString();
            }

            if (!Page.IsPostBack)
            {
                GetSubsidiaryAccount();
            }
            
        }

        public void GetSubsidiaryAccount()
        {
            DataTable dt = GLRBL.GetSubsidiaryAccount();
            DataRow drPleaseSelect = dt.NewRow();
            drPleaseSelect["Subsidiary_Account_Title"] = "Please Select";
            drPleaseSelect["Account_No"] = 0;
            dt.Rows.InsertAt(drPleaseSelect, 0);
            ddlAccountNo.DataSource = dt;
            ddlAccountNo.DataTextField = "Subsidiary_Account_Title";
            ddlAccountNo.DataValueField = "Account_No";
            ddlAccountNo.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (ddlAccountNo.SelectedValue == "0")
            {
                msgerror.Text = "Please Select Account";
                return;
            }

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
            msgerror.Text = "";
            string reportPath = Server.MapPath("~/Reports/GeneralLedgerReport.rdlc");
            ReportViewer5.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
            ReportViewer5.LocalReport.ReportPath = reportPath;

            string dateFormat = Cls_Common.GetDateFormat();
            ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
            ReportViewer5.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

            DataTable dtrep = GLRBL.GetRecord(ddlAccountNo.SelectedValue, Convert.ToInt32(BranchId), Convert.ToString(ParsedStartDate.ToString("yyyy-MM-dd")), Convert.ToString(ParsedEndDate.ToString("yyyy-MM-dd")));
            if (dtrep.Rows.Count > 0)
            {
                lblNoRecordsFound.Visible = false;
                ReportViewer5.Visible = true;
            }
            else
            {
                lblNoRecordsFound.Visible = true;
                ReportViewer5.Visible = false;
            }

            ReportDataSource rptdatasource = new ReportDataSource("GeneralLedgerReport", GLRBL.GetRecord(ddlAccountNo.SelectedValue, Convert.ToInt32(BranchId), Convert.ToString(ParsedStartDate.ToString("yyyy-MM-dd")), Convert.ToString(ParsedEndDate.ToString("yyyy-MM-dd"))));
            ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", GLRBL.GetReportSetup());
            ReportViewer5.LocalReport.DataSources.Clear();
            ReportViewer5.LocalReport.DataSources.Add(rptdatasource);
            ReportViewer5.LocalReport.DataSources.Add(rptdatasource1);
            ReportViewer5.LocalReport.Refresh();
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtStartDate.Text = string.Empty;
            txtEndDate.Text = string.Empty;
            ddlAccountNo.SelectedValue = "0";
            Response.Redirect("GeneralLedgerReport.aspx");
        }
    }
}