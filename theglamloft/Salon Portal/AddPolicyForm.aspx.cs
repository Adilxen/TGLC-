using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Ajax.Utilities;
using MiddleLayer;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class AddPolicyForm : System.Web.UI.Page
    {
        AddPolicyFormBL apfbl = new AddPolicyFormBL();
        private int userId;
        private string BranchId;
        DataTable inouttime;
        char PageMode;

        protected void Page_Load(object sender, EventArgs e)
        {
            System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US");
            PageMode = Convert.ToChar(Session["PageMode"]);
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];
                if (Session["UserBranch"].ToString() == "0")
                {
                    if (!IsPostBack) //added due to FS - 557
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
                if (PageMode != 'U')
                {
                    GetBranch();
                    GetEmployee();
                    GetOffDays();
                    GetWeekDays();
                    GetRemainingDays();
                }
                else
                {
                    lblheading.Text = "Edit Policy";
                    GetRemainingDays();
                    GetBranch();
                    GetOffDays();
                    GetWeekDays();
                    GetMasterDataForEdit();
                    GetGridviewData();

                    btnUpdateall.Visible = true;
                }

            }
        }


        public void GetBranch()
        {
            try
            {
                DataTable dt = apfbl.GetBranch();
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

        public void GetEmployee()
        {
            DataTable dt = apfbl.GetEmployee("", "", Convert.ToInt32(BranchId));
            grdEmp.DataSource = dt;
            grdEmp.DataBind();
        }

        public void GetOffDays()
        {
            try
            {
                DataTable dt = apfbl.GetOffDays();
                DataRow dr = dt.NewRow();
                dr["Day_Name"] = "Please Select An Option";
                dr["Day_Id"] = 0;
                dt.Rows.InsertAt(dr, 0);
                ddloffday.DataSource = dt;
                ddloffday.DataTextField = "Day_Name";
                ddloffday.DataValueField = "Day_Id";
                ddloffday.DataBind();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void GetWeekDays()
        {
            try
            {
                DataTable dt = apfbl.GetOffDays();
                DataRow dr = dt.NewRow();
                dr["Day_Name"] = "Please Select An Option";
                dr["Day_Id"] = 0;
                dt.Rows.InsertAt(dr, 0);
                ddlweekdays.DataSource = dt;
                ddlweekdays.DataTextField = "Day_Name";
                ddlweekdays.DataValueField = "Day_Id";
                ddlweekdays.DataBind();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (ddlsearchby.SelectedValue == "1")
            {
                DataTable dt = apfbl.GetEmployee(txtSearch.Text, "", Convert.ToInt32(BranchId));
                grdEmp.DataSource = dt;
                grdEmp.DataBind();
            }
            else if (ddlsearchby.SelectedValue == "2")
            {
                DataTable dt = apfbl.GetEmployee("", txtSearch.Text, Convert.ToInt32(BranchId));
                grdEmp.DataSource = dt;
                grdEmp.DataBind();
            }
            else
            {
                GetEmployee();
            }

        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ddlsearchby.SelectedIndex = 0;
            txtSearch.Text = "";
            GetEmployee();
        }

        protected void chkSelect_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chkSelect = (CheckBox)sender;
            GridViewRow row = (GridViewRow)chkSelect.NamingContainer;
            Label lblEmployeeCode = (Label)row.FindControl("lblEmployeeCode");
            Label lblEmployeeName = (Label)row.FindControl("lblEmployeeName");

            if (chkSelect.Checked)
            {
                if (Session["UserBranch"].ToString() == "0")
                {
                    ddlbranch.SelectedValue = Convert.ToString(apfbl.Employeewisebrancid(lblEmployeeCode.Text));
                    ddlbranch.Enabled = false;
                }
                txtemployeecode.Text = lblEmployeeCode.Text;
                txtEmployeeName.Text = lblEmployeeName.Text;

                foreach (GridViewRow gridViewRow in grdEmp.Rows)
                {
                    if (gridViewRow != row)
                    {
                        CheckBox otherCheckbox = (CheckBox)gridViewRow.FindControl("chkSelect");
                        otherCheckbox.Checked = false;
                    }
                }
            }
            else
            {
                txtemployeecode.Text = "";
                txtEmployeeName.Text = "";
            }
        }

        protected void ddloffday_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbloffdayMessage.Visible = false;
            string Selectedoffday = ddloffday.SelectedItem.ToString();
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            if (ddloffday.SelectedIndex != 0)
            {
                int currentMonth = userTime.Month;
                int currentYear = userTime.Year;
                int remainingDays = 0;

                // Loop through the days of the current month and count the remaining days.
                for (int day = 1; day <= DateTime.DaysInMonth(currentYear, currentMonth); day++)
                {
                    DateTime currentDate = new DateTime(currentYear, currentMonth, day);
                    if (currentDate.DayOfWeek.ToString() != Selectedoffday)
                    {
                        remainingDays++;
                    }
                }

                txtNoofWorkingDays.Text = remainingDays.ToString();
            }
            else
            {
                lbloffdayMessage.Visible = true;
                txtNoofWorkingDays.Text = "";
                return;
            }
        }

        protected void txtouttime_TextChanged(object sender, EventArgs e)
        {
            lblintimeMessage.Visible = false;
            lblouttimeMessage.Visible = false;
            lblouttimeMessage.Text = "Please Select Out Time";
            if (txtintime.Text != "" && txtouttime.Text != "")
            {
                DateTime intime;
                DateTime outtime;

                if (DateTime.TryParse(txtintime.Text, out intime) && DateTime.TryParse(txtouttime.Text, out outtime))
                {
                    if (outtime > intime)
                    {
                        TimeSpan Workinghours = outtime - intime;
                        int workingHoursAsInt = (int)Workinghours.TotalHours;
                        txtworkinghours.Text = workingHoursAsInt.ToString();
                    }
                    else
                    {
                        lblouttimeMessage.Text = "Please Select Correct Out Time";
                        lblouttimeMessage.Visible = true;
                        txtworkinghours.Text = "";
                    }

                }
            }
            else
            {
                lblintimeMessage.Visible = true;
                lblouttimeMessage.Visible = true;
            }
        }

        protected void chkleave_CheckedChanged(object sender, EventArgs e)
        {
            lblnoofleavesMessage.Visible = false;// added this due to FS - 553
            txtnoofleaves.Text = string.Empty; //added this due to FS - 554
            if (chkleave.Checked)
            {
                txtnoofleaves.Enabled = true;
            }
            else
            {
                txtnoofleaves.Enabled = false;
            }
        }

        protected void chkhalfday_CheckedChanged(object sender, EventArgs e)
        {
            lblnoofhalfdayMessage.Visible = false;//added this due to FS - 554
            lblhalfdayhoursMessage.Visible = false; //added this due to FS - 554
            txtnoofhalfday.Text = string.Empty; //added this due to FS - 554
            txthalfdayhours.Text = string.Empty; //added this due to FS - 554
            if (chkhalfday.Checked)
            {
                txtnoofhalfday.Enabled = true;
                txthalfdayhours.Enabled = true;
            }
            else
            {
                txtnoofhalfday.Enabled = false;
                txthalfdayhours.Enabled = false;
            }
        }


        DataTable GetTable()
        {
            DataTable Table = new DataTable();
            Table.Columns.Add("Day_Id");
            Table.Columns.Add("Day");
            Table.Columns.Add("Time_In");
            Table.Columns.Add("Time_Out");
            Table.Columns.Add("IsNew");
            return Table;
        }

        protected void txtAdd_Click(object sender, EventArgs e)
        {
            lblEmployeeNameMessage.Visible = false;
            lblBranchMessage.Visible = false;
            lbloffdayMessage.Visible = false;
            lblweekdaysMessage.Visible = false;
            lblintimeMessage.Visible = false;
            lblouttimeMessage.Visible = false;
            lblnoofleavesMessage.Visible = false;
            lblnoofleavesMessage.Visible = false;
            lblnoofhalfdayMessage.Visible = false;
            lblhalfdayhoursMessage.Visible = false;
            lblerror1.Visible = false;

            if (txtemployeecode.Text != "" && ddlbranch.SelectedValue != "0" /*&& ddloffday.SelectedValue != "0"*/ && ddlweekdays.SelectedValue != "0" && txtintime.Text != "" && txtouttime.Text != "")
            {
                if (chkleave.Checked)
                {
                    if (txtnoofleaves.Text == "")
                    {
                        lblnoofleavesMessage.Visible = true;
                        lblnoofleavesMessage.Text = "Please Insert No of Leaves"; //added due to FS-570
                        return;
                    }
                    if (txtnoofleaves.Text == "0") //added due to FS-570
                    {
                        lblnoofleavesMessage.Visible = true;
                        lblnoofleavesMessage.Text = "Please Insert Valid No of Leaves";
                        return;
                    }
                }

                if (chkhalfday.Checked)
                {
                    if (txtnoofhalfday.Text == "")
                    {
                        lblnoofhalfdayMessage.Visible = true;
                        lblnoofhalfdayMessage.Text = "Please Insert No of Half Day"; //added due to FS-572
                        return;
                    }
                    if (txtnoofhalfday.Text == "0")
                    {
                        lblnoofhalfdayMessage.Visible = true;
                        lblnoofhalfdayMessage.Text = "Please Insert Valid No of Half Day"; //added due to FS-572
                        return;
                    }

                    if (txthalfdayhours.Text == "") 
                    {
                        lblhalfdayhoursMessage.Visible = true;
                        lblhalfdayhoursMessage.Text = "Please Insert Hours";  //added due to FS-572
                        return;
                    }
                    if (txthalfdayhours.Text == "0")
                    {
                        lblhalfdayhoursMessage.Visible = true;
                        lblhalfdayhoursMessage.Text = "Please Insert Valid Hours";  //added due to FS-572
                        return;
                    }
                }

                if (Session["dtinsettime"] == null)
                {
                    inouttime = GetTable();
                }
                else
                {
                    inouttime = (DataTable)Session["dtinsettime"];

                    if (inouttime.Rows.Count > 0)
                    {
                        for (int i = 0; i < inouttime.Rows.Count; i++)
                        {
                            string Day = inouttime.Rows[i]["Day"].ToString();
                            if (Day == ddlweekdays.SelectedItem.ToString())
                            {
                                lblerror1.Text = "Duplicate Data Cannot be Added";
                                lblerror1.Visible = true;
                                return;
                            }

                        }
                    }
                }
                inouttime.Rows.Add(ddlweekdays.SelectedValue, ddlweekdays.SelectedItem.ToString(), DateTime.ParseExact(txtintime.Text, "HH:mm", CultureInfo.InvariantCulture).ToString("hh:mm tt"), DateTime.ParseExact(txtouttime.Text, "HH:mm", CultureInfo.InvariantCulture).ToString("hh:mm tt"), 1);
                grdinout.DataSource = inouttime;
                grdinout.DataBind();
                Session["dtinsettime"] = inouttime;
                if (grdinout.Rows.Count > 0)
                {
                    btnSave.Visible = true;

                }
                else
                {
                    btnSave.Visible = false;
                }
            }
            else
            {
                if (txtemployeecode.Text == "")
                {
                    lblEmployeeNameMessage.Visible = true;
                }
                if (ddlbranch.SelectedValue == "0")
                {
                    lblBranchMessage.Visible = true;
                }
                //if (ddloffday.SelectedValue == "0")
                //{
                //    lbloffdayMessage.Visible = true;
                //}
                if (ddlweekdays.SelectedValue == "0")
                {
                    lblweekdaysMessage.Visible = true;
                }
                if (txtintime.Text == "")
                {
                    lblintimeMessage.Visible = true;
                }
                if (txtouttime.Text == "")
                {
                    lblouttimeMessage.Visible = true;
                }
            }
        }

        protected void txthalfdayhours_TextChanged(object sender, EventArgs e)
        {
            lblhalfdayhoursMessage.Visible = false;
            lblhalfdayhoursMessage.Text = "Please Insert Hours";
            if(txthalfdayhours.Text != "" && txthalfdayhours.Text != "0")
            {
                if (Convert.ToInt32(txthalfdayhours.Text) >= Convert.ToInt32(txtworkinghours.Text))
                {
                    lblhalfdayhoursMessage.Text = "Please Insert Less Than Working Hours";
                    lblhalfdayhoursMessage.Visible = true;
                }
            }
            else
            {
                if (txthalfdayhours.Text == "")
                {
                    lblhalfdayhoursMessage.Visible = true;
                    lblhalfdayhoursMessage.Text = "Please Insert Hours";  //added due to FS-572
                    return;
                }
                if (txthalfdayhours.Text == "0")
                {
                    lblhalfdayhoursMessage.Visible = true;
                    lblhalfdayhoursMessage.Text = "Please Insert Valid Hours";  //added due to FS-572
                    return;
                }
            }
            
        }

        protected void grdinout_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int rowIndex = e.RowIndex;
                DataTable dt = (DataTable)Session["dtinsettime"];
                dt.Rows[rowIndex].Delete();
                dt.AcceptChanges();
                grdinout.DataSource = dt;
                Session["dtinsettime"] = dt;
                grdinout.DataBind();

                if (grdinout.Rows.Count > 0)
                {
                    btnSave.Visible = true;

                }
                else
                {
                    btnSave.Visible = false;
                }

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public void reset()
        {
            GetEmployee();
            txtemployeecode.Text = string.Empty;
            txtEmployeeName.Text = string.Empty;
            ddloffday.SelectedIndex = 0;
            txtNoofWorkingDays.Text = string.Empty;
            ddlweekdays.SelectedIndex = 0;
            txtintime.Text = string.Empty;
            txtouttime.Text = string.Empty;
            txtworkinghours.Text = string.Empty;
            chkleave.Checked = false;
            txtnoofleaves.Text = string.Empty;
            txtnoofleaves.Enabled = false;
            chkhalfday.Checked = false;
            txtnoofhalfday.Enabled = false;
            txtnoofhalfday.Text = string.Empty;
            txthalfdayhours.Text = string.Empty;
            txthalfdayhours.Enabled = false;
            chkadvance.Checked = false;
            chkloan.Checked = false;
            grdinout.DataSource = null;
            grdinout.DataBind();
            lblerror2.Text = string.Empty;
            lblnoofleavesMessage.Visible = false;
            lblnoofhalfdayMessage.Visible = false;
            lblhalfdayhoursMessage.Visible = false;
            PageMode = ' ';
            if (PageMode != 'U')
            {
                lblheading.Text = "Add Policy";
            }
            GetRemainingDays();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int isleave = 0;
            int ishalfday = 0;
            int isadvance = 0;
            int isloan = 0;
            lblerror1.Visible = false;
            lblerror1.Text = "";
            lblerror2.Text = "";
            lblmsg.Text = "";
            lblnoofleavesMessage.Visible = false;
            lblnoofhalfdayMessage.Visible = false;
            lblhalfdayhoursMessage.Visible = false;
            if (grdinout.Rows.Count < 7)
            {
                lblerror1.Text = "Please Add Whole Week's In and Out Time";
                lblerror1.Visible = true;
                return;
            }
            if (chkleave.Checked)
            {
                if (txtnoofleaves.Text == "")
                {
                    lblnoofleavesMessage.Visible = true;
                    lblnoofleavesMessage.Text = "Please Insert No of Leaves"; //added due to FS-570
                    return;
                }
                if (txtnoofleaves.Text == "0") //added due to FS-570
                {
                    lblnoofleavesMessage.Visible = true;
                    lblnoofleavesMessage.Text = "Please Insert Valid No of Leaves";
                    return;
                }
            }

            if (chkhalfday.Checked)
            {
                if (txtnoofhalfday.Text == "")
                {
                    lblnoofhalfdayMessage.Visible = true;
                    lblnoofhalfdayMessage.Text = "Please Insert No of Half Day"; //added due to FS-572
                    return;
                }
                if (txtnoofhalfday.Text == "0")
                {
                    lblnoofhalfdayMessage.Visible = true;
                    lblnoofhalfdayMessage.Text = "Please Insert Valid No of Half Day"; //added due to FS-572
                    return;
                }

                if (txthalfdayhours.Text == "")
                {
                    lblhalfdayhoursMessage.Visible = true;
                    lblhalfdayhoursMessage.Text = "Please Insert Hours";  //added due to FS-572
                    return;
                }
                if (txthalfdayhours.Text == "0")
                {
                    lblhalfdayhoursMessage.Visible = true;
                    lblhalfdayhoursMessage.Text = "Please Insert Valid Hours";  //added due to FS-572
                    return;
                }
                
            }
            if (txtnoofleaves.Text == "")
            {
                txtnoofleaves.Text = "0";
            }
            if (txtnoofhalfday.Text == "")
            {
                txtnoofhalfday.Text = "0";
            }
            if (txthalfdayhours.Text == "")
            {
                txthalfdayhours.Text = "0";
            }
            if (chkleave.Checked)
            {
                isleave = 1;
            }
            else
            {
                isleave = 0;
            }
            if (chkhalfday.Checked)
            {
                ishalfday = 1;
            }
            else
            {
                ishalfday = 0;
            }
            if (chkadvance.Checked)
            {
                isadvance = 1;
            }
            else
            {
                isadvance = 0;
            }
            if (chkloan.Checked)
            {
                isloan = 1;
            }
            else
            {
                isloan = 0;
            }
            DataTable dtinout = new DataTable();
            dtinout = (DataTable)Session["dtinsettime"];
            int employeeid = apfbl.GetEmployeeid(txtemployeecode.Text);
            if (PageMode != 'U')
            {   
                DataTable duplicationcheck = apfbl.CheckDuplication(employeeid);  //changes in DAL due to FS-569 added condtion Active = 1 in where clause
                if (duplicationcheck.Rows.Count > 0)
                {
                    lblerror2.Text = "Policy Exist Against Selected Employee";
                    return;
                }
                apfbl.SavePolicy(employeeid, Convert.ToInt32(ddlbranch.SelectedValue), /*Convert.ToInt32(ddloffday.SelectedValue)*/0, Convert.ToInt32(isleave), Convert.ToInt32(txtnoofleaves.Text), Convert.ToInt32(ishalfday), Convert.ToInt32(txthalfdayhours.Text), Convert.ToInt32(txtnoofhalfday.Text), Convert.ToInt32(isadvance), Convert.ToInt32(isloan), Convert.ToInt32(userId), dtinout);
                lblmsg.Text = "Record Save Successfully";
                Session.Remove("dtinsettime");
                reset();
            }
            else
            {
                apfbl.UpdatePolicy(/*Convert.ToInt32(ddloffday.SelectedValue)*/0, Convert.ToInt32(isleave), Convert.ToInt32(txtnoofleaves.Text), Convert.ToInt32(ishalfday), Convert.ToInt32(txthalfdayhours.Text), Convert.ToInt32(txtnoofhalfday.Text), Convert.ToInt32(isadvance), Convert.ToInt32(isloan), Convert.ToInt32(userId), Convert.ToInt32(Session["policyid"].ToString()), dtinout, employeeid);
                lblmsg.Text = "Record update Successfully";
                Session.Remove("dtinsettime");
                reset();
            }
        }

        public void GetMasterDataForEdit()
        {
            int policyid = Convert.ToInt32(Session["policyid"]);
            DataTable dt = apfbl.GetMasterDataForEdit(policyid);
            if (dt.Rows.Count > 0)
            {
                txtemployeecode.Text = dt.Rows[0]["Employee_Code"].ToString();
                txtEmployeeName.Text = dt.Rows[0]["Employee_Name"].ToString();
                ddlbranch.SelectedValue = dt.Rows[0]["Branch_Id"].ToString();
                ddlbranch.Enabled = false; //added due to FS - 557
                ddloffday.SelectedValue = dt.Rows[0]["Off_Day"].ToString();
                txtintime.Text = dt.Rows[0]["Off_Day"].ToString();
                //ddloffday_SelectedIndexChanged(ddloffday, EventArgs.Empty);
                chkleave.Checked = Convert.ToBoolean(dt.Rows[0]["Leave_Allow"].ToString());
                if (chkleave.Checked == true)
                {
                    txtnoofleaves.Text = dt.Rows[0]["No_Of_Leaves"].ToString();
                    txtnoofleaves.Enabled = true;
                }
                else
                {
                    txtnoofleaves.Enabled = false;
                }
                chkhalfday.Checked = Convert.ToBoolean(dt.Rows[0]["Half_Day_Allow"].ToString());
                if (chkhalfday.Checked == true)
                {
                    txtnoofhalfday.Text = dt.Rows[0]["No_Of_HalfDay"].ToString();
                    txthalfdayhours.Text = dt.Rows[0]["Half_Day_Hours"].ToString();
                    txthalfdayhours.Enabled = true;
                    txtnoofhalfday.Enabled = true;
                }
                else
                {
                    txthalfdayhours.Enabled = false;
                    txtnoofhalfday.Enabled = false;
                }
                chkadvance.Checked = Convert.ToBoolean(dt.Rows[0]["Advance_Allow"].ToString());
                chkloan.Checked = Convert.ToBoolean(dt.Rows[0]["Loan_Allow"].ToString());
            }
        }


        public void GetGridviewData()
        {
            int employeeid = apfbl.GetEmployeeid(txtemployeecode.Text);
            DataTable dtgrid = apfbl.GetGridviewData(employeeid);

            if (dtgrid.Rows.Count > 0)
            {
                //added time in and out due to FS-553
                txtintime.Text = Convert.ToDateTime(dtgrid.Rows[0]["Time_In"]).ToString("HH:mm");
                txtouttime.Text = Convert.ToDateTime(dtgrid.Rows[0]["Time_Out"]).ToString("HH:mm");
                txtouttime_TextChanged(null, EventArgs.Empty);

                btnSave.Visible = true;
                grdinout.DataSource = Session["fromdb"] = dtgrid;
                grdinout.DataBind();
                Session["dtinsettime"] = Session["fromdb"];

            }
            else
            {
                btnSave.Visible = false;
            }
        }

        protected void btnList_Click(object sender, EventArgs e)
        {
            Session.Remove("dtinsettime");
            Session.Remove("PageMode");
            Response.Redirect("PolicyViewForm.aspx");
        }

        protected void btnUpdateall_Click(object sender, EventArgs e)
        {
            lblerror1.Visible = false;
            lblerror1.Text = "";
            lblerror2.Text = "";
            lblmsg.Text = "";
            if (grdinout.Rows.Count < 7)
            {
                lblerror1.Text = "Please Add Whole Week's In and Out Time";
                lblerror1.Visible = true;
                return;
            }
            if (txtnoofleaves.Text == "")
            {
                txtnoofleaves.Text = "0";
            }
            if (txtnoofhalfday.Text == "")
            {
                txtnoofhalfday.Text = "0";
            }
            if (txthalfdayhours.Text == "")
            {
                txthalfdayhours.Text = "0";
            }
            DataTable dtinout = new DataTable();
            dtinout = (DataTable)Session["dtinsettime"];
            int employeeid = apfbl.GetEmployeeid(txtemployeecode.Text);
            apfbl.UpdateAllEmployeePolicy(/*Convert.ToInt32(ddloffday.SelectedValue)*/0, Convert.ToInt32(chkleave.Checked), Convert.ToInt32(txtnoofleaves.Text), Convert.ToInt32(chkhalfday.Checked), Convert.ToInt32(txthalfdayhours.Text), Convert.ToInt32(txtnoofhalfday.Text), Convert.ToInt32(chkadvance.Checked), Convert.ToInt32(chkloan.Checked), Convert.ToInt32(userId), Convert.ToInt32(BranchId), dtinout);
            lblmsg.Text = "Record update Successfully";
            Session.Remove("dtinsettime");
            reset();
        }

        protected void btnReset1_Click(object sender, EventArgs e)
        {
            GetEmployee();
            txtemployeecode.Text = string.Empty;
            txtEmployeeName.Text = string.Empty;
            ddloffday.SelectedIndex = 0;
            txtNoofWorkingDays.Text = string.Empty;
            ddlweekdays.SelectedIndex = 0;
            txtintime.Text = string.Empty;
            txtouttime.Text = string.Empty;
            txtworkinghours.Text = string.Empty;
            chkleave.Checked = false;
            txtnoofleaves.Text = string.Empty;
            txtnoofleaves.Enabled = false;
            chkhalfday.Checked = false;
            txtnoofhalfday.Enabled = false;
            txtnoofhalfday.Text = string.Empty;
            txthalfdayhours.Text = string.Empty;
            txthalfdayhours.Enabled = false;
            chkadvance.Checked = false;
            chkloan.Checked = false;
            grdinout.DataSource = null;
            grdinout.DataBind();
            Session.Remove("dtinsettime");
            Session.Remove("PageMode");
            btnSave.Visible = false;
            lblerror2.Text = string.Empty;

            //added these due to FS - 556
            lblEmployeeNameMessage.Visible = false;
            lblBranchMessage.Visible = false;
            lbloffdayMessage.Visible = false;
            lblweekdaysMessage.Visible = false;
            lblintimeMessage.Visible = false;
            lblouttimeMessage.Visible = false;
            lblnoofleavesMessage.Visible = false;
            lblnoofleavesMessage.Visible = false;
            lblnoofhalfdayMessage.Visible = false;
            lblhalfdayhoursMessage.Visible = false;
            lblerror1.Visible = false;
            lblmsg.Text = "";
            btnUpdateall.Visible = false;
            if (Session["UserBranch"] != null)//added due to FS - 557
            {
                if (Session["UserBranch"].ToString() == "0")
                {
                    ddlbranch.Enabled = true;
                    if(ddlbranch != null)
                    {
                        ddlbranch.SelectedValue = "0";
                    }                    
                }
            }
            PageMode = ' ';
            if (PageMode != 'U')
            {
                lblheading.Text = "Add Policy";
            }
            GetRemainingDays();
        }

        protected void txtintime_TextChanged(object sender, EventArgs e)
        {
            lblintimeMessage.Visible = false;
            lblouttimeMessage.Visible = false;
            lblouttimeMessage.Text = "Please Select Out Time";
            if (txtintime.Text != "" && txtouttime.Text != "")
            {
                DateTime intime;
                DateTime outtime;
                if (txtouttime.Text != "")
                {
                                   if (DateTime.TryParse(txtintime.Text, out intime) && DateTime.TryParse(txtouttime.Text, out outtime))
                {
                    if (outtime > intime)
                    {
                        TimeSpan Workinghours = outtime - intime;
                        int workingHoursAsInt = (int)Workinghours.TotalHours;
                        txtworkinghours.Text = workingHoursAsInt.ToString();
                    }
                    else
                    {
                        lblouttimeMessage.Text = "Please Select Correct Out Time";
                        lblouttimeMessage.Visible = true;
                        txtworkinghours.Text = "";
                    }

                }
            }
            else
            {
                lblintimeMessage.Visible = true;
                lblouttimeMessage.Visible = true;
            }
                }
 
        }
        public void GetRemainingDays()
        {
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            int currentMonth = userTime.Month;
            int currentYear = userTime.Year;
            int TotalDaysinMonth = DateTime.DaysInMonth(currentYear, currentMonth);
            txtNoofWorkingDays.Text = (TotalDaysinMonth - 4).ToString();
        }
    }
}