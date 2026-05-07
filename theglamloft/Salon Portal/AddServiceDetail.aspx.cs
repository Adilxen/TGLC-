using MiddleLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class AddServiceDetail : System.Web.UI.Page
    {
        ServiceDetailInsertBL insertRecipe = new ServiceDetailInsertBL();
        private int userId;
        private int RecipeId;
        DataTable dtRecipe = new DataTable();
        
        // List to track deleted detail IDs for database deletion
        private List<int> DeletedDetailIds
        {
            get
            {
                if (Session["DeletedDetailIds"] == null)
                {
                    Session["DeletedDetailIds"] = new List<int>();
                }
                return (List<int>)Session["DeletedDetailIds"];
            }
            set
            {
                Session["DeletedDetailIds"] = value;
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                GetGender();
                GetServices();
                GetProducts();
            }
            if (Session["User_Id"] != null)
            {
                userId = (int)Session["User_Id"];
            }
            if (!IsPostBack)
            {
                if (Session["RecipeId"] != null && !string.IsNullOrEmpty(Session["RecipeId"].ToString()))
                {
                    lblheading.Text = "Edit Service Detail";
                    RecipeId = Convert.ToInt32(Session["RecipeId"]);
                    ViewState["RecipeId"] = RecipeId;
                    FillServiceRecipeForm();
                }
            }
            else
            {
                if (ViewState["RecipeId"] != null)
                {
                    RecipeId = Convert.ToInt32(ViewState["RecipeId"]);
                }
                else if (Session["RecipeId"] != null && !string.IsNullOrEmpty(Session["RecipeId"].ToString()))
                {
                    RecipeId = Convert.ToInt32(Session["RecipeId"]);
                    ViewState["RecipeId"] = RecipeId;
                }
            }
        }
        public void GetGender()
        {
            try
            {
                DataTable dt = insertRecipe.GetGender();
                DataRow dr = dt.NewRow();
                dr["Gender_Name"] = "Please Select An Option";
                dr["Gender_Id"] = 0;
                dt.Rows.InsertAt(dr, 0);
                ddlgender.DataSource = dt;
                ddlgender.DataTextField = "Gender_Name";
                ddlgender.DataValueField = "Gender_Id";
                ddlgender.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void GetServices()
        {
            try
            {
                DataTable dt = insertRecipe.GetServices();
                DataRow dr = dt.NewRow();
                dr["Service_Name"] = "Please Select An Option";
                dr["Service_Id"] = 0;
                dt.Rows.InsertAt(dr, 0);
                ddlservice.DataSource = dt;
                ddlservice.DataTextField = "Service_Name";
                ddlservice.DataValueField = "Service_Id";
                ddlservice.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void GetProducts()
        {
            try
            {
                DataTable dt = insertRecipe.GetProducts();
                DataRow dr = dt.NewRow();
                dr["Product_Name"] = "Please Select An Option";
                dr["Product_Id"] = 0;
                dt.Rows.InsertAt(dr, 0);
                ddlproduct.DataSource = dt;
                ddlproduct.DataTextField = "Product_Name";
                ddlproduct.DataValueField = "Product_Id";
                ddlproduct.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void InsertServiceRecipe(DataTable dtServiceRecipe)
        {
            int ServiceId;
            int Duration;
            int Gender;
            try
            {
                Duration = int.Parse(txtDuration.Text);
                ServiceId = Convert.ToInt32(ddlservice.SelectedValue);
                Gender = Convert.ToInt32(ddlgender.SelectedValue);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            string DetailName = "";
            string imagePath = "";
            try
            {
                insertRecipe.InsertServiceRecipeMaster(ServiceId, DetailName, Duration, imagePath, Gender, userId, dtServiceRecipe);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void UpdateServiceDetail(DataTable dtServiceRecipe)
        {
            // ===== Validate DataTable =====
            if (dtServiceRecipe == null || dtServiceRecipe.Rows.Count == 0)
            {
                throw new ArgumentException("Service recipe data is empty.");
            }

            // ===== Date & Time =====
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);

            // ===== Input Validation =====
            if (!int.TryParse(txtDuration.Text, out int duration))
            {
                throw new ApplicationException("Invalid Duration value.");
            }

            if (string.IsNullOrWhiteSpace(ddlservice.SelectedValue))
            {
                throw new ApplicationException("Service not selected.");
            }

            if (string.IsNullOrWhiteSpace(ddlgender.SelectedValue))
            {
                throw new ApplicationException("Gender not selected.");
            }

            int serviceId = Convert.ToInt32(ddlservice.SelectedValue);
            int gender = Convert.ToInt32(ddlgender.SelectedValue);

            DateTime modifyDate = userTime;

            // ===== Optional Fields =====
            string detailName = string.Empty;
            string imagePath = string.Empty;

            // ===== Get Deleted Detail IDs =====
            List<int> deletedIds = DeletedDetailIds;

            // ===== DB Update =====
            insertRecipe.UpdateServiceRecipeMaster(
                RecipeId,
                serviceId,
                detailName,
                duration,
                imagePath,
                gender,
                userId,
                modifyDate,
                dtServiceRecipe,
                deletedIds
            );
        }

        public void FillServiceRecipeForm()
        {
            DataTable dt, dt1 = new DataTable();
            int RecipeMasterId = RecipeId;
            dt = insertRecipe.FilterServiceRecipeMaster(RecipeMasterId);
            try
            {
                // Loop through the rows of the DataTable
                foreach (DataRow row in dt.Rows)
                {
                    txtDuration.Text = row["Duration"].ToString();
                    ddlgender.SelectedValue = row["Gender"].ToString();
                    ddlservice.SelectedValue = row["Service_Id"].ToString();
                }
                dt1 = insertRecipe.AdminGetRecipeDetail(RecipeMasterId);
                grdServiceProduct.DataSource = Session["ServiceProductData"] = dt1;
                grdServiceProduct.DataBind();

                ddlservice.Enabled = false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetTable()
        {
            DataTable dtTable = new DataTable();
            dtTable.Columns.Add("RecipeDetail_Id");
            dtTable.Columns.Add("RecipeMaster_Id");
            dtTable.Columns.Add("Service_Id");
            dtTable.Columns.Add("Service_Name");
            dtTable.Columns.Add("Product_Id");
            dtTable.Columns.Add("Product_Name");
            dtTable.Columns.Add("No_of_Usage");
            dtTable.Columns.Add("Steps");
            dtTable.Columns.Add("IsNew");
            return dtTable;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {

            lblserviceErr.Text = string.Empty;
            lblusageerror.Text = string.Empty;
            lblgenderErr.Text = string.Empty;

            if (Page.IsValid)
            {
                if (ddlservice.SelectedValue != "0" && txtNoofUsage.Text != "0" && ddlgender.SelectedValue != "0") 
                {
                    if (ddlservice.SelectedValue != "0")
                    {
                        if (Session["ServiceProductData"] == null)
                        {
                            dtRecipe = GetTable();
                        }
                        else
                        {
                            dtRecipe = (DataTable)Session["ServiceProductData"];
                            if (dtRecipe.Rows.Count > 0)
                            {
                                for (int i = 0; i < dtRecipe.Rows.Count; i++)
                                {
                                    int productid = Convert.ToInt32(dtRecipe.Rows[i]["Product_Id"]);
                                    //added this check because when user add step without product and again add step without product then dtRecipe got a product id with 0 already in it so it shows that Duplicate data not allowed.
                                    if (productid != 0)
                                    {
                                        if (productid == Convert.ToInt32(ddlproduct.SelectedValue))
                                        {
                                            lblmsg.Visible = true;
                                            lblmsg.Text = "Duplicate Data cannot be Added.";
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                        // ✅ RecipeMasterId properly set karein - Edit mode mein RecipeId use karein
                        int recipeMasterId = 0;
                        if (Session["PageMode"] != null && Session["PageMode"].ToString() == "U")
                        {
                            // RecipeId ko ViewState ya Session se get karein agar 0 ho
                            if (RecipeId > 0)
                            {
                                recipeMasterId = RecipeId;
                            }
                            else if (ViewState["RecipeId"] != null)
                            {
                                recipeMasterId = Convert.ToInt32(ViewState["RecipeId"]);
                                RecipeId = recipeMasterId;
                            }
                            else if (Session["RecipeId"] != null && !string.IsNullOrEmpty(Session["RecipeId"].ToString()))
                            {
                                recipeMasterId = Convert.ToInt32(Session["RecipeId"]);
                                RecipeId = recipeMasterId;
                                ViewState["RecipeId"] = recipeMasterId;
                            }
                        }
                        
                        int recipeDetailId = 0;
                        string productName = "";
                        int NoofUsage = 0;
                        lblmsg.Text = string.Empty;
                        if (ddlproduct.SelectedValue != "0" && txtNoofUsage.Text != "")
                        {
                            productName = ddlproduct.SelectedItem.Text;
                            NoofUsage = Convert.ToInt32(txtNoofUsage.Text);
                        }
                        dtRecipe.Rows.Add(recipeDetailId, recipeMasterId, ddlservice.SelectedValue, ddlservice.SelectedItem.Text, ddlproduct.SelectedValue, productName, NoofUsage, txtSteps.Text, 1);
                        grdServiceProduct.DataSource = dtRecipe;
                        grdServiceProduct.DataBind();
                        Session["ServiceProductData"] = dtRecipe;
                        recipeMasterdiv.Visible = true;
                        btnSavediv.Visible = true;
                        ResetDetailFields();
                    }
                }
                else
                {
                    if (ddlservice.SelectedValue == "0")
                    {
                        lblserviceErr.Text = "Please Select a Service";
                    }
                    if (txtNoofUsage.Text == "0")
                    {
                        lblusageerror.Text = "Please Enter Valid No of Usage";
                    }
                    if (ddlgender.SelectedValue == "0")
                    {
                        lblgenderErr.Text = "Please Select a gender";
                    }
                    return;
                }
                    
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblmsg.Visible = false;

            if (!Page.IsValid)
                return;

            if (ddlgender.SelectedValue == "0" || ddlservice.SelectedValue == "0")
                return;

            if (grdServiceProduct.Rows.Count == 0)
                return;

            DataTable serviceTable = Session["ServiceProductData"] as DataTable;

            if (serviceTable == null || serviceTable.Rows.Count == 0)
                return;

            try
            {
                // ===== ADD MODE =====
                if (Session["PageMode"].ToString() == "A")
                {
                    DataView dv = new DataView(serviceTable);
                    dv.RowFilter = "IsNew = 1";   // Only new rows for insert

                    DataTable insertTable = dv.ToTable();

                    if (insertTable.Rows.Count == 0)
                        return;

                    InsertServiceRecipe(insertTable);

                    lblmsg.Visible = true;
                    lblmsg.Text = "Record Saved Successfully";
                }
                // ===== UPDATE MODE =====
                else if (Session["PageMode"].ToString() == "U")
                {
                    // IMPORTANT: NO FILTER HERE
                    UpdateServiceDetail(serviceTable);

                    lblmsg.Visible = true;
                    lblmsg.Text = "Detail Updated Successfully";
                }

                ResetForm();
            }
            catch (Exception ex)
            {
                lblmsg.Visible = true;
                lblmsg.Text = ex.Message; // helpful for debugging
            }
        }

        protected void ddlservice_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlservice.SelectedValue != "0")
            {
                Session.Remove("DetailDataFromDb");
                Session["ServiceProductData"] = null;
                Session["DeletedDetailIds"] = null; // Clear deleted IDs when service changes
                
                int serviceId = Convert.ToInt32(ddlservice.SelectedValue);
                
                // Check if recipe already exists for this service
                DataTable dtMaster = insertRecipe.GetRecipeMasterByServiceId(serviceId);
                
                if (dtMaster.Rows.Count > 0)
                {
                    // Recipe exists - Switch to EDIT MODE
                    int recipeMasterId = Convert.ToInt32(dtMaster.Rows[0]["RecipeMaster_Id"]);
                    
                    // Set Edit mode
                    Session["PageMode"] = "U";
                    Session["RecipeId"] = recipeMasterId;
                    ViewState["RecipeId"] = recipeMasterId;
                    RecipeId = recipeMasterId;
                    lblheading.Text = "Edit Service Detail";
                    
                    // Load master data
                    txtDuration.Text = dtMaster.Rows[0]["Duration"].ToString();
                    ddlgender.SelectedValue = dtMaster.Rows[0]["Gender"].ToString();
                    
                    // Load recipe details using the new method
                    DataTable dtDetails = insertRecipe.GetRecipeDetailByServiceId(serviceId);
                    if (dtDetails.Rows.Count > 0)
                    {
                        grdServiceProduct.DataSource = Session["DetailDataFromDb"] = dtDetails;
                        grdServiceProduct.DataBind();
                        Session["ServiceProductData"] = Session["DetailDataFromDb"];
                        recipeMasterdiv.Visible = true;
                        btnSavediv.Visible = true;
                    }
                    else
                    {
                        grdServiceProduct.DataSource = null;
                        grdServiceProduct.DataBind();
                    }
                    
                    // Disable service dropdown in edit mode
                    ddlservice.Enabled = false;
                    
                    lblmsg.Visible = true;
                    lblmsg.ForeColor = System.Drawing.Color.Blue;
                    lblmsg.Text = "Recipe already exists for this service. You are now in Edit mode.";
                }
                else
                {
                    // No recipe exists - Stay in ADD MODE
                    Session["PageMode"] = "A";
                    Session["RecipeId"] = "";
                    ViewState["RecipeId"] = null;
                    lblheading.Text = "Add Service Detail";
                    txtDuration.Text = "";
                    ddlgender.SelectedValue = "0";
                    
                    grdServiceProduct.DataSource = null;
                    grdServiceProduct.DataBind();
                    
                    ddlservice.Enabled = true;
                    lblmsg.Text = "";
                    lblmsg.Visible = false;
                }
            }
            else
            {
                // No service selected - Reset form
                Session["PageMode"] = "A";
                Session["RecipeId"] = "";
                lblheading.Text = "Add Service Detail";
                grdServiceProduct.DataSource = null;
                grdServiceProduct.DataBind();
                Session["DeletedDetailIds"] = null;
                ddlservice.Enabled = true;
                lblmsg.Text = "";
                lblmsg.Visible = false;
            }
        }
        protected void dtValidatorService_ServerValidate(object source, ServerValidateEventArgs args)
        {
            int serviceid = Convert.ToInt32(ddlservice.SelectedValue);
            int productid = Convert.ToInt32(ddlproduct.SelectedValue);
            DataTable dt = insertRecipe.FilterServiceProduct(0, serviceid, productid);
            if (dt.Rows.Count > 0)
            {
                dtValidatorService.IsValid = false;
                dtValidatorService.ErrorMessage = "Service and Product Mapping Already Exist";
                dtValidatorService.Display = ValidatorDisplay.Dynamic;
                args.IsValid = false;
            }
            else
            {
                args.IsValid = true;
            }
        }
        protected void grdServiceProduct_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int rowIndex = e.RowIndex;

                DataTable dt = (DataTable)Session["ServiceProductData"];
                
                // Get the RecipeDetail_Id before deleting the row
                int recipeDetailId = 0;
                if (dt.Rows[rowIndex]["RecipeDetail_Id"] != DBNull.Value)
                {
                    recipeDetailId = Convert.ToInt32(dt.Rows[rowIndex]["RecipeDetail_Id"]);
                }
                
                // If this row was from database (has valid RecipeDetail_Id), track it for deletion
                if (recipeDetailId > 0)
                {
                    List<int> deletedIds = DeletedDetailIds;
                    if (!deletedIds.Contains(recipeDetailId))
                    {
                        deletedIds.Add(recipeDetailId);
                        DeletedDetailIds = deletedIds;
                    }
                }
                
                dt.Rows[rowIndex].Delete();
                dt.AcceptChanges();
                grdServiceProduct.DataSource = dt;
                grdServiceProduct.DataBind();
                Session["ServiceProductData"] = dt;
                lblmsg.Visible = false;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void ResetForm()
        {
            txtDuration.Text = "";
            txtNoofUsage.Text = "";
            txtSteps.Text = "";
            ddlgender.SelectedValue = "0";
            ddlproduct.SelectedValue = "0";
            ddlservice.SelectedValue = "0";
            Session["PageMode"] = "A";
            Session["ServiceProductData"] = null;
            Session["DetailDataFromDb"] = null;
            Session["RecipeId"] = "";
            ViewState["RecipeId"] = null;
            Session["DeletedDetailIds"] = null; // Clear deleted IDs on reset
            ddlservice.Enabled = true;
            lblheading.Text = "Add Service Detail";
            
            // Clear GridView
            grdServiceProduct.DataSource = null;
            grdServiceProduct.DataBind();
            
            // Hide grid and save button divs
            recipeMasterdiv.Visible = false;
            btnSavediv.Visible = false;
            
            // Clear message
            lblmsg.Text = "";
            lblmsg.Visible = false;
        }
        public void ResetDetailFields()
        {
            ddlproduct.SelectedValue = "0";
            txtNoofUsage.Text = "";
            txtNoofUsage.ReadOnly= true;
            txtSteps.Text = "";
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtDuration.Text = "";
            txtNoofUsage.Text = "";
            txtSteps.Text = "";
            ddlgender.SelectedValue = "0";
            ddlproduct.SelectedValue = "0";
            ddlservice.SelectedValue = "0";
            grdServiceProduct.DataSource = null;
            grdServiceProduct.DataBind();
            Session["PageMode"] = "A";
            Session["ServiceProductData"] = null;
            Session["DetailDataFromDb"] = null;
            Session["RecipeId"] = "";
            ViewState["RecipeId"] = null;
            Session["DeletedDetailIds"] = null; // Clear deleted IDs on clear
            ddlservice.Enabled = true;
            lblmsg.Text = string.Empty;
            lblmsg.Visible = false;
            lblheading.Text = "Add Service Detail";
            
            // Hide grid and save button divs
            recipeMasterdiv.Visible = false;
            btnSavediv.Visible = false;
        }

        protected void btnList_Click(object sender, EventArgs e)
        {
            ViewState["RecipeId"] = "";
            Session["RecipeId"] = "";
            Response.Redirect("ServiceDetailViewForm.aspx");
        }

        protected void dtValidatorAddDetail_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (grdServiceProduct.Rows.Count == 0)
            {
                dtValidatorAddDetail.IsValid = false;
                dtValidatorAddDetail.ErrorMessage = "Please Add Details";
                dtValidatorAddDetail.Display = ValidatorDisplay.Dynamic;
                args.IsValid = false;
            }
            else
            {
                args.IsValid = true;
            }
        }

        protected void ddlproduct_SelectedIndexChanged(object sender, EventArgs e)
        {

            int ProductId = Convert.ToInt32(ddlproduct.SelectedValue);
            if (ProductId != 0)
            {
                txtNoofUsage.ReadOnly = false;
                txtNoofUsage.Text = string.Empty;
            }
            else
            {
                txtNoofUsage.ReadOnly = true;
                txtNoofUsage.Text = string.Empty;
            }
        }

    }
}