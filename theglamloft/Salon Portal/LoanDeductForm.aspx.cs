using DataAccessLayer;
using MiddleLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class LoanDeductForm : System.Web.UI.Page
    {
        LoanDeductionBL loanDedbl = new LoanDeductionBL();
        AppointmentAddBL appointAddbl = new AppointmentAddBL();
        AttendanceAddBL addattendancebl = new AttendanceAddBL();
        IssuanceAddBL issueaddbl = new IssuanceAddBL();
        AddAdvanceFormBL aafbl = new AddAdvanceFormBL();
        private int userId;
        private string BranchId;
        char PageMode;
        private int EmployeeId;
        protected void Page_Load(object sender, EventArgs e)
        {
            PageMode = Convert.ToChar(Session["PageMode"]);
            if (!Page.IsPostBack)
            {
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
                //GetPaymentMode();
               // GetUsers();

                if (PageMode != 'U')
                {
                    //txtLoanApproveMonth.Text = DateTime.Now.Date.ToString("yyyy-MM");
                    //GetService();
                }
                else
                {
                    lblheading.Text = "Edit Loan Deduction";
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
            DataTable dt = loanDedbl.AdminGetEmployees(Convert.ToInt32(ddlbranch.SelectedValue));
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
                dt = loanDedbl.FilterEmployee("", "", Convert.ToInt32(BranchId));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
            }
            if (drpsearchby.SelectedValue == "1")
            {
                dt = loanDedbl.FilterEmployee(txtSearch.Text, "", Convert.ToInt32(BranchId));
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
            }
            else if (drpsearchby.SelectedValue == "2")
            {
                dt = loanDedbl.FilterEmployee("", txtSearch.Text, Convert.ToInt32(BranchId));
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
            Label lblLoanAmount = (Label)row.FindControl("lblLoanAmount");
            Label lblEmpRemLoan = (Label)row.FindControl("lblRemainingLoan");
            HiddenField hdnEmployeeId = (HiddenField)row.FindControl("hdnEmployeeId");
            Session["hdnEmployeeId"] = Convert.ToInt32(hdnEmployeeId.Value);
            DataTable dt = loanDedbl.AdminGetEmployees();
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
                    DataTable dt2 = loanDedbl.AdminGetEmployees();
                    DataRow dr2 = dt2.NewRow();
                    dr2["Employee_Name"] = "";
                    dr2["Employee_Id"] = "0";
                    dt2.Rows.InsertAt(dr2, 0);
                    ddlEmployeeName.DataSource = dt2;
                    ddlEmployeeName.DataTextField = "Employee_Name";
                    ddlEmployeeName.DataValueField = "Employee_Id";
                    ddlEmployeeName.DataBind();
                }
                if (ddlbranch.SelectedValue != "0")
                {
                    DataTable dtsalprocess = loanDedbl.CheckSalaryProcess(Convert.ToInt32(ddlbranch.SelectedValue));
                    if(dtsalprocess.Rows.Count > 0)
                    {
                        lblerror.Text = "Salary Processed Already for this Month";
                        return;
                    }

                    DataTable dtcheck = loanDedbl.CheckDeductionLoan(Convert.ToInt32(hdnEmployeeId.Value), Convert.ToInt32(ddlbranch.SelectedValue));
                    if (dtcheck.Rows.Count > 0)
                    {
                        lblerror.Text = "Employee Loan Deduction Already Exist";
                        return;
                    }
                    else
                    {
                        ddlEmployeeName.SelectedValue = hdnEmployeeId.Value;
                        txtEmpCode.Text = lblEmpCode.Text;
                        txtLoanAmount.Text = lblLoanAmount.Text;
                        txtRemainAmount.Text = lblEmpRemLoan.Text;
                        txtDeductionAmount.Enabled = true;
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
            Session.Remove("LoanDeductid");
            Session.Remove("PageMode");
            Response.Redirect("LoanDeductViewForm.aspx");
        }


        protected void txtDeductionAmount_TextChanged(object sender, EventArgs e)
        {
            lblSelectEmpMsg.Text = string.Empty;
            lblLoanAmountMsg.Text = string.Empty;
            lblDeductionAmountMsg.Text = string.Empty;
            lblNoofInstallMsg.Text = string.Empty;

            if (ddlEmployeeName.SelectedValue != "0" && ddlEmployeeName.SelectedValue != "" && txtDeductionAmount.Text != "" && decimal.TryParse(txtDeductionAmount.Text, out decimal num) && num >= 1 && ddlbranch.SelectedValue != "0")
            {
                DataTable dt = loanDedbl.CheckRemainingLoan(Convert.ToInt32(ddlEmployeeName.SelectedValue));
                if (dt != null && dt.Rows.Count > 0)
                {
                    decimal RemainingLoan = Convert.ToDecimal(dt.Rows[0]["Remaining_Loan"]);

                    decimal deductAmount = 0;
                    if (Convert.ToDecimal(txtDeductionAmount.Text) <= RemainingLoan)
                    {
                        decimal result = 0;
                        deductAmount = Convert.ToDecimal(txtDeductionAmount.Text);

                        result = RemainingLoan / deductAmount;
                        txtNoofInstall.Text = Convert.ToString((int)Math.Ceiling(result));

                    }
                    else
                    {
                        if (Session["PageMode"] != null)
                        {
                            if ((char)Session["PageMode"] == 'U')
                            {
                                decimal deductamount = 0;
                                if (Session["LoanDeductid"] != null)
                                {
                                    DataTable dtcheck = loanDedbl.GetLoanDeductDataForEdit(Convert.ToInt32(Session["LoanDeductid"].ToString()));
                                    if (dtcheck.Rows.Count > 0)
                                    {
                                        deductamount = Convert.ToDecimal(dtcheck.Rows[0]["Deduction_Amount"]);
                                        if (RemainingLoan == 0)
                                        {
                                            if (Convert.ToDecimal(txtDeductionAmount.Text) <= deductamount)
                                            {
                                                decimal result = 0;
                                                decimal deductAmount1 = Convert.ToDecimal(txtDeductionAmount.Text);

                                                result = deductamount / deductAmount1;
                                                txtNoofInstall.Text = Convert.ToString((int)Math.Ceiling(result));
                                            }
                                            else
                                            {
                                                lblDeductionAmountMsg.Text = "You have Entered more Amount than existed Deduction Amount";
                                                return;
                                            }
                                        }
                                        else
                                        {
                                            if (Convert.ToDecimal(txtDeductionAmount.Text) <= RemainingLoan)
                                            {
                                                decimal result = 0;
                                                decimal deductAmount2 = Convert.ToDecimal(txtDeductionAmount.Text);

                                                result = RemainingLoan / deductAmount2;
                                                txtNoofInstall.Text = Convert.ToString((int)Math.Ceiling(result));
                                            }
                                            else
                                            {
                                                lblDeductionAmountMsg.Text = "You have Entered more Amount than Remaining Loan";
                                                return;
                                            }
                                        }
                                    }
                                }
                            }
                            else
                            {
                                lblDeductionAmountMsg.Text = "You have Entered more Amount than Remaining Loan";
                                return;
                            }
                        }
                        else
                        {
                            if (Convert.ToDecimal(txtDeductionAmount.Text) > RemainingLoan)
                            {
                                lblDeductionAmountMsg.Text = "You have Entered more Amount than Remaining Loan";
                                return;
                            }
                        }

                        

                    }
                    

                }
                else
                {
                    lblDeductionAmountMsg.Text = "Loan not found";
                    return;
                }
            }
            else
            {
                if (ddlEmployeeName.SelectedValue == "0" || ddlEmployeeName.SelectedValue == "")
                {
                    lblSelectEmpMsg.Text = "Please Select Employee";
                }
                if (txtDeductionAmount.Text == "")
                {
                    lblDeductionAmount.Text = "Please Enter Deduction Amount";
                }
                if (decimal.TryParse(txtDeductionAmount.Text, out decimal num1) && num1 < 1)
                {
                    lblDeductionAmount.Visible = true;
                    lblDeductionAmount.Text = "Please Enter Valid Deduction Amount";
                }
                if (ddlbranch.SelectedValue == "0")
                {
                    lblBranchErrMsg.Text = "Please Select Branch";
                }
                
                return;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblmsg.Text = string.Empty;
            lblerror.Text = string.Empty;
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);


            if (ddlEmployeeName.SelectedValue != "0" && ddlEmployeeName.SelectedValue != "" && txtDeductionAmount.Text != "" && decimal.TryParse(txtDeductionAmount.Text, out decimal num) && num >= 1 && ddlbranch.SelectedValue != "0" && txtNoofInstall.Text != "")
                {
                if (PageMode != 'U')
                {
                    DataTable dt = loanDedbl.CheckRemainingLoan(Convert.ToInt32(ddlEmployeeName.SelectedValue));
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        decimal RemainingLoan = Convert.ToDecimal(dt.Rows[0]["Remaining_Loan"]);


                        if (Convert.ToDecimal(txtDeductionAmount.Text) <= RemainingLoan)
                        {
                            
                            loanDedbl.SaveLoanDeduction(Convert.ToInt32(ddlEmployeeName.SelectedValue), Convert.ToDecimal(txtDeductionAmount.Text), userTime.ToString("yyyy-MM-dd"), Convert.ToInt32(ddlbranch.SelectedValue), userId);
                            reset();
                            lblmsg.Text = "Loan Deduction Saved Successfully";
                        }
                        else
                        {

                            lblDeductionAmountMsg.Text = "You have Entered more Amount than Remaining Loan";
                            return;
                        }

                    }
                    else
                    {
                        lblDeductionAmountMsg.Text = "Loan not found";
                        return;
                    }
                }
                else
                {
                    DataTable dt = loanDedbl.CheckRemainingLoan(Convert.ToInt32(ddlEmployeeName.SelectedValue));
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        decimal RemainingLoan = Convert.ToDecimal(dt.Rows[0]["Remaining_Loan"]);


                        if (Convert.ToDecimal(txtDeductionAmount.Text) <= RemainingLoan)
                        {
                            loanDedbl.UpdateLoanDeduction(Convert.ToInt32(Session["LoanDeductid"].ToString()), Convert.ToInt32(ddlEmployeeName.SelectedValue), Convert.ToDecimal(txtDeductionAmount.Text), userId);
                            reset();
                            lblmsg.Text = "Loan Deduction Updated Successfully";
                        }
                        else
                        {
                            if (Session["PageMode"] != null)
                            {
                                if ((char)Session["PageMode"] == 'U')
                                {
                                    decimal deductamount = 0;
                                    if (Session["LoanDeductid"] != null)
                                    {
                                        DataTable dtcheck = loanDedbl.GetLoanDeductDataForEdit(Convert.ToInt32(Session["LoanDeductid"].ToString()));
                                        if (dtcheck.Rows.Count > 0)
                                        {
                                            deductamount = Convert.ToDecimal(dtcheck.Rows[0]["Deduction_Amount"]);
                                            if (RemainingLoan == 0)
                                            {
                                                if (Convert.ToDecimal(txtDeductionAmount.Text) <= deductamount)
                                                {
                                                    loanDedbl.UpdateLoanDeduction(Convert.ToInt32(Session["LoanDeductid"].ToString()), Convert.ToInt32(ddlEmployeeName.SelectedValue), Convert.ToDecimal(txtDeductionAmount.Text), userId);
                                                    reset();
                                                    lblmsg.Text = "Loan Deduction Updated Successfully";
                                                }
                                                else
                                                {
                                                    lblDeductionAmountMsg.Text = "You have Entered more Amount than existed Deduction Amount";
                                                    return;
                                                }
                                            }
                                            else
                                            {
                                                if (Convert.ToDecimal(txtDeductionAmount.Text) > RemainingLoan)
                                                {
                                                    lblDeductionAmountMsg.Text = "You have Entered more Amount than Remaining Loan";
                                                    return;
                                                }                                                
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    lblDeductionAmountMsg.Text = "You have Entered more Amount than Remaining Loan";
                                    return;
                                }
                            }
                            else
                            {
                                if (Convert.ToDecimal(txtDeductionAmount.Text) > RemainingLoan)
                                {
                                    lblDeductionAmountMsg.Text = "You have Entered more Amount than Remaining Loan";
                                    return;
                                }
                            }

                        }

                    }
                    else
                    {
                        lblDeductionAmountMsg.Text = "Loan not found";
                        return;
                    }
                }                                     

                }
                else
                {
                    if (ddlEmployeeName.SelectedValue == "0" || ddlEmployeeName.SelectedValue == "")
                    {
                        lblSelectEmpMsg.Text = "Please Select Employee";
                    }
                    if (txtDeductionAmount.Text == "")
                    {
                        lblDeductionAmountMsg.Text = "Please Enter Deduction Amount";
                    }
                    if (decimal.TryParse(txtDeductionAmount.Text, out decimal num2) && num2 < 1)
                    {
                        lblDeductionAmountMsg.Visible = true;
                        lblDeductionAmountMsg.Text = "Please Enter Valid Deduction Amount";
                    }                   
                    if (ddlbranch.SelectedValue == "0")
                    {
                        lblBranchErrMsg.Text = "Please Select Branch";
                    }
                    if (txtNoofInstall.Text == "")
                    {
                    lblNoofInstallMsg.Text = "Please Enter Deduction Amount";
                    }
                    return;
                }

        }
        public void reset()
        {
            txtEmpCode.Text = string.Empty;
            if (ddlEmployeeName != null)
            {
                ddlEmployeeName.SelectedValue = "0";
            }
            txtLoanAmount.Text = string.Empty;
            txtDeductionAmount.Text = string.Empty;
            txtRemainAmount.Text = string.Empty;
            
            lblSelectEmpMsg.Text = string.Empty;
            lblEmpCodeMsg.Text = string.Empty;
            ddlEmployeeNameMsg.Text = string.Empty;
            lblLoanAmountMsg.Text = string.Empty;
            lblDeductionAmountMsg.Text = string.Empty;
            lblBranchErrMsg.Text = string.Empty;
            lblmsg.Text = string.Empty;
            lblerror.Text = string.Empty;

            txtDeductionAmount.Enabled = false;
            btnSave.Enabled = true;
            
            Session.Remove("LoanDeductid");
            Session.Remove("PageMode");

            if (Session["UserBranch"] != null) //incase of superadmin the branch drp will be enabled.
            {
                if (Session["UserBranch"].ToString() == "0")
                {
                    ddlbranch.Enabled = true;
                    ddlbranch.SelectedValue = "0";
                }
            }
            txtNoofInstall.Text = string.Empty;

            PageMode = ' ';
            if (PageMode != 'U')
            {
                lblheading.Text = "Add Loan Deduction";
            }

        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            reset();
        }
        public void GetMasterDataForView()
        {
            DataTable dt = loanDedbl.GetLoanDeductDataForEdit(Convert.ToInt32(Session["LoanDeductid"].ToString()));
            GetBranch();
            ddlbranch.SelectedValue = dt.Rows[0]["Branch_Id"].ToString();
            txtEmpCode.Text = dt.Rows[0]["Employee_Code"].ToString();
            DataTable dt1 = loanDedbl.AdminGetEmployees();
            DataRow dr = dt1.NewRow();
            dr["Employee_Name"] = "";
            dr["Employee_Id"] = "0";
            dt1.Rows.InsertAt(dr, 0);
            ddlEmployeeName.DataSource = dt1;
            ddlEmployeeName.DataTextField = "Employee_Name";
            ddlEmployeeName.DataValueField = "Employee_Id";
            ddlEmployeeName.DataBind();
            ddlEmployeeName.SelectedValue = dt.Rows[0]["Employee_Id"].ToString();
            
            txtDeductionAmount.Text = dt.Rows[0]["Deduction_Amount"].ToString();
            DataTable dt2 = loanDedbl.GetLoanDeductforEdit(Convert.ToInt32(dt.Rows[0]["Employee_Id"].ToString()));
            txtLoanAmount.Text = dt2.Rows[0]["Loan_Amount"].ToString();
            txtRemainAmount.Text = dt2.Rows[0]["Remaining_Loan"].ToString();

            string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);

            txtEmpCode.Enabled = false;
            ddlEmployeeName.Enabled = false;
            txtLoanAmount.Enabled = false;
            txtDeductionAmount.Enabled = true;
            
            btnSave.Enabled = true;
            ddlbranch.Enabled = false;

            decimal deductamount = 0;
            decimal RemainingLoan = Convert.ToDecimal(dt2.Rows[0]["Remaining_Loan"]);
            deductamount = Convert.ToDecimal(dt.Rows[0]["Deduction_Amount"]);
            if (RemainingLoan == 0)
            {
                if (Convert.ToDecimal(txtDeductionAmount.Text) <= deductamount)
                {
                    decimal result = 0;
                    decimal deductAmount1 = Convert.ToDecimal(txtDeductionAmount.Text);

                    result = deductamount / deductAmount1;
                    txtNoofInstall.Text = Convert.ToString((int)Math.Ceiling(result));
                }
                
            }
            else
            {
                if (Convert.ToDecimal(txtDeductionAmount.Text) <= RemainingLoan)
                {
                    decimal result = 0;
                    decimal deductAmount2 = Convert.ToDecimal(txtDeductionAmount.Text);

                    result = RemainingLoan / deductAmount2;
                    txtNoofInstall.Text = Convert.ToString((int)Math.Ceiling(result));
                }
                
            }


        }
        
    }
}