using Microsoft.Reporting.WebForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MiddleLayer;
using System.Globalization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;
using Salon_Portal.Common;
using System.Data;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class DailyReceivingReport : System.Web.UI.Page
    {
        DailyReceivingReportBL dailysalerptbl = new DailyReceivingReportBL();
        DateTime ParsedStartDate;
        DateTime ParsedEndDate;
        private string BranchId;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                GetProducts();
            }
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                BranchId = Session["UserBranch"].ToString();
            }
            if (!IsPostBack)
            {
                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                string RecNo = "";
                string reportPath = Server.MapPath("~/Reports/DailyReceivingReport.rdlc");
                ReportViewer2.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                ReportViewer2.LocalReport.ReportPath = reportPath;
                ReportViewer2.LocalReport.DataSources.Clear();

                string dateFormat = Cls_Common.GetDateFormat();
                ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                ReportViewer2.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                DataTable dtrep = dailysalerptbl.GetReceiving(userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd"), Convert.ToInt32(BranchId));
                if (dtrep.Rows.Count > 0)
                {
                    lblNoRecordsFound.Visible = false;
                    ReportViewer2.Visible = true;
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    ReportViewer2.Visible = false;
                }


                ReportDataSource rptdatasource = new ReportDataSource("DailyReceiving", dailysalerptbl.GetReceiving(userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd"), Convert.ToInt32(BranchId)));
                ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", dailysalerptbl.GetReportSetup());
                ReportViewer2.LocalReport.DataSources.Add(rptdatasource);
                ReportViewer2.LocalReport.DataSources.Add(rptdatasource1);
                ReportViewer2.LocalReport.Refresh();
            }
        }
        public void GetProducts()
        {
            DataTable dt = dailysalerptbl.GetProducts();
            DataRow dr = dt.NewRow();
            dr["Product_Name"] = "Please Select Product";
            dr["Product_Id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            ddlProducts.DataSource = dt;
            ddlProducts.DataTextField = "Product_Name";
            ddlProducts.DataValueField = "Product_Id";
            ddlProducts.DataBind();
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
                string reportPath = Server.MapPath("~/Reports/DailyReceivingReport.rdlc");
                ReportViewer2.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                ReportViewer2.LocalReport.ReportPath = reportPath;
                ReportViewer2.LocalReport.DataSources.Clear();

                string dateFormat = Cls_Common.GetDateFormat();
                ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                ReportViewer2.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                DataTable dtrep = dailysalerptbl.GetReceiving(txtReceiveNo.Text, Convert.ToString(ParsedStartDate.ToString("yyyy-MM-dd")), Convert.ToString(ParsedEndDate.ToString("yyyy-MM-dd")), Convert.ToInt32(BranchId), Convert.ToInt32(ddlProducts.SelectedValue));
                if (dtrep.Rows.Count > 0)
                {
                    lblNoRecordsFound.Visible = false;
                    ReportViewer2.Visible = true;
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    ReportViewer2.Visible = false;
                }

                ReportDataSource rptdatasource = new ReportDataSource("DailyReceiving", dailysalerptbl.GetReceiving(txtReceiveNo.Text, Convert.ToString(ParsedStartDate.ToString("yyyy-MM-dd")), Convert.ToString(ParsedEndDate.ToString("yyyy-MM-dd")), Convert.ToInt32(BranchId), Convert.ToInt32(ddlProducts.SelectedValue)));
                ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", dailysalerptbl.GetReportSetup());
                ReportViewer2.LocalReport.DataSources.Add(rptdatasource);
                ReportViewer2.LocalReport.DataSources.Add(rptdatasource1);
                ReportViewer2.LocalReport.Refresh();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            txtReceiveNo.Text = string.Empty;
            txtStartDate.Text = string.Empty;
            txtEndDate.Text = string.Empty;

            string RecNo = "";
            string reportPath = Server.MapPath("~/Reports/DailyReceivingReport.rdlc");
            ReportViewer2.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
            ReportViewer2.LocalReport.ReportPath = reportPath;
            ReportViewer2.LocalReport.DataSources.Clear();

            string dateFormat = Cls_Common.GetDateFormat();
            ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
            ReportViewer2.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

            DataTable dtrep = dailysalerptbl.GetReceiving(userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd"), Convert.ToInt32(BranchId));
            if (dtrep.Rows.Count > 0)
            {
                lblNoRecordsFound.Visible = false;
                ReportViewer2.Visible = true;
            }
            else
            {
                lblNoRecordsFound.Visible = true;
                ReportViewer2.Visible = false;
            }

            ReportDataSource rptdatasource = new ReportDataSource("DailyReceiving", dailysalerptbl.GetReceiving(userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd"), Convert.ToInt32(BranchId)));
            ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", dailysalerptbl.GetReportSetup());
            ReportViewer2.LocalReport.DataSources.Add(rptdatasource);
            ReportViewer2.LocalReport.DataSources.Add(rptdatasource1);
            ReportViewer2.LocalReport.Refresh();

        }
    }
}