using MiddleLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static Salon_Portal.Common.Cls_Common;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace Salon_Portal
{
    public partial class AddBankPaymentVoucher : System.Web.UI.Page
    {
        BankPaymentVoucherAddBL insertBPVBL = new BankPaymentVoucherAddBL();
        CashPaymentVoucherAddBL insertCPVBL = new CashPaymentVoucherAddBL();
        CustomerInsertBL cvgetBranch = new CustomerInsertBL();
        private int userId;
        private string BranchId;
        char PageMode;
        string key = "BPV";
        //DataTable BPVoucher;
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
                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                // Set the minimum and maximum date values
                dtVoucherDate.Attributes["min"] = userTime.AddDays(-1).ToString("yyyy-MM-dd");
                dtVoucherDate.Attributes["max"] = userTime.ToString("yyyy-MM-dd");

                dtVoucherDate.Text = userTime.Date.ToString("yyyy-MM-dd");
                GetBranch();
                if (PageMode != 'U')
                {
                    GetBPVCode();
                    GetDebitAccount();
                    GetCreditAccount();
                }
                else
                {
                    lblheading.Text = "Edit Bank Payment Voucher";
                    GetBankPaymentVoucherEdit();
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
        public void GetBPVCode()
        {
            string currentCode = insertBPVBL.GetBPVCode();
            int currentcodeno = int.Parse(currentCode) + 1;
            string newJVcode = currentcodeno.ToString("00000");
            string AccountNo = key.ToString().ToUpper() + newJVcode;
            txtBPVCode.Text = AccountNo;
        }
        public void GetDebitAccount()
        {
            DataTable dt = insertBPVBL.GetDebitAccount();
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
            DataTable dt = insertBPVBL.GetCreditAccount();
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
        //    table.Columns.Add("BPV_Code");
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
        //        if (Session["BPVoucher"] == null)
        //        {
        //            BPVoucher = GetTable();
        //        }
        //        else
        //        {
        //            lblAddMessage.Visible = false;
        //            BPVoucher = (DataTable)Session["BPVoucher"];
        //            if (BPVoucher.Rows.Count > 0)
        //            {
        //                for (int i = 0; i < BPVoucher.Rows.Count; i++)
        //                {
        //                    int subsidiaryAccId = Convert.ToInt32(BPVoucher.Rows[i]["DebitAccount_Id"].ToString());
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
        //            BPVoucher.Rows.Add(txtBPVCode.Text, ddlDebitAcc.SelectedValue, ddlDebitAcc.SelectedItem, ddlCreditAcc.SelectedValue, ddlCreditAcc.SelectedItem, txtJVAmount.Text, txtDescription.Text, dtVoucherDate.Text, 1);
        //            grdBPVoucher.DataSource = BPVoucher;
        //            grdBPVoucher.DataBind();
        //            Session["BPVoucher"] = BPVoucher;
        //        }
        //    }
        //}
        //protected void btnSave_Click(object sender, EventArgs e)
        //{
        //    lbldtVoucherDateMessage.Visible = false;
        //    if (PageMode != 'U')
        //    {
        //        if (grdBPVoucher.Rows.Count > 0)
        //        {
        //            if (dtVoucherDate.Text != "")
        //            {

        //                DataTable finaltable = new DataTable();
        //                finaltable = (DataTable)Session["BPVoucher"];
        //                DataView dvfinaltable = new DataView(finaltable);
        //                dvfinaltable.RowFilter = "IsNew = 1";
        //                finaltable = dvfinaltable.ToTable();
        //                if (finaltable.Rows.Count > 0)
        //                {
        //                    for (int i = 0; i < finaltable.Rows.Count; i++)
        //                    {
        //                        //the Debit Card id is going 0 because we reset after add record
        //                        DataTable dt = insertBPVBL.CheckDataForUpdate(Convert.ToInt32(finaltable.Rows[i]["DebitAccount_Id"].ToString()), Convert.ToInt32(finaltable.Rows[i]["CreditAccount_Id"].ToString()));
        //                        if (dt.Rows.Count > 0)
        //                        {
        //                            insertBPVBL.UpdateBankPaymentVoucher(finaltable, userId);
        //                        }
        //                        else
        //                        {
        //                            insertBPVBL.InsertBankPaymentVoucher(finaltable, userId);
        //                        }
        //                    }
        //                }

        //                insertBPVBL.DeleteBankPaymentVoucher(txtBPVCode.Text, (DataTable)Session["BPVoucher"], userId);
        //                Session.Remove("BPVoucher");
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
        //        finaltable1 = (DataTable)Session["BPVoucher"];
        //        DataView dvfinaltable1 = new DataView(finaltable1);
        //        dvfinaltable1.RowFilter = "IsNew = 1";
        //        finaltable1 = dvfinaltable1.ToTable();
        //        if (finaltable1.Rows.Count > 0)
        //        {
        //            for (int i = 0; i < finaltable1.Rows.Count; i++)
        //            {
        //                DataTable dt = insertBPVBL.CheckDataForUpdate(Convert.ToInt32(finaltable1.Rows[i]["DebitAccount_Id"].ToString()), Convert.ToInt32(finaltable1.Rows[i]["CreditAccount_Id"].ToString()));
        //                if (dt.Rows.Count > 0)
        //                {
        //                    insertBPVBL.UpdateBankPaymentVoucher(finaltable1, userId);

        //                }
        //                else
        //                {

        //                    insertBPVBL.InsertBankPaymentVoucher(finaltable1, userId);
        //                }
        //            }
        //        }
        //        insertBPVBL.DeleteBankPaymentVoucher(txtBPVCode.Text, (DataTable)Session["BPVoucher"], userId);
        //        Session.Remove("BPVoucher");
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
            lblEmployeeErr.Visible = false;
            if (dtVoucherDate.Text == "" || ddlDebitAcc.SelectedValue == "0" || ddlCreditAcc.SelectedValue == "0" || ddlbranch.SelectedValue == "0" || txtJVAmount.Text == "" || txtDescription.Text == "" || !decimal.TryParse(txtJVAmount.Text, out decimal num) && num < 1)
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
                        if (ddlEmployee.Enabled && ddlEmployee.SelectedValue != "0")
                        {
                            insertBPVBL.InsertBankPaymentVoucher(txtBPVCode.Text, Convert.ToInt32(ddlDebitAcc.SelectedValue), Convert.ToInt32(ddlCreditAcc.SelectedValue), decimal.Parse(txtJVAmount.Text), txtDescription.Text, DateTime.Parse(dtVoucherDate.Text), userId, Convert.ToInt32(ddlEmployee.SelectedValue), Convert.ToInt32(ddlbranch.SelectedValue));
                            Reset();
                            lblmsg.Visible = true;
                            lblmsg.Text = "Voucher Created Successfully";
                        }
                        else if (!ddlEmployee.Enabled)
                        {
                            insertBPVBL.InsertBankPaymentVoucher(txtBPVCode.Text, Convert.ToInt32(ddlDebitAcc.SelectedValue), Convert.ToInt32(ddlCreditAcc.SelectedValue), decimal.Parse(txtJVAmount.Text), txtDescription.Text, DateTime.Parse(dtVoucherDate.Text), userId, 0, Convert.ToInt32(ddlbranch.SelectedValue));
                            Reset();
                            lblmsg.Visible = true;
                            lblmsg.Text = "Voucher Created Successfully";
                        }
                        else
                        {
                            if (ddlEmployee.SelectedValue == "0")
                            {
                                lblEmployeeErr.Visible = true;
                                lblEmployeeErr.Text = "Please Select an Option";
                            }
                            return;
                        }
                    }
                    else
                    {
                        if(ddlEmployee.Enabled && ddlEmployee.SelectedValue != "0")
                        {
                            insertBPVBL.UpdateBankPaymentVoucher(txtBPVCode.Text, Convert.ToInt32(ddlDebitAcc.SelectedValue), Convert.ToInt32(ddlCreditAcc.SelectedValue), decimal.Parse(txtJVAmount.Text), txtDescription.Text, DateTime.Parse(dtVoucherDate.Text), userId, Convert.ToInt32(ddlEmployee.SelectedValue), Convert.ToInt32(ddlbranch.SelectedValue));
                            Reset();
                            lblmsg.Visible = true;
                            lblmsg.Text = "Voucher Updated Successfully";
                        }
                        else if (!ddlEmployee.Enabled)
                        {
                            insertBPVBL.UpdateBankPaymentVoucher(txtBPVCode.Text, Convert.ToInt32(ddlDebitAcc.SelectedValue), Convert.ToInt32(ddlCreditAcc.SelectedValue), decimal.Parse(txtJVAmount.Text), txtDescription.Text, DateTime.Parse(dtVoucherDate.Text), userId, 0, Convert.ToInt32(ddlbranch.SelectedValue));
                            Reset();
                            lblmsg.Visible = true;
                            lblmsg.Text = "Voucher Updated Successfully";
                        }
                        else
                        {
                            if (ddlEmployee.SelectedValue == "0")
                            {
                                lblEmployeeErr.Visible = true;
                                lblEmployeeErr.Text = "Please Select an Option";
                            }
                            return;
                        }
                    }
                }
            }
        }
        public void GetBankPaymentVoucherEdit()
        {
            DataTable dt = insertBPVBL.GetBankPaymentVoucherForEdit(Convert.ToInt32(Session["BPVoucherid"].ToString()));
            if (dt.Rows.Count > 0)
            {
                //grdBPVoucher.DataSource = Session["BPVfromdb"] = dt;
                //grdBPVoucher.DataBind();
                //Session["BPVoucher"] = Session["BPVfromdb"];

                txtBPVCode.Text = dt.Rows[0]["BPV_Code"].ToString();
                GetDebitAccount();
                GetCreditAccount();
                ddlDebitAcc.SelectedValue = dt.Rows[0]["DebitAccount_Id"].ToString();
                ddlCreditAcc.SelectedValue = dt.Rows[0]["CreditAccount_Id"].ToString();
                txtJVAmount.Text = dt.Rows[0]["Amount"].ToString();
                txtDescription.Text = dt.Rows[0]["Description"].ToString();
                dtVoucherDate.Text = Convert.ToDateTime(dt.Rows[0]["VoucherDate"]).ToString("yyyy-MM-dd");
                GetEmployeeList();
                ddlEmployee.SelectedValue = dt.Rows[0]["Employee_id"].ToString();
                ddlbranch.SelectedValue = dt.Rows[0]["Branch_Id"].ToString();
            }
        }
        //protected void grdBPVoucher_RowDeleting(object sender, GridViewDeleteEventArgs e)
        //{
        //    int index = Convert.ToInt32(e.RowIndex);
        //    DataTable dt = (DataTable)Session["BPVoucher"];
        //    dt.Rows[index].Delete();
        //    dt.AcceptChanges(); // commit the deletion to the DataTable
        //    grdBPVoucher.DataSource = dt;
        //    Session["BPVoucher"] = dt;
        //    grdBPVoucher.DataBind();
        //}
        public void Reset()
        {
            ddlDebitAcc.SelectedValue = "0";
            ddlCreditAcc.SelectedValue = "0";
            txtJVAmount.Text = string.Empty;
            txtDescription.Text = string.Empty;
            txtBPVCode.Text = string.Empty;
            lblCreditAccMessage.Visible = false;
            lblDebitAccMessage.Visible = false;
            lblDescriptionMsg.Visible = false;
            lbldtVoucherDateMessage.Visible = false;
            lblJVAmountMsg.Visible = false;
            lblmsg.Text = string.Empty;
            lblAddMessage.Visible = false;
            lblBranchErr.Visible = false;
            GetBPVCode();
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            dtVoucherDate.Text = userTime.Date.ToString("yyyy-MM-dd");
            //Session.Remove("BPVoucher");
            //Session.Remove("BPVfromdb");
            //grdBPVoucher.DataSource = null;
            //grdBPVoucher.DataBind();
            ddlEmployee.Enabled = false;
            ddlEmployee.Items.Clear();
            ddlEmployee.DataSource = null;
            ddlEmployee.DataBind();

            PageMode = ' ';
            if (PageMode != 'U')
            {
                lblheading.Text = "Add Bank Payment Voucher";
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            Reset();
        }
        protected void btnList_Click(object sender, EventArgs e)
        {
            Session.Remove("BPVfromdb");
            Session.Remove("PageMode");
            Session.Remove("BPVoucher");
            Response.Redirect("BankPaymentVoucherViewForm.aspx");
        }

        protected void ddlDebitAcc_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Session["UserBranch"] != null)
            {
                if (Session["UserBranch"].ToString() == "0")
                {
                    ddlbranch.SelectedValue = "0";
                }
            }
            GetEmployeeList();
        }

        public void GetEmployeeList()
        {
            int AccountNo = Convert.ToInt32(ddlDebitAcc.SelectedValue);
            DataTable dt = insertCPVBL.GetAccountType(AccountNo);
            if (dt.Rows.Count > 0)
            {
                ddlEmployee.Enabled = true;
                DataTable dt1 = insertCPVBL.GetEmployee(Convert.ToInt32(BranchId));
                if (dt1.Rows.Count > 0)
                {
                    DataRow dr = dt1.NewRow();
                    dr["Employee_Name"] = "Please Select an Option";
                    dr["Employee_Id"] = "0";
                    dt1.Rows.InsertAt(dr, 0);
                    ddlEmployee.DataSource = dt1;
                    ddlEmployee.DataTextField = "Employee_Name";
                    ddlEmployee.DataValueField = "Employee_Id";
                    ddlEmployee.DataBind();
                }
            }
            else
            {
                ddlEmployee.Enabled = false;
                ddlEmployee.Items.Clear();
                ddlEmployee.DataSource = null;
                ddlEmployee.DataBind();
            }
        }
        protected void ddlbranch_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlbranch.SelectedValue != "0")
            {
                int AccountNo = Convert.ToInt32(ddlDebitAcc.SelectedValue);
                DataTable dt = insertCPVBL.GetAccountType(AccountNo);
                if (dt.Rows.Count > 0)
                {
                    ddlEmployee.Enabled = true;
                    DataTable dt1 = insertCPVBL.GetEmployee(Convert.ToInt32(ddlbranch.SelectedValue));
                    if (dt1.Rows.Count > 0)
                    {
                        DataRow dr = dt1.NewRow();
                        dr["Employee_Name"] = "Please Select an Option";
                        dr["Employee_Id"] = "0";
                        dt1.Rows.InsertAt(dr, 0);
                        ddlEmployee.DataSource = dt1;
                        ddlEmployee.DataTextField = "Employee_Name";
                        ddlEmployee.DataValueField = "Employee_Id";
                        ddlEmployee.DataBind();
                    }
                }
                else
                {
                    ddlEmployee.Enabled = false;
                    ddlEmployee.Items.Clear();
                    ddlEmployee.DataSource = null;
                    ddlEmployee.DataBind();
                }
            }
        }
    }
}