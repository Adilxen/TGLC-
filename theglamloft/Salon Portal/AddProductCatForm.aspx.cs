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
    public partial class AddProductCatForm : System.Web.UI.Page
    {
        ProductCatInsertBL insertProductCat = new ProductCatInsertBL();
        private int userId;
        private int ProdCatId;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                GetProdCategoryCode();
            }
            if (Session["User_Id"] != null)
            {
                userId = (int)Session["User_Id"];
            }
            if (!IsPostBack)
            {
                if (Session["ProdCatId"] != null && !string.IsNullOrEmpty(Session["ProdCatId"].ToString()))
                {
                    lblheading.Text = "Edit Product Category";
                    ProdCatId = Convert.ToInt32(Session["ProdCatId"]);
                    ViewState["ProdCatId"] = ProdCatId;
                    FillProductForm();
                    //PageMode = "U";
                }
            }
            else
            {
                ProdCatId = Convert.ToInt32(ViewState["ProdCatId"]);
            }
        }
        public void GetProdCategoryCode()
        {
            string currentCode = insertProductCat.GetProdCategoryCode();
            int currentcodeno = int.Parse(currentCode) + 1;
            string newproductcode = currentcodeno.ToString("0000");
            txtPCatCode.Text = newproductcode;
        }
        public void FillProductForm()
        {
            DataTable dt = new DataTable();
            dt = insertProductCat.FilterProductCat(ProdCatId);
            int newprodcatcode;
            try
            {
                // Loop through the rows of the DataTable
                foreach (DataRow row in dt.Rows)
                {
                    newprodcatcode = Convert.ToInt32(row["Category_Code"].ToString());
                    txtPCatCode.Text = newprodcatcode.ToString("0000");

                    txtPCatName.Text = row["Category_Name"].ToString();
                    txtPCatDesc.Text = row["Category_Description"].ToString();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void ResetForm()
        {
            txtPCatName.Text = "";
            txtPCatDesc.Text = "";
            Session["ProdCatId"] = "";
            Session["PageMode"] = "A";
            GetProdCategoryCode();
            if ((string)Session["PageMode"] != "U")
            {
                lblheading.Text = "Add Product Category";
            }
        }

        public void InsertProductCat()
        {
            int PCatCode;
            string CategoryName = txtPCatName.Text;
            string CategoryDesc = txtPCatDesc.Text;
            try
            {
                PCatCode = int.Parse(txtPCatCode.Text);
                insertProductCat.InsertProductCat(PCatCode ,CategoryName, CategoryDesc, userId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void UpdateProductCat()
        {
            int PCatCode;
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            DateTime ModifyDate;
            try
            {
                PCatCode = int.Parse(txtPCatCode.Text);
                ModifyDate = userTime.Date;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            string CategoryName = txtPCatName.Text;
            string CategoryDesc = txtPCatDesc.Text;
            try
            {
                int PCat_Id = ProdCatId;
                insertProductCat.UpdateProductCat(PCat_Id, PCatCode, CategoryName, CategoryDesc, userId, ModifyDate);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void btnList_Click(object sender, EventArgs e)
        {
            ViewState["ProdCatId"] = "";
            Session["ProdCatId"] = "";
            Response.Redirect("ProductCatViewForm.aspx");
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
                        InsertProductCat();
                        lblmsg.Visible = true;
                        lblmsg.Text = "Product Category Register Successfully";
                        ResetForm();

                    }
                    else if (Session["PageMode"].ToString() == "U")
                    {
                        UpdateProductCat();
                        lblmsg.Visible = true;
                        lblmsg.Text = "Product Category Updated Successfully";
                        ResetForm();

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
            txtPCatName.Text = "";
            txtPCatDesc.Text = "";
            lblmsg.Visible = false;
            if ((string)Session["PageMode"] != "U")
            {
                lblheading.Text = "Add Product Category";
            }
        }

        protected void dtValidatorPCatName_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (Session["PageMode"].ToString() == "A")
            {
                string CategoryName = txtPCatName.Text.Trim();
                DataTable dt = insertProductCat.FilterCategoryName(0, CategoryName);
                if (dt.Rows.Count > 0)
                {
                    dtValidatorPCatName.IsValid = false;
                    dtValidatorPCatName.ErrorMessage = "Category Name Already Exist";
                    dtValidatorPCatName.Display = ValidatorDisplay.Dynamic;
                    args.IsValid = false;
                }
                else
                {
                    args.IsValid = true;
                }
            }
            else if (Session["PageMode"].ToString() == "U")
            {
                string CategoryName = txtPCatName.Text.Trim();
                int Category_Id = ProdCatId;
                DataTable dt = insertProductCat.FilterCategoryName(Category_Id, "");
                if (dt.AsEnumerable().Any(row => row.Field<string>("Category_Name") == CategoryName))
                {
                    args.IsValid = true;
                }
                else
                {
                    DataTable dt1 = insertProductCat.FilterCategoryName(0, CategoryName);
                    if (dt1.Rows.Count > 0)
                    {
                        dtValidatorPCatName.IsValid = false;
                        dtValidatorPCatName.ErrorMessage = "Category Name Already Exist";
                        dtValidatorPCatName.Display = ValidatorDisplay.Dynamic;
                        args.IsValid = false;
                    }
                    else { args.IsValid = true; }
                }
            }
        }
    }
}