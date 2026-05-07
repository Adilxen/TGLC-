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
    public partial class AddRoleForm : System.Web.UI.Page
    {
        RoleInsertBL insertRole = new RoleInsertBL();
        private int userId;
        private int RoleId;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null)
            {
                userId = (int)Session["User_Id"];
            }
            if (!IsPostBack)
            {
                if (Session["RoleId"] != null && !string.IsNullOrEmpty(Session["RoleId"].ToString()))
                {
                    lblheading.Text = "Edit Role";
                    RoleId = Convert.ToInt32(Session["RoleId"]);
                    ViewState["RoleId"] = RoleId;
                    // Use the Role ID to retrieve the Role record from the database and populate the form fields
                    FillRoleForm();
                    //PageMode = "U";
                }
            }
            else
            {
                // If this is a postback, get the Role ID from ViewState
                RoleId = Convert.ToInt32(ViewState["RoleId"]);
            }
        }
        public void InsertRole()
        {
            String RoleName = txtRoleName.Text;
            try
            {
                insertRole.InsertRole(RoleName, userId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void FillRoleForm()
        {
            DataTable dt = new DataTable();
            dt = insertRole.FilterRole(RoleId);
            try
            {
                // Loop through the rows of the DataTable
                foreach (DataRow row in dt.Rows)
                {
                    //lblRoleId.Text = row["Role_Id"].ToString();
                    // Set the value of the first name field
                    txtRoleName.Text = row["Role_Name"].ToString();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void UpdateRole()
        {
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            DateTime ModifyTime;
            try
            {
                ModifyTime = userTime.Date;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            String RoleName = txtRoleName.Text;
            try
            {
                int Role_Id = RoleId;
                insertRole.UpdateRole(Role_Id, RoleName, userId, ModifyTime);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void ResetForm()
        {
            //lblRoleId.Text = "";
            txtRoleName.Text = "";
            Session["RoleId"] = "";
            Session["PageMode"] = "A";
            if ((string)Session["PageMode"] != "U")
            {
                lblheading.Text = "Add Role";
            }
        }
        protected void btnList_Click(object sender, EventArgs e)
        {
            Response.Redirect("RoleViewForm.aspx");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblmsg.Visible = false;
            if (Page.IsValid)
            {
                try
                {
                    if (Session["PageMode"].ToString() == "A")
                    {
                        if (txtRoleName.Text != "")
                        {
                            InsertRole();
                            lblmsg.Visible = true;
                            lblmsg.Text = "Role Register Successfully";
                            ResetForm();
                        }
                        else
                        {
                            lblmsg.Text = "Please Fill All Fields";
                        }
                    }
                    else if (Session["PageMode"].ToString() == "U")
                    {
                        if (txtRoleName.Text != "")
                        {
                            UpdateRole();
                            lblmsg.Visible = true;
                            lblmsg.Text = "Role Updated Successfully";
                            ResetForm();
                        }
                        else
                        {
                            lblmsg.Text = "Please Fill All Fields";
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            else
            {
                //DataTableValidator.ErrorMessage = "Record Already Exist";
                //return;
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtRoleName.Text = "";
            lblmsg.Visible = false;
            if ((string)Session["PageMode"] != "U")
            {
                lblheading.Text = "Add Role";
            }
        }
        protected void dtValidatorRName_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (Session["PageMode"].ToString() == "A")
            {
                string RoleName = txtRoleName.Text.Trim();
                DataTable dt = insertRole.FilterRoleName(0, RoleName);
                if (dt.Rows.Count > 0)
                {
                    dtValidatorRName.IsValid = false;
                    dtValidatorRName.ErrorMessage = "Role Name Already Exist";
                    dtValidatorRName.Display = ValidatorDisplay.Dynamic;
                    args.IsValid = false;
                }
                else
                {
                    args.IsValid = true;
                }
            }
            else if (Session["PageMode"].ToString() == "U")
            {
                string RoleName = txtRoleName.Text.Trim();
                int Role_Id = RoleId;
                DataTable dt = insertRole.FilterRoleName(RoleId, "");
                if (dt.AsEnumerable().Any(row => row.Field<string>("Role_Name") == RoleName))
                {
                    args.IsValid = true;
                }
                else
                {
                    DataTable dt1 = insertRole.FilterRoleName(0, RoleName);
                    if (dt1.Rows.Count > 0)
                    {
                        dtValidatorRName.IsValid = false;
                        dtValidatorRName.ErrorMessage = "Role Name Already Exist";
                        dtValidatorRName.Display = ValidatorDisplay.Dynamic;
                        args.IsValid = false;
                    }
                    else { args.IsValid = true; }
                }
            }
        }

    }
}