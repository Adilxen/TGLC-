using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using MiddleLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static Salon_Portal.Common.Cls_Common;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace Salon_Portal
{
    public partial class AddAttendanceForm : System.Web.UI.Page
    {
        AppointmentAddBL appointAddbl = new AppointmentAddBL();
        AttendanceAddBL addattendancebl = new AttendanceAddBL();
        private int userId;
        private string BranchId;
        char PageMode;
        private int EmployeeId;
        protected void Page_Load(object sender, EventArgs e)
        {
            TimeZoneInfo pstTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time");
            TimeZoneInfo pktTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time");
            DateTime currentTimePST = TimeZoneInfo.ConvertTime(DateTime.Now, pstTimeZone);
            DateTime minDatePKT = currentTimePST.AddHours(12).AddDays(-1); // Add 5 hours for PKT
            DateTime maxDatePKT = currentTimePST.AddHours(12);
            PageMode = Convert.ToChar(Session["PageMode"]);
            if (!Page.IsPostBack)
            {
                if (PageMode != 'U')
                {

                    if (Session["UserBranch"] != null)
                    {
                        if (Session["UserBranch"].ToString() != "0")
                        {
                            txtInDate.Attributes["min"] = maxDatePKT.ToString("yyyy-MM-dd");
                            txtInDate.Attributes["max"] = maxDatePKT.ToString("yyyy-MM-dd");
                            txtInDate.Text = maxDatePKT.ToString("yyyy-MM-dd");

                            txtOutDate.Attributes["min"] = maxDatePKT.ToString("yyyy-MM-dd");
                            txtOutDate.Attributes["max"] = maxDatePKT.ToString("yyyy-MM-dd");
                            //txtOutDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
                        }
                        else
                        {
                            txtInDate.Attributes["max"] = maxDatePKT.ToString("yyyy-MM-dd");
                            txtInDate.Text = maxDatePKT.ToString("yyyy-MM-dd");
                            txtOutDate.Attributes["max"] = maxDatePKT.ToString("yyyy-MM-dd");
                        }
                    }

                }
                else
                {
                    if (Session["Attendanceid"] != null)
                    {
                        DataTable dt = addattendancebl.GetAttendanceDataForEdit(Convert.ToInt32(Session["Attendanceid"].ToString()));
                        txtInDate.Attributes["min"] = Convert.ToDateTime(dt.Rows[0]["In_Date"]).ToString("yyyy-MM-dd");
                        txtInDate.Attributes["max"] = Convert.ToDateTime(dt.Rows[0]["In_Date"]).ToString("yyyy-MM-dd");

                        if (Session["UserBranch"] != null)
                        {
                            if (Session["UserBranch"].ToString() != "0")
                            {
                                txtOutDate.Attributes["min"] = Convert.ToDateTime(dt.Rows[0]["In_Date"]).ToString("yyyy-MM-dd");
                                //txtOutDate.Attributes["max"] = DateTime.Today.ToString("yyyy-MM-dd");
                                if (Convert.ToDateTime(dt.Rows[0]["In_Date"]) < DateTime.Today)
                                {

                                    txtOutDate.Attributes["max"] = Convert.ToDateTime(dt.Rows[0]["In_Date"]).AddDays(+1).ToString("yyyy-MM-dd");

                                }
                                else
                                {
                                    txtOutDate.Attributes["max"] = maxDatePKT.ToString("yyyy-MM-dd");
                                }
                            }
                            else
                            {
                                txtOutDate.Attributes["min"] = Convert.ToDateTime(dt.Rows[0]["In_Date"]).ToString("yyyy-MM-dd");
                            }
                        }


                    }
                }
                GetBranch();
            }

            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];

                if (Session["UserBranch"].ToString() == "0")
                {
                    if (!IsPostBack)
                    {
                        ddlbranch.Enabled = true;
                    }

                }
                else
                {
                    BranchId = (string)Session["UserBranch"];
                    ddlbranch.SelectedValue = Convert.ToString(BranchId);
                }

            }
            if (!Page.IsPostBack)
            {
                GetEmployeeLookup();

                if (PageMode != 'U')
                {
                    //GetService();
                }
                else
                {
                    lblheading.Text = "Edit Attendance";
                    //GetService();
                    GetAttendanceDataForEdit();
                }
            }

            if (Session["PageMode"] != null)
            {
                char sessionPageModeChar = (char)(Session["PageMode"]);
                sessionPageModeHidden.Value = sessionPageModeChar.ToString();
            }
            else
            {
                sessionPageModeHidden.Value = " "; // Set a default value if Session["PageMode"] is null
            }

        }
        public void GetBranch()
        {
            try
            {
                DataTable dt = appointAddbl.GetBranch();
                // Create a new row for the "Please select" option
                DataRow dr = dt.NewRow();
                dr["Branch_Name"] = "Please Select An Option";
                dr["Id"] = 0;

                // Insert the new row at the top of the DataTable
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
        public void GetEmployeeLookup()
        {
            DataTable dt;
            if (Session["UserBranch"] != null) //added due to FS-613
            {
                if (Session["UserBranch"].ToString() != "0")
                {
                    dt = addattendancebl.AdminGetEmployees(Convert.ToInt32(ddlbranch.SelectedValue));
                }
                else
                {
                    dt = addattendancebl.AdminGetEmployees(Convert.ToInt32(0));
                }
            }

            dt = addattendancebl.AdminGetEmployees(Convert.ToInt32(ddlbranch.SelectedValue));
            if (dt != null && dt.Rows.Count > 0)
            {
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
                //UpdatePanel1.Update();
            }
            else
            {
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
                //UpdatePanel1.Update();
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (drpsearchby.SelectedValue == "0")
            {
                dt = addattendancebl.FilterEmployee("", "", "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(10));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
            }
            if (drpsearchby.SelectedValue == "1")
            {
                dt = addattendancebl.FilterEmployee(txtSearch.Text, "", "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
            }
            else if (drpsearchby.SelectedValue == "2")
            {
                dt = addattendancebl.FilterEmployee("", txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
            }
            else if (drpsearchby.SelectedValue == "3")
            {
                dt = addattendancebl.FilterEmployee("", "", txtSearch.Text, "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
            }
            if (grdEmployee.Rows.Count == 0)
            {

                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
            }
            else
            {
                lblNoRecordsFound.Visible = false;
            }
        }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            lblNoRecordsFound.Visible = false;
            GetEmployeeLookup();
            drpsearchby.SelectedIndex = 0;
        }
        protected void chkSelect_CheckedChanged(object sender, EventArgs e)
        {
            lblmsg.Text = string.Empty;
            lblerror.Text = string.Empty;
            lblSelectEmpMsg.Text = string.Empty;
            RadioButton chkSelect = (RadioButton)sender;
            GridViewRow row = (GridViewRow)chkSelect.NamingContainer;
            Label lblEmpCode = (Label)row.FindControl("lblEmpCode");
            //Label lblEmpName = (Label)row.FindControl("lblEmpName");
            //Label lblEmpPhoneNo = (Label)row.FindControl("lblEmpPhoneNo");
            HiddenField hdnEmployeeId = (HiddenField)row.FindControl("hdnEmployeeId");
            Session["hdnEmployeeId"] = Convert.ToInt32(hdnEmployeeId.Value);
            DataTable dt = addattendancebl.AdminGetEmployees(Convert.ToInt32(ddlbranch.SelectedValue));
            DataRow dr = dt.NewRow();
            dr["Employee_Name"] = "";
            dr["Employee_Id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            ddlEmployeeName.DataSource = dt;
            ddlEmployeeName.DataTextField = "Employee_Name";
            ddlEmployeeName.DataValueField = "Employee_Id";
            ddlEmployeeName.DataBind();
            if (chkSelect.Checked)
            {
                if (Session["UserBranch"].ToString() == "0")
                {
                    DataTable dtbranch = addattendancebl.GetEmpBranch(Convert.ToInt32(hdnEmployeeId.Value));
                    ddlbranch.SelectedValue = dtbranch.Rows[0]["Branch_Id"].ToString();
                    ddlbranch.Enabled = false;
                    DataTable dt3 = addattendancebl.AdminGetEmployees(Convert.ToInt32(ddlbranch.SelectedValue));
                    DataRow dr3 = dt3.NewRow();
                    dr3["Employee_Name"] = "";
                    dr3["Employee_Id"] = "0";
                    dt3.Rows.InsertAt(dr3, 0);
                    ddlEmployeeName.DataSource = dt3;
                    ddlEmployeeName.DataTextField = "Employee_Name";
                    ddlEmployeeName.DataValueField = "Employee_Id";
                    ddlEmployeeName.DataBind();
                }
                if (ddlbranch.SelectedValue != "0" && txtInDate.Text != "")
                {
                    DataTable dtcheck = addattendancebl.CheckEmpAttendance(Convert.ToInt32(hdnEmployeeId.Value), txtInDate.Text);
                    if (dtcheck != null && dtcheck.Rows.Count > 0)
                    {
                        //chkisOff.Checked = Convert.ToBoolean(dtcheck.Rows[0]["IsOff"].ToString());
                        if (Convert.ToBoolean(dtcheck.Rows[0]["IsOff"].ToString())) //added leave option
                        {
                            lblerror.Text = "Employee Off Marked for Today";
                            //txtInDate.Enabled = false;
                            //txtOutDate.Enabled = false;
                            //txtInTime.Enabled = false;
                            //txtOutTime.Enabled = false;
                            //txtInTime.Text = string.Empty;
                            //txtOutTime.Text = string.Empty;
                            return;
                        }
                        DataTable dtIsRec = addattendancebl.CheckEmployeeIsRecoverable(Convert.ToInt32(hdnEmployeeId.Value));
                        DataTable dtIsOff = addattendancebl.CheckEmployeeIsOff(Convert.ToInt32(hdnEmployeeId.Value), Convert.ToDateTime(txtInDate.Text));
                        int IsRec = 0;
                        int IsOff = 0;
                        if (dtIsRec != null && dtIsRec.Rows.Count > 0)
                        {
                            IsRec = Convert.ToInt32(dtIsRec.Rows.Count);

                        }
                        if (dtIsOff != null && dtIsOff.Rows.Count > 0)
                        {
                            IsOff = Convert.ToInt32(dtIsOff.Rows.Count);
                        }
                        if (IsRec > 0)
                        {
                            int result = IsRec + IsOff;
                            if (result >= 4)
                            {
                                divchkisOff.Visible = false;
                            }
                        }

                        string intime = dtcheck.Rows[0]["In_Time"].ToString();
                        string outtime = dtcheck.Rows[0]["Out_Time"].ToString();
                        if (intime != "" && outtime != "")
                        {
                            lblerror.Text = "Employee Attendance Already Marked for Today";
                            txtEmpCode.Text = string.Empty;
                            ddlEmployeeName.SelectedValue = "0";


                            foreach (GridViewRow gridViewRow in grdEmployee.Rows)
                            {
                                if (gridViewRow != row)
                                {
                                    RadioButton otherCheckbox = (RadioButton)gridViewRow.FindControl("chkSelect");
                                    otherCheckbox.Checked = false;
                                }
                            }

                            return;
                        }

                        Session["PageMode"] = Convert.ToChar("U");
                        Session["Attendanceid"] = dtcheck.Rows[0]["Attendance_Id"].ToString();
                        ddlEmployeeName.SelectedValue = hdnEmployeeId.Value;
                        txtEmpCode.Text = dtcheck.Rows[0]["Employee_Code"].ToString();
                        txtInDate.Text = Convert.ToDateTime(dtcheck.Rows[0]["In_Date"]).ToString("yyyy-MM-dd");
                        txtInTime.Text = intime;
                        txtOutTime.Text = outtime;
                        txtEmpCode.Enabled = false;
                        txtInDate.Enabled = false;
                        txtInTime.Enabled = false;

                        if (Session["UserBranch"] != null)
                        {
                            if (Session["UserBranch"].ToString() != "0")
                            {
                                DateTime serverTime = DateTime.Now;
                                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                                txtOutDate.Attributes["min"] = Convert.ToDateTime(dtcheck.Rows[0]["In_Date"]).ToString("yyyy-MM-dd");
                                txtOutDate.Attributes["max"] = userTime.ToString("yyyy-MM-dd");
                            }
                        }

                        if (Session["PageMode"] != null)
                        {
                            char sessionPageModeChar = (char)(Session["PageMode"]);
                            sessionPageModeHidden.Value = sessionPageModeChar.ToString();
                        }

                    }
                    else
                    {
                        DataTable dtIsRec = addattendancebl.CheckEmployeeIsRecoverable(Convert.ToInt32(hdnEmployeeId.Value));
                        DataTable dtIsOff = addattendancebl.CheckEmployeeIsOff(Convert.ToInt32(hdnEmployeeId.Value), Convert.ToDateTime(txtInDate.Text));
                        int IsRec = 0;
                        int IsOff = 0;
                        if (dtIsRec != null && dtIsRec.Rows.Count > 0)
                        {
                            IsRec = Convert.ToInt32(dtIsRec.Rows.Count);

                        }
                        if (dtIsOff != null && dtIsOff.Rows.Count > 0)
                        {
                            IsOff = Convert.ToInt32(dtIsOff.Rows.Count);
                        }
                        if (IsRec > 0 || IsOff > 0)
                        {
                            int result = IsRec + IsOff;
                            if (result >= 4)
                            {
                                divchkisOff.Visible = false;
                            }
                        }

                        //string date =  DateTime.Now.AddMonths(-1).ToString("yyyy-MM-dd");
                        txtEmpCode.Text = lblEmpCode.Text;
                        ddlEmployeeName.SelectedValue = hdnEmployeeId.Value;
                    }
                }
                else
                {
                    if (ddlbranch.SelectedValue == "0")
                    {
                        lblBranchErrMsg.Text = "Please Select Branch";
                    }
                    if (txtInDate.Text == "")
                    {
                        lblInDateMsg.Text = "Please Select Date";
                    }
                    return;
                }


                // Uncheck all other RadioButtons in the GridView
                foreach (GridViewRow gridViewRow in grdEmployee.Rows)
                {
                    if (gridViewRow != row)
                    {
                        RadioButton otherCheckbox = (RadioButton)gridViewRow.FindControl("chkSelect");
                        otherCheckbox.Checked = false;
                    }
                }
            }
            ddlEmployeeName.Enabled = false;
            txtEmpCode.Enabled = false;
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblSelectEmpMsg.Text = string.Empty;
            lblmsg.Text = string.Empty;
            lblInDateMsg.Text = string.Empty;
            lblOutDateMsg.Text = string.Empty;
            lblInTimeMsg.Text = string.Empty;
            lblOuttimeMsg.Text = string.Empty;
            lblBranchErrMsg.Text = string.Empty;
            lblEmpCodeMsg.Text = string.Empty;
            ddlEmployeeNameMsg.Text = string.Empty;

            


            if (PageMode != 'U')
            {
                if (chkisOff.Checked)
                {
                    if (txtEmpCode.Text != "" && ddlEmployeeName.SelectedValue != "0" && txtInDate.Text != "")
                    {
                        DataTable dt = addattendancebl.CheckEmployeeJoining(txtEmpCode.Text);
                        DateTime joinDate = DateTime.Parse(dt.Rows[0]["Joining_Date"].ToString());
                        DateTime attdatde = DateTime.Parse(txtInDate.Text);
                        if (joinDate > attdatde)
                        {
                            lblInDateMsg.Text = "The In Date should not be less than the Joining Date";
                            return;
                        }
                        TimeSpan? inTime = null; // Initialize it as null by default incase user mark in attendance only at save time
                        if (!string.IsNullOrEmpty(txtInTime.Text))
                        {
                            inTime = TimeSpan.Parse(txtInTime.Text);
                        }

                        TimeSpan? outTime = null; // Initialize it as null by default incase user mark in attendance only at save time
                        if (!string.IsNullOrEmpty(txtOutTime.Text))
                        {
                            outTime = TimeSpan.Parse(txtOutTime.Text);
                        }
                        addattendancebl.SaveAttendance(Convert.ToInt32(ddlEmployeeName.SelectedValue), DateTime.Parse(txtInDate.Text), DateTime.Parse(txtOutDate.Text), inTime, outTime, Convert.ToInt32(ddlbranch.SelectedValue), 1, userId);
                    }
                    else
                    {
                        if (txtEmpCode.Text == "")
                        {
                            lblSelectEmpMsg.Text = "Please Select Employee";
                        }
                        if (ddlEmployeeName.SelectedValue == "0")
                        {
                            lblSelectEmpMsg.Text = "Please Select Employee";
                        }
                        if (txtInDate.Text == "")
                        {
                            lblInDateMsg.Text = "Please Select Date";
                        }
                        return;
                    }
                    reset();
                    lblmsg.Text = "Record Saved Successfully";
                }
                else
                {
                    if (txtEmpCode.Text != "" && ddlEmployeeName.SelectedValue != "0" && txtInDate.Text != "" && txtInTime.Text != "")
                    {
                        DataTable dt = addattendancebl.CheckEmployeeJoining(txtEmpCode.Text);
                        DateTime joinDate = DateTime.Parse(dt.Rows[0]["Joining_Date"].ToString());
                        DateTime attdatde = DateTime.Parse(txtInDate.Text);

                        if (joinDate > attdatde)
                        {
                            lblInDateMsg.Text = "The In Date should not be less than the Joining Date";
                            return;
                        }

                        if (txtOutDate.Text != "")
                        {
                            DateTime indate;
                            DateTime outdate;

                            if (DateTime.TryParse(txtInDate.Text, out indate) && DateTime.TryParse(txtOutDate.Text, out outdate))
                            {
                                if (outdate >= indate)
                                {

                                }
                                else
                                {
                                    lblOutDateMsg.Text = "Please Select Correct Out Date";
                                    return;
                                }
                            }
                        }


                        if (txtOutTime.Text != "" && txtOutDate.Text != "")
                        {
                            DateTime intime;
                            DateTime outtime;

                            //if (DateTime.TryParse(txtInTime.Text, out intime) && DateTime.TryParse(txtOutTime.Text, out outtime))
                            if (DateTime.TryParse(txtInDate.Text + " " + txtInTime.Text, out intime) && DateTime.TryParse(txtOutDate.Text + " " + txtOutTime.Text, out outtime))
                            {
                                if (outtime > intime)
                                {
                                    //lblOuttimeMsg.Text = "Please Select Correct Out Time";
                                }
                                else
                                {
                                    lblOuttimeMsg.Text = "Please Select Correct Out Time";
                                    return;
                                }
                            }
                        }
                        else
                        {
                            if (txtOutTime.Text != "" && txtOutDate.Text == "")
                            {
                                lblOutDateMsg.Text = "Please Select Out Date";
                                return;
                            }
                        }

                        DateTime? outDate = null; // Initialize it as null by default incase user mark in attendance only at save time
                        if (!string.IsNullOrEmpty(txtOutDate.Text))
                        {
                            outDate = DateTime.Parse(txtOutDate.Text);
                        }

                        TimeSpan? outTime = null; // Initialize it as null by default incase user mark in attendance only at save time
                        if (!string.IsNullOrEmpty(txtOutTime.Text))
                        {
                            outTime = TimeSpan.Parse(txtOutTime.Text);
                        }
                        addattendancebl.SaveAttendance(Convert.ToInt32(ddlEmployeeName.SelectedValue), DateTime.Parse(txtInDate.Text), outDate, TimeSpan.Parse(txtInTime.Text), /*TimeSpan.Parse(txtOutTime.Text)*/ outTime, Convert.ToInt32(ddlbranch.SelectedValue), 0, userId);
                    }
                    else
                    {
                        if (txtEmpCode.Text == "")
                        {
                            lblSelectEmpMsg.Text = "Please Select Employee";
                        }
                        if (ddlEmployeeName.SelectedValue == "0")
                        {
                            lblSelectEmpMsg.Text = "Please Select Employee";
                        }
                        if (txtInDate.Text == "")
                        {
                            lblInDateMsg.Text = "Please Select Date";
                        }
                        if (txtInTime.Text == "")
                        {
                            lblInTimeMsg.Text = "Please Select In Time";
                        }
                        return;
                    }
                    reset();
                    lblmsg.Text = "Record Saved Successfully";
                    //Session.Remove("PageMode");
                }

            }

            if (PageMode == 'U')
            {
                if (chkisOff.Checked)
                {
                    if (txtEmpCode.Text != "" && ddlEmployeeName.SelectedValue != "0" && txtInDate.Text != "" && txtOutDate.Text != "")
                    {
                        DataTable dt = addattendancebl.CheckEmployeeJoining(txtEmpCode.Text);
                        DateTime joinDate = DateTime.Parse(dt.Rows[0]["Joining_Date"].ToString());
                        DateTime attdatde = DateTime.Parse(txtInDate.Text);
                        lblInDateMsg.Text = string.Empty;
                        lblOutDateMsg.Text = string.Empty;

                        if (joinDate > attdatde)
                        {
                            lblInDateMsg.Text = "The In Date should not be less than the Joining Date";
                            return;
                        }

                        TimeSpan? inTime = null; // Initialize it as null by default incase user mark in attendance only at save time
                        if (!string.IsNullOrEmpty(txtInTime.Text))
                        {
                            inTime = TimeSpan.Parse(txtInTime.Text);
                        }

                        TimeSpan? outTime = null; // Initialize it as null by default incase user mark in attendance only at save time
                        if (!string.IsNullOrEmpty(txtOutTime.Text))
                        {
                            outTime = TimeSpan.Parse(txtOutTime.Text);
                        }
                        addattendancebl.UpdateAttendance(Convert.ToInt32(Session["Attendanceid"].ToString()), Convert.ToInt32(ddlEmployeeName.SelectedValue), DateTime.Parse(txtInDate.Text), DateTime.Parse(txtOutDate.Text), inTime, outTime, Convert.ToInt32(ddlbranch.SelectedValue), 1, userId);
                    }
                    else
                    {
                        if (txtEmpCode.Text == "")
                        {
                            lblSelectEmpMsg.Text = "Please Select Employee";
                        }
                        if (ddlEmployeeName.SelectedValue == "0")
                        {
                            lblSelectEmpMsg.Text = "Please Select Employee";
                        }
                        if (txtInDate.Text == "")
                        {
                            lblInDateMsg.Text = "Please Select Date";
                        }
                        if (txtOutDate.Text == "")
                        {
                            lblOutDateMsg.Text = "Please Select Date";
                        }
                        return;
                    }
                    reset();
                    lblmsg.Text = "Record Saved Successfully";
                    //Session.Remove("PageMode");
                }
                else
                {
                    if (txtEmpCode.Text != "" && ddlEmployeeName.SelectedValue != "0" && txtInDate.Text != "" && txtInTime.Text != "" && txtOutDate.Text != "" && txtOutTime.Text != "")
                    {
                        DataTable dt = addattendancebl.CheckEmployeeJoining(txtEmpCode.Text);
                        DateTime joinDate = DateTime.Parse(dt.Rows[0]["Joining_Date"].ToString());
                        DateTime attdatde = DateTime.Parse(txtInDate.Text);
                        lblInDateMsg.Text = string.Empty;
                        lblOutDateMsg.Text = string.Empty;
                        if (joinDate > attdatde)
                        {
                            lblInDateMsg.Text = "The In Date should not be less than the Joining Date";
                            return;
                        }
                        if (txtOutDate.Text != "")
                        {
                            DateTime indate;
                            DateTime outdate;

                            if (DateTime.TryParse(txtInDate.Text, out indate) && DateTime.TryParse(txtOutDate.Text, out outdate))
                            {
                                if (outdate >= indate)
                                {

                                }
                                else
                                {
                                    lblOutDateMsg.Text = "Please Select Correct Out Date";
                                    return;
                                }
                            }
                        }


                        if (txtOutTime.Text != "")
                        {
                            DateTime intime;
                            DateTime outtime;

                            //if (DateTime.TryParse(txtInTime.Text, out intime) && DateTime.TryParse(txtOutTime.Text, out outtime))
                            if (DateTime.TryParse(txtInDate.Text + " " + txtInTime.Text, out intime) && DateTime.TryParse(txtOutDate.Text + " " + txtOutTime.Text, out outtime))
                            {
                                if (outtime > intime)
                                {
                                    //lblOuttimeMsg.Text = "Please Select Correct Out Time";
                                }
                                else
                                {
                                    lblOuttimeMsg.Text = "Please Select Correct Out Time";
                                    return;
                                }
                            }
                        }



                        DateTime? outDate = null; // Initialize it as null by default incase user mark in attendance only at save time
                        if (!string.IsNullOrEmpty(txtOutDate.Text))
                        {
                            outDate = DateTime.Parse(txtOutDate.Text);
                        }

                        TimeSpan? outTime = null; // Initialize it as null by default incase user mark in attendance only at save time
                        if (!string.IsNullOrEmpty(txtOutTime.Text))
                        {
                            outTime = TimeSpan.Parse(txtOutTime.Text);
                        }
                        addattendancebl.UpdateAttendance(Convert.ToInt32(Session["Attendanceid"].ToString()), Convert.ToInt32(ddlEmployeeName.SelectedValue), DateTime.Parse(txtInDate.Text), outDate, TimeSpan.Parse(txtInTime.Text), /*TimeSpan.Parse(txtOutTime.Text)*/ outTime, Convert.ToInt32(ddlbranch.SelectedValue), 0, userId);
                    }
                    else
                    {
                        if (txtEmpCode.Text == "")
                        {
                            lblSelectEmpMsg.Text = "Please Select Employee";
                        }
                        if (ddlEmployeeName.SelectedValue == "0")
                        {
                            lblSelectEmpMsg.Text = "Please Select Employee";
                        }
                        if (txtInDate.Text == "")
                        {
                            lblInDateMsg.Text = "Please Select Date";
                        }
                        if (txtInTime.Text == "")
                        {
                            lblInTimeMsg.Text = "Please Select In Time";
                        }
                        if (txtOutDate.Text == "")
                        {
                            lblOutDateMsg.Text = "Please Select Date";
                        }
                        if (txtOutTime.Text == "")
                        {
                            lblOuttimeMsg.Text = "Please Select Out Time";
                        }
                        return;
                    }
                    reset();
                    lblmsg.Text = "Record Saved Successfully";
                    //Session.Remove("PageMode");
                }

            }
        }

        public void GetAttendanceDataForEdit()
        {
            DataTable dt = addattendancebl.GetAttendanceDataForEdit(Convert.ToInt32(Session["Attendanceid"].ToString()));
            if (Convert.ToBoolean(dt.Rows[0]["IsOff"].ToString())) //added leave option
            {
                lblerror.Text = "Employee Off Marked for Today";
                return;
                //txtInDate.Enabled = false;
                //txtOutDate.Enabled = false;
                //txtInTime.Enabled = false;
                //txtOutTime.Enabled = false;
                //txtInTime.Text = string.Empty;
                //txtOutTime.Text = string.Empty;
            }
            txtEmpCode.Text = dt.Rows[0]["Employee_Code"].ToString();
            DataTable dt1 = addattendancebl.AdminGetEmployees(Convert.ToInt32(ddlbranch.SelectedValue));
            DataRow dr = dt1.NewRow();
            dr["Employee_Name"] = "";
            dr["Employee_Id"] = "0";
            dt1.Rows.InsertAt(dr, 0);
            ddlEmployeeName.DataSource = dt1;
            ddlEmployeeName.DataTextField = "Employee_Name";
            ddlEmployeeName.DataValueField = "Employee_Id";
            ddlEmployeeName.DataBind();
            ddlEmployeeName.SelectedValue = dt.Rows[0]["Employee_Id"].ToString();
            DataTable dtIsRec = addattendancebl.CheckEmployeeIsRecoverable(Convert.ToInt32(dt.Rows[0]["Employee_Id"].ToString()));
            DataTable dtIsOff = addattendancebl.CheckEmployeeIsOff(Convert.ToInt32(dt.Rows[0]["Employee_Id"].ToString()), Convert.ToDateTime(dt.Rows[0]["In_Date"].ToString()));
            int IsRec = 0;
            int IsOff = 0;
            if (dtIsRec != null && dtIsRec.Rows.Count > 0)
            {
                IsRec = Convert.ToInt32(dtIsRec.Rows.Count);

            }
            if (dtIsOff != null && dtIsOff.Rows.Count > 0)
            {
                IsOff = Convert.ToInt32(dtIsOff.Rows.Count);
            }
            if (IsRec > 0 || IsOff > 0)
            {
                int result = IsRec + IsOff;
                if (result >= 4)
                {
                    divchkisOff.Visible = false;
                }
            }
            txtInDate.Text = Convert.ToDateTime(dt.Rows[0]["In_Date"]).ToString("yyyy-MM-dd");
            if (dt.Rows[0]["Out_Date"].ToString() != "")
            {
                txtOutDate.Text = Convert.ToDateTime(dt.Rows[0]["Out_Date"]).ToString("yyyy-MM-dd");
            }
            txtInDate.Enabled = false;
            txtInTime.Text = dt.Rows[0]["In_Time"].ToString();
            txtInTime.Enabled = false;
            txtOutTime.Text = dt.Rows[0]["Out_Time"].ToString();
            //GetBranch();
            ddlbranch.SelectedValue = dt.Rows[0]["Branch_Id"].ToString();
            ddlbranch.Enabled = false;
            chkisOff.Checked = Convert.ToBoolean(dt.Rows[0]["IsOff"].ToString());
            
            if (dt.Rows[0]["In_Time"].ToString() != "" && dt.Rows[0]["Out_Time"].ToString() != "")
            {
                txtInDate.Enabled = false;
                txtOutDate.Enabled = false;
                txtInTime.Enabled = false;
                txtOutTime.Enabled = false;
                string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                btnSave.Enabled = false;

            }
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);

            DateTime inDate = Convert.ToDateTime(dt.Rows[0]["In_Date"]);
            DateTime currentDate = userTime; // Current_Date
            TimeSpan difference = currentDate - inDate;
            int daysDifference = difference.Days;

            if (Session["UserBranch"] != null)
            {
                if (Session["UserBranch"].ToString() != "0")
                {
                    if (daysDifference > 1)
                    {
                        txtInDate.Enabled = false;
                        txtOutDate.Enabled = false;
                        txtInTime.Enabled = false;
                        txtOutTime.Enabled = false;
                        string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                        btnSave.Enabled = false;

                    }
                }
            }


            //DateTime inDate1 = Convert.ToDateTime(dt.Rows[0]["In_Date"]);

            // DateTime compareDate = DateTime.ParseExact("2023/09/11", "yyyy/MM/dd", CultureInfo.InvariantCulture);

            // if (inDate1 >= compareDate)
            // {
            //     txtInDate.Enabled = false;
            //     txtOutDate.Enabled = false;
            //     txtInTime.Enabled = false;
            //     txtOutTime.Enabled = false;
            //     string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
            //     Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
            //     btnSave.Enabled = false;
            // }

        }



        public void reset()
        {
            //Label Messages
            lblSelectEmpMsg.Text = string.Empty;
            lblerror.Text = string.Empty;
            lblmsg.Text = string.Empty;
            lblInDateMsg.Text = string.Empty;
            lblOutDateMsg.Text = string.Empty;
            lblInTimeMsg.Text = string.Empty;
            lblOuttimeMsg.Text = string.Empty;
            lblBranchErrMsg.Text = string.Empty;
            lblEmpCodeMsg.Text = string.Empty;
            ddlEmployeeNameMsg.Text = string.Empty;
            //Fields Controls
            txtEmpCode.Text = string.Empty;
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            txtInDate.Text = userTime.ToString("yyyy-MM-dd");
            if (Session["UserBranch"] != null) //added due to FS-613
            {
                if (Session["UserBranch"].ToString() != "0")
                {
                    txtInDate.Attributes["min"] = userTime.ToString("yyyy-MM-dd");
                    txtInDate.Attributes["max"] = userTime.ToString("yyyy-MM-dd");
                    txtOutDate.Attributes["min"] = userTime.ToString("yyyy-MM-dd");
                    txtOutDate.Attributes["max"] = userTime.ToString("yyyy-MM-dd");
                }
                else
                {
                    txtInDate.Attributes.Remove("min");
                    txtInDate.Attributes.Remove("max");
                    txtInDate.Attributes["max"] = userTime.ToString("yyyy-MM-dd");
                    txtInDate.Text = userTime.ToString("yyyy-MM-dd");
                    txtOutDate.Attributes.Remove("min");
                    txtOutDate.Attributes.Remove("max");
                    txtOutDate.Attributes["max"] = userTime.ToString("yyyy-MM-dd");
                }
            }
            
            txtOutDate.Text = string.Empty;
            txtInTime.Text = string.Empty;
            txtOutTime.Text = string.Empty;
            if (ddlEmployeeName != null)
            {
                ddlEmployeeName.SelectedValue = "0";
            }

            txtInDate.Enabled = true;
            txtOutDate.Enabled = true;
            txtInTime.Enabled = true;
            txtOutTime.Enabled = true;

            Session.Remove("Attendanceid");
            Session.Remove("PageMode");
            btnSave.Enabled = true;
            divchkisOff.Visible = true;
            chkisOff.Checked = false;
            PageMode = ' ';
            if (PageMode != 'U')
            {
                lblheading.Text = "Add Attendance";
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            reset();
        }

        protected void btnList_Click(object sender, EventArgs e)
        {
            Session.Remove("Attendanceid");
            Session.Remove("PageMode");
            Response.Redirect("AttendanceViewForm.aspx");
        }

        protected void txtOutTime_TextChanged(object sender, EventArgs e)
        {
            lblInTimeMsg.Text = string.Empty;
            lblOuttimeMsg.Text = string.Empty;
            if (txtInTime.Text != "" && txtOutTime.Text != "" && txtOutDate.Text != "")
            {
                DateTime intime;
                DateTime outtime;

                //if (DateTime.TryParse(txtInTime.Text, out intime) && DateTime.TryParse(txtOutTime.Text, out outtime))
                if (DateTime.TryParse(txtInDate.Text + " " + txtInTime.Text, out intime) && DateTime.TryParse(txtOutDate.Text + " " + txtOutTime.Text, out outtime))
                {
                    if (outtime > intime)
                    {
                        //lblOuttimeMsg.Text = "Please Select Correct Out Time";
                    }
                    else
                    {
                        lblOuttimeMsg.Text = "Please Select Correct Out Time";
                        return;
                    }
                }
            }
            else
            {
                if (txtInTime.Text == "")
                {
                    lblInTimeMsg.Text = "Please Select In Time";
                }
                if (txtOutTime.Text == "")
                {
                    lblOuttimeMsg.Text = "Please Select Out Time";
                }
                if (txtOutDate.Text == "")
                {
                    lblOutDateMsg.Text = "Please Select Out Date";
                }
                return;

            }
        }

        protected void txtOutDate_TextChanged(object sender, EventArgs e)
        {
            lblInDateMsg.Text = string.Empty;
            lblOutDateMsg.Text = string.Empty;
            if (txtInDate.Text != "" && txtOutDate.Text != "")
            {
                DateTime indate;
                DateTime outdate;

                if (DateTime.TryParse(txtInDate.Text, out indate) && DateTime.TryParse(txtOutDate.Text, out outdate))
                {
                    if (outdate >= indate)
                    {

                    }
                    else
                    {
                        lblOutDateMsg.Text = "Please Select Correct Out Date";
                        return;
                    }
                }
            }
            else
            {
                if (txtInDate.Text == "")
                {
                    lblInDateMsg.Text = "Please Select In Date";
                }
                if (txtOutDate.Text == "")
                {
                    lblOutDateMsg.Text = "Please Select Out Date";
                }
                return;

            }
        }

        protected void txtInDate_TextChanged(object sender, EventArgs e) //added this due to FS-607
        {
            lblerror.Text = string.Empty;
            lblInDateMsg.Text = string.Empty;
            divchkisOff.Visible = true;
            if(txtEmpCode.Text != "")
            {
                DataTable dt = addattendancebl.CheckEmployeeJoining(txtEmpCode.Text);
                DateTime joinDate = DateTime.Parse(dt.Rows[0]["Joining_Date"].ToString());
                DateTime attdatde = DateTime.Parse(txtInDate.Text);
                if (ddlbranch.SelectedValue != "0" && txtInDate.Text != "")
                {
                    if (joinDate > attdatde)
                    {
                        lblInDateMsg.Text = "The In Date should not be less than the Joining Date";
                        return;
                    }

                    DataTable dtcheck = addattendancebl.CheckEmpAttendance(Convert.ToInt32(ddlEmployeeName.SelectedValue), txtInDate.Text);
                    if (dtcheck != null && dtcheck.Rows.Count > 0)
                    {
                        if (Convert.ToBoolean(dtcheck.Rows[0]["IsOff"].ToString())) //added leave option
                        {
                            lblerror.Text = "Employee Off Marked for Today";
                            return;
                        }
                        DataTable dtIsRec = addattendancebl.CheckEmployeeIsRecoverable(Convert.ToInt32(ddlEmployeeName.SelectedValue));
                        DataTable dtIsOff = addattendancebl.CheckEmployeeIsOff(Convert.ToInt32(ddlEmployeeName.SelectedValue), Convert.ToDateTime(txtInDate.Text));
                        int IsRec = 0;
                        int IsOff = 0;
                        if (dtIsRec != null && dtIsRec.Rows.Count > 0)
                        {
                            IsRec = Convert.ToInt32(dtIsRec.Rows.Count);

                        }
                        if (dtIsOff != null && dtIsOff.Rows.Count > 0)
                        {
                            IsOff = Convert.ToInt32(dtIsOff.Rows.Count);
                        }
                        if (IsRec > 0 )
                        {
                            int result = IsRec + IsOff;
                            if (result >= 4)
                            {
                                divchkisOff.Visible = false;
                            }
                        }

                        string intime = dtcheck.Rows[0]["In_Time"].ToString();
                        string outtime = dtcheck.Rows[0]["Out_Time"].ToString();
                        if (intime != "" && outtime != "")
                        {
                            lblerror.Text = "Employee Attendance Already Marked for Today";
                            txtEmpCode.Text = string.Empty;
                            ddlEmployeeName.SelectedValue = "0";
                            return;
                        }

                        Session["PageMode"] = Convert.ToChar("U");
                        Session["Attendanceid"] = dtcheck.Rows[0]["Attendance_Id"].ToString();
                        txtInDate.Text = Convert.ToDateTime(dtcheck.Rows[0]["In_Date"]).ToString("yyyy-MM-dd");
                        txtInTime.Text = intime;
                        txtOutTime.Text = outtime;
                        txtEmpCode.Enabled = false;
                        txtInDate.Enabled = false;
                        txtInTime.Enabled = false;

                        if (Session["UserBranch"] != null)
                        {
                            if (Session["UserBranch"].ToString() != "0")
                            {
                                DateTime serverTime = DateTime.Now;
                                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                                txtOutDate.Attributes["min"] = Convert.ToDateTime(dtcheck.Rows[0]["In_Date"]).ToString("yyyy-MM-dd");
                                txtOutDate.Attributes["max"] = userTime.ToString("yyyy-MM-dd");
                            }
                        }

                        if (Session["PageMode"] != null)
                        {
                            char sessionPageModeChar = (char)(Session["PageMode"]);
                            sessionPageModeHidden.Value = sessionPageModeChar.ToString();
                        }


                    }
                    else
                    {
                        DataTable dtIsRec = addattendancebl.CheckEmployeeIsRecoverable(Convert.ToInt32(dt.Rows[0]["Employee_Id"].ToString()));
                        DataTable dtIsOff = addattendancebl.CheckEmployeeIsOff(Convert.ToInt32(ddlEmployeeName.SelectedValue), Convert.ToDateTime(txtInDate.Text));
                        int IsRec = 0;
                        int IsOff = 0;
                        if (dtIsRec != null && dtIsRec.Rows.Count > 0)
                        {
                            IsRec = Convert.ToInt32(dtIsRec.Rows.Count);

                        }
                        if (dtIsOff != null && dtIsOff.Rows.Count > 0)
                        {
                            IsOff = Convert.ToInt32(dtIsOff.Rows.Count);
                        }
                        if (IsRec > 0 || IsOff > 0)
                        {
                            int result = IsRec + IsOff;
                            if (result >= 4)
                            {
                                divchkisOff.Visible = false;
                            }
                        }

                    }

                                      
                    //DataTable dtcheck = addattendancebl.CheckEmpAttendance(Convert.ToInt32(ddlEmployeeName.SelectedValue), txtInDate.Text);
                    //if (dtcheck != null && dtcheck.Rows.Count > 0)
                    //{
                    //    string intime = dtcheck.Rows[0]["In_Time"].ToString();
                    //    string outtime = dtcheck.Rows[0]["Out_Time"].ToString();
                    //    if (intime != "" && outtime != "")
                    //    {
                    //        lblerror.Text = "Employee Attendance Already Marked for Today";
                    //        txtEmpCode.Text = string.Empty;
                    //        ddlEmployeeName.SelectedValue = "0";

                    //        return;
                    //    }

                    //    Session["PageMode"] = Convert.ToChar("U");
                    //    Session["Attendanceid"] = dtcheck.Rows[0]["Attendance_Id"].ToString();
                    //    txtInDate.Text = Convert.ToDateTime(dtcheck.Rows[0]["In_Date"]).ToString("yyyy-MM-dd");
                    //    txtInTime.Text = intime;
                    //    txtOutTime.Text = outtime;
                    //    txtEmpCode.Enabled = false;
                    //    txtInDate.Enabled = false;
                    //    txtInTime.Enabled = false;

                    //    if (Session["UserBranch"] != null)
                    //    {
                    //        if (Session["UserBranch"].ToString() != "0")
                    //        {
                    //            txtOutDate.Attributes["min"] = Convert.ToDateTime(dtcheck.Rows[0]["In_Date"]).ToString("yyyy-MM-dd");
                    //            txtOutDate.Attributes["max"] = DateTime.Today.ToString("yyyy-MM-dd");
                    //        }
                    //    }

                    //    if (Session["PageMode"] != null)
                    //    {
                    //        char sessionPageModeChar = (char)(Session["PageMode"]);
                    //        sessionPageModeHidden.Value = sessionPageModeChar.ToString();
                    //    }
                    //}

                }
                else
                {
                    if (ddlbranch.SelectedValue == "0")
                    {
                        lblBranchErrMsg.Text = "Please Select Branch";
                    }
                    if (txtInDate.Text == "")
                    {
                        lblInDateMsg.Text = "Please Select Date";
                    }
                    return;
                }
            }
            else
            {
                if (txtEmpCode.Text == "")
                {
                    lblSelectEmpMsg.Text = "Please Select Employee";
                }
                return;
            }
            
        }

        protected void chkisOff_CheckedChanged(object sender, EventArgs e)
        {
            DataTable dt = addattendancebl.CheckEmployeeJoining(txtEmpCode.Text);
            DateTime joinDate = DateTime.Parse(dt.Rows[0]["Joining_Date"].ToString());
            DateTime attdatde = DateTime.Parse(txtInDate.Text);
            if (chkisOff.Checked)
            {
                
                if (Session["UserBranch"] != null)
                {
                    if (Session["UserBranch"].ToString() == "0")
                    {
                        if(txtInDate.Text != "")
                        {
                            if (joinDate > attdatde)
                            {
                                lblInDateMsg.Text = "The In Date should not be less than the Joining Date";
                                return;
                            }
                            DateTime indate = Convert.ToDateTime(txtInDate.Text);
                            txtOutDate.Text = indate.ToString("yyyy-MM-dd");
                            txtInDate.Enabled = false;
                            txtOutDate.Enabled = false;
                            txtInTime.Enabled = false;
                            txtOutTime.Enabled = false;
                            txtInTime.Text = string.Empty;
                            txtOutTime.Text = string.Empty;
                        }

                    }
                    else
                    {
                        DateTime serverTime = DateTime.Now;
                        DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                        txtInDate.Text = userTime.ToString("yyyy-MM-dd");
                        txtOutDate.Text = userTime.ToString("yyyy-MM-dd");
                        txtInDate.Enabled = false;
                        txtOutDate.Enabled = false;
                        txtInTime.Enabled = false;
                        txtOutTime.Enabled = false;
                        txtInTime.Text = string.Empty;
                        txtOutTime.Text = string.Empty;
                    }
                }

            }
            else
            {
                txtInDate.Enabled = true;
                txtOutDate.Enabled = true;
                txtOutDate.Text = string.Empty;
                txtInTime.Enabled = true;
                txtOutTime.Enabled = true;
            }
        }
    }
}