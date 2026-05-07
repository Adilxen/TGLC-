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

namespace Salon_Portal
{
    public partial class CustomerHistoryReport : System.Web.UI.Page
    {
        AppointmentHistoryBL appbl = new AppointmentHistoryBL();
        AddServiceSaleBL getEmpbranchwise = new AddServiceSaleBL(); //adding this due to 561
        DateTime ParsedStartDate;
        DateTime ParsedEndDate;
        private string BranchId;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //GetBranch();//adding this due to 561   // comment this due to 631 
            }
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                BranchId = Session["UserBranch"].ToString(); // comment this due to 561    //== Uncommiting this due to 631
                //if (Session["UserBranch"].ToString() == "0")   //== Removing this due to 631
                //{
                //    ddlbranch.Enabled = true;
                //}
                //else
                //{
                //    BranchId = (string)Session["UserBranch"];
                //    ddlbranch.SelectedValue = Convert.ToString(BranchId);

                //}
            }

            if (!Page.IsPostBack)
            {
                DataTable dtcustomer = appbl.GetEmployee();
                DataRow dr = dtcustomer.NewRow();
                dr["Customer_Name"] = "Please Select An Option";
                dr["Customer_Id"] = 0;

                // Insert the new row at the top of the DataTable
                dtcustomer.Rows.InsertAt(dr, 0);

                ddlEmployeeName.DataSource = dtcustomer;
                ddlEmployeeName.DataTextField = "Customer_Name";
                ddlEmployeeName.DataValueField = "Customer_Id";
                ddlEmployeeName.DataBind();
            }

        }
        //public void GetBranch() //adding this due to 561       //== Removing this due 631
        //{
        //    DataTable dt = getEmpbranchwise.GetBranch();
        //    DataRow dr = dt.NewRow();
        //    dr["Branch_Name"] = "Please Select An Option";
        //    dr["Id"] = 0;
        //    dt.Rows.InsertAt(dr, 0);
        //    ddlbranch.DataSource = dt;
        //    ddlbranch.DataTextField = "Branch_Name";
        //    ddlbranch.DataValueField = "Id";
        //    ddlbranch.DataBind();
        //}
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            lblddlrpttypeMessage.Text = "";
            //lblBranchErr.Text = string.Empty;     //== Removing this due 631
            if (ddlrpttype.SelectedValue == "0"/* || ddlbranch.SelectedValue == "0"*/)
            {
                if(ddlrpttype.SelectedValue == "0")
                {
                    lblddlrpttypeMessage.Text = "Please Select";
                    return;
                }
                //if(ddlbranch.SelectedValue == "0")
                //{
                //    lblBranchErr.Text = "Please Select Branch";
                //    return;
                //}
                
            }
            else
            {
                if (ddlrpttype.SelectedValue == "1")
                {
                    if (txtstartdate.Text != "")
                    {
                        DateTime.TryParseExact(txtstartdate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedStartDate);
                    }
                    else
                    {
                        string ParsedStartDate = "";
                    }

                    if (txtenddate.Text != "")
                    {
                        DateTime.TryParseExact(txtenddate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedEndDate);
                    }
                    else
                    {
                        string ParsedEndDate = "";
                    }
                    string reportPath = Server.MapPath("~/Reports/AppointHistory.rdlc");
                    ReportViewer12.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                    ReportViewer12.LocalReport.ReportPath = reportPath;

                    string dateFormat = Cls_Common.GetDateFormat();
                    ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                    ReportViewer12.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                    DataTable dtrep = appbl.getData(Convert.ToInt32(ddlEmployeeName.SelectedValue), Convert.ToString(ParsedStartDate.ToString("yyyy-MM-dd")), Convert.ToString(ParsedEndDate.ToString("yyyy-MM-dd")), Convert.ToInt32(BranchId));
                    if (dtrep.Rows.Count > 0)
                    {
                        lblNoRecordsFound.Visible = false;
                        ReportViewer12.Visible = true;
                    }
                    else
                    {
                        lblNoRecordsFound.Visible = true;
                        ReportViewer12.Visible = false;
                    }

                    ReportViewer12.LocalReport.DataSources.Clear();
                    ReportDataSource rptdatasource = new ReportDataSource("AppointmentHistory", appbl.getData(Convert.ToInt32(ddlEmployeeName.SelectedValue), Convert.ToString(ParsedStartDate.ToString("yyyy-MM-dd")), Convert.ToString(ParsedEndDate.ToString("yyyy-MM-dd")), Convert.ToInt32(BranchId))); //adding ddlbranch due to 561 instead of BranchId -- again doing BranchId due to 631
                    ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", appbl.GetReportSetup());
                    ReportViewer12.LocalReport.DataSources.Add(rptdatasource);
                    ReportViewer12.LocalReport.DataSources.Add(rptdatasource1);
                    ReportViewer12.LocalReport.Refresh();
                }

                if (ddlrpttype.SelectedValue == "2")
                {
                    if (txtstartdate.Text != "")
                    {
                        DateTime.TryParseExact(txtstartdate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedStartDate);
                    }
                    else
                    {
                        string ParsedStartDate = "";
                    }

                    if (txtenddate.Text != "")
                    {
                        DateTime.TryParseExact(txtenddate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedEndDate);
                    }
                    else
                    {
                        string ParsedEndDate = "";
                    }
                    string reportPath = Server.MapPath("~/Reports/SaleHistory.rdlc");
                    ReportViewer12.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                    ReportViewer12.LocalReport.ReportPath = reportPath;

                    string dateFormat = Cls_Common.GetDateFormat();
                    ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                    ReportViewer12.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                    DataTable dtrep = appbl.GetSaleData(Convert.ToInt32(ddlEmployeeName.SelectedValue), Convert.ToString(ParsedStartDate.ToString("yyyy-MM-dd")), Convert.ToString(ParsedEndDate.ToString("yyyy-MM-dd")), Convert.ToInt32(BranchId));
                    if (dtrep.Rows.Count > 0)
                    {
                        lblNoRecordsFound.Visible = false;
                        ReportViewer12.Visible = true;
                    }
                    else
                    {
                        lblNoRecordsFound.Visible = true;
                        ReportViewer12.Visible = false;
                    }

                    ReportViewer12.LocalReport.DataSources.Clear();
                    ReportDataSource rptdatasource = new ReportDataSource("SaleHistory", appbl.GetSaleData(Convert.ToInt32(ddlEmployeeName.SelectedValue), Convert.ToString(ParsedStartDate.ToString("yyyy-MM-dd")), Convert.ToString(ParsedEndDate.ToString("yyyy-MM-dd")), Convert.ToInt32(BranchId))); //adding ddlbranch due to 561 instead of BranchId  -- again doing BranchId due to 631
                    ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", appbl.GetReportSetup());
                    ReportViewer12.LocalReport.DataSources.Add(rptdatasource);
                    ReportViewer12.LocalReport.DataSources.Add(rptdatasource1);
                    ReportViewer12.LocalReport.Refresh();
                }

                if (ddlrpttype.SelectedValue == "3")
                {
                    if (txtstartdate.Text != "")
                    {
                        DateTime.TryParseExact(txtstartdate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedStartDate);
                    }
                    else
                    {
                        string ParsedStartDate = "";
                    }

                    if (txtenddate.Text != "")
                    {
                        DateTime.TryParseExact(txtenddate.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out ParsedEndDate);
                    }
                    else
                    {
                        string ParsedEndDate = "";
                    }
                    string reportPath = Server.MapPath("~/Reports/ProductSaleHistory.rdlc");
                    ReportViewer12.ProcessingMode = Microsoft.Reporting.WebForms.ProcessingMode.Local;
                    ReportViewer12.LocalReport.ReportPath = reportPath;

                    string dateFormat = Cls_Common.GetDateFormat();
                    ReportParameter dateFormatParam = new ReportParameter("DateFormat", dateFormat);
                    ReportViewer12.LocalReport.SetParameters(new ReportParameter[] { dateFormatParam });

                    DataTable dtrep = appbl.GetProductSaleData(Convert.ToInt32(ddlEmployeeName.SelectedValue), Convert.ToString(ParsedStartDate.ToString("yyyy-MM-dd")), Convert.ToString(ParsedEndDate.ToString("yyyy-MM-dd")), Convert.ToInt32(BranchId));
                    if (dtrep.Rows.Count > 0)
                    {
                        lblNoRecordsFound.Visible = false;
                        ReportViewer12.Visible = true;
                    }
                    else
                    {
                        lblNoRecordsFound.Visible = true;
                        ReportViewer12.Visible = false;
                    }

                    ReportViewer12.LocalReport.DataSources.Clear();
                    ReportDataSource rptdatasource = new ReportDataSource("ProductSaleHistory", appbl.GetProductSaleData(Convert.ToInt32(ddlEmployeeName.SelectedValue), Convert.ToString(ParsedStartDate.ToString("yyyy-MM-dd")), Convert.ToString(ParsedEndDate.ToString("yyyy-MM-dd")), Convert.ToInt32(BranchId)));//adding ddlbranch due to 561 instead of BranchId  -- again doing BranchId due to 631
                    ReportDataSource rptdatasource1 = new ReportDataSource("ReportSetup", appbl.GetReportSetup());
                    ReportViewer12.LocalReport.DataSources.Add(rptdatasource);
                    ReportViewer12.LocalReport.DataSources.Add(rptdatasource1);
                    ReportViewer12.LocalReport.Refresh();
                }
            }
        }

    }
}