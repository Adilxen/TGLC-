using MiddleLayer;
using Salon_Portal.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

using System.Threading.Tasks;

namespace Salon_Portal
{
    public partial class AttendanceViewForm : System.Web.UI.Page
    {
        AttendanceViewBL attendancebl = new AttendanceViewBL();
        private string BranchId;
        private int userId;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];
                BranchId = (string)Session["UserBranch"];
            }
            if (!Page.IsPostBack)
            {
                GetAttendance(Convert.ToInt32(BranchId));
                GetPageNo();
                GetTotalRecords();
            }
        }
        protected string FormatSaleDate(string saleDateString)
        {
            return Cls_Common.formateDate(saleDateString);
        }

        public void GetAttendance(int BranchId)
        {
            grdAttendance.DataSource = attendancebl.GetAttendance(BranchId);
            grdAttendance.DataBind();
        }

        public void GetPageNo()
        {
            ddlPageNo.Items.Clear();
            DataTable dt = attendancebl.GetAttendance(Convert.ToInt32(BranchId));
            if (dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else
            {
                lblNoRecordsFound.Visible = true;
                grdAttendance.DataSource = null;
                grdAttendance.DataBind();
            }
        }

        public void GetTotalRecords()
        {
            DataTable dt = attendancebl.GetAttendance(Convert.ToInt32(BranchId));
            if (dt.Rows.Count > 0)
            {
                lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][10].ToString();
            }
            else
            {
                return;
            }

        }

        protected void drpSearchby_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "3")
            {
                txtDatePicker.Visible = true;
                txtSearch.Visible = false;
                txtSearch.Text = string.Empty;
            }
            else
            {
                txtDatePicker.Visible = false;
                txtSearch.Visible = true;
                txtDatePicker.Text = string.Empty;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdAttendance.DataSource = attendancebl.AttendanceSearchFilter(txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdAttendance.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdAttendance.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][10].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                    for (int i = 1; i <= Page; i++)
                    {
                        ListItem item = new ListItem(i.ToString(), i.ToString());
                        ddlPageNo.Items.Add(item);
                        lblNoRecordsFound.Visible = false;
                    }
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    grdAttendance.DataSource = null;
                    grdAttendance.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdAttendance.DataSource = attendancebl.AttendanceSearchFilter("", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdAttendance.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdAttendance.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][10].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                    for (int i = 1; i <= Page; i++)
                    {
                        ListItem item = new ListItem(i.ToString(), i.ToString());
                        ddlPageNo.Items.Add(item);
                        lblNoRecordsFound.Visible = false;
                    }
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    grdAttendance.DataSource = null;
                    grdAttendance.DataBind();
                    return;
                }
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdAttendance.DataSource = attendancebl.AttendanceSearchFilter("", "", txtDatePicker.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdAttendance.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdAttendance.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][10].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                    for (int i = 1; i <= Page; i++)
                    {
                        ListItem item = new ListItem(i.ToString(), i.ToString());
                        ddlPageNo.Items.Add(item);
                        lblNoRecordsFound.Visible = false;
                    }
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    grdAttendance.DataSource = null;
                    grdAttendance.DataBind();
                    return;
                }
            }
            else
            {
                grdAttendance.DataSource = attendancebl.AttendanceSearchFilter("", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdAttendance.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdAttendance.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][10].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                    for (int i = 1; i <= Page; i++)
                    {
                        ListItem item = new ListItem(i.ToString(), i.ToString());
                        ddlPageNo.Items.Add(item);
                        lblNoRecordsFound.Visible = false;
                    }
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    grdAttendance.DataSource = null;
                    grdAttendance.DataBind();
                    return;
                }
            }
        }

        public void GetPageNoFilter()
        {
            if (drpSearchby.SelectedValue == "1")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = attendancebl.AttendanceSearchFilter(txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = attendancebl.AttendanceSearchFilter("", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = attendancebl.AttendanceSearchFilter("", "", txtDatePicker.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
            else
            {
                ddlPageNo.Items.Clear();
                DataTable dt = attendancebl.AttendanceSearchFilter("", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][11].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
            }
        }

        protected void drpNoofRecord_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdAttendance.DataSource = attendancebl.AttendanceSearchFilter(txtSearch.Text, "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAttendance.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdAttendance.DataSource = attendancebl.AttendanceSearchFilter("", txtSearch.Text, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAttendance.DataBind();
                GetPageNoFilter();
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdAttendance.DataSource = attendancebl.AttendanceSearchFilter("", "", txtDatePicker.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAttendance.DataBind();
                GetPageNoFilter();
            }
            else
            {
                grdAttendance.DataSource = attendancebl.AttendanceSearchFilter("", "", "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAttendance.DataBind();
                GetPageNoFilter();
            }
        }

        protected void ddlPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdAttendance.DataSource = attendancebl.AttendanceSearchFilter(txtSearch.Text, "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAttendance.DataBind();
            }
            else if (drpSearchby.SelectedValue == "2")
            {
                grdAttendance.DataSource = attendancebl.AttendanceSearchFilter("", txtSearch.Text, "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAttendance.DataBind();
            }
            else if (drpSearchby.SelectedValue == "3")
            {
                grdAttendance.DataSource = attendancebl.AttendanceSearchFilter("", "", txtDatePicker.Text, Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAttendance.DataBind();
            }
            else
            {
                grdAttendance.DataSource = attendancebl.AttendanceSearchFilter("", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdAttendance.DataBind();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            drpSearchby.SelectedIndex = 0;
            txtDatePicker.Visible = false;
            txtSearch.Visible = true;
            txtSearch.Text = string.Empty;
            GetAttendance(Convert.ToInt32(BranchId));
            GetPageNo();
            GetTotalRecords();
            drpNoofRecord.SelectedIndex = 0;
            ddlPageNo.SelectedIndex = 0;
            lblNoRecordsFound.Visible = false;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Session.Remove("dtinsertAttendance");
            Session.Remove("PageMode");
            Response.Redirect("AddAttendanceForm.aspx");
        }

        protected void grdAttendance_RowEditing(object sender, GridViewEditEventArgs e)
        {
            Session.Remove("dtinsertAttendance");
            grdAttendance.EditIndex = e.NewEditIndex;
            Session["PageMode"] = Convert.ToChar("U");
            Session["Attendanceid"] = ((HiddenField)grdAttendance.Rows[e.NewEditIndex].Cells[0].FindControl("hdnAttendanceid")).Value;
            Response.Redirect("AddAttendanceForm.aspx");
        }

        protected void btnMigrate_Click(object sender, EventArgs e)
        {
            try
            {
                // Increase timeout for long transfers
                Server.ScriptTimeout = 600; // seconds (10 minutes)

                string result = attendancebl.TransferAttendanceData();

                // Refresh grid after successful migration
                GetAttendance(Convert.ToInt32(BranchId));
                GetPageNo();
                GetTotalRecords();

                ScriptManager.RegisterStartupScript(this, GetType(), "success",
                    $"alert('{result}');", true);
            }
            catch (Exception ex)
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "error",
                    $"alert('Error: {ex.Message}');", true);
            }
        }





        //private async Task CallApi()
        //{
        //    string apiUrl = "https://localhost:7094/api/Attendance/TransferData"; // <-- Local API
        //    //string apiUrl = "http://xenasys-001-site12.atempurl.com/api/Attendance/TransferData"; // <-- Production API

        //    try
        //    {
        //        // Ignore SSL certificate validation (for localhost testing only)
        //        ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        //        HttpClientHandler handler = new HttpClientHandler();
        //        handler.ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true;

        //        using (HttpClient client = new HttpClient(handler))
        //        {
        //            client.Timeout = TimeSpan.FromMinutes(5); // increase timeout for large data

        //            HttpResponseMessage response = await client.PostAsync(apiUrl, null);

        //            if (response.IsSuccessStatusCode)
        //            {
        //                string result = await response.Content.ReadAsStringAsync();

        //                ScriptManager.RegisterStartupScript(this, GetType(), "success",
        //                    $"alert('Attendance data transferred successfully!\\nServer Response: {result}');", true);
        //            }
        //            else
        //            {
        //                ScriptManager.RegisterStartupScript(this, GetType(), "fail",
        //                    $"alert('API call failed. Status: {response.StatusCode}');", true);
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ScriptManager.RegisterStartupScript(this, GetType(), "exception",
        //            $"alert('Exception occurred: {ex.Message}');", true);
        //    }
        //}

    }
}