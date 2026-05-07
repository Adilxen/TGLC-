using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Antlr.Runtime.Tree;
using Microsoft.Reporting.WebForms;
using MiddleLayer;
using Salon_Portal.Common;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class ProductReport : System.Web.UI.Page
    {
        AddServiceSaleBL getEmpbranchwise = new AddServiceSaleBL();
        MonthlyTargetReportBL mtrbl = new MonthlyTargetReportBL();
        ProductExpiryReportBAL perbal = new ProductExpiryReportBAL();
        private string BranchId;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                GetBranch();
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

                if (!IsPostBack)
                {
                    string reportPath = Server.MapPath("~/Reports/ProductExpiryReport.rdlc");
                    ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                    ReportViewer1.LocalReport.ReportPath = reportPath;

                    string dateFormat = Cls_Common.GetDateFormat();
                    ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                    ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                    DateTime serverTime = DateTime.Now;
                    DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);

                    //ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { });

                    DataTable dtexpire = perbal.GetProductExpiry(Convert.ToInt32(ddlbranch.SelectedValue),userTime.ToString("yyyy-MM-dd"),userTime.ToString("yyyy-MM-dd"));
                    if (dtexpire.Rows.Count > 0)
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

                    ReportDataSource rptdatasource = new ReportDataSource("ProductExpiryReport", perbal.GetProductExpiry(Convert.ToInt32(ddlbranch.SelectedValue),userTime.ToString("yyyy-MM-dd"),userTime.ToString("yyyy-MM-dd")));
                    ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", perbal.GetReportSetup());
                    ReportViewer1.LocalReport.DataSources.Add(rptdatasource);
                    ReportViewer1.LocalReport.DataSources.Add(rptdatasource1);
                    ReportViewer1.LocalReport.Refresh();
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

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtStartDate.Text == "" && txtEndDate.Text == "")
            {
                string reportPath = Server.MapPath("~/Reports/ProductExpiryReport.rdlc");
                ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                ReportViewer1.LocalReport.ReportPath = reportPath;

                string dateFormat = Cls_Common.GetDateFormat();
                ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);

                //ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { });

                DataTable dtexpire = perbal.GetProductExpiry(Convert.ToInt32(ddlbranch.SelectedValue), userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd"));
                if (dtexpire.Rows.Count > 0)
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
                ReportViewer1.LocalReport.DataSources.Clear();
                ReportDataSource rptdatasource = new ReportDataSource("ProductExpiryReport", perbal.GetProductExpiry(Convert.ToInt32(ddlbranch.SelectedValue), userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd")));
                ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", perbal.GetReportSetup());
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource);
                ReportViewer1.LocalReport.DataSources.Add(rptdatasource1);
                ReportViewer1.LocalReport.Refresh();
            }
            else
            {
                if (txtStartDate.Text != "" && txtEndDate.Text != "")
                {
                    DateTime ParsedDate;
                    DateTime ParsedDateEnd;
                    DateTime.TryParseExact(txtStartDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedDate);
                    DateTime.TryParseExact(txtEndDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedDateEnd);


                    string reportPath = Server.MapPath("~/Reports/ProductExpiryReport.rdlc");
                    ReportViewer1.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                    ReportViewer1.LocalReport.ReportPath = reportPath;

                    string dateFormat = Cls_Common.GetDateFormat();
                    ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                    ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                    DateTime serverTime = DateTime.Now;
                    DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);

                    //ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { });

                    DataTable dtexpire = perbal.GetProductExpiry(Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToString(ParsedDate.ToString("yyyy-MM-dd")), Convert.ToString(ParsedDateEnd.ToString("yyyy-MM-dd")));
                    if (dtexpire.Rows.Count > 0)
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
                    ReportViewer1.LocalReport.DataSources.Clear();
                    ReportDataSource rptdatasource = new ReportDataSource("ProductExpiryReport", perbal.GetProductExpiry(Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToString(ParsedDate.ToString("yyyy-MM-dd")), Convert.ToString(ParsedDateEnd.ToString("yyyy-MM-dd"))));
                    ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", perbal.GetReportSetup());
                    ReportViewer1.LocalReport.DataSources.Add(rptdatasource);
                    ReportViewer1.LocalReport.DataSources.Add(rptdatasource1);
                    ReportViewer1.LocalReport.Refresh();
                }
            }
        }
    }
}