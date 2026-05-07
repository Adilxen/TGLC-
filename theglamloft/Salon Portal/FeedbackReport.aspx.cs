using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Reporting.WebForms;
using System.Globalization;
using MiddleLayer;
using Salon_Portal.Common;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class FeedbackReport : System.Web.UI.Page
    {

        AddServiceSaleBL getEmpbranchwise = new AddServiceSaleBL();
        FeedBackReportBAL fbrbal = new FeedBackReportBAL();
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
            }

            if (!IsPostBack)
            {

                GetBranch();

                string reportPath = Server.MapPath("~/Reports/Report1.rdlc");
                ReportViewer20.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                ReportViewer20.LocalReport.ReportPath = reportPath;

                string dateFormat = Cls_Common.GetDateFormat();
                ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                //ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });


                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);

                ReportViewer20.LocalReport.SetParameters(new ReportParameter[] { });


                DataTable dtrep = fbrbal.GetFeedback(Convert.ToInt32(Session["UserBranch"]), userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd"));
                if (dtrep.Rows.Count > 0)
                {
                    lblNoRecordsFound.Visible = false;
                    ReportViewer20.Visible = true;
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    ReportViewer20.Visible = false;
                }
                ReportViewer20.LocalReport.DataSources.Clear();
                ReportDataSource rptdatasource = new ReportDataSource("FeedBack", fbrbal.GetFeedback(Convert.ToInt32(Session["UserBranch"]),userTime.ToString("yyyy-MM-dd"),userTime.ToString("yyyy-MM-dd")));
                ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", fbrbal.GetReportSetup());
                ReportViewer20.LocalReport.DataSources.Add(rptdatasource);
                ReportViewer20.LocalReport.DataSources.Add(rptdatasource1);
                ReportViewer20.LocalReport.Refresh();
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
                string reportPath = Server.MapPath("~/Reports/Report1.rdlc");
                ReportViewer20.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                ReportViewer20.LocalReport.ReportPath = reportPath;

                string dateFormat = Cls_Common.GetDateFormat();
                ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                //ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });


                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);

                ReportViewer20.LocalReport.SetParameters(new ReportParameter[] { });


                DataTable dtrep = fbrbal.GetFeedBack1(Convert.ToInt32(Session["UserBranch"]), userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd"));
                if (dtrep.Rows.Count > 0)
                {
                    lblNoRecordsFound.Visible = false;
                    ReportViewer20.Visible = true;
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    ReportViewer20.Visible = false;
                }
                ReportViewer20.LocalReport.DataSources.Clear();
                ReportDataSource rptdatasource = new ReportDataSource("FeedBack", fbrbal.GetFeedback(Convert.ToInt32(Session["UserBranch"]), userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd")));
                ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", fbrbal.GetReportSetup());
                ReportViewer20.LocalReport.DataSources.Add(rptdatasource);
                ReportViewer20.LocalReport.DataSources.Add(rptdatasource1);
                ReportViewer20.LocalReport.Refresh();
            }
            else if (txtStartDate.Text != "" && txtEndDate.Text != "")
            {
                DateTime ParsedDate;
                DateTime ParsedDateEnd;
                DateTime.TryParseExact(txtStartDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedDate);
                DateTime.TryParseExact(txtEndDate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedDateEnd);

                string reportPath = Server.MapPath("~/Reports/Report1.rdlc");
                ReportViewer20.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                ReportViewer20.LocalReport.ReportPath = reportPath;


                string dateFormat = Cls_Common.GetDateFormat();
                ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                //ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);

                ReportViewer20.LocalReport.SetParameters(new ReportParameter[] { });

                DataTable dtrep = fbrbal.GetFeedBack1(Convert.ToInt32(Session["UserBranch"]), Convert.ToString(ParsedDate.ToString("yyyy-MM-dd")), Convert.ToString(ParsedDateEnd.ToString("yyyy-MM-dd")));
                if (dtrep.Rows.Count > 0)
                {
                    lblNoRecordsFound.Visible = false;
                    ReportViewer20.Visible = true;
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    ReportViewer20.Visible = false;
                }
                ReportViewer20.LocalReport.DataSources.Clear();
                ReportDataSource rptdatasource = new ReportDataSource("FeedBack", fbrbal.GetFeedBack1(Convert.ToInt32(Session["UserBranch"]), Convert.ToString(ParsedDate.ToString("yyyy-MM-dd")), Convert.ToString(ParsedDateEnd.ToString("yyyy-MM-dd"))));
                ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", fbrbal.GetReportSetup());
                ReportViewer20.LocalReport.DataSources.Add(rptdatasource);
                ReportViewer20.LocalReport.DataSources.Add(rptdatasource1);
                ReportViewer20.LocalReport.Refresh();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtStartDate.Text = string.Empty;
            txtEndDate.Text = string.Empty;

            string reportPath = Server.MapPath("~/Reports/Report1.rdlc");
            ReportViewer20.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
            ReportViewer20.LocalReport.ReportPath = reportPath;

            string dateFormat = Cls_Common.GetDateFormat();
            ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
            //ReportViewer1.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });


            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);

            ReportViewer20.LocalReport.SetParameters(new ReportParameter[] { });


            DataTable dtrep = fbrbal.GetFeedback(Convert.ToInt32(Session["UserBranch"]), userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd"));
            if (dtrep.Rows.Count > 0)
            {
                lblNoRecordsFound.Visible = false;
                ReportViewer20.Visible = true;
            }
            else
            {
                lblNoRecordsFound.Visible = true;
                ReportViewer20.Visible = false;
            }
            ReportViewer20.LocalReport.DataSources.Clear();
            ReportDataSource rptdatasource = new ReportDataSource("FeedBack", fbrbal.GetFeedback(Convert.ToInt32(Session["UserBranch"]), userTime.ToString("yyyy-MM-dd"), userTime.ToString("yyyy-MM-dd")));
            ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", fbrbal.GetReportSetup());
            ReportViewer20.LocalReport.DataSources.Add(rptdatasource);
            ReportViewer20.LocalReport.DataSources.Add(rptdatasource1);
            ReportViewer20.LocalReport.Refresh();

        }
    }
    
}