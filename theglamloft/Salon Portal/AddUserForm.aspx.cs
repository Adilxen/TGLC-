using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MiddleLayer;
using WebGrease.Css.Ast;

namespace Salon_Portal
{
    public partial class AddUserForm : System.Web.UI.Page
    {
        UserInsertBL userbl = new UserInsertBL();
        private int userId;
        char PageMode;
        private string BranchId;
        protected void Page_Load(object sender, EventArgs e)
        {
            PageMode = Convert.ToChar(Session["PageMode"]);
            if (!Page.IsPostBack)
            {
                if (PageMode != 'U')
                {
                    GetBranch();
                }
            }
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];

                if (Session["UserBranch"].ToString() == "0")
                {
                    ddlBranch.Enabled = true;
                }
                else
                {
                    BranchId = (string)Session["UserBranch"];
                    ddlBranch.SelectedValue = Convert.ToString(BranchId);
                }
            }
            if (!IsPostBack)
            {
                if (PageMode != 'U')
                {
                    GetBranch();
                }
                else
                {
                    lblheading.Text = "Edit User";
                    GetEditData();
                }

            }
        }

        public void GetBranch()
        {
            DataTable dt = userbl.GetBranch();
            DataRow dr = dt.NewRow();
            dr["Branch_Name"] = "Please Select Branch";
            dr["Id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            ddlBranch.DataSource = dt;
            ddlBranch.DataTextField = "Branch_Name";
            ddlBranch.DataValueField = "Id";
            ddlBranch.DataBind();
        }

        public bool validation()
        {
            string strEmail = @"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$";
            string strPhone = @"^\+92\d{10}$";
            string strPass = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$";

            Regex EmailRegex = new Regex(strEmail);
            Regex PhoneRegex = new Regex(strPhone);
            Regex PassRegex = new Regex(strPass);
            if (!EmailRegex.IsMatch(txtEmail.Text) || !PhoneRegex.IsMatch(txtPhoneNo.Text) || !PassRegex.IsMatch(txtPassword.Text))
            {
                if (!EmailRegex.IsMatch(txtEmail.Text))
                {
                    lblEmailMessage.Visible = true;
                    lblEmailMessage.Text = "Please Insert Email in Proper Format";
                }
                if (!PhoneRegex.IsMatch(txtPhoneNo.Text))
                {
                    lblPhoneNoMessage.Visible = true;
                    lblPhoneNoMessage.Text = "Please Enter Phone No as +92XXXXXXXXXX";
                }
                if (!PassRegex.IsMatch(txtPassword.Text))
                {
                    lblPasswordMessage.Visible = true;
                    lblPasswordMessage.Text = "Password Must Contain Small Letters, Capital Letters, Special Character, Numbers and at Least 8 Digits";
                }
                return false;
            }
            else
            {
                return true;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (txtUserName.Text == "" || txtEmail.Text == "" || txtPhoneNo.Text == "" || txtPassword.Text == "" || ddlBranch.SelectedValue == "0")
            {
                if (txtUserName.Text == "")
                {
                    lblUserNameMessage.Visible = true;
                    lblUserNameMessage.Text = "Please Insert User Name";
                }
                if (txtEmail.Text == "")
                {
                    lblEmailMessage.Visible = true;
                    lblEmailMessage.Text = "Please Insert Email";
                }
                if (txtPhoneNo.Text == "")
                {
                    lblPhoneNoMessage.Visible = true;
                    lblPhoneNoMessage.Text = "Please Insert Phone No";
                }
                if (txtPassword.Text == "")
                {
                    lblPasswordMessage.Visible = true;
                    lblPasswordMessage.Text = "Please Insert Password";
                }
                if (ddlBranch.SelectedValue == "0")
                {
                    lblBranchMessage.Visible = true;
                    lblBranchMessage.Text = "Please Select Branch";
                }
            }
            else
            {
                lblUserNameMessage.Text = string.Empty;
                lblEmailMessage.Text = string.Empty;
                lblPhoneNoMessage.Text = string.Empty;
                lblPasswordMessage.Text = string.Empty;
                lblBranchMessage.Text = string.Empty;

                if (validation())
                {
                    if (PageMode != 'U')
                    {
                        DataTable dt = userbl.CheckDeplicateOnAdd(txtUserName.Text, txtEmail.Text, txtPhoneNo.Text);
                        if (dt.Rows.Count > 0)
                        {
                            if (txtUserName.Text == dt.Rows[0]["User_Name"].ToString())
                            {
                                lblUserNameMessage.Visible = true;
                                lblUserNameMessage.Text = "User Name Already Exist";
                            }
                            if (txtEmail.Text == dt.Rows[0]["Email"].ToString())
                            {
                                lblEmailMessage.Visible = true;
                                lblEmailMessage.Text = "Email Already Exist";
                            }
                            if (txtPhoneNo.Text == dt.Rows[0]["Phone_No"].ToString())
                            {
                                lblPhoneNoMessage.Visible = true;
                                lblPhoneNoMessage.Text = "Phone No Already Exist";
                            }
                            return;
                        }
                        userbl.InsertUser(txtUserName.Text, txtPassword.Text, txtPhoneNo.Text, txtEmail.Text, Convert.ToInt32(ddlBranch.SelectedValue), userId);
                        Reset();
                        lblmsg.Text = "Record Saved Successfully";
                        Session.Remove("PageMode");
                    }

                    if (PageMode == 'U')
                    {
                        int id = Convert.ToInt32(Session["UserId"].ToString());
                        DataTable dt = userbl.CheckDeplicateOnEdit(txtUserName.Text, txtEmail.Text, txtPhoneNo.Text, id);
                        if (dt.Rows.Count > 0)
                        {
                            if (txtUserName.Text == dt.Rows[0]["User_Name"].ToString())
                            {
                                lblUserNameMessage.Visible = true;
                                lblUserNameMessage.Text = "User Name Already Exist";
                            }
                            if (txtEmail.Text == dt.Rows[0]["Email"].ToString())
                            {
                                lblEmailMessage.Visible = true;
                                lblEmailMessage.Text = "Email Already Exist";
                            }
                            if (txtPhoneNo.Text == dt.Rows[0]["Phone_No"].ToString())
                            {
                                lblPhoneNoMessage.Visible = true;
                                lblPhoneNoMessage.Text = "Phone No Already Exist";
                            }
                            return;
                        }
                        else
                        {
                            userbl.UpdateUser(txtUserName.Text, txtEmail.Text, txtPhoneNo.Text, txtPassword.Text, userId, id);
                            lblmsg.Text = "Record Updated Successfully";
                            Session.Remove("PageMode");
                        }
                    }
                }
            }
        }

        public void Reset()
        {
            txtUserName.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtPhoneNo.Text = string.Empty;
            txtPassword.Text = string.Empty;
            lblUserNameMessage.Visible = false;
            lblEmailMessage.Visible = false;
            lblPhoneNoMessage.Visible = false;
            lblPasswordMessage.Visible = false;
            lblBranchMessage.Visible = false;
        }

        protected void btnList_Click(object sender, EventArgs e)
        {
            Session.Remove("PageMode");
            Response.Redirect("UserViewForm.aspx");
        }

        public void GetEditData()
        {
            int id = Convert.ToInt32(Session["UserId"].ToString());
            DataTable dt = userbl.GetEditData(id);
            if (dt.Rows.Count > 0)
            {
                txtUserName.Text = dt.Rows[0]["User_Name"].ToString();
                txtEmail.Text = dt.Rows[0]["Email"].ToString();
                txtPhoneNo.Text = dt.Rows[0]["Phone_No"].ToString();
                txtPassword.Text = dt.Rows[0]["Password"].ToString();
                GetBranch();
                ddlBranch.SelectedValue = dt.Rows[0]["Branch_Id"].ToString();
            }

        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            Reset();
        }
    }
}