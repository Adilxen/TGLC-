using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Microsoft.Ajax.Utilities;
using MiddleLayer;

namespace Salon_Portal
{
    public partial class AddControlForm : System.Web.UI.Page
    {
        AddControlFormBL addcontrolbl = new AddControlFormBL();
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
                    GetMasterAccount();
                }
                else
                {
                    lblheading.Text = "Edit Control Account";
                    GetDataForEdit();
                }

            }
        }

        public void GetCode()
        {
            string Code = addcontrolbl.GetCode();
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

        public void GetMasterAccount()
        {
            try
            {
                DataTable dt = addcontrolbl.GetMasterAccount();
                DataRow dr = dt.NewRow();
                dr["COA_AccountTitle"] = "Please Select Master Account";
                dr["COA_ID"] = "0";
                dt.Rows.InsertAt(dr, 0);
                drpMaster.DataSource = dt;
                drpMaster.DataTextField = "COA_AccountTitle";
                drpMaster.DataValueField = "COA_ID";
                drpMaster.DataBind();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void reset()
        {
            txtTitle.Text = string.Empty;
            drpMaster.SelectedIndex = 0;
            lblTitleMessage.Text = string.Empty;
            lblMasterMessage.Text = string.Empty;
            GetCode();
            drpMaster.Enabled = true;
            PageMode = ' ';
            if (PageMode != 'U')
            {
                lblheading.Text = "Add Control Account";
            }
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblTitleMessage.Visible = false;
            lblMasterMessage.Visible = false;
            if (txtTitle.Text != "" && drpMaster.SelectedValue != "0")
            {
                if (PageMode != 'U')
                {
                    DataTable dt = addcontrolbl.CheckDuplication(txtTitle.Text);
                    if (dt.Rows.Count > 0)
                    {
                        lblTitleMessage.Visible = true;
                        lblTitleMessage.Text = "Account Title Already Exist";
                        return;
                    }
                    else
                    {
                        addcontrolbl.SaveAccount(txtCode.Text, txtTitle.Text, Convert.ToInt32(drpMaster.SelectedValue), userId);
                        lblmsg.Text = "Record Saved Successfully";
                        GetCode();
                        reset();

                    }
                }
                else
                {
                    DataTable dt = addcontrolbl.CheckDuplication(txtTitle.Text);
                    if (dt.Rows.Count > 0)
                    {
                        DataTable dt1 = addcontrolbl.GetDataForEdit(Convert.ToInt32(Session["accountid"]));
                        if (txtTitle.Text == dt1.Rows[0]["Control_Account_Title"].ToString()) 
                        {
                            addcontrolbl.UpdateControlAccount(txtTitle.Text, userId, Convert.ToInt32(Session["accountid"].ToString()));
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
                        addcontrolbl.UpdateControlAccount(txtTitle.Text, userId, Convert.ToInt32(Session["accountid"].ToString()));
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
                if (drpMaster.SelectedValue == "0")
                {
                    lblMasterMessage.Visible = true;
                    lblMasterMessage.Text = "Please Select Master Account";
                }
                return;
            }
        }

        protected void btnReser_Click(object sender, EventArgs e)
        {
            reset();
            Session.Remove("PageMode");
        }

        protected void btnList_Click(object sender, EventArgs e)
        {
            Session.Remove("PageMode");
            Response.Redirect("ControlAccountView.aspx");
            
        }

        public void GetDataForEdit()
        {
            DataTable dt = addcontrolbl.GetDataForEdit(Convert.ToInt32(Session["accountid"]));
            if (dt.Rows.Count > 0)
            {
                txtCode.Text = dt.Rows[0]["Control_Account_Code"].ToString();
                txtTitle.Text = dt.Rows[0]["Control_Account_Title"].ToString();
                GetMasterAccount();
                drpMaster.SelectedValue = dt.Rows[0]["Master_Account"].ToString();
                drpMaster.Enabled = false;
            }
        }
    }
}