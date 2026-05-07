using DataAccessLayer;
using MiddleLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class AddCashReceiptVoucher : System.Web.UI.Page
    {
        CashReceiptVoucherAddBL insertCRVBL = new CashReceiptVoucherAddBL();
        CustomerInsertBL cvgetBranch = new CustomerInsertBL();
        BankReceiptVoucherAddBL insertBRVBL = new BankReceiptVoucherAddBL();
        LoanDeductionBL loanDedbl = new LoanDeductionBL();
        AddServiceSaleBL servicesalebl = new AddServiceSaleBL();
        private int userId;
        private string BranchId;
        char PageMode;
        string key = "CRV";
        //DataTable CRvoucher;
        protected void Page_Load(object sender, EventArgs e)
        {
            PageMode = Convert.ToChar(Session["PageMode"]);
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
            if (!IsPostBack)
            {
                // Set the minimum and maximum date values
                ddlRecFrom.Enabled = false;
                ddlbor.Enabled = false;
                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                dtVoucherDate.Attributes["min"] = userTime.AddDays(-1).ToString("yyyy-MM-dd");
                dtVoucherDate.Attributes["max"] = userTime.ToString("yyyy-MM-dd");

                dtVoucherDate.Text = userTime.Date.ToString("yyyy-MM-dd");
                GetBranch();
                if (PageMode != 'U')
                {
                    GetCRVCode();
                    GetDebitAccount();
                    GetCreditAccount();
                }
                else
                {
                    lblheading.Text = "Edit Cash Receipt Voucher";
                    GetCashReceiptVoucherEdit();
                }
            }
        }
        public void GetBranch()
        {
            try
            {
                DataTable dt = cvgetBranch.GetBranch();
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
        public void GetCRVCode()
        {
            string currentCode = insertCRVBL.GetCRVCode();
            int currentcodeno = int.Parse(currentCode) + 1;
            string newJVcode = currentcodeno.ToString("00000");
            string AccountNo = key.ToString().ToUpper() + newJVcode;
            txtCRVCode.Text = AccountNo;
        }
        public void GetDebitAccount()
        {
            DataTable dt = insertCRVBL.GetDebitAccount();
            DataRow dr = dt.NewRow();
            dr["Subsidiary_Account_Title"] = "Please Select Account Title";
            dr["Subsidiary_Account_Id"] = "0";
            dt.Rows.InsertAt(dr, 0);

            ddlDebitAcc.DataSource = dt;
            ddlDebitAcc.DataTextField = "Subsidiary_Account_Title";
            ddlDebitAcc.DataValueField = "Subsidiary_Account_Id";
            ddlDebitAcc.DataBind();
        }
        public void GetCreditAccount()
        {
            DataTable dt = insertCRVBL.GetCreditAccount();
            DataRow dr = dt.NewRow();
            dr["Subsidiary_Account_Title"] = "Please Select Account Title";
            dr["Subsidiary_Account_Id"] = "0";
            dt.Rows.InsertAt(dr, 0);

            ddlCreditAcc.DataSource = dt;
            ddlCreditAcc.DataTextField = "Subsidiary_Account_Title";
            ddlCreditAcc.DataValueField = "Subsidiary_Account_Id";
            ddlCreditAcc.DataBind();
        }
        //DataTable GetTable()
        //{
        //    DataTable table = new DataTable();
        //    table.Columns.Add("CRV_Code");
        //    table.Columns.Add("DebitAccount_Id");
        //    table.Columns.Add("DebitAccountName");
        //    table.Columns.Add("CreditAccount_Id");
        //    table.Columns.Add("CreditAccountName");
        //    table.Columns.Add("Amount");
        //    table.Columns.Add("Description");
        //    table.Columns.Add("VoucherDate");
        //    table.Columns.Add("IsNew");
        //    return table;
        //}
        //protected void btnAdd_Click(object sender, EventArgs e)
        //{
        //    lblDebitAccMessage.Text = string.Empty;
        //    lblCreditAccMessage.Text = string.Empty;
        //    lblJVAmountMsg.Text = string.Empty;
        //    lblDescriptionMsg.Text = string.Empty;
        //    if (dtVoucherDate.Text == "" || ddlDebitAcc.SelectedValue == "0" || ddlCreditAcc.SelectedValue == "0" || txtJVAmount.Text == "" || !decimal.TryParse(txtJVAmount.Text, out decimal num) && num < 1)
        //    {
        //        if (dtVoucherDate.Text == "")
        //        {
        //            lbldtVoucherDateMessage.Visible = true;
        //            lbldtVoucherDateMessage.Text = "Please Select a Date";
        //        }
        //        if (ddlDebitAcc.SelectedValue == "0")
        //        {
        //            lblDebitAccMessage.Visible = true;
        //            lblDebitAccMessage.Text = "Please Select Account Title";
        //        }
        //        if (ddlCreditAcc.SelectedValue == "0")
        //        {
        //            lblCreditAccMessage.Visible = true;
        //            lblCreditAccMessage.Text = "Please Select Account Title";
        //        }
        //        if (txtJVAmount.Text == "")
        //        {
        //            lblJVAmountMsg.Visible = true;
        //            lblJVAmountMsg.Text = "Please Enter Amount";
        //        }
        //        if (decimal.TryParse(txtJVAmount.Text, out decimal num1) && num1 < 1)
        //        {
        //            lblJVAmountMsg.Visible = true;
        //            lblJVAmountMsg.Text = "Please Enter Valid Amount";
        //        }
        //        if (txtDescription.Text == "")
        //        {
        //            lblDescriptionMsg.Visible = true;
        //            lblDescriptionMsg.Text = "Please Enter Description";
        //        }
        //        return;
        //    }
        //    else
        //    {
        //        if (Session["CRvoucher"] == null)
        //        {
        //            CRvoucher = GetTable();
        //        }
        //        else
        //        {
        //            lblAddMessage.Visible = false;
        //            CRvoucher = (DataTable)Session["CRvoucher"];
        //            if (CRvoucher.Rows.Count > 0)
        //            {
        //                for (int i = 0; i < CRvoucher.Rows.Count; i++)
        //                {
        //                    int subsidiaryAccId = Convert.ToInt32(CRvoucher.Rows[i]["DebitAccount_Id"].ToString());
        //                    if (subsidiaryAccId == Convert.ToInt32(ddlDebitAcc.SelectedValue))
        //                    {
        //                        lblAddMessage.Visible = true;
        //                        lblAddMessage.Text = "Account Title Already Exist";
        //                        return;
        //                    }
        //                }
        //                lblAddMessage.Visible = true;
        //                lblAddMessage.Text = "Sorry! Data can not be Added";
        //                return;
        //            }
        //        }
        //        if (ddlDebitAcc.SelectedValue == ddlCreditAcc.SelectedValue)
        //        {
        //            lblAddMessage.Visible = true;
        //            lblAddMessage.Text = "Same Account Can't be Debit and Credit in one Entry";
        //            return;
        //        }
        //        else
        //        {
        //            CRvoucher.Rows.Add(txtCRVCode.Text, ddlDebitAcc.SelectedValue, ddlDebitAcc.SelectedItem, ddlCreditAcc.SelectedValue, ddlCreditAcc.SelectedItem, txtJVAmount.Text, txtDescription.Text, dtVoucherDate.Text, 1);
        //            grdCRVoucher.DataSource = CRvoucher;
        //            grdCRVoucher.DataBind();
        //            Session["CRvoucher"] = CRvoucher;
        //        }
        //    }
        //}
        //protected void btnSave_Click(object sender, EventArgs e)
        //{
        //    lbldtVoucherDateMessage.Visible = false;
        //    if (PageMode != 'U')
        //    {
        //        if (grdCRVoucher.Rows.Count > 0)
        //        {
        //            if (dtVoucherDate.Text != "")
        //            {

        //                DataTable finaltable = new DataTable();
        //                finaltable = (DataTable)Session["CRvoucher"];
        //                DataView dvfinaltable = new DataView(finaltable);
        //                dvfinaltable.RowFilter = "IsNew = 1";
        //                finaltable = dvfinaltable.ToTable();
        //                if (finaltable.Rows.Count > 0)
        //                {
        //                    for (int i = 0; i < finaltable.Rows.Count; i++)
        //                    {
        //                        //the Debit Card id is going 0 because we reset after add record
        //                        DataTable dt = insertCRVBL.CheckDataForUpdate(Convert.ToInt32(finaltable.Rows[i]["DebitAccount_Id"].ToString()), Convert.ToInt32(finaltable.Rows[i]["CreditAccount_Id"].ToString()));
        //                        if (dt.Rows.Count > 0)
        //                        {
        //                            insertCRVBL.UpdateCashReceiptVoucher( finaltable, userId);
        //                        }
        //                        else
        //                        {
        //                            insertCRVBL.InsertCashReceiptVoucher(finaltable, userId);
        //                        }
        //                    }
        //                }

        //                insertCRVBL.DeleteCashReceiptVoucher(txtCRVCode.Text, (DataTable)Session["CRvoucher"], userId);
        //                Session.Remove("CRvoucher");
        //                lbldtVoucherDateMessage.Visible = false;
        //                Reset();
        //                lblmsg.Visible = true;
        //                lblmsg.Text = "Voucher Created Successfully";
        //            }
        //            else
        //            {
        //                if (dtVoucherDate.Text == "")
        //                {
        //                    lbldtVoucherDateMessage.Visible = true;
        //                    lbldtVoucherDateMessage.Text = "Please Select a Date";
        //                }
        //                return;
        //            }
        //        }
        //        else
        //        {
        //            lblmsg.Text = "Please Add Records";
        //            return;
        //        }
        //    }
        //    else
        //    {
        //        DataTable finaltable1 = new DataTable();
        //        finaltable1 = (DataTable)Session["CRvoucher"];
        //        DataView dvfinaltable1 = new DataView(finaltable1);
        //        dvfinaltable1.RowFilter = "IsNew = 1";
        //        finaltable1 = dvfinaltable1.ToTable();
        //        if (finaltable1.Rows.Count > 0)
        //        {
        //            for (int i = 0; i < finaltable1.Rows.Count; i++)
        //            {
        //                DataTable dt = insertCRVBL.CheckDataForUpdate(Convert.ToInt32(finaltable1.Rows[i]["DebitAccount_Id"].ToString()), Convert.ToInt32(finaltable1.Rows[i]["CreditAccount_Id"].ToString()));
        //                if (dt.Rows.Count > 0)
        //                {
        //                    insertCRVBL.UpdateCashReceiptVoucher(finaltable1, userId);

        //                }
        //                else
        //                {

        //                    insertCRVBL.InsertCashReceiptVoucher(finaltable1, userId);
        //                }
        //            }
        //        }
        //        insertCRVBL.DeleteCashReceiptVoucher(txtCRVCode.Text, (DataTable)Session["CRvoucher"], userId);
        //        Session.Remove("CRvoucher");
        //        lbldtVoucherDateMessage.Visible = false;
        //        Reset();
        //        lblmsg.Visible = true;
        //        lblmsg.Text = "Voucher Updated Successfully";
        //    }
        //}

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblDebitAccMessage.Visible = false;
            lblCreditAccMessage.Visible = false;
            lblJVAmountMsg.Visible = false;
            lblDescriptionMsg.Visible = false;
            lbldtVoucherDateMessage.Visible = false;
            lblAddMessage.Visible = false;
            lblBranchErr.Visible = false;
            lblRecFormerr.Text = string.Empty;
            lblborerr.Text = string.Empty;
            if (dtVoucherDate.Text == "" || ddlDebitAcc.SelectedValue == "0" || ddlCreditAcc.SelectedValue == "0" || ddlbranch.SelectedValue == "0" || txtJVAmount.Text == "" || txtDescription.Text == "" || decimal.TryParse(txtJVAmount.Text, out decimal num) && num < 1)
            {
                
                    if (dtVoucherDate.Text == "")
                    {
                        lbldtVoucherDateMessage.Visible = true;
                        lbldtVoucherDateMessage.Text = "Please Select a Date";
                    }
                    if (ddlDebitAcc.SelectedValue == "0")
                    {
                        lblDebitAccMessage.Visible = true;
                        lblDebitAccMessage.Text = "Please Select Account Title";
                    }
                    if (ddlCreditAcc.SelectedValue == "0")
                    {
                        lblCreditAccMessage.Visible = true;
                        lblCreditAccMessage.Text = "Please Select Account Title";
                    }
                    if (ddlbranch.SelectedValue == "0")
                    {
                        lblBranchErr.Visible = true;
                        lblBranchErr.Text = "Please Select Branch";
                    }
                    if (txtJVAmount.Text == "")
                    {
                        lblJVAmountMsg.Visible = true;
                        lblJVAmountMsg.Text = "Please Enter Amount";
                    }
                    if (decimal.TryParse(txtJVAmount.Text, out decimal num1) && num1 < 1)
                    {
                        lblJVAmountMsg.Visible = true;
                        lblJVAmountMsg.Text = "Please Enter Valid Amount";
                    }
                    if (txtDescription.Text == "")
                    {
                        lblDescriptionMsg.Visible = true;
                        lblDescriptionMsg.Text = "Please Enter Description";
                    }
                    return;
            }
            else
            {
                if (ddlDebitAcc.SelectedValue == ddlCreditAcc.SelectedValue)
                {
                    lblAddMessage.Visible = true;
                    lblAddMessage.Text = "Same Account Can't be Debit and Credit in one Entry";
                    return;
                }
                else
                {
                    if (PageMode != 'U')
                    {
                        if (chkCreditReceived.Checked)
                        {
                            if (ddlRecFrom.SelectedValue == "0" || ddlbor.SelectedValue == "0")
                            {
                                if (ddlRecFrom.SelectedValue == "0")
                                {
                                    lblRecFormerr.Text = "Please Select Receive From";
                                }
                                if (ddlbor.SelectedValue == "0")
                                {
                                    lblborerr.Text = "Please Select Customer or Employee";
                                }
                                return;
                            }
                        }

                        DataTable dt = insertBRVBL.GetLoanReceivableEmployees(Convert.ToInt32(ddlCreditAcc.SelectedValue));
                        if (dt != null && dt.Rows.Count > 0)
                        {
                            DataTable dt1 = loanDedbl.CheckRemainingLoan(Convert.ToInt32(dt.Rows[0]["Employee_Id"]));
                            if (dt1 != null && dt.Rows.Count > 0)
                            {
                                decimal RemainingLoan = Convert.ToDecimal(dt1.Rows[0]["Remaining_Loan"]);

                                if (Convert.ToDecimal(txtJVAmount.Text) <= RemainingLoan)
                                {
                                    insertCRVBL.InsertCashReceiptVoucher(txtCRVCode.Text, Convert.ToInt32(ddlDebitAcc.SelectedValue), Convert.ToInt32(ddlCreditAcc.SelectedValue), decimal.Parse(txtJVAmount.Text), txtDescription.Text, DateTime.Parse(dtVoucherDate.Text), userId, Convert.ToInt32(ddlbranch.SelectedValue),0,0,0);
                                    Reset();
                                    lblmsg.Visible = true;
                                    lblmsg.Text = "Voucher Created Successfully";
                                }
                                else
                                {
                                    if (RemainingLoan == 0)
                                    {
                                        lblJVAmountMsg.Visible = true;
                                        lblJVAmountMsg.Text = "Cannot Create Voucher Remaining Loan is 0";
                                    }
                                    else
                                    {
                                        lblJVAmountMsg.Visible = true;
                                        lblJVAmountMsg.Text = "You have Entered more Amount than Remaining Loan";
                                    }
                                    return;
                                }
                            }
                        }
                        else
                        {
                            int isemp = 0;
                            if (chkCreditReceived.Checked)
                            {
                                if (ddlRecFrom.SelectedValue == "1")
                                {
                                    decimal rem = servicesalebl.GetRemCredit(Convert.ToInt32(ddlbor.SelectedValue), 0);
                                    decimal amount = Convert.ToDecimal(txtJVAmount.Text);
                                    if(rem == 0)
                                    {
                                        lblJVAmountMsg.Visible = true;
                                        lblJVAmountMsg.Text = "Remaining Credit is " + rem;
                                        return;
                                    }
                                    else if(amount > rem)
                                    {
                                        lblJVAmountMsg.Visible = true;
                                        lblJVAmountMsg.Text = "Please Enter Amount Less than or Equal to Remaining Credit " + rem;
                                        return;
                                    }
                                }
                                else
                                {
                                    decimal rem = servicesalebl.GetRemCredit(Convert.ToInt32(ddlbor.SelectedValue), 1);
                                    decimal amount = Convert.ToDecimal(txtJVAmount.Text);
                                    if (rem == 0)
                                    {
                                        lblJVAmountMsg.Visible = true;
                                        lblJVAmountMsg.Text = "Remaining Credit is " + rem;
                                        return;
                                    }
                                    else if (amount > rem)
                                    {
                                        lblJVAmountMsg.Visible = true;
                                        lblJVAmountMsg.Text = "Please Enter Amount Less than or Equal to Remaining Credit " + rem;
                                        return;
                                    }
                                }
                                if (ddlRecFrom.SelectedValue == "2")
                                {
                                    isemp = 1;
                                }
                                insertCRVBL.InsertCashReceiptVoucher(txtCRVCode.Text, Convert.ToInt32(ddlDebitAcc.SelectedValue), Convert.ToInt32(ddlCreditAcc.SelectedValue), decimal.Parse(txtJVAmount.Text), txtDescription.Text, DateTime.Parse(dtVoucherDate.Text), userId, Convert.ToInt32(ddlbranch.SelectedValue),1,isemp,Convert.ToInt32(ddlbor.SelectedValue));
                                insertCRVBL.InsertCreditReceiving(Convert.ToInt32(ddlbor.SelectedValue), decimal.Parse(txtJVAmount.Text), isemp, "CRV", txtCRVCode.Text, userId, DateTime.Parse(dtVoucherDate.Text));
                                Reset();
                                lblmsg.Visible = true;
                                lblmsg.Text = "Voucher Created Successfully";
                            }
                            else
                            {
                                insertCRVBL.InsertCashReceiptVoucher(txtCRVCode.Text, Convert.ToInt32(ddlDebitAcc.SelectedValue), Convert.ToInt32(ddlCreditAcc.SelectedValue), decimal.Parse(txtJVAmount.Text), txtDescription.Text, DateTime.Parse(dtVoucherDate.Text), userId, Convert.ToInt32(ddlbranch.SelectedValue),0,0,0);
                                Reset();
                                lblmsg.Visible = true;
                                lblmsg.Text = "Voucher Created Successfully";
                            }
                        }                        
                    }
                    else
                    {
                        if (chkCreditReceived.Checked)
                        {
                            DataTable dt = insertCRVBL.GetCashReceiptVoucherForEdit(Convert.ToInt32(Session["CRvoucherid"].ToString()));
                            if (ddlRecFrom.SelectedValue == "1")
                            {                                
                                decimal rem = servicesalebl.GetRemCredit(Convert.ToInt32(ddlbor.SelectedValue), 0);
                                decimal amount = Convert.ToDecimal(dt.Rows[0]["Amount"]);
                                
                                if (Convert.ToDecimal(txtJVAmount.Text) > rem + amount)
                                {
                                    lblJVAmountMsg.Visible = true;
                                    lblJVAmountMsg.Text = "Please Enter Amount Less than or Equal to Remaining Credit " + (rem+amount);
                                    return;
                                }
                            }
                            else
                            {
                                decimal rem = servicesalebl.GetRemCredit(Convert.ToInt32(ddlbor.SelectedValue), 1);
                                decimal amount = Convert.ToDecimal(dt.Rows[0]["Amount"]);
                                if (Convert.ToDecimal(txtJVAmount.Text) > rem + amount)
                                {
                                    lblJVAmountMsg.Visible = true;
                                    lblJVAmountMsg.Text = "Please Enter Amount Less than or Equal to Remaining Credit " + (rem + amount);
                                    return;
                                }
                            }

                            insertCRVBL.UpdateCashReceiptVoucher(txtCRVCode.Text, Convert.ToInt32(ddlDebitAcc.SelectedValue), Convert.ToInt32(ddlCreditAcc.SelectedValue), decimal.Parse(txtJVAmount.Text), txtDescription.Text, DateTime.Parse(dtVoucherDate.Text), userId, Convert.ToInt32(ddlbranch.SelectedValue));
                            insertCRVBL.UpdateCreditReceiving(decimal.Parse(txtJVAmount.Text), userId, txtCRVCode.Text, DateTime.Parse(dtVoucherDate.Text));
                            Reset();
                            lblmsg.Visible = true;
                            lblmsg.Text = "Voucher Updated Successfully";
                        }
                        else
                        {
                            insertCRVBL.UpdateCashReceiptVoucher(txtCRVCode.Text, Convert.ToInt32(ddlDebitAcc.SelectedValue), Convert.ToInt32(ddlCreditAcc.SelectedValue), decimal.Parse(txtJVAmount.Text), txtDescription.Text, DateTime.Parse(dtVoucherDate.Text), userId, Convert.ToInt32(ddlbranch.SelectedValue));
                            Reset();
                            lblmsg.Visible = true;
                            lblmsg.Text = "Voucher Updated Successfully";
                        }

                    }
                }
            }
        }
        public void GetCashReceiptVoucherEdit()
        {
            DataTable dt = insertCRVBL.GetCashReceiptVoucherForEdit(Convert.ToInt32(Session["CRvoucherid"].ToString()));
            if (dt.Rows.Count > 0)
            {
                //grdCRVoucher.DataSource = Session["CRVfromdb"] = dt;
                //grdCRVoucher.DataBind();
                //Session["CRvoucher"] = Session["CRVfromdb"];

                txtCRVCode.Text = dt.Rows[0]["CRV_Code"].ToString();
                GetDebitAccount();
                GetCreditAccount();
                ddlDebitAcc.SelectedValue = dt.Rows[0]["DebitAccount_Id"].ToString();
                ddlCreditAcc.SelectedValue = dt.Rows[0]["CreditAccount_Id"].ToString();
                txtJVAmount.Text = dt.Rows[0]["Amount"].ToString();
                txtDescription.Text = dt.Rows[0]["Description"].ToString();
                dtVoucherDate.Text = Convert.ToDateTime(dt.Rows[0]["VoucherDate"]).ToString("yyyy-MM-dd");
                ddlbranch.SelectedValue = dt.Rows[0]["Branch_Id"].ToString();
                int creditRec = Convert.ToInt32(dt.Rows[0]["CreditReceive"].ToString());
                if (creditRec == 1)
                {
                    chkCreditReceived.Checked = true;
                    int isemp = Convert.ToInt32(dt.Rows[0]["FromEmployee"].ToString());
                    if (isemp == 0)
                    {
                        ddlRecFrom.SelectedValue = "1";
                        DataTable dtemp = insertCRVBL.GetCusForRec(Convert.ToInt32(BranchId));

                        DataRow dr = dtemp.NewRow();
                        dr["Customer_Name"] = "Please Select";
                        dr["Customer_Id"] = "0";
                        dtemp.Rows.InsertAt(dr, 0);

                        ddlbor.DataSource = dtemp;
                        ddlbor.DataTextField = "Customer_Name";
                        ddlbor.DataValueField = "Customer_Id";
                        ddlbor.DataBind();

                        ScriptManager.RegisterStartupScript(this, GetType(), "Select2Init", "$('.searchable-dropdown').select2();", true);

                        ddlbor.SelectedValue = dt.Rows[0]["EmployeeId"].ToString();
                    }
                    else
                    {
                        ddlRecFrom.SelectedValue = "2";
                        DataTable dtemp = insertCRVBL.GetEmployeeForRec(Convert.ToInt32(BranchId));

                        DataRow dr = dtemp.NewRow();
                        dr["Employee_Name"] = "Please Select";
                        dr["Employee_Id"] = "0";
                        dtemp.Rows.InsertAt(dr, 0);

                        ddlbor.DataSource = dtemp;
                        ddlbor.DataTextField = "Employee_Name";
                        ddlbor.DataValueField = "Employee_Id";
                        ddlbor.DataBind();

                        ScriptManager.RegisterStartupScript(this, GetType(), "Select2Init", "$('.searchable-dropdown').select2();", true);

                        ddlbor.SelectedValue = dt.Rows[0]["EmployeeId"].ToString();
                    }
                }
                else
                {
                    ddlbor.Items.Clear();
                    ddlbor.Items.Add(new ListItem("Please Select", "0"));
                    ddlRecFrom.SelectedIndex = 0;
                }
            }
        }
        //protected void grdCRVoucher_RowDeleting(object sender, GridViewDeleteEventArgs e)
        //{
        //    int index = Convert.ToInt32(e.RowIndex);
        //    DataTable dt = (DataTable)Session["CRvoucher"];
        //    dt.Rows[index].Delete();
        //    dt.AcceptChanges(); // commit the deletion to the DataTable
        //    grdCRVoucher.DataSource = dt;
        //    Session["CRvoucher"] = dt;
        //    grdCRVoucher.DataBind();
        //}
        public void Reset()
        {
            ddlDebitAcc.SelectedValue = "0";
            ddlCreditAcc.SelectedValue = "0";
            txtJVAmount.Text = string.Empty;
            txtDescription.Text = string.Empty;
            txtCRVCode.Text = string.Empty;
            lblCreditAccMessage.Visible = false;
            lblDebitAccMessage.Visible = false;
            lblDescriptionMsg.Visible = false;
            lbldtVoucherDateMessage.Visible = false;
            lblJVAmountMsg.Visible = false;
            lblmsg.Text = string.Empty;
            lblAddMessage.Visible = false;
            GetCRVCode();
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            dtVoucherDate.Text = userTime.Date.ToString("yyyy-MM-dd");
            lblBranchErr.Visible = false;
            chkCreditReceived.Checked = false;
            ddlRecFrom.SelectedIndex = 0;
            if (ddlbor.Items.Count > 0)
            {
                ddlbor.SelectedIndex = 0;
            }
            ddlRecFrom.Enabled = false;
            ddlbor.Enabled = false;
            Session.Remove("CRvoucherid");
            //Session.Remove("CRvoucher");
            //Session.Remove("CRVfromdb");
            //grdCRVoucher.DataSource = null;
            //grdCRVoucher.DataBind();
            PageMode = ' ';
            if (PageMode != 'U')
            {
                lblheading.Text = "Add Cash Receipt Voucher";
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            Reset();
        }

        protected void btnList_Click(object sender, EventArgs e)
        {
            Session.Remove("CRvoucherid");
            Session.Remove("CRVfromdb");
            Session.Remove("PageMode");
            Session.Remove("CRvoucher");
            Response.Redirect("CashReceiptVoucherViewForm.aspx");
        }

        protected void chkCreditReceived_CheckedChanged(object sender, EventArgs e)
        {
            if (chkCreditReceived.Checked)
            {
                ddlRecFrom.Enabled = true;
                ddlbor.Enabled = true;
                ddlbor.Items.Clear();
                ddlbor.Items.Add(new ListItem("Please Select", "0"));
            }
            else
            {
                ddlRecFrom.SelectedValue = "0";
                ddlRecFrom.Enabled = false;

                ddlbor.SelectedValue = "0";
                ddlbor.Enabled = false;
            }
        }

        protected void ddlRecFrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlRecFrom.SelectedValue == "1")
            {
                DataTable dtemp = insertCRVBL.GetCusForRec(Convert.ToInt32(BranchId));

                DataRow dr = dtemp.NewRow();
                dr["Customer_Name"] = "Please Select";
                dr["Customer_Id"] = "0";
                dtemp.Rows.InsertAt(dr, 0);

                ddlbor.DataSource = dtemp;
                ddlbor.DataTextField = "Customer_Name";
                ddlbor.DataValueField = "Customer_Id";
                ddlbor.DataBind();

                ScriptManager.RegisterStartupScript(this, GetType(), "Select2Init", "$('.searchable-dropdown').select2();", true);
            }
            else if (ddlRecFrom.SelectedValue == "2")
            {
                DataTable dtemp = insertCRVBL.GetEmployeeForRec(Convert.ToInt32(BranchId));

                DataRow dr = dtemp.NewRow();
                dr["Employee_Name"] = "Please Select";
                dr["Employee_Id"] = "0";
                dtemp.Rows.InsertAt(dr, 0);

                ddlbor.DataSource = dtemp;
                ddlbor.DataTextField = "Employee_Name";
                ddlbor.DataValueField = "Employee_Id";
                ddlbor.DataBind();

                ScriptManager.RegisterStartupScript(this, GetType(), "Select2Init", "$('.searchable-dropdown').select2();", true);
            }
            else
            {
                ddlbor.Items.Clear();
                ddlbor.Items.Add(new ListItem("Please Select", "0"));
            }
        }

    }
}