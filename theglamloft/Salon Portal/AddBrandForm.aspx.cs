using MiddleLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebGrease.Css.Ast;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class AddBrandForm : System.Web.UI.Page
    {
        BrandInsertBL insertBrand = new BrandInsertBL();
        private int userId;
        private int BrandId;
        //private string PageMode = "A";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null)
            {
                userId = (int)Session["User_Id"];
            }
            if (!IsPostBack)
            {
                lblheading.Text = "Add Brand";
                if (Session["BrandId"] != null && !string.IsNullOrEmpty(Session["BrandId"].ToString()))
                {
                    lblheading.Text = "Edit Brand";

                    BrandId = Convert.ToInt32(Session["BrandId"]);
                    ViewState["BrandId"] = BrandId;
                    // Use the Brand ID to retrieve the Brand record from the database and populate the form fields
                    FillBrandForm();
                    //PageMode = "U";
                }
            }
            else
            {
                // If this is a postback, get the Brand ID from ViewState
                BrandId = Convert.ToInt32(ViewState["BrandId"]);
            }
        }
        public void InsertBrand()
        {
            String BrandName = txtBrandName.Text;
            try
            {
                insertBrand.InsertBrand(BrandName, userId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void FillBrandForm()
        {
            DataTable dt = new DataTable();
            dt = insertBrand.FilterBrand(BrandId);
            try
            {
                // Loop through the rows of the DataTable
                foreach (DataRow row in dt.Rows)
                {
                    //lblBrandId.Text = row["Brand_Id"].ToString();
                    // Set the value of the first name field
                    txtBrandName.Text = row["Brand_Name"].ToString();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void UpdateBrand()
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
            String BrandName = txtBrandName.Text;
            try
            {
                int Brand_Id = BrandId;
                insertBrand.UpdateBrand(Brand_Id, BrandName, userId, ModifyTime);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void ResetForm()
        {
            //lblBrandId.Text = "";
            txtBrandName.Text = "";
            Session["BrandId"] = "";
            Session["PageMode"] = "A";
           if ((string)Session["PageMode"] != "U")
            {
                lblheading.Text = "Add Brand";
            }
        }
        protected void btnList_Click(object sender, EventArgs e)
        {
            ViewState["BrandId"] = "";
            Session["BrandId"] = "";
            Response.Redirect("BrandViewForm.aspx");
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
                        if (txtBrandName.Text != "")
                        {
                            InsertBrand();
                            lblmsg.Visible = true;
                            lblmsg.Text = "Brand Register Successfully";
                            ResetForm();
                        }
                        else
                        {
                            lblmsg.Text = "Please Fill All Fields";
                        }
                    }
                    else if (Session["PageMode"].ToString() == "U")
                    {
                        if (txtBrandName.Text != "")
                        {
                            UpdateBrand();
                            lblmsg.Visible = true;
                            lblmsg.Text = "Brand Updated Successfully";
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
            txtBrandName.Text = "";
            lblmsg.Visible = false;
            if ((string)Session["PageMode"] != "U")
            {
                lblheading.Text = "Add Brand";
            }
        }
        protected void dtValidatorBName_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (Session["PageMode"].ToString() == "A")
            {
                lblheading.Text = "Add Brand";
                string brandName = txtBrandName.Text.Trim();
                DataTable dt = insertBrand.FilterBrandName(0, brandName);
                if (dt.Rows.Count > 0)
                {
                    dtValidatorBName.IsValid = false;
                    dtValidatorBName.ErrorMessage = "Brand Name Already Exist";
                    dtValidatorBName.Display = ValidatorDisplay.Dynamic;
                    args.IsValid = false;
                }
                else
                {
                    args.IsValid = true;
                }
            }
            else if (Session["PageMode"].ToString() == "U")
            {
                string brandName = txtBrandName.Text.Trim();
                int Brand_Id = BrandId;
                DataTable dt = insertBrand.FilterBrandName(Brand_Id, "");
                if (dt.AsEnumerable().Any(row => row.Field<string>("Brand_Name") == brandName))
                {
                    args.IsValid = true;
                }
                else
                {
                    DataTable dt1 = insertBrand.FilterBrandName(0, brandName);
                    if (dt1.Rows.Count > 0)
                    {
                        dtValidatorBName.IsValid = false;
                        dtValidatorBName.ErrorMessage = "Brand Name Already Exist";
                        dtValidatorBName.Display = ValidatorDisplay.Dynamic;
                        args.IsValid = false;
                    }
                    else { args.IsValid = true; }
                }
            }
        }

    }
}