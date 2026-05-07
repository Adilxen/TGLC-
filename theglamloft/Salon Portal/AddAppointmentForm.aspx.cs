using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;
using WebGrease.Css.Ast;
using MiddleLayer;
using System.Data;
using System.Text.RegularExpressions;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class AddAppointmentForm : System.Web.UI.Page
    {
        AppointmentAddBL appointAddbl = new AppointmentAddBL();
        AddServiceSaleBL servicesalebl = new AddServiceSaleBL();
        private int userId;
        private string BranchId;
        char PageMode;
        DataTable dtAppointment;
        private int CustomerId;
        protected void Page_Load(object sender, EventArgs e)
        {

            PageMode = Convert.ToChar(Session["PageMode"]);
            if (Request.QueryString["pagemode"] != null)
            {
                PageMode = Convert.ToChar(Request.QueryString["pagemode"]);
                Session["PageMode"] = PageMode;
            }

            if (Request.QueryString["appointmentid"] != null)
            {
                int appointmentId = Convert.ToInt32(Request.QueryString["appointmentid"]);
                Session["appointmentid"] = appointmentId;
            }

            if (!Page.IsPostBack)
            {
                if (PageMode != 'U')
                {
                    DateTime serverTime = DateTime.Now;
                    DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                    dtAppointmentDate.Attributes["min"] = userTime.ToString("yyyy-MM-dd");
                    txtrecc.Text = "0";
                }
                else
                {
                    DataTable dt = appointAddbl.GetMasterDataForEdit(Convert.ToInt32(Session["appointmentid"].ToString()));
                    DateTime saleDate = Convert.ToDateTime(dt.Rows[0]["Appointment_Date"]);
                    DateTime userSaleDate = TimeZoneHelper.ConvertToUserTimeZone(saleDate);
                    dtAppointmentDate.Attributes["min"] = userSaleDate.ToString("yyyy-MM-dd");
                    ddlserviceperson.SelectedValue = dt.Rows[0]["ServiceProvider_Id"].ToString();
                    divfollowup.Visible = true;
                }
                GetBranch();
            }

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
                GetCustomerLookup();

                if (PageMode != 'U')
                {
                    GetService();
                    GetServicePerson();
                    GetDeal();
                }
                else
                {
                    lblheading.Text = "Edit Appointment";
                    GetService();
                    GetServicePerson();
                    GetMasterDataForEdit();
                    GetAppointmentServices();
                }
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
        public void GetCustomerLookup()
        {
            DataTable dt = appointAddbl.AdminGetCustomers(Convert.ToInt32(ddlbranch.SelectedValue));
            if (dt != null && dt.Rows.Count > 0)
            {
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
                //UpdatePanel1.Update();
            }
            else
            {
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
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
                dt = appointAddbl.FilterCustomer("", "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(10));
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
            }
            if (drpsearchby.SelectedValue == "1")
            {
                dt = appointAddbl.FilterCustomer(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
            }
            else if (drpsearchby.SelectedValue == "2")
            {
                dt = appointAddbl.FilterCustomer("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
            }
            else if (drpsearchby.SelectedValue == "3")
            {
                dt = appointAddbl.FilterCustomer("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
            }
            else if (drpsearchby.SelectedValue == "4")
            {
                dt = appointAddbl.FilterCustomer("", "", "", txtSearch.Text, Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
            }
            if (grdCustomer.Rows.Count == 0)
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
            GetCustomerLookup();
            drpsearchby.SelectedIndex = 0;
        }
        protected void chkSelect_CheckedChanged(object sender, EventArgs e)
        {
            lblPhoneMsg.Text = string.Empty;
            lblCustomerNameMsg.Text = string.Empty;
            RadioButton chkSelect = (RadioButton)sender;
            GridViewRow row = (GridViewRow)chkSelect.NamingContainer;
            Label lblCustCode = (Label)row.FindControl("lblCustCode");
            Label lblCustName = (Label)row.FindControl("lblCustName");
            Label lblCustPhoneNo = (Label)row.FindControl("lblCustPhoneNo");
            HiddenField hdnCustomerId = (HiddenField)row.FindControl("hdnCustomerId");
            Session["hdnCustomerId"] = Convert.ToInt32(hdnCustomerId.Value);
            if (chkSelect.Checked)
            {

                txtCustomerName.Text = lblCustName.Text;
                txtPhone.Text = lblCustPhoneNo.Text;

                // Uncheck all other RadioButtons in the GridView
                foreach (GridViewRow gridViewRow in grdCustomer.Rows)
                {
                    if (gridViewRow != row)
                    {
                        RadioButton otherCheckbox = (RadioButton)gridViewRow.FindControl("chkSelect");
                        otherCheckbox.Checked = false;
                    }
                }
            }
            txtCustomerName.Enabled = false;
            txtPhone.Enabled = false;
        }
        public void GetService()
        {
            DataTable dt = servicesalebl.GetService();
            DataRow dr = dt.NewRow();
            dr["Service_Name"] = "Please Select Service";
            dr["Service_Id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            ddlService.DataSource = dt;
            ddlService.DataTextField = "Service_Name";
            ddlService.DataValueField = "Service_Id";
            ddlService.DataBind();
        }

        public void GetDeal()
        {
            DataTable dt = servicesalebl.GetDeal();
            DataRow dr = dt.NewRow();
            dr["Deal_Name"] = "Please Select Service";
            dr["Deal_Id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            ddldeal.DataSource = dt;
            ddldeal.DataTextField = "Deal_Name";
            ddldeal.DataValueField = "Deal_Id";
            ddldeal.DataBind();
        }



        public void GetServicePerson()
        {
            DataTable dt = servicesalebl.GetServicePerson(Convert.ToInt32(BranchId));
            DataRow dr = dt.NewRow();
            dr["Employee_Name"] = "Please Select";
            dr["Employee_id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            ddlserviceperson.DataSource = dt;
            ddlserviceperson.DataTextField = "Employee_Name";
            ddlserviceperson.DataValueField = "Employee_id";
            ddlserviceperson.DataBind();
        }
        protected void ddlService_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblServiceMsg.Text = string.Empty;
            if (ddlService.SelectedValue != "0")
            {
                DataTable dt = servicesalebl.GetServicePrice(Convert.ToInt32(ddlService.SelectedValue));
                if (dt.Rows.Count > 0)
                {
                    txtServAmount.Text = dt.Rows[0]["Service_Price"].ToString();
                }
            }
        }
        protected void dtAppointmentDate_TextChanged(object sender, EventArgs e)
        {
            lblTimeMsg.Text = string.Empty;
            lbldtAppointDateMsg.Text = string.Empty;
            lblBranchErrMsg.Text = string.Empty;
            if (ddlbranch.SelectedValue == "0")
            {
                dtAppointmentDate.Text = "";
                lblBranchErrMsg.Text = "Please Select Branch";
                return;
            }


            //adding mobile check to get customer id
            lblCustomerNameMsg.Text = string.Empty;
            lblPhoneMsg.Text = string.Empty;
            int customerid;
            string regexPattern = @"^\+92\d{10}$";
            string mobilenumber = txtPhone.Text;
            if (Regex.IsMatch(mobilenumber, regexPattern))
            {
                //DataTable dt = servicesalebl.GetCustomer(txtPhone.Text);
                DataTable dt = appointAddbl.CheckCustomerIdinApp(txtPhone.Text, dtAppointmentDate.Text, Convert.ToInt32(ddlbranch.SelectedValue));
                if (dt.Rows.Count > 0)
                {
                    customerid = Convert.ToInt32(dt.Rows[0]["Customer_Id"].ToString());
                }
                else
                {
                    customerid = 0;
                }
            }
            else
            {
                customerid = 0;
            }

            if (dtAppointmentDate.Text != "" && ddlbranch.SelectedValue != "0" && txtPhone.Text != "" && txtCustomerName.Text != "")
            {
                DataTable dt = appointAddbl.GetAvailableTimeSlots(dtAppointmentDate.Text, Convert.ToInt32(ddlbranch.SelectedValue), customerid);
                //DataRow dr = dt.NewRow();
                //dr["Service_Name"] = "Please Select Service";
                //dr["Service_Id"] = "0";
                //dt.Rows.InsertAt(dr, 0);
                ddlTime.DataSource = dt;
                ddlTime.DataTextField = "TimeSlot_Description";
                ddlTime.DataValueField = "TimeSlot_Id";
                ddlTime.DataBind();
                ddlTime.Enabled = true;
            }
            else
            {
                if (dtAppointmentDate.Text == "")
                {
                    lbldtAppointDateMsg.Text = "Please Select Appointment Date";
                    ddlTime.Items.Clear();
                    ddlTime.DataSource = null;
                    ddlTime.DataBind();
                    ddlTime.Enabled = false;
                }
                if (ddlbranch.SelectedValue == "0")
                {
                    lblBranchErrMsg.Text = "Please Select Branch";
                }
                if (txtPhone.Text == "")
                {
                    dtAppointmentDate.Text = string.Empty;
                    lblPhoneMsg.Text = "Please Enter Customer PhoneNo";
                }
                if (txtCustomerName.Text == "")
                {
                    dtAppointmentDate.Text = string.Empty;
                    lblCustomerNameMsg.Text = "Please Enter Customer Name";
                }
                return;
            }
        }
        DataTable GetTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("Service_Id");
            table.Columns.Add("Service_Name");
            table.Columns.Add("Service_Amount");
            table.Columns.Add("Appointment_Date");
            table.Columns.Add("TimeSlot_Id");
            table.Columns.Add("Time");
            table.Columns.Add("DealId");
            table.Columns.Add("IsNew");
            return table;
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            lblCustomerNameMsg.Text = string.Empty;
            lblPhoneMsg.Text = string.Empty;
            lblServiceMsg.Text = string.Empty;
            lbldtAppointDateMsg.Text = string.Empty;
            lblTimeMsg.Text = string.Empty;
            lblServAmountMsg.Text = string.Empty;
            lblerror.Text = string.Empty;
            lbldealmsg.Text = string.Empty;

            string regexPattern = @"^\+92\d{10}$";
            string mobilenumber = txtPhone.Text;
            if (Regex.IsMatch(mobilenumber, regexPattern))
            {
                if (rbser.Checked)
                {

                    if (txtCustomerName.Text != "" && ddlService.SelectedValue != "0" && dtAppointmentDate.Text != "" && ddlTime != null && ddlTime.SelectedValue != "" && ddlbranch.SelectedValue != "0")
                    {


                        if (Session["dtinsertAppointment"] == null)
                        {
                            dtAppointment = GetTable();
                        }
                        else
                        {
                            dtAppointment = (DataTable)Session["dtinsertAppointment"];
                            if (dtAppointment.Rows.Count > 0)
                            {
                                for (int i = 0; i < dtAppointment.Rows.Count; i++)
                                {
                                    string serviceid = dtAppointment.Rows[i]["Service_Id"].ToString();
                                    if (serviceid == ddlService.SelectedValue)
                                    {
                                        lblerror.Text = "Duplicate Data Cannot be Added";
                                        return;
                                    }
                                }
                            }
                        }

                        divgrdAppoint.Visible = true;
                        dtAppointment.Rows.Add(ddlService.SelectedValue, ddlService.SelectedItem, txtServAmount.Text, dtAppointmentDate.Text, ddlTime.SelectedValue, ddlTime.SelectedItem, 0, 1);
                        grdAppointment.DataSource = dtAppointment;
                        grdAppointment.DataBind();
                        decimal totalAmount = dtAppointment.AsEnumerable()
                         .Sum(row => Convert.ToDecimal(row["Service_Amount"]));
                        txtTotalAmount.Text = totalAmount.ToString();

                        Session["dtinsertAppointment"] = dtAppointment;

                        txtCustomerName.Enabled = false;
                        txtPhone.Enabled = false;
                        txtServAmount.Text = string.Empty;
                        ddlService.SelectedValue = "0";
                        dtAppointmentDate.Enabled = false;
                        ddlTime.Enabled = false;
                        ddlserviceperson.Enabled = false;
                    }
                    else
                    {
                        if (txtCustomerName.Text == "")
                        {
                            lblCustomerNameMsg.Text = "Please Enter Customer Name";
                        }
                        if (ddlService.SelectedValue == "0")
                        {
                            lblServiceMsg.Text = "Please Select Service";
                        }
                        if (dtAppointmentDate.Text == "")
                        {
                            lbldtAppointDateMsg.Text = "Please Select Appointment Date";
                        }
                        if (ddlTime == null)
                        {
                            lblTimeMsg.Text = "Please Select Date First";
                        }
                        if (ddlTime.SelectedValue == "")
                        {
                            lblTimeMsg.Text = "Please Select Date First";
                        }
                        if (ddlbranch.SelectedValue == "0")
                        {
                            lblBranchErrMsg.Text = "Please Select Branch";
                        }
                        return;
                    }
                }
                else if (rddea.Checked)
                {
                    if (txtCustomerName.Text != "" && ddldeal.SelectedValue != "0" && dtAppointmentDate.Text != "" && ddlTime != null && ddlTime.SelectedValue != "" && ddlbranch.SelectedValue != "0")
                    {
                        if (Session["dtinsertAppointment"] == null)
                        {
                            dtAppointment = GetTable();
                        }
                        else
                        {
                            dtAppointment = (DataTable)Session["dtinsertAppointment"];
                            if (dtAppointment.Rows.Count > 0)
                            {
                                for (int i = 0; i < dtAppointment.Rows.Count; i++)
                                {
                                    string dealid = dtAppointment.Rows[i]["DealId"].ToString();
                                    if (dealid == ddldeal.SelectedValue)
                                    {
                                        lblerror.Text = "Duplicate Data Cannot be Added";
                                        return;
                                    }
                                }
                            }
                        }
                        divgrdAppoint.Visible = true;
                        DataTable dtt = appointAddbl.GetAppointmentdetailsfromtextbox(dtAppointmentDate.Text, ddlTime.SelectedValue, Convert.ToString(ddlTime.SelectedItem), Convert.ToInt32(ddldeal.SelectedValue));
                        DataTable combinedTable = dtAppointment.Clone();
                        foreach (DataRow row in dtAppointment.Rows)
                        {
                            combinedTable.ImportRow(row);
                        }

                        foreach (DataRow row in dtt.Rows)
                        {
                            combinedTable.ImportRow(row);
                        }

                        decimal totalAmount = combinedTable.AsEnumerable()
                      .Sum(row => Convert.ToDecimal(row["Service_Amount"]));
                        txtTotalAmount.Text = totalAmount.ToString();
                        dtAppointment = combinedTable;
                        grdAppointment.DataSource = dtAppointment;
                        grdAppointment.DataBind();
                        Session["dtinsertAppointment"] = dtAppointment;

                    }
                    else
                    {
                        if (txtCustomerName.Text == "")
                        {
                            lblCustomerNameMsg.Text = "Please Enter Customer Name";
                        }
                        if (dtAppointmentDate.Text == "")
                        {
                            lbldtAppointDateMsg.Text = "Please Select Appointment Date";
                        }
                        if (ddlTime == null)
                        {
                            lblTimeMsg.Text = "Please Select Date First";
                        }
                        if (ddlTime.SelectedValue == "")
                        {
                            lblTimeMsg.Text = "Please Select Date First";
                        }
                        if (ddlbranch.SelectedValue == "0")
                        {
                            lblBranchErrMsg.Text = "Please Select Branch";
                        }
                        if (ddldeal.SelectedValue == "0")
                        {
                            lbldealmsg.Text = "Please Select Deal";
                        }
                        return;
                    }
                }
            }
            else
            {
                lblPhoneMsg.Visible = true;
                lblPhoneMsg.Text = "Please Insert Mobile No as +92xxxxxxxxxx";
                return;
            }
        }
        protected void grdAppointment_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int rowindex = e.RowIndex;
                DataTable dt = (DataTable)Session["dtinsertAppointment"];
                dt.Rows[rowindex].Delete();
                dt.AcceptChanges();
                grdAppointment.DataSource = dt;
                Session["dtinsertAppointment"] = dt;
                grdAppointment.DataBind();
                decimal totalAmount = dt.AsEnumerable()
       .Sum(row => Convert.ToDecimal(row["Service_Amount"]));
                txtTotalAmount.Text = totalAmount.ToString();

                if (dt.Rows.Count == 0)
                {
                    divgrdAppoint.Visible = false;
                    dtAppointmentDate.Enabled = true;
                    ddlTime.Enabled = true;
                    ddlserviceperson.Enabled = true;
                }
                //if (PageMode != 'U')
                //{

                //}
                //else
                //{
                //    if(dt.Rows.Count == 0) { 
                //        appointAddbl.DeleteAllAppointService(userId, Convert.ToInt32(Session["appointmentid"].ToString()));
                //    }
                //}
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public string GetCustomerCode()
        {
            string currentCode = servicesalebl.GetCustomerCode();
            int currentcodeno = int.Parse(currentCode) + 1;
            string newCustomercode = currentcodeno.ToString("000000");
            return newCustomercode;
        }
        public void reset()
        {
            lblAdvAmountMsg.Text = string.Empty;
            lblmsg.Text = string.Empty;
            txtCustomerName.Text = string.Empty;
            txtPhone.Text = string.Empty;
            txtServAmount.Text = string.Empty;
            txtTotalAmount.Text = string.Empty;
            txtAdvAmount.Text = string.Empty;
            dtAppointmentDate.Text = string.Empty;
            ddlTime.Items.Clear();
            ddlTime.DataSource = null;
            ddlTime.DataBind();
            ddlTime.Enabled = false;
            txtCustomerName.Enabled = true;
            txtPhone.Enabled = true;
            txtAdvAmount.Enabled = true;
            btnAdd.Enabled = true;
            btnSave.Enabled = true;
            dtAppointmentDate.Enabled = true;
            grdAppointment.DataSource = null;
            grdAppointment.DataBind();
            ddlserviceperson.Enabled = true;
            ddlserviceperson.SelectedValue = "0";
            txtrecc.Text = string.Empty;
            Session.Remove("dtinsertAppointment");
            Session.Remove("PageMode");
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (PageMode != 'U')
            {
                lblmsg.Text = string.Empty;
                lblerror.Text = string.Empty;
                lblPhoneMsg.Text = string.Empty;
                lblAdvAmountMsg.Text = string.Empty;
                string regexPattern = @"^\+92\d{10}$";
                string mobilenumber = txtPhone.Text;
                if (Regex.IsMatch(mobilenumber, regexPattern))//checking regex here also bcz i do not disabled field after Add
                {
                    if (grdAppointment.Rows.Count > 0)
                    {
                        if (txtCustomerName.Text != "" && dtAppointmentDate.Text != "" && ddlTime != null)
                        {
                            decimal advanceAmount;
                            if (txtAdvAmount.Text == "")
                            {
                                advanceAmount = 0;
                            }
                            else
                            {
                                advanceAmount = Convert.ToDecimal(txtAdvAmount.Text);
                                if (advanceAmount >= Convert.ToDecimal(txtTotalAmount.Text))
                                {
                                    lblAdvAmountMsg.Text = "Advance Amount must be Less than Total Amount";
                                    return;
                                }
                            }
                            //DateTime selectedDate = DateTime.Parse(dtAppointmentDate.Text).Date.Add(DateTime.Now.TimeOfDay);
                            DataTable dt = servicesalebl.GetCustomer(txtPhone.Text);
                            if (dt.Rows.Count > 0)
                            {
                                CustomerId = Convert.ToInt32(dt.Rows[0]["Customer_Id"].ToString());
                                string CustomerName = Convert.ToString(dt.Rows[0]["Customer_Name"].ToString());
                                //if(Session["hdnCustomerId"] != null)
                                //{
                                //    CustomerId = (int)Session["hdnCustomerId"];
                                //}
                                DataTable dtinsertAppoint = new DataTable();
                                dtinsertAppoint = (DataTable)Session["dtinsertAppointment"];


                                DataTable dtCode = appointAddbl.SaveAppointmentMaster(CustomerId, CustomerName, "", txtPhone.Text, Convert.ToDecimal(txtTotalAmount.Text), advanceAmount, /*selectedDate*/ DateTime.Parse(dtAppointmentDate.Text), Convert.ToInt32(ddlTime.SelectedValue), Convert.ToInt32(ddlbranch.SelectedValue), userId, Convert.ToInt32(ddlserviceperson.SelectedValue), 0, 0, 0, "", 0, 0, 0, Convert.ToInt32(txtrecc.Text), dtinsertAppoint);
                                Session.Remove("dtinsertAppointment");

                                reset();
                                //lblmsg.Text = "Record Saved Successfully";
                                if (dtCode != null)
                                {
                                    string code = dtCode.Rows[0]["Appointment_No"].ToString();
                                    lblmsg.Text = "Record Saved Successfully and your Appointment No is " + code;
                                    //string script = $"swal({{ title: '{code}', icon: 'success', button: 'OK' }});";
                                    //ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", script, true);
                                    //return;

                                }
                            }
                            else
                            {
                                
                                    string CustomerCode = GetCustomerCode();
                                    DataTable dtinsertAppoint = new DataTable();
                                    dtinsertAppoint = (DataTable)Session["dtinsertAppointment"];
                                    DataTable dtCode = appointAddbl.SaveAppointmentMaster(CustomerId, txtCustomerName.Text, CustomerCode, txtPhone.Text, Convert.ToDecimal(txtTotalAmount.Text), advanceAmount, /*selectedDate*/ DateTime.Parse(dtAppointmentDate.Text), Convert.ToInt32(ddlTime.SelectedValue), Convert.ToInt32(ddlbranch.SelectedValue), userId, Convert.ToInt32(ddlserviceperson.SelectedValue), 0, 0, 0, "", 0, 0, 0, Convert.ToInt32(txtrecc.Text), dtinsertAppoint);
                                    Session.Remove("dtinsertAppointment");

                                    reset();
                                    if (dtCode != null)
                                    {
                                        string code = dtCode.Rows[0]["Appointment_No"].ToString();
                                        lblmsg.Text = "Record Saved Successfully and your Appointment No is " + code;
                                    }
                            }


                        }
                        else
                        {
                            if (txtCustomerName.Text == "")
                            {
                                lblCustomerNameMsg.Text = "Please Enter Customer Name";
                            }
                            if (int.TryParse(txtAdvAmount.Text, out int num1) && num1 < 0)
                            {
                                lblAdvAmountMsg.Text = "Please Insert Valid Advance Amount";
                            }
                            if (ddlTime == null)
                            {
                                lblTimeMsg.Text = "Please Select Date First";
                            }
                            return;
                        }
                    }
                    else
                    {
                        lblmsg.Text = "Please Add Products";
                    }
                }
                else
                {
                    lblPhoneMsg.Visible = true;
                    lblPhoneMsg.Text = "Please Insert Mobile No as +92xxxxxxxxxx";
                    return;
                }

            }
            else
            {
                DataTable dtinsertAppoint = new DataTable();
                dtinsertAppoint = (DataTable)Session["dtinsertAppointment"];
                DataView dvInsertAppoint = new DataView(dtinsertAppoint);
                dvInsertAppoint.RowFilter = "IsNew = 1";
                dtinsertAppoint = dvInsertAppoint.ToTable();
                decimal advanceAmount = Convert.ToDecimal(txtAdvAmount.Text);
                if (advanceAmount >= Convert.ToDecimal(txtTotalAmount.Text))
                {
                    lblAdvAmountMsg.Text = "Advance Amount must be Less than Total Amount";
                    return;
                }
                if (dtinsertAppoint.Rows.Count > 0)
                {
                    for (int i = 0; i < dtinsertAppoint.Rows.Count; i++)
                    {
                        DataTable dt = appointAddbl.CheckDataForUpdate(Convert.ToInt32(Session["appointmentid"].ToString()), Convert.ToInt32(dtinsertAppoint.Rows[i]["Service_Id"].ToString()));
                        if (dt.Rows.Count > 0)
                        {
                            DataTable dtCode = appointAddbl.UpdateAppointment(Convert.ToDecimal(txtTotalAmount.Text), advanceAmount, DateTime.Parse(dtAppointmentDate.Text), Convert.ToInt32(ddlTime.SelectedValue), userId, Convert.ToInt32(Session["appointmentid"].ToString()), Convert.ToInt32(txtrecc.Text), dtinsertAppoint, Convert.ToInt32(dtinsertAppoint.Rows[i]["Service_Id"].ToString()));

                            reset();
                            if (dtCode != null)
                            {
                                string code = dtCode.Rows[0]["Appointment_No"].ToString();
                                lblmsg.Text = "Record Updated Successfully and your Appointment No is " + code;
                            }
                        }
                        else
                        {
                            DataTable dtCode = appointAddbl.UpdateMasterInsertDetail(Convert.ToDecimal(txtTotalAmount.Text), advanceAmount, DateTime.Parse(dtAppointmentDate.Text), Convert.ToInt32(ddlTime.SelectedValue), userId, Convert.ToInt32(Session["appointmentid"].ToString()), Convert.ToInt32(ddlserviceperson.SelectedValue), Convert.ToInt32(txtrecc.Text), dtinsertAppoint);
                            reset();
                            if (dtCode != null)
                            {
                                string code = dtCode.Rows[0]["Appointment_No"].ToString();
                                lblmsg.Text = "Record Updated Successfully and your Appointment No is " + code;
                            }
                        }

                    }

                    //lblmsg.Text = "Record Updated Successfully";
                    //reset();
                }
                else
                {
                    if (Convert.ToDecimal(txtTotalAmount.Text) > 0)
                    {
                        DataTable dtCode = appointAddbl.DeleteAppointService(Convert.ToDecimal(txtTotalAmount.Text), advanceAmount, DateTime.Parse(dtAppointmentDate.Text), Convert.ToInt32(ddlTime.SelectedValue), userId, Convert.ToInt32(Session["appointmentid"].ToString()), Convert.ToInt32(ddlserviceperson.SelectedValue), (DataTable)Session["dtinsertAppointment"]);
                        //reset();
                        if (dtCode != null)
                        {
                            string code = dtCode.Rows[0]["Appointment_No"].ToString();
                            lblmsg.Text = "Record Updated Successfully and your Appointment No is " + code;
                        }
                        else
                        {
                            appointAddbl.updateonlymaster(Convert.ToDecimal(txtTotalAmount.Text), advanceAmount, DateTime.Parse(dtAppointmentDate.Text), Convert.ToInt32(ddlTime.SelectedValue), userId, Convert.ToInt32(Session["appointmentid"].ToString()), Convert.ToInt32(ddlserviceperson.SelectedValue), Convert.ToInt32(txtrecc.Text));
                            reset();
                            lblmsg.Text = "Record Updated Successfully";
                            
                        }
                    }
                    else
                    {
                        DataTable dttCode = appointAddbl.DeleteAppointService(Convert.ToDecimal(txtTotalAmount.Text), advanceAmount, DateTime.Parse(dtAppointmentDate.Text), Convert.ToInt32(ddlTime.SelectedValue), userId, Convert.ToInt32(Session["appointmentid"].ToString()), Convert.ToInt32(ddlserviceperson.SelectedValue), (DataTable)Session["dtinsertAppointment"]);
                        appointAddbl.DeleteAppointMaster(Convert.ToInt32(Session["appointmentid"].ToString()));
                        appointAddbl.DeleteAppointDetail(Convert.ToInt32(Session["appointmentid"].ToString()));
                        reset();
                        string code = dttCode.Rows[0]["Appointment_No"].ToString();
                        lblmsg.Text = "Record Updated Successfully and your Appointment No is " + code;
                        if (dttCode != null)
                        {
                            string codee = dttCode.Rows[0]["Appointment_No"].ToString();
                            lblmsg.Text = "Record Updated Successfully and your Appointment No is " + code;
                        }
                    }



                }
            }
        }

        public void GetMasterDataForEdit()
        {
            DataTable dt = appointAddbl.GetMasterDataForEdit(Convert.ToInt32(Session["appointmentid"].ToString()));
            DataTable dtcheck = appointAddbl.CheckAppointmentSale(Convert.ToInt32(Session["appointmentid"].ToString()));
            if (dtcheck.Rows.Count > 0)
            {
                txtCustomerName.Text = dt.Rows[0]["Customer_Name"].ToString();
                txtPhone.Text = dt.Rows[0]["Customer_PhoneNo"].ToString();
                txtTotalAmount.Text = dt.Rows[0]["Total_Amount"].ToString();
                txtAdvAmount.Text = dt.Rows[0]["Advance_Amount"].ToString();
                txtrecc.Text = dt.Rows[0]["Reccuring_Days"].ToString();
                GetBranch();
                ddlbranch.SelectedValue = dt.Rows[0]["Branch_Id"].ToString();
                dtAppointmentDate.Text = Convert.ToDateTime(dt.Rows[0]["Appointment_Date"]).ToString("yyyy-MM-dd");
                int custid = Convert.ToInt32(dt.Rows[0]["Customer_Id"].ToString());
                DataTable dt1 = appointAddbl.GetAvailableTimeSlotsonEdit(dtAppointmentDate.Text, Convert.ToInt32(ddlbranch.SelectedValue), custid);
                ddlTime.DataSource = dt1;
                ddlTime.DataTextField = "TimeSlot_Description";
                ddlTime.DataValueField = "TimeSlot_Id";
                ddlTime.DataBind();
                ddlTime.SelectedValue = dt.Rows[0]["TimeSlot_Id"].ToString();
                ddlTime.Enabled = false;
                txtAdvAmount.Enabled = false;
                txtCustomerName.Enabled = false;
                txtPhone.Enabled = false;
                divgrdAppoint.Visible = true;
                dtAppointmentDate.Enabled = false;
                btnAdd.Enabled = false;
                btnSave.Enabled = false;
                string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);

            }
            else
            {
                txtCustomerName.Text = dt.Rows[0]["Customer_Name"].ToString();
                txtPhone.Text = dt.Rows[0]["Customer_PhoneNo"].ToString();
                txtTotalAmount.Text = dt.Rows[0]["Total_Amount"].ToString();
                txtAdvAmount.Text = dt.Rows[0]["Advance_Amount"].ToString();
                txtrecc.Text = dt.Rows[0]["Reccuring_Days"].ToString();
                GetBranch();
                ddlbranch.SelectedValue = dt.Rows[0]["Branch_Id"].ToString();
                dtAppointmentDate.Text = Convert.ToDateTime(dt.Rows[0]["Appointment_Date"]).ToString("yyyy-MM-dd");
                int custid = Convert.ToInt32(dt.Rows[0]["Customer_Id"].ToString());
                DataTable dt1 = appointAddbl.GetAvailableTimeSlotsonEdit(dtAppointmentDate.Text, Convert.ToInt32(ddlbranch.SelectedValue), custid);
                ddlTime.DataSource = dt1;
                ddlTime.DataTextField = "TimeSlot_Description";
                ddlTime.DataValueField = "TimeSlot_Id";
                ddlTime.DataBind();
                ddlTime.SelectedValue = dt.Rows[0]["TimeSlot_Id"].ToString();
                ddlTime.Enabled = false;
                dtAppointmentDate.Enabled = false;
                txtCustomerName.Enabled = false;
                txtPhone.Enabled = false;
                divgrdAppoint.Visible = true;
            }
        }

        public void GetAppointmentServices()
        {
            DataTable dt = appointAddbl.GetAppointmentServices(Convert.ToInt32(Session["appointmentid"].ToString()));
            if (dt.Rows.Count > 0)
            {
                DataTable dtcheck = appointAddbl.CheckAppointmentSale(Convert.ToInt32(Session["appointmentid"].ToString()));
                if (dtcheck.Rows.Count > 0)
                {
                    grdAppointment.DataSource = Session["fromdb"] = dt;
                    grdAppointment.DataBind();
                    Session["dtinsertAppointment"] = Session["fromdb"];

                    foreach (GridViewRow row in grdAppointment.Rows)
                    {
                        LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;

                        if (lnkDelete != null)
                        {
                            lnkDelete.Enabled = false;

                            lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                        }
                    }
                }
                else
                {
                    grdAppointment.DataSource = Session["fromdb"] = dt;
                    grdAppointment.DataBind();
                    Session["dtinsertAppointment"] = Session["fromdb"];
                }

            }
        }





        protected void btnClear_Click(object sender, EventArgs e)
        {
            lblmsg.Text = string.Empty;
            lblAdvAmountMsg.Text = string.Empty;
            txtCustomerName.Text = string.Empty;
            txtPhone.Text = string.Empty;
            txtServAmount.Text = string.Empty;
            txtTotalAmount.Text = string.Empty;
            txtAdvAmount.Text = string.Empty;
            dtAppointmentDate.Text = string.Empty;
            ddlTime.Items.Clear();
            ddlTime.DataSource = null;
            ddlTime.DataBind();
            ddlTime.Enabled = false;
            txtCustomerName.Enabled = true;
            txtPhone.Enabled = true;
            txtAdvAmount.Enabled = true;
            btnAdd.Enabled = true;
            btnSave.Enabled = true;
            dtAppointmentDate.Enabled = true;
            grdAppointment.DataSource = null;
            grdAppointment.DataBind();
            Session.Remove("dtinsertAppointment");
            Session.Remove("PageMode");
            divgrdAppoint.Visible = false;
            ddlserviceperson.Enabled = true;
            PageMode = ' ';
            if (PageMode != 'U')
            {
                lblheading.Text = "Add Appointment";
            }
        }

        protected void btnList_Click(object sender, EventArgs e)
        {
            Session.Remove("dtinsertAppointment");
            Response.Redirect("AppointmentViewForm.aspx");
        }

        protected void txtPhone_TextChanged(object sender, EventArgs e)
        {
            lblCustomerNameMsg.Text = string.Empty;
            lblPhoneMsg.Text = string.Empty;
            string regexPattern = @"^\+92\d{10}$";
            string mobilenumber = txtPhone.Text;
            if (Regex.IsMatch(mobilenumber, regexPattern))
            {
                DataTable dt = servicesalebl.GetCustomer(txtPhone.Text);
                if (dt.Rows.Count > 0)
                {
                    txtCustomerName.Text = dt.Rows[0]["Customer_Name"].ToString();
                    txtCustomerName.Enabled = false;
                }
                else
                {
                    //if the phoneNo entered is not available in database
                    txtCustomerName.Text = string.Empty;
                    lblPhoneMsg.Text = "This Phone No is not Registered";
                    txtCustomerName.Enabled = true;
                }
            }
            else
            {
                txtCustomerName.Text = string.Empty;
                lblPhoneMsg.Text = "Please Insert Mobile No as +92xxxxxxxxxx";
                return;
            }
        }

        protected void rbMessage_CheckedChanged(object sender, EventArgs e)
        {
            if (rbMessage.Checked)
            {
                divcomment.Visible = true;
                divcommentopt.Visible = true;
            }
            else
            {
                divcomment.Visible = false;
            }
        }

        protected void rbCall_CheckedChanged(object sender, EventArgs e)
        {
            if (rbCall.Checked)
            {
                divcomment.Visible = false;
                divcommentopt.Visible = true;
            }
        }

        protected void btnResponse_Click(object sender, EventArgs e)
        {
            DataTable dt = appointAddbl.CheckUpdateFollowup(Convert.ToInt32(Session["appointmentid"].ToString()));

            if (dt.Rows.Count > 0)
            {
                lblmsg.Visible = true;
                lblmsg.Text = "Client Follow Up already Updated";
                return;
            }
            else
            {
                appointAddbl.updatefllowup(1, rbCall.Checked, rbMessage.Checked, txtComments.Text, rbconfirm.Checked, rbreject.Checked, rbreschedule.Checked, Convert.ToInt32(Session["appointmentid"].ToString()));
                reset();

                lblmsg.Visible = true;
                lblmsg.Text = "Client Follow Up Updated";
            }
        }

        protected void rbser_CheckedChanged(object sender, EventArgs e)
        {

            ddldeal.Enabled = false;
            ddlService.Enabled = true;
            ddldeal.SelectedIndex = 0;
        }

        protected void rddea_CheckedChanged(object sender, EventArgs e)
        {

            ddldeal.Enabled = true;
            ddlService.Enabled = false;
            ddlService.SelectedIndex = 0;
        }

        protected void ddldeal_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbldealmsg.Text = string.Empty;
            if (ddldeal.SelectedValue != "0")
            {
                DataTable dt = servicesalebl.GetDealPrice(Convert.ToInt32(ddldeal.SelectedValue));
                if (dt.Rows.Count > 0)
                {
                    txtServAmount.Text = dt.Rows[0]["Deal_Price"].ToString();
                }
            }
        }
    }
}