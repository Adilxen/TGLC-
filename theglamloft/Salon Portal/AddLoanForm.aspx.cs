using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using MiddleLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;
using WebGrease.Css.Ast;
using System.Web.Http.Results;
using DataAccessLayer;
using System.IO;
using System.Text.RegularExpressions;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class AddLoanForm : System.Web.UI.Page
    {
        LoanAddBL loanAddbl = new LoanAddBL();
        AppointmentAddBL appointAddbl = new AppointmentAddBL();
        AttendanceAddBL addattendancebl = new AttendanceAddBL();
        IssuanceAddBL issueaddbl = new IssuanceAddBL();
        AddAdvanceFormBL aafbl = new AddAdvanceFormBL();
        AddSubsidiaryFormBL addsubbl = new AddSubsidiaryFormBL();
        string key;
        string MasterCode;
        string ControlCode;
        string NewAccount;
        private int userId;
        private string BranchId;
        char PageMode;
        private int EmployeeId;
        Stream globalStream = null;
        string globalFileName = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            PageMode = Convert.ToChar(Session["PageMode"]);
            if (!Page.IsPostBack)
            {
                GetBranch();
                GetLoanType();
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
                GetPaymentMode();
                GetUsers();

                if (PageMode != 'U')
                {
                    DateTime serverTime = DateTime.Now;
                    DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                    txtLoanApproveMonth.Attributes["max"] = userTime.ToString("yyyy-MM-dd");
                    txtLoanApproveMonth.Text = userTime.Date.ToString("yyyy-MM-dd");

                    txtPaymentDate.Attributes["max"] = userTime.ToString("yyyy-MM-dd");
                    txtPaymentDate.Text = userTime.Date.ToString("yyyy-MM-dd");
                    //GetService();
                }
                else
                {
                    lblheading.Text = "Loan";
                    //GetService();
                    GetMasterDataForView();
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
        public void GetLoanType()
        {
            try
            {
                DataTable dt = loanAddbl.GetLoanType();
                DataRow dr = dt.NewRow();
                dr["LoanType_Name"] = "Please Select An Option";
                dr["LoanType_Id"] = 0;
                dt.Rows.InsertAt(dr, 0);
                ddlLoanType.DataSource = dt;
                ddlLoanType.DataTextField = "LoanType_Name";
                ddlLoanType.DataValueField = "LoanType_Id";
                ddlLoanType.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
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
            DataTable dt = loanAddbl.AdminGetEmployees(Convert.ToInt32(ddlbranch.SelectedValue));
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
                dt = loanAddbl.FilterEmployee("", "", "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(10));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
            }
            if (drpsearchby.SelectedValue == "1")
            {
                dt = loanAddbl.FilterEmployee(txtSearch.Text, "", "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
            }
            else if (drpsearchby.SelectedValue == "2")
            {
                dt = loanAddbl.FilterEmployee("", txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
            }
            else if (drpsearchby.SelectedValue == "3")
            {
                dt = loanAddbl.FilterEmployee("", "", txtSearch.Text, "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(99999999));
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
            lblBranchErrMsg.Text = string.Empty;
            txtLoanAmount.Text = string.Empty;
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
            DataTable dt = loanAddbl.AdminGetEmployees(Convert.ToInt32(ddlbranch.SelectedValue));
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
                    DataTable dt2 = loanAddbl.AdminGetEmployees(Convert.ToInt32(ddlbranch.SelectedValue));
                    DataRow dr2 = dt2.NewRow();
                    dr2["Employee_Name"] = "";
                    dr2["Employee_Id"] = "0";
                    dt2.Rows.InsertAt(dr2, 0);
                    ddlEmployeeName.DataSource = dt2;
                    ddlEmployeeName.DataTextField = "Employee_Name";
                    ddlEmployeeName.DataValueField = "Employee_Id";
                    ddlEmployeeName.DataBind();

                    GetUsers(); //added on 22/09/23 due to Advance form has Employee drp with accountant cat
                }
                if (ddlbranch.SelectedValue != "0")
                {
                    DataTable dtcheck = loanAddbl.CheckEmpLoan(Convert.ToInt32(hdnEmployeeId.Value));
                    if (dtcheck != null && dtcheck.Rows.Count > 0)
                    {
                        decimal salary = Convert.ToDecimal(dtcheck.Rows[0]["Employee_Salary"]);
                        decimal totalLoan = 0;
                        foreach (DataRow rows in dtcheck.Rows)
                        {
                            totalLoan += Convert.ToDecimal(rows["Loan_Amount"]);
                        }

                        //if(totalLoan < salary)
                        //{
                            //Session["PageMode"] = Convert.ToChar("U");
                            ddlEmployeeName.SelectedValue = hdnEmployeeId.Value;
                            txtEmpCode.Text = dtcheck.Rows[0]["Employee_Code"].ToString();

                            txtLoanAmount.Enabled = true; //Loan Field Enabled

                            if (Session["PageMode"] != null)
                            {
                                char sessionPageModeChar = (char)(Session["PageMode"]);
                                sessionPageModeHidden.Value = sessionPageModeChar.ToString();
                            }
                        //}
                        //else 
                        //{
                        //    lblerror.Text = "Employee Previous Loan Not Complete yet";
                        //    txtEmpCode.Text = string.Empty;
                        //    ddlEmployeeName.SelectedValue = "0";

                        //    txtLoanAmount.Enabled = false; //Loan Field Disabled

                        //    foreach (GridViewRow gridViewRow in grdEmployee.Rows)
                        //    {
                        //        if (gridViewRow != row)
                        //        {
                        //            RadioButton otherCheckbox = (RadioButton)gridViewRow.FindControl("chkSelect");
                        //            otherCheckbox.Checked = false;
                        //        }
                        //    }

                        //    return;
                        //}                        

                    }
                    else
                    {
                        txtEmpCode.Text = lblEmpCode.Text;
                        ddlEmployeeName.SelectedValue = hdnEmployeeId.Value;

                        txtLoanAmount.Enabled = true; //Loan Field Disabled
                    }
                }
                else
                {
                    if (ddlbranch.SelectedValue == "0")
                    {
                        lblBranchErrMsg.Text = "Please Select Branch";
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

        protected void btnList_Click(object sender, EventArgs e)
        {
            Session.Remove("Loanid");
            Session.Remove("PageMode");
            Response.Redirect("LoanViewForm.aspx");
        }

        protected void txtLoanAmount_TextChanged(object sender, EventArgs e)
        {
            lblSelectEmpMsg.Text = string.Empty;
            lblLoanAmountMsg.Text = string.Empty;
            lblLoanApprvMonMsg.Text = string.Empty;


            if (ddlEmployeeName.SelectedValue != "0" && ddlEmployeeName.SelectedValue != "" && txtLoanAmount.Text != "" && decimal.TryParse(txtLoanAmount.Text, out decimal num) && num >= 1)
            {
                
            }
            else
            {
                if(ddlEmployeeName.SelectedValue == "0" || ddlEmployeeName.SelectedValue == "")
                {
                    lblSelectEmpMsg.Text = "Please Select Employee";
                }
                if(txtLoanAmount.Text == "")
                {
                    lblLoanAmountMsg.Text = "Please Enter Loan Amount";
                }
                if (decimal.TryParse(txtLoanAmount.Text, out decimal num1) && num1 < 1)
                {
                    lblLoanAmountMsg.Visible = true;
                    lblLoanAmountMsg.Text = "Please Enter Valid Loan Amount";
                }
                return;
            }
            
        }
       
        public void GetUsers()//for Issued By Dropdown
        {
            //DataTable dt = issueaddbl.GetUsers();
            //DataRow dr = dt.NewRow();
            //dr["User_Name"] = "Please Select";
            //dr["User_Id"] = "0";
            //dt.Rows.InsertAt(dr, 0);
            //ddlApprovalPerson.DataSource = dt;
            //ddlApprovalPerson.DataTextField = "User_Name";
            //ddlApprovalPerson.DataValueField = "User_Id";
            //ddlApprovalPerson.DataBind();
            if (ddlbranch.SelectedValue != "0")
            {
                try
                {

                    DataTable dt = aafbl.GetApprovelperson(Convert.ToInt32(ddlbranch.SelectedValue));
                    DataRow dr = dt.NewRow();
                    dr["Employee_Name"] = "Please Select An Option";
                    dr["Employee_Id"] = 0;
                    dt.Rows.InsertAt(dr, 0);
                    ddlApprovalPerson.DataSource = dt;
                    ddlApprovalPerson.DataTextField = "Employee_Name";
                    ddlApprovalPerson.DataValueField = "Employee_Id";
                    ddlApprovalPerson.DataBind();
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
            
        }
        public void GetPaymentMode()
        {
            DataTable dt = loanAddbl.GetPaymentMode();
            ddlPaymentMode.DataSource = dt;
            ddlPaymentMode.DataTextField = "PaymentMode_Name";
            ddlPaymentMode.DataValueField = "PaymentMode_Id";
            ddlPaymentMode.DataBind();
        }
        protected void btnUpload_Click(object sender, EventArgs e)
        {
            lblAttachImgMsg.Text = string.Empty;
            if (!FUImgDoc.HasFile)
            {
                lblAttachImgMsg.Text = "Please Upload a File";
                return;
            }
            //if (Session["PageMode"].ToString() == "U" && !FUImgDoc.HasFile)
            //{
            //    return;
            //}
            else
            {
                if (FUImgDoc.HasFile)
                {
                    string ext = System.IO.Path.GetExtension(FUImgDoc.PostedFile.FileName);
                    if (ext.ToLower() == ".jpg" ||
                        ext.ToLower() == ".jpeg" ||
                        ext.ToLower() == ".png" ||
                        ext.ToLower() == ".img" ||
                        ext.ToLower() == ".doc" ||
                        ext.ToLower() == ".docx" ||
                        ext.ToLower() == ".pdf"
                        )
                    {
                        int fileSize = FUImgDoc.PostedFile.ContentLength; // File size in bytes
                        int maxSize = 512 * 1024; // Maximum size in bytes (512 KB)
                        if (fileSize <= maxSize)
                        {
                            byte[] bArr = null;
                            Session["uploadedImageName1"] = globalFileName = FUImgDoc.PostedFile.FileName;
                            globalStream = FUImgDoc.PostedFile.InputStream;
                            Session["isImageUploaded1"] = true;
                            Session["uploadedImageEx1"] = System.IO.Path.GetExtension(FUImgDoc.PostedFile.FileName);
                            BinaryReader br = new BinaryReader(globalStream);
                            bArr = br.ReadBytes((Int32)globalStream.Length);
                            string base64str = Convert.ToBase64String(bArr, 0, bArr.Length);
                            Session["Base64String1"] = base64str;
                            if (ext.ToLower() == ".jpg" || ext.ToLower() == ".jpeg" || ext.ToLower() == ".png" || ext.ToLower() == ".img")
                            { 
                                AttachmentImgDoc.ImageUrl = "data:image/png;base64," + base64str; 
                            }
                            else if (ext.ToLower() == ".doc" || ext.ToLower() == ".docx" || ext.ToLower() == ".pdf")
                            {
                                AttachmentImgDoc.ImageUrl = "/Documents_Server/doc.png";
                            }
                            AttachmentImgDoc.Visible = true;
                            ImageViewLink.Visible = false;
                            lblAttachImgMsg.Text = string.Empty;
                        }
                        else
                        {
                            AttachmentImgDoc.ImageUrl = "";
                            lblAttachImgMsg.Text = "The selected file size exceeds the limit of 5 MB.";
                            ImageViewLink.Visible = false;
                        }
                    }
                    else
                    {
                        AttachmentImgDoc.ImageUrl = "";
                        lblAttachImgMsg.Text = "Please Select a Valid File";
                        ImageViewLink.Visible = false;
                    }
                }
                else
                {
                    AttachmentImgDoc.ImageUrl = "";
                    lblAttachImgMsg.Text = "Please Upload a File";
                    ImageViewLink.Visible = false;
                }
            }
        }
        public void uploadImg()
        {
            if (Session["uploadedImageName1"] != null && !string.IsNullOrEmpty(Session["uploadedImageName1"].ToString()))
            {
                if (HttpContext.Current.Session["uploadedImageName1"].ToString() != null)
                {
                    byte[] bytes = System.Convert.FromBase64String(Session["Base64String1"].ToString());
                    Session["ImagePath"] = Path.Combine("/Documents_Server/", Session["uploadedImageName1"].ToString());
                    string savePath = Server.MapPath("/Documents_Server/" + Session["uploadedImageName1"].ToString());
                    File.WriteAllBytes(savePath, bytes);
                }
            }
        }
        public string GetCode()
        {
            string Code = addsubbl.GetCode();
            if (Code == "000")
            {
               return Code = "001";
            }
            else
            {
                int Currentcode = int.Parse(Code) + 1;
                string NewCurrentCode = Currentcode.ToString("D3");
                return  NewCurrentCode;
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblmsg.Text = string.Empty;
            lblerror.Text = string.Empty;
            lblApprovalPersonMsg.Text = string.Empty;
            lblAttachImgMsg.Text = string.Empty;
            lblLoanApprvMonMsg.Text = string.Empty;
            lblPaymentDateMsg.Text = string.Empty;
            lblLoanTypeMsg.Text = string.Empty;

            if (PageMode != 'U')
            {

                if (ddlEmployeeName.SelectedValue != "0" && ddlEmployeeName.SelectedValue != "" && txtLoanAmount.Text != "" && decimal.TryParse(txtLoanAmount.Text, out decimal num) && num >= 1 && txtLoanApproveMonth.Text != "" && txtPaymentDate.Text != "" && ddlApprovalPerson.SelectedValue != "0" && ddlLoanType.SelectedValue != "0" && ddlbranch.SelectedValue != "0" && AttachmentImgDoc.ImageUrl != "")
                {
                    DateTime loanapprovedate;
                    DateTime loanpaymentdate;

                    //if (DateTime.TryParse(txtInTime.Text, out intime) && DateTime.TryParse(txtOutTime.Text, out outtime))
                    if (DateTime.TryParse(txtLoanApproveMonth.Text, out loanapprovedate) && DateTime.TryParse(txtPaymentDate.Text, out loanpaymentdate))
                    {
                        if (loanpaymentdate >= loanapprovedate)
                        {
                            //lblOuttimeMsg.Text = "Please Select Correct Out Time";
                        }
                        else
                        {
                            lblPaymentDateMsg.Text = "Please Select Correct Date";
                            return;
                        }
                    }

                    DataTable dt = addsubbl.GetDetailForAccountNo(Convert.ToInt32(4));
                    if (dt.Rows[0]["COA_ID"].ToString() == "1")
                    {
                        key = "AA";
                        MasterCode = dt.Rows[0]["Master_Account_Code"].ToString();
                        ControlCode = dt.Rows[0]["Control_Account_Code"].ToString();
                    }
                    DataTable dt1 = addsubbl.GetLastAccountNo(Convert.ToInt32(4));
                    if (dt1.Rows.Count > 0)
                    {
                        int CurrentAccount = int.Parse(dt1.Rows[0]["Account_No"].ToString()) + 1;
                        NewAccount = CurrentAccount.ToString("D4");
                    }
                    else
                    {
                        NewAccount = "0001";
                    }
                    string txtTitle;
                    txtTitle = txtEmpCode.Text + ddlEmployeeName.SelectedItem.Text + " Loan Receivable";
                    
                    DataTable dt3 = addsubbl.CheckDuplication(txtTitle);
                    if (dt3.Rows.Count > 0)
                    {
                        //lblerror.Text = "Account Title Already Exist";
                        //return;
                    }
                    else
                    {
                        string AccountNo = key.ToString().ToUpper() + MasterCode.ToString() + ControlCode.ToString() + NewAccount.ToString();
                        addsubbl.SaveSubsidiaryAccount(GetCode(), txtTitle, Convert.ToInt32(4), AccountNo.ToString(), userId);
                    }


                    uploadImg();
                    string imagePath = Session["ImagePath"].ToString();
                    loanAddbl.SaveLoanMaster(Convert.ToInt32(ddlEmployeeName.SelectedValue), Convert.ToDecimal(txtLoanAmount.Text), DateTime.Parse(txtLoanApproveMonth.Text), Convert.ToInt32(ddlApprovalPerson.SelectedValue), imagePath, Convert.ToInt32(ddlPaymentMode.SelectedValue), DateTime.Parse(txtPaymentDate.Text), Convert.ToInt32(ddlLoanType.SelectedValue), Convert.ToInt32(ddlbranch.SelectedValue), userId);
                    reset();

                    string script = @"
                                swal({
                                    title: 'Loan Saved Successfully',
                                    icon: 'success',
                                    buttons: {
                                        confirm: 'OK'
                                    }
                                }).then (function () {
                                    window.location.href = 'LoanViewForm.aspx';
                                });
                            ";
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "successScript", script, true);
                    //lblmsg.Text = "Loan Saved Successfully";


                }
                else
                {
                    if (ddlEmployeeName.SelectedValue == "0" || ddlEmployeeName.SelectedValue == "")
                    {
                        lblSelectEmpMsg.Text = "Please Select Employee";
                    }                    
                    if (txtLoanAmount.Text == "")
                    {
                        lblLoanAmountMsg.Text = "Please Enter Loan Amount";
                    }
                    if (decimal.TryParse(txtLoanAmount.Text, out decimal num2) && num2 < 1)
                    {
                        lblLoanAmountMsg.Visible = true;
                        lblLoanAmountMsg.Text = "Please Enter Valid Loan Amount";
                    }
                    if (txtLoanApproveMonth.Text == "")
                    {
                        lblLoanApprvMonMsg.Text = "Please Select Date";
                    }
                    if (txtPaymentDate.Text == "")
                    {
                        lblPaymentDateMsg.Text = "Please Select Date";
                    }
                    if (ddlApprovalPerson.SelectedValue == "0")
                    {
                        lblApprovalPersonMsg.Text = "Please Select Approval Person";
                    }
                    if(ddlLoanType.SelectedValue == "0")
                    {
                        lblLoanTypeMsg.Text = "Please Select Loan Type";
                    }
                    if(ddlbranch.SelectedValue == "0")
                    {
                        lblBranchErrMsg.Text = "Please Select Branch";
                    }
                    if(AttachmentImgDoc.ImageUrl == "")
                    {
                        lblAttachImgMsg.Text = "Please Upload File";
                    }
                    return;
                }




            }

        }
        public void reset()
        {
            txtEmpCode.Text = string.Empty;
            if(ddlEmployeeName != null)
            {
                ddlEmployeeName.SelectedValue = "0";
            }
            txtLoanAmount.Text = string.Empty;
            ddlApprovalPerson.SelectedValue = "0";
            AttachmentImgDoc.ImageUrl = "";
            ImageViewLink.Visible = false;

            lblSelectEmpMsg.Text = string.Empty;
            lblEmpCodeMsg.Text = string.Empty;
            ddlEmployeeNameMsg.Text = string.Empty;
            lblLoanAmountMsg.Text = string.Empty;
            lblLoanApprvMonMsg.Text = string.Empty;
            lblApprovalPersonMsg.Text = string.Empty;
            lblAttachImgMsg.Text = string.Empty;
            lblBranchErrMsg.Text = string.Empty;
            lblmsg.Text = string.Empty;
            lblerror.Text = string.Empty;

            ddlApprovalPerson.Enabled = true;
            ddlPaymentMode.Enabled = true;
            FUImgDoc.Enabled = true;
            AttachmentImgDoc.Enabled = true;
            btnUpload.Enabled = true;
            btnSave.Enabled = true;
            ddlLoanType.Enabled = true;

            Session.Remove("dtInstallment");
            Session.Remove("ImagePath");
            Session.Remove("uploadedImageName1");
            Session.Remove("isImageUploaded1");
            Session.Remove("uploadedImageEx1");
            Session.Remove("Base64String1");
            Session.Remove("Loanid");
            Session.Remove("PageMode");

            ddlLoanType.SelectedValue = "0";

            PageMode = ' ';
            if (PageMode != 'U')
            {
                lblheading.Text = "Add Loan";
            }
            txtLoanApproveMonth.Enabled = true;
            txtPaymentDate.Enabled = true;
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            txtLoanApproveMonth.Attributes["max"] = userTime.ToString("yyyy-MM-dd");
            txtLoanApproveMonth.Text = userTime.Date.ToString("yyyy-MM-dd");

            txtPaymentDate.Attributes["max"] = userTime.ToString("yyyy-MM-dd");
            txtPaymentDate.Text = userTime.Date.ToString("yyyy-MM-dd");
            lblLoanTypeMsg.Text = string.Empty;
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            reset();
        }
        public void GetMasterDataForView()
        {
            DataTable dt = loanAddbl.GetMasterDataForView(Convert.ToInt32(Session["Loanid"].ToString()));
            GetBranch();
            ddlbranch.SelectedValue = dt.Rows[0]["Branch_Id"].ToString();
            txtEmpCode.Text = dt.Rows[0]["Employee_Code"].ToString();
            DataTable dt1 = loanAddbl.AdminGetEmployees(Convert.ToInt32(ddlbranch.SelectedValue));
            DataRow dr = dt1.NewRow();
            dr["Employee_Name"] = "";
            dr["Employee_Id"] = "0";
            dt1.Rows.InsertAt(dr, 0);
            ddlEmployeeName.DataSource = dt1;
            ddlEmployeeName.DataTextField = "Employee_Name";
            ddlEmployeeName.DataValueField = "Employee_Id";
            ddlEmployeeName.DataBind();
            ddlEmployeeName.SelectedValue = dt.Rows[0]["Employee_Id"].ToString();
            txtLoanAmount.Text = dt.Rows[0]["Loan_Amount"].ToString();
            txtLoanApproveMonth.Text = Convert.ToDateTime(dt.Rows[0]["Loan_Approve_Month"]).ToString("yyyy-MM-dd");
            txtPaymentDate.Text = Convert.ToDateTime(dt.Rows[0]["Loan_Payment_Date"]).ToString("yyyy-MM-dd");
            ddlLoanType.SelectedValue = dt.Rows[0]["LoanType_Id"].ToString();
            ddlApprovalPerson.SelectedValue = dt.Rows[0]["Approval_Person"].ToString();
            //image work
            string DocImgPath = dt.Rows[0]["Approval_DocImage"].ToString();
            if (!string.IsNullOrEmpty(DocImgPath))
            {
                // Check if the URL ends with ".pdf" to identify PDF files
                if (DocImgPath.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) ||
                    DocImgPath.EndsWith(".doc", StringComparison.OrdinalIgnoreCase) ||
                    DocImgPath.EndsWith(".docx", StringComparison.OrdinalIgnoreCase))
                {
                    // If it's a PDF, set the image URL to a PDF icon URL
                    AttachmentImgDoc.ImageUrl = "/Documents_Server/doc.png"; // Replace with the actual path to your PDF icon image
                    ImageViewLink.Visible = true;
                    ImageViewLink.NavigateUrl = DocImgPath;
                }
                else
                {
                    Session["ImagePath"] = DocImgPath;
                    AttachmentImgDoc.ImageUrl = DocImgPath;
                    ImageViewLink.Visible = true;
                    ImageViewLink.NavigateUrl = DocImgPath;
                }                
            }

            string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);


            ddlPaymentMode.SelectedValue = dt.Rows[0]["PaymentMode_Id"].ToString();


            txtEmpCode.Enabled = false;
            ddlEmployeeName.Enabled = false;
            txtLoanAmount.Enabled = false;
            txtLoanApproveMonth.Enabled = false;
            txtPaymentDate.Enabled = false;
            ddlApprovalPerson.Enabled = false;
            ddlPaymentMode.Enabled = false;
            btnUpload.Enabled = false;
            FUImgDoc.Enabled = false;
            btnSave.Enabled = false;
            ddlbranch.Enabled = false;
            ddlLoanType.Enabled = false;

        }

        protected void ddlbranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(ddlbranch.SelectedValue != "0")
            {
                GetUsers();
            }
        }

        protected void txtPaymentDate_TextChanged(object sender, EventArgs e)
        {
            lblLoanApprvMonMsg.Text = string.Empty;
            lblPaymentDateMsg.Text = string.Empty;

            if (txtLoanApproveMonth.Text != "" && txtPaymentDate.Text != "")
            {
                DateTime loanapprovedate;
                DateTime loanpaymentdate;

                //if (DateTime.TryParse(txtInTime.Text, out intime) && DateTime.TryParse(txtOutTime.Text, out outtime))
                if (DateTime.TryParse(txtLoanApproveMonth.Text, out loanapprovedate) && DateTime.TryParse(txtPaymentDate.Text, out loanpaymentdate))
                {
                    if (loanpaymentdate >= loanapprovedate)
                    {
                        //lblOuttimeMsg.Text = "Please Select Correct Out Time";
                    }
                    else
                    {
                        lblPaymentDateMsg.Text = "Please Select Correct Date";
                        return;
                    }
                }
            }
            else
            {
                if (txtLoanApproveMonth.Text == "")
                {
                    lblLoanApprvMonMsg.Text = "Please Select Date";
                }
                if (txtPaymentDate.Text == "")
                {
                    lblPaymentDateMsg.Text = "Please Select Date";
                }
                return;
            }
        }
    }
}