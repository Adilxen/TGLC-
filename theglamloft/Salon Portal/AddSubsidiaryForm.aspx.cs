using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MiddleLayer;

namespace Salon_Portal
{
    public partial class AddSubsidiaryForm : System.Web.UI.Page
    {
        AddSubsidiaryFormBL addsubbl = new AddSubsidiaryFormBL();
        string key;
        string MasterCode;
        string ControlCode;
        string NewAccount;
        private int userId;
        char PageMode;
        protected void Page_Load(object sender, EventArgs e)
        {
            PageMode = Convert.ToChar(Session["PageMode"]);
            if (Session["User_Id"] != null)
            {
                userId = (int)Session["User_Id"];
            }
            if (!Page.IsPostBack)
            {
                if (PageMode != 'U')
                {
                    GetCode();
                    GetControlAccount();
                }
                else
                {
                    lblheading.Text = "Edit Subsidiary Account";
                    GetEditData();
                }
            }

        }

        public void GetCode()
        {
            string Code = addsubbl.GetCode();
            if (Code == "000")
            {
                Code = "001";
            }
            else
            {
                int Currentcode = int.Parse(Code) + 1;
                string NewCurrentCode = Currentcode.ToString("D3");
                txtCode.Text = NewCurrentCode;
            }
        }

        public void GetControlAccount()
        {
            try
            {
                DataTable dt = addsubbl.GetControlAccount();
                DataRow dr = dt.NewRow();
                dr["Control_Account_Title"] = "Please Select Control Account";
                dr["Control_Account_Id"] = "0";
                dt.Rows.InsertAt(dr, 0);
                drpControl.DataSource = dt;
                drpControl.DataTextField = "Control_Account_Title";
                drpControl.DataValueField = "Control_Account_Id";
                drpControl.DataBind();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }


        public void Reset()
        {
            txtTitle.Text = string.Empty;
            lblTitleMessage.Visible = false;
            lblControlMessage.Visible = false;
            lblmsg.Text = string.Empty;
            drpControl.SelectedIndex = 0;
            
        }



        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblTitleMessage.Visible = false;
            lblControlMessage.Visible = false;
            lblmsg.Text = string.Empty;
            if (txtTitle.Text != "" && drpControl.SelectedValue != "0")
            {
                if (PageMode != 'U')
                {
                    DataTable dt = addsubbl.GetDetailForAccountNo(Convert.ToInt32(drpControl.SelectedValue));
                    if (dt.Rows[0]["COA_ID"].ToString() == "1")
                    {
                        key = "AA";
                        MasterCode = dt.Rows[0]["Master_Account_Code"].ToString();
                        ControlCode = dt.Rows[0]["Control_Account_Code"].ToString();
                    }
                    if (dt.Rows[0]["COA_ID"].ToString() == "2")
                    {
                        key = "AC";
                        MasterCode = dt.Rows[0]["Master_Account_Code"].ToString();
                        ControlCode = dt.Rows[0]["Control_Account_Code"].ToString();
                    }
                    if (dt.Rows[0]["COA_ID"].ToString() == "3")
                    {
                        key = "AL";
                        MasterCode = dt.Rows[0]["Master_Account_Code"].ToString();
                        ControlCode = dt.Rows[0]["Control_Account_Code"].ToString();
                    }
                    if (dt.Rows[0]["COA_ID"].ToString() == "4")
                    {
                        key = "AI";
                        MasterCode = dt.Rows[0]["Master_Account_Code"].ToString();
                        ControlCode = dt.Rows[0]["Control_Account_Code"].ToString();
                    }
                    if (dt.Rows[0]["COA_ID"].ToString() == "5")
                    {
                        key = "AE";
                        MasterCode = dt.Rows[0]["Master_Account_Code"].ToString();
                        ControlCode = dt.Rows[0]["Control_Account_Code"].ToString();
                    }
                    DataTable dt1 = addsubbl.GetLastAccountNo(Convert.ToInt32(drpControl.SelectedValue));
                    if (dt1.Rows.Count > 0)
                    {
                        int CurrentAccount = int.Parse(dt1.Rows[0]["Account_No"].ToString()) + 1;
                        NewAccount = CurrentAccount.ToString("D4");
                    }
                    else
                    {
                        NewAccount = "0001";
                    }

                    DataTable dt3 = addsubbl.CheckDuplication(txtTitle.Text);
                    if (dt3.Rows.Count > 0)
                    {
                        lblTitleMessage.Visible = true;
                        lblTitleMessage.Text = "Account Title Already Exist";
                        return;
                    }
                    else
                    {
                        string AccountNo = key.ToString().ToUpper() + MasterCode.ToString() + ControlCode.ToString() + NewAccount.ToString();
                        addsubbl.SaveSubsidiaryAccount(txtCode.Text, txtTitle.Text, Convert.ToInt32(drpControl.SelectedValue), AccountNo.ToString(), userId);
                        Reset();
                        lblmsg.Text = "Record Saved Successfully";
                        GetCode();
                    }
                }
                else
                {
                    DataTable dt = addsubbl.CheckDuplication(txtTitle.Text);
                    if (dt.Rows.Count > 0)
                    {
                        DataTable dt1 = addsubbl.GetEditData(Convert.ToInt32(Session["accountid"]));
                        if (txtTitle.Text == dt1.Rows[0]["Subsidiary_Account_Id"].ToString())
                        {
                            addsubbl.UpdateData(txtTitle.Text, userId, Convert.ToInt32(Session["accountid"].ToString()));
                            lblmsg.Text = "Record Updated Successfully";
                        }
                        else
                        {
                            lblTitleMessage.Visible = true;
                            lblTitleMessage.Text = "Account Title Already Exist";
                            return;
                        }
                    }
                    else
                    {
                        addsubbl.UpdateData(txtTitle.Text, userId, Convert.ToInt32(Session["accountid"].ToString()));
                        lblmsg.Text = "Record Updated Successfully";
                    }
                }

            }
            else
            {
                if (txtTitle.Text == "")
                {
                    lblTitleMessage.Visible = true;
                    lblTitleMessage.Text = "Please Insert Account Title";
                }
                if (drpControl.SelectedValue == "0")
                {
                    lblControlMessage.Visible = true;
                    lblControlMessage.Text = "Please Select Control Account";
                }
                return;
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            Reset();
        }

        public void GetEditData()
        {
            DataTable dt = addsubbl.GetEditData(Convert.ToInt32(Session["accountid"].ToString()));
            if (dt.Rows.Count > 0)
            {
                txtCode.Text = dt.Rows[0]["Subsidiary_Account_Code"].ToString();
                txtTitle.Text = dt.Rows[0]["Subsidiary_Account_Title"].ToString();
                GetControlAccount();
                drpControl.SelectedValue = dt.Rows[0]["Control_Account"].ToString();
                drpControl.Enabled = false;
                txtAccountNo.Text = dt.Rows[0]["Account_No"].ToString();
            }
        }

        protected void btnList_Click(object sender, EventArgs e)
        {
            Session.Remove("PageMode");
            Response.Redirect("SubsidiaryAccountView.aspx");
        }
    }
}