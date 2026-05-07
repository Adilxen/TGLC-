using DataAccessLayer;
using MiddleLayer;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebGrease.Css.Ast;
using static Salon_Portal.Common.Cls_Common;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace Salon_Portal
{
    public partial class AddProductSale : System.Web.UI.Page
    {
        AppointmentAddBL appointAddbl = new AppointmentAddBL();
        ProductSaleAddBL salAddbl = new ProductSaleAddBL();
        AddServiceSaleBL servicesalebl = new AddServiceSaleBL();
        IssuanceAddBL issueaddbl = new IssuanceAddBL();
        private int userId;
        private string BranchId;
        char PageMode;
        private int ProdId;
        private int CustId;
        DataTable dtProducts;
        protected void Page_Load(object sender, EventArgs e)
        {
            PageMode = Convert.ToChar(Session["PageMode"]);
            if (!Page.IsPostBack)
            {
                // TimeZoneInfo pstTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time");
                //TimeZoneInfo pktTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time");
                //DateTime currentTimePST = TimeZoneInfo.ConvertTime(DateTime.Now, pstTimeZone);
                //DateTime minDatePKT = currentTimePST.AddHours(12).AddDays(-1); // Add 5 hours for PKT
                //DateTime maxDatePKT = currentTimePST.AddHours(12);
                if (PageMode != 'U')
                {
                    DateTime serverTime = DateTime.Now;
                    DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);

                    dtSaleDate.Attributes["min"] = userTime.AddDays(-1).ToString("yyyy-MM-dd");
                    dtSaleDate.Attributes["max"] = userTime.ToString("yyyy-MM-dd");
                    dtSaleDate.Text = userTime.ToString("yyyy-MM-dd");
                }
                else
                {
                    DataTable dt = salAddbl.GetMasterDataForEdit(Convert.ToInt32(Session["ProductSaleid"].ToString()));
                    DateTime saleDate = Convert.ToDateTime(dt.Rows[0]["Sale_Date"]);
                    DateTime userSaleDate = TimeZoneHelper.ConvertToUserTimeZone(saleDate);
                    dtSaleDate.Attributes["min"] = userSaleDate.AddDays(-1).ToString("yyyy-MM-dd");
                    dtSaleDate.Attributes["max"] = userSaleDate.ToString("yyyy-MM-dd");
                    //dtSaleDate.Text = Convert.ToDateTime(dt.Rows[0]["Appointment_Date"]).ToString("yyyy-MM-dd");
                }
                GetBranch();
                GetPaymentMethod();
                GetCustomerSource(); // Load Customer Source dropdown
            }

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
            if (!Page.IsPostBack)
            {
                GetCustomerLookup();
                //GetProductsLookup();

                if (PageMode != 'U')
                {
                    GetProductsLookup(0);
                }
                else
                {
                    lblheading.Text = "Edit Product Sale";
                    GetProductsLookup(Convert.ToInt32(Session["ProductSaleid"].ToString()));
                    GetMasterDataForEdit();
                    GetDetailDataForEdit();
                }
            }
        }
        public void GetBranch()
        {
            try
            {
                DataTable dt = appointAddbl.GetBranch();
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
        
        /// <summary>
        /// Loads Customer Source dropdown from Customer_Source_Master table.
        /// If existingSourceId is provided, includes that source even if inactive.
        /// </summary>
        public void GetCustomerSource(int? existingSourceId = null)
        {
            try
            {
                CommonDAL commonDal = new CommonDAL();
                DataTable dt = commonDal.GetCustomerSource(existingSourceId);
                ddlCustomerSource.DataSource = dt;
                ddlCustomerSource.DataTextField = "Source_Name";
                ddlCustomerSource.DataValueField = "Source_Id";
                ddlCustomerSource.DataBind();
                ddlCustomerSource.Items.Insert(0, new ListItem("Please Select", "0"));
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void GetCustomerLookup()
        {
            DataTable dt = appointAddbl.AdminGetCustomers(Convert.ToInt32(ddlbranch.SelectedValue));
            if (dt != null && dt.Rows.Count > 0)
            {
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
            }
            else
            {
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (drpsearchby.SelectedValue == "0")
            {
                dt = appointAddbl.FilterCustomer("", "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(10));
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
            }
            if (drpsearchby.SelectedValue == "1")
            {
                dt = appointAddbl.FilterCustomer(txtSearch.Text, "", "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
            }
            else if (drpsearchby.SelectedValue == "2")
            {
                dt = appointAddbl.FilterCustomer("", txtSearch.Text, "", "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
            }
            else if (drpsearchby.SelectedValue == "3")
            {
                dt = appointAddbl.FilterCustomer("", "", txtSearch.Text, "", Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
            }
            else if (drpsearchby.SelectedValue == "4")
            {
                dt = appointAddbl.FilterCustomer("", "", "", txtSearch.Text, Convert.ToInt32(BranchId), Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
            }
            if (grdCustomer.Rows.Count == 0)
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
            GetCustomerLookup();
            drpsearchby.SelectedIndex = 0;
        }
        protected void chkSelect_CheckedChanged(object sender, EventArgs e)
        {
            lblPhoneMsg.Text = string.Empty;
            lblCustomerSourceError.Text = string.Empty;
            lblCustomerSourceError.Visible = false;
            RadioButton chkSelect = (RadioButton)sender;
            GridViewRow row = (GridViewRow)chkSelect.NamingContainer;
            Label lblCustName = (Label)row.FindControl("lblCustName");
            Label lblCustPhoneNo = (Label)row.FindControl("lblCustPhoneNo");
            HiddenField hdnCustomerId = (HiddenField)row.FindControl("hdnCustomerId");
            Session["hdnCustomerId"] = Convert.ToInt32(hdnCustomerId.Value);
            if (chkSelect.Checked)
            {

                txtCustomerName.Text = lblCustName.Text;
                txtPhone.Text = lblCustPhoneNo.Text;

                // Uncheck all other RadioButtons in the GridView
                foreach (GridViewRow gridViewRow in grdCustomer.Rows)
                {
                    if (gridViewRow != row)
                    {
                        RadioButton otherCheckbox = (RadioButton)gridViewRow.FindControl("chkSelect");
                        otherCheckbox.Checked = false;
                    }
                }
                
                // Handle Customer Source for selected customer from lookup
                CommonDAL commonDal = new CommonDAL();
                DataTable dtCust = commonDal.GetCustomerById(Convert.ToInt32(hdnCustomerId.Value));
                if (dtCust != null && dtCust.Rows.Count > 0)
                {
                    if (dtCust.Rows[0]["Customer_Source_Id"] != DBNull.Value)
                    {
                        // Customer has source - Auto-fill and DISABLE
                        int sourceId = Convert.ToInt32(dtCust.Rows[0]["Customer_Source_Id"]);
                        GetCustomerSource(sourceId);
                        ddlCustomerSource.SelectedValue = sourceId.ToString();
                        ddlCustomerSource.Enabled = false;
                    }
                    else
                    {
                        // Customer has NULL source - ENABLE dropdown (optional selection)
                        GetCustomerSource();
                        ddlCustomerSource.SelectedValue = "0";
                        ddlCustomerSource.Enabled = true;
                    }
                }
            }
            txtCustomerName.Enabled = false;
            txtPhone.Enabled = false;
        }

        protected void txtPhone_TextChanged(object sender, EventArgs e)
        {
            //here will be added the condition to check registered customers
            lblCustomerNameMsg.Text = string.Empty;
            lblPhoneMsg.Text = string.Empty;
            lblCustomerSourceError.Text = string.Empty;
            lblCustomerSourceError.Visible = false;
            string regexPattern = @"^\+92\d{10}$";
            string mobilenumber = txtPhone.Text;
            if (Regex.IsMatch(mobilenumber, regexPattern))
            {
                DataTable dt = servicesalebl.GetCustomer(txtPhone.Text);
                if (dt.Rows.Count > 0)
                {
                    txtCustomerName.Text = dt.Rows[0]["Customer_Name"].ToString();
                    txtCustomerName.Enabled = false;
                    
                    // Handle Customer Source for existing customer
                    if (dt.Rows[0]["Customer_Source_Id"] != DBNull.Value)
                    {
                        // Customer has source - Auto-fill and DISABLE
                        int sourceId = Convert.ToInt32(dt.Rows[0]["Customer_Source_Id"]);
                        GetCustomerSource(sourceId); // Include existing source even if inactive
                        ddlCustomerSource.SelectedValue = sourceId.ToString();
                        ddlCustomerSource.Enabled = false;
                    }
                    else
                    {
                        // Customer has NULL source - ENABLE dropdown (optional selection)
                        GetCustomerSource();
                        ddlCustomerSource.SelectedValue = "0";
                        ddlCustomerSource.Enabled = true;
                    }
                }
                else
                {
                    //if the phoneNo entered is not available in database - New Customer
                    txtCustomerName.Text = string.Empty;
                    lblPhoneMsg.Text = "This Phone No is not Registered";
                    txtCustomerName.Enabled = true;
                    
                    // New customer - Enable dropdown (required selection)
                    GetCustomerSource();
                    ddlCustomerSource.SelectedValue = "0";
                    ddlCustomerSource.Enabled = true;
                }
            }
            else
            {
                txtCustomerName.Text = string.Empty;
                lblPhoneMsg.Text = "Please Insert Mobile No as +92xxxxxxxxxx";
                return;
            }
        }

        public void GetProductsLookup(int SaleMasterId)
        {
            DataTable dt = salAddbl.AdminGetProductsLookup(SaleMasterId);
            if (dt != null && dt.Rows.Count > 0)
            {
                grdProd.DataSource = dt;
                grdProd.DataBind();
            }
            else
            {
                grdProd.DataSource = dt;
                grdProd.DataBind();
                lblNoRecProduct.Visible = true;
                lblNoRecProduct.Text = "Sorry! No Records Found";
            }
        }

        protected void btnSearchProduct_Click(object sender, EventArgs e)
        {
            int SaleMasterId;
            if (PageMode != 'U')
            {
                SaleMasterId = 0;
            }
            else
            {
                if(Session["ProductSaleid"] != null)
                {
                    SaleMasterId = Convert.ToInt32(Session["ProductSaleid"].ToString());
                }
                else
                {
                    SaleMasterId = 0;
                }
            }
            DataTable dt = new DataTable();
            if (drpSearchByProd.SelectedValue == "0")
            {
                dt = salAddbl.ProductLookupSearch("", "", "", "", Convert.ToInt32(1), Convert.ToInt32(99999999), SaleMasterId);
                grdProd.DataSource = dt;
                grdProd.DataBind();
            }
            if (drpSearchByProd.SelectedValue == "1")
            {
                dt = salAddbl.ProductLookupSearch(txtSearchProduct.Text, "", "", "", Convert.ToInt32(1), Convert.ToInt32(99999999), SaleMasterId);
                grdProd.DataSource = dt;
                grdProd.DataBind();
            }
            else if (drpSearchByProd.SelectedValue == "2")
            {
                dt = salAddbl.ProductLookupSearch("", txtSearchProduct.Text, "", "", Convert.ToInt32(1), Convert.ToInt32(99999999), SaleMasterId);
                grdProd.DataSource = dt;
                grdProd.DataBind();
            }
            else if (drpSearchByProd.SelectedValue == "3")
            {
                dt = salAddbl.ProductLookupSearch("", "", txtSearchProduct.Text, "", Convert.ToInt32(1), Convert.ToInt32(99999999), SaleMasterId);
                grdProd.DataSource = dt;
                grdProd.DataBind();
            }
            if (grdCustomer.Rows.Count == 0)
            {

                lblNoRecProduct.Visible = true;
                lblNoRecProduct.Text = "Sorry! No Records Found";
            }
            else
            {
                lblNoRecProduct.Visible = false;
            }
        }

        protected void btnResetProduct_Click(object sender, EventArgs e)
        {
            txtSearchProduct.Text = "";
            lblNoRecProduct.Visible = false;
            int SaleMasterId;
            if (PageMode != 'U')
            {
                SaleMasterId = 0;
            }
            else
            {
                if (Session["ProductSaleid"] != null)
                {
                    SaleMasterId = Convert.ToInt32(Session["ProductSaleid"].ToString());
                }
                else
                {
                    SaleMasterId = 0;
                }
            }
            GetProductsLookup(SaleMasterId);
            drpSearchByProd.SelectedIndex = 0;
        }

        protected void chkSelectProduct_CheckedChanged(object sender, EventArgs e)
        {
            lblQtyMsg.Text = string.Empty;
            txtQty.Text = string.Empty;
            lblProductMsg.Text = string.Empty;
            RadioButton chkSelectProduct = (RadioButton)sender;
            GridViewRow row = (GridViewRow)chkSelectProduct.NamingContainer;
            Label lblProductName = (Label)row.FindControl("lblProductName");
            Label lblSalePrice = (Label)row.FindControl("lblSalePrice");
            HiddenField hdnProductId = (HiddenField)row.FindControl("hdnProductId");
            int SaleMasterId;
            if (PageMode != 'U')
            {
                SaleMasterId = 0;
            }
            else
            {
                if (Session["ProductSaleid"] != null)
                {
                    SaleMasterId = Convert.ToInt32(Session["ProductSaleid"].ToString());
                }
                else
                {
                    SaleMasterId = 0;
                }
            }
            DataTable dt = salAddbl.AdminGetProductsLookup(SaleMasterId);
            DataRow dr = dt.NewRow();
            dr["Product_Name"] = "Please Select Products";
            dr["Product_Id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            ddlProduct.DataSource = dt;
            ddlProduct.DataTextField = "Product_Name";
            ddlProduct.DataValueField = "Product_Id";
            ddlProduct.DataBind();
            if (chkSelectProduct.Checked)
            {
                ddlProduct.SelectedValue = hdnProductId.Value;
                txtProdPrice.Text = lblSalePrice.Text;


                // Uncheck all other RadioButtons in the GridView
                foreach (GridViewRow gridViewRow in grdProd.Rows)
                {
                    if (gridViewRow != row)
                    {
                        RadioButton otherCheckbox = (RadioButton)gridViewRow.FindControl("chkSelectProduct");
                        otherCheckbox.Checked = false;
                    }
                }
            }            
        }   

        
        public void GetPaymentMethod()
        {
            DataTable dt = servicesalebl.GetPaymentMethod();
            ddlPaymentMethod.DataSource = dt;
            ddlPaymentMethod.DataTextField = "PaymentMethod_Name";
            ddlPaymentMethod.DataValueField = "PaymentMethod_Id";
            ddlPaymentMethod.DataBind();
        }
        protected void ddlPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlPaymentMethod.SelectedValue == "2")
            {
                divreferenceNobank.Visible = true;
                divpaymentboth.Visible = false;
            }
            else if (ddlPaymentMethod.SelectedValue == "3")
            {
                divreferenceNobank.Visible = true;
                divpaymentboth.Visible = true;
            }
            else
            {
                divreferenceNobank.Visible = false;
                divpaymentboth.Visible = false;
            }
        }

        DataTable GetTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("Product_Id");
            table.Columns.Add("Product_Name");
            table.Columns.Add("Qty");
            table.Columns.Add("Price");
            table.Columns.Add("Total_Amount");
            table.Columns.Add("IsNew");
            return table;
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            lblCustomerNameMsg.Text = string.Empty;
            lblPhoneMsg.Text = string.Empty;
            lbldtSaleDateMsg.Text = string.Empty;
            lblQtyMsg.Text = string.Empty;
            lblProdPriceMsg.Text = string.Empty;
            lblerror.Text = string.Empty;
            lblBranchErrMsg.Text = string.Empty;

            string regexPattern = @"^\+92\d{10}$";
            string mobilenumber = txtPhone.Text;
            if (Regex.IsMatch(mobilenumber, regexPattern))
            {
                if (txtCustomerName.Text != "" && ddlProduct.SelectedValue != "" && dtSaleDate.Text != "" && txtQty.Text != "" && txtQty.Text != "0" && ddlbranch.SelectedValue != "0")
                {
                    DataTable dtprod = salAddbl.GetProductStock(Convert.ToInt32(ddlProduct.SelectedValue), Convert.ToInt32(ddlbranch.SelectedValue));
                    if(dtprod != null &&  dtprod.Rows.Count > 0)
                    {
                        decimal Balance = Convert.ToDecimal(dtprod.Rows[0]["Bal"].ToString());
                        decimal Qty = Convert.ToDecimal(txtQty.Text);
                        if(Qty > Balance)
                        {
                            if(Balance < 1) //Checking this condition if user select a product whose balance is 0 or less than 1 like 0.96 then the message should be Out of stock
                            {
                                lblQtyMsg.Text = "Product Out of Stock";
                            }
                            else 
                            {
                                lblQtyMsg.Text = "Please Insert Quantity Equal or Less Than Stock";
                            }                            
                            return;
                        }
                    }
                    else
                    {
                        lblmsg.Text = "";
                        lblerror.Text = "Product Out of Stock";
                        return;
                    }
                    //==========
                    if (Session["dtinsertProdSale"] == null)
                    {
                        dtProducts = GetTable();
                    }
                    else
                    {
                        dtProducts = (DataTable)Session["dtinsertProdSale"];
                        if (dtProducts.Rows.Count > 0)
                        {
                            for (int i = 0; i < dtProducts.Rows.Count; i++)
                            {
                                string serviceid = dtProducts.Rows[i]["Product_Id"].ToString();
                                if (serviceid == ddlProduct.SelectedValue)
                                {
                                    lblerror.Text = "Duplicate Data Cannot be Added";
                                    return;
                                }
                            }
                        }
                    }
                    int result = Convert.ToInt32(Convert.ToDecimal(txtProdPrice.Text) * Convert.ToInt32(txtQty.Text));
                    divgrdSale.Visible = true;
                    int prodprice = Convert.ToInt32(Convert.ToDecimal(txtProdPrice.Text));
                    dtProducts.Rows.Add(ddlProduct.SelectedValue, ddlProduct.SelectedItem, txtQty.Text, prodprice, result, 1);
                    grdSale.DataSource = dtProducts;
                    grdSale.DataBind();
                    decimal totalAmount = dtProducts.AsEnumerable()
                     .Sum(row => Convert.ToDecimal(row["Total_Amount"]));
                    txtTotalAmount.Text = totalAmount.ToString();
                    txtcostprod.Text = string.Empty;
                    //GetProductCost(dtProducts);
                    Session["dtinsertProdSale"] = dtProducts;
                    txtQty.Text = string.Empty;
                    txtCustomerName.Enabled = false;
                    txtPhone.Enabled = false;
                    txtProdPrice.Text = string.Empty;
                    ddlProduct.Items.Clear();
                    ddlProduct.DataSource = null; 
                    ddlProduct.DataBind();
                    dtSaleDate.Enabled = false;
                    masteramountsdiv.Visible = true;
                }
                else
                {
                    if (txtCustomerName.Text == "")
                    {
                        lblCustomerNameMsg.Text = "Please Enter Customer Name";
                    }
                    if (ddlProduct.SelectedValue == "")
                    {
                        lblProductMsg.Text = "Please Select Product";
                    }
                    if (dtSaleDate.Text == "")
                    {
                        lbldtSaleDateMsg.Text = "Please Select Sale Date";
                    }
                    if (txtQty.Text == "")
                    {
                        lblQtyMsg.Text = "Please Enter Quantity";
                    }
                    else if (txtQty.Text == "0")
                    {
                        lblQtyMsg.Text = "Please Insert Quantity Greater Than 0";
                    }
                    if (ddlbranch.SelectedValue == "0")
                    {
                        lblBranchErrMsg.Text = "Please Select Branch";
                    }
                    return;
                }
            }
            else
            {
                lblPhoneMsg.Visible = true;
                lblPhoneMsg.Text = "Please Insert Mobile No as +92xxxxxxxxxx";
                return;
            }
        }

        protected void grdSale_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int rowindex = e.RowIndex;
                DataTable dt = (DataTable)Session["dtinsertProdSale"];
                dt.Rows[rowindex].Delete();
                dt.AcceptChanges();
                grdSale.DataSource = dt;
                Session["dtinsertProdSale"] = dt;
                grdSale.DataBind();
                decimal totalAmount = dt.AsEnumerable()
       .Sum(row => Convert.ToDecimal(row["Total_Amount"]));
                txtTotalAmount.Text = totalAmount.ToString();

                //adding product cost functionality    -- -- Commented this on 05/09/23 evening bcz now we are directly validating Total amount
                //txtcostprod.Text = string.Empty;
                //GetProductCost(dt);
                //if (txtcostprod.Text != "")
                //{
                //    if (txtcostprod.Text == "0")
                //    {
                //        divTotalCost.Visible = false;
                //    }
                //    else
                //    {
                //        divTotalCost.Visible = true;
                //    }
                //}
                if (dt.Rows.Count == 0)
                {
                    divgrdSale.Visible = false;
                    dtSaleDate.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public string GetCustomerCode()
        {
            string currentCode = servicesalebl.GetCustomerCode();
            int currentcodeno = int.Parse(currentCode) + 1;
            string newCustomercode = currentcodeno.ToString("000000");
            return newCustomercode;
        }
        public void reset()
        {
            
            txtCustomerName.Text = string.Empty;
            txtPhone.Text = string.Empty;
            //dtSaleDate.Text = string.Empty;
            txtQty.Text = string.Empty;
            txtProdPrice.Text = string.Empty;
            txtRecAmount.Text = string.Empty;
            txtTotalAmount.Text = string.Empty;
            txtCash.Text = string.Empty;
            txtBank.Text = string.Empty;
            txtbankref.Text = string.Empty;
            
            ddlProduct.Items.Clear();
            ddlProduct.DataSource = null;
            ddlProduct.DataBind();
            txtCustomerName.Enabled = true;
            txtPhone.Enabled = true;

            lblCustomerNameMsg.Text = string.Empty;
            lblPhoneMsg.Text = string.Empty;
            lblProdPriceMsg.Text = string.Empty;
            lblQtyMsg.Text = string.Empty;
            lblProductMsg.Text = string.Empty;
            lblTotalAmtMsg.Text = string.Empty;
            lblBranchErrMsg.Text = string.Empty;
            lblbankrefmsg.Text = string.Empty;
            lblcashmsg.Text = string.Empty;
            lblbankmsg.Text = string.Empty;
            lbldtSaleDateMsg.Text = string.Empty;
            lblPaymentMethodMessage.Text = string.Empty;
            lblRecAmountMessage.Text = string.Empty;
            lblmsg.Text = string.Empty;
            lblerror.Text = string.Empty;
            
            // Reset Customer Source dropdown
            GetCustomerSource();
            ddlCustomerSource.SelectedValue = "0";
            ddlCustomerSource.Enabled = true;
            lblCustomerSourceError.Text = string.Empty;
            lblCustomerSourceError.Visible = false;

            ddlPaymentMethod.Enabled = true;
           
            btnAdd.Enabled = true;
            btnSave.Enabled = true;
            dtSaleDate.Enabled = true;
            grdSale.DataSource = null;
            grdSale.DataBind();
            Session.Remove("dtinsertProdSale");
            Session.Remove("PageMode");
            PageMode = ' ';
            if (PageMode != 'U')
            {
                lblheading.Text = "Add Product Sale";
            }
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblmsg.Text = string.Empty;
            lblRecAmountMessage.Text =string.Empty;
            lblbankrefmsg.Text = string.Empty;
            lblcashmsg.Text = string.Empty;
            lblbankmsg.Text = string.Empty;
            lblerror.Text = string.Empty;
            lblPhoneMsg.Text = string.Empty;
            lblCustomerNameMsg.Text = string.Empty;
            lblPhoneMsg.Text = string.Empty;
            lbldtSaleDateMsg.Text = string.Empty;
            lblQtyMsg.Text = string.Empty;
            lblProdPriceMsg.Text = string.Empty;
            lblCustomerSourceError.Text = string.Empty;
            lblCustomerSourceError.Visible = false;
            
            if (PageMode != 'U')
            {
                
                string regexPattern = @"^\+92\d{10}$";
                string mobilenumber = txtPhone.Text;
                if (Regex.IsMatch(mobilenumber, regexPattern))//checking regex here also bcz i do not disabled field after Add
                {
                    if (grdSale.Rows.Count > 0)
                    {
                        if (txtCustomerName.Text != "" && dtSaleDate.Text != "" && txtRecAmount.Text != "" && int.TryParse(txtRecAmount.Text, out int num) && num >= 1 && ddlbranch.SelectedValue != "0" && dtSaleDate.Text != "" && txtPhone.Text != "" )
                        {
                            if (/*txtcostprod.Text != ""*/ txtTotalAmount.Text != "")
                            {
                                decimal receiveamount = decimal.Parse(txtRecAmount.Text);
                                //decimal costamount = decimal.Parse(txtcostprod.Text);
                                decimal costamount = decimal.Parse(txtTotalAmount.Text);
                                if (costamount > receiveamount)
                                {
                                    lblmsg.Text = "Received Amount should be greater than or equal to Total Amount";
                                    return;
                                }
                            }

                            // Get Customer Source ID for new customer validation
                            int customerSourceId = 0;
                            DataTable dtCheckCustomer = servicesalebl.GetCustomer(txtPhone.Text);
                            bool isNewCustomer = (dtCheckCustomer == null || dtCheckCustomer.Rows.Count == 0);
                            
                            if (isNewCustomer)
                            {
                                // New customer - Source is REQUIRED
                                if (ddlCustomerSource.SelectedValue == "0" || string.IsNullOrEmpty(ddlCustomerSource.SelectedValue))
                                {
                                    lblCustomerSourceError.Text = "Customer Source is required.";
                                    lblCustomerSourceError.Visible = true;
                                    return;
                                }
                                customerSourceId = Convert.ToInt32(ddlCustomerSource.SelectedValue);
                            }
                            else
                            {
                                // Existing customer - check if source update needed (NULL source case)
                                if (dtCheckCustomer.Rows[0]["Customer_Source_Id"] == DBNull.Value)
                                {
                                    // Existing customer with NULL source - optional update
                                    if (ddlCustomerSource.Enabled && ddlCustomerSource.SelectedValue != "0" && !string.IsNullOrEmpty(ddlCustomerSource.SelectedValue))
                                    {
                                        int selectedSourceId = Convert.ToInt32(ddlCustomerSource.SelectedValue);
                                        int existingCustId = Convert.ToInt32(dtCheckCustomer.Rows[0]["Customer_Id"]);
                                        salAddbl.UpdateCustomerSource(existingCustId, selectedSourceId, userId);
                                    }
                                }
                            }

                            DataTable dtInsertSale = new DataTable();
                            dtInsertSale = (DataTable)Session["dtinsertProdSale"];
                            DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                            if (ddlPaymentMethod.SelectedValue == "1")
                            {
                                DataTable dt = servicesalebl.CheckCashSaleAccount("Cash");

                                if (dt.Rows.Count > 0)
                                {
                                    

                                    DataTable dtc = servicesalebl.GetCustomer(txtPhone.Text);
                                    if (dtc.Rows.Count > 0)
                                    {
                                        CustId = Convert.ToInt32(dtc.Rows[0]["Customer_Id"].ToString());
                                        string CustomerName = Convert.ToString(dtc.Rows[0]["Customer_Name"].ToString());

                                        salAddbl.SaveSaleMaster(CustId, CustomerName, "", txtPhone.Text, selectedDate, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", decimal.Parse(txtRecAmount.Text), 0, "", Convert.ToDecimal(txtTotalAmount.Text), Convert.ToInt32(txtRecAmount.Text), Convert.ToInt32(ddlbranch.SelectedValue), userId, dtInsertSale, 0);
                                    }
                                    else
                                    {
                                        string CustomerCode = GetCustomerCode();
                                        salAddbl.SaveSaleMaster(CustId, txtCustomerName.Text, CustomerCode, txtPhone.Text, selectedDate, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", decimal.Parse(txtRecAmount.Text), 0, "", Convert.ToDecimal(txtTotalAmount.Text), Convert.ToInt32(txtRecAmount.Text), Convert.ToInt32(ddlbranch.SelectedValue), userId, dtInsertSale, customerSourceId);
                                    }
                                    //lblmsg.Text = "Record Saved Successfully";
                                    //Session.Remove("dtinsertProdSale");
                                    //Session.Remove("PageMode");
                                    //lblRecAmountMessage.Text = string.Empty;
                                    //lbldtSaleDateMsg.Text = string.Empty;
                                    //btnSave.Enabled = false;
                                    //btnAdd.Enabled = false;
                                    //// Disable the buttons in the GridView
                                    //foreach (GridViewRow row in grdSale.Rows)
                                    //{
                                    //    LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                    //    if (lnkDelete != null)
                                    //    {
                                    //        lnkDelete.Enabled = false;
                                    //        lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                    //    }
                                    //}
                                }
                                else
                                {
                                    lblmsg.Text = "Please Create Cash Subsidiary Account";
                                    return;
                                }

                            }
                            else if (ddlPaymentMethod.SelectedValue == "2" && txtbankref.Text != "")
                            {
                                DataTable dt = servicesalebl.CheckCashSaleAccount("Bank");

                                if (dt.Rows.Count > 0)
                                {

                                    DataTable dtc = servicesalebl.GetCustomer(txtPhone.Text);
                                    if (dtc.Rows.Count > 0)
                                    {
                                        CustId = Convert.ToInt32(dtc.Rows[0]["Customer_Id"].ToString());
                                        string CustomerName = Convert.ToString(dtc.Rows[0]["Customer_Name"].ToString());

                                        salAddbl.SaveSaleMaster(CustId, CustomerName, "", txtPhone.Text, selectedDate, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, decimal.Parse(txtRecAmount.Text), "", Convert.ToDecimal(txtTotalAmount.Text), Convert.ToInt32(txtRecAmount.Text), Convert.ToInt32(ddlbranch.SelectedValue), userId, dtInsertSale, 0);
                                    }
                                    else
                                    {
                                        string CustomerCode = GetCustomerCode();
                                        salAddbl.SaveSaleMaster(CustId, txtCustomerName.Text, CustomerCode, txtPhone.Text, selectedDate, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, decimal.Parse(txtRecAmount.Text), "", Convert.ToDecimal(txtTotalAmount.Text), Convert.ToInt32(txtRecAmount.Text), Convert.ToInt32(ddlbranch.SelectedValue), userId, dtInsertSale, customerSourceId);
                                    }
                                    //lblmsg.Text = "Record Saved Successfully";
                                    //Session.Remove("dtinsertProdSale");
                                    //Session.Remove("PageMode");
                                    //lblRecAmountMessage.Text = string.Empty;
                                    //lbldtSaleDateMsg.Text = string.Empty;
                                    //btnSave.Enabled = false;
                                    //btnAdd.Enabled = false;
                                    //// Disable the buttons in the GridView
                                    //foreach (GridViewRow row in grdSale.Rows)
                                    //{
                                    //    LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                    //    if (lnkDelete != null)
                                    //    {
                                    //        lnkDelete.Enabled = false;
                                    //        lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                    //    }
                                    //}
                                }
                                else
                                {
                                    lblmsg.Text = "Please Create Bank Subsidiary Account";
                                    return;
                                }
                            }
                            else if (ddlPaymentMethod.SelectedValue == "3" && txtbankref.Text != "" && txtCash.Text != "" && txtBank.Text != "")
                            {
                                decimal bank, cash, receive;
                                bank = decimal.Parse(txtBank.Text);
                                cash = decimal.Parse(txtCash.Text);
                                receive = decimal.Parse(txtRecAmount.Text);
                                if ((bank + cash) == receive)
                                {

                                    DataTable dt = servicesalebl.CheckCashSaleAccount("Cash");
                                    DataTable dt2 = servicesalebl.CheckCashSaleAccount("Bank");

                                    if (dt.Rows.Count > 0 && dt2.Rows.Count > 0)
                                    {
                                        DataTable dtc = servicesalebl.GetCustomer(txtPhone.Text);
                                        if (dtc.Rows.Count > 0)
                                        {
                                            CustId = Convert.ToInt32(dtc.Rows[0]["Customer_Id"].ToString());
                                            string CustomerName = Convert.ToString(dtc.Rows[0]["Customer_Name"].ToString());

                                            salAddbl.SaveSaleMaster(CustId, CustomerName, "", txtPhone.Text, selectedDate, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtCash.Text), decimal.Parse(txtBank.Text), dt2.Rows[0]["Account_No"].ToString(), Convert.ToDecimal(txtTotalAmount.Text), Convert.ToInt32(txtRecAmount.Text), Convert.ToInt32(ddlbranch.SelectedValue), userId, dtInsertSale, 0);
                                        }
                                        else
                                        {
                                            string CustomerCode = GetCustomerCode();
                                            salAddbl.SaveSaleMaster(CustId, txtCustomerName.Text, CustomerCode, txtPhone.Text, selectedDate, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtCash.Text), decimal.Parse(txtBank.Text), dt2.Rows[0]["Account_No"].ToString(), Convert.ToDecimal(txtTotalAmount.Text), Convert.ToInt32(txtRecAmount.Text), Convert.ToInt32(ddlbranch.SelectedValue), userId, dtInsertSale, customerSourceId);
                                        }
                                        //lblmsg.Text = "Record Saved Successfully";
                                        //Session.Remove("dtinsertProdSale");
                                        //Session.Remove("PageMode");
                                        //lblRecAmountMessage.Text = string.Empty;
                                        //lbldtSaleDateMsg.Text = string.Empty;
                                        //btnSave.Enabled = false;
                                        //btnAdd.Enabled = false;
                                        //// Disable the buttons in the GridView
                                        //foreach (GridViewRow row in grdSale.Rows)
                                        //{
                                        //    LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                        //    if (lnkDelete != null)
                                        //    {
                                        //        lnkDelete.Enabled = false;
                                        //        lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                        //    }
                                        //}
                                    }
                                    else
                                    {
                                        if(dt.Rows.Count == 0)
                                        {
                                            lblmsg.Text = "Please Create Cash Subsidiary Account";
                                        }
                                        if (dt2.Rows.Count == 0)
                                        {
                                            lblmsg.Text = "Please Create Bank Subsidiary Account";
                                        }
                                        return;
                                    }
                                }
                                else
                                {
                                    lblRecAmountMessage.Text = "Received Amount must be equal to Cash and Bank Amount";
                                    return;
                                }
                            }
                            else
                            {
                                if (txtbankref.Text == "")
                                {
                                    lblbankrefmsg.Visible = true;
                                    lblbankrefmsg.Text = "Please Insert Reference No";
                                }
                                if (txtBank.Text == "")
                                {
                                    lblbankmsg.Visible = true;
                                    lblbankmsg.Text = "Please Insert Amount";
                                }
                                if (txtCash.Text == "")
                                {
                                    lblcashmsg.Visible = true;
                                    lblcashmsg.Text = "Please Insert Amount";
                                }
                                return;
                            }
                            reset();
                            lblmsg.Text = "Record Saved Successfully";

                        }
                        else
                        {
                            if (txtCustomerName.Text == "")
                            {
                                lblCustomerNameMsg.Text = "Please Enter Customer Name";
                            }
                            if (txtRecAmount.Text == "")
                            {
                                lblRecAmountMessage.Visible = true;
                                lblRecAmountMessage.Text = "Please Insert Received Amount";
                            }
                            if (int.TryParse(txtRecAmount.Text, out int num1) && num1 < 1)
                            {
                                lblRecAmountMessage.Visible = true;
                                lblRecAmountMessage.Text = "Please Insert Valid Received Amount";
                            }
                            if (ddlbranch.SelectedValue == "0")
                            {
                                lblBranchErrMsg.Visible = true;
                                lblBranchErrMsg.Text = "Please Select Branch";
                            }
                            if (dtSaleDate.Text == "")
                            {
                                lbldtSaleDateMsg.Visible = true;
                                lbldtSaleDateMsg.Text = "Please Select a Date";
                            }
                            if (txtPhone.Text == "")
                            {
                                lblPhoneMsg.Visible = true;
                                lblPhoneMsg.Text = "Please Insert Phone No";
                            }
                            return;
                        }
                    }
                    else
                    {
                        lblmsg.Text = "Please Add Products";
                    }
                }
                else
                {
                    lblPhoneMsg.Visible = true;
                    lblPhoneMsg.Text = "Please Insert Mobile No as +92xxxxxxxxxx";
                    return;
                }

            }
            else
            {
                if (txtCustomerName.Text != "" && dtSaleDate.Text != "" && txtRecAmount.Text != "" && decimal.TryParse(txtRecAmount.Text, out decimal num) && num >= 1 && ddlbranch.SelectedValue != "0"  && txtPhone.Text != "")
                {
                    if (/*txtcostprod.Text != ""*/ txtTotalAmount.Text != "")
                    {
                        decimal receiveamount = decimal.Parse(txtRecAmount.Text);
                        //decimal costamount = decimal.Parse(txtcostprod.Text);
                        decimal costamount = decimal.Parse(txtTotalAmount.Text);
                        if (costamount > receiveamount)
                        {
                            lblmsg.Text = "Received Amount should be greater than or equal to Total Amount";
                            return;
                        }
                    }
                    DateTime serverTime = DateTime.Now;
                    DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                    DataTable dtInsertSale = new DataTable();
                    dtInsertSale = (DataTable)Session["dtinsertProdSale"];
                    DataView dvInserProduct = new DataView(dtInsertSale);
                    dvInserProduct.RowFilter = "IsNew = 1";
                    dtInsertSale = dvInserProduct.ToTable();
                    DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(userTime.TimeOfDay);
                    if (dtInsertSale.Rows.Count > 0)
                    {
                        for (int i = 0; i < dtInsertSale.Rows.Count; i++)
                        {
                            DataTable dt = salAddbl.CheckDataForUpdate(Convert.ToInt32(Session["ProductSaleid"].ToString()), Convert.ToInt32(dtInsertSale.Rows[i]["Product_Id"].ToString()));
                            if (dt.Rows.Count > 0)
                            {
                                if (ddlPaymentMethod.SelectedValue == "1") {
                                    DataTable dtc = servicesalebl.CheckCashSaleAccount("Cash");

                                    if (dtc.Rows.Count > 0)
                                    {
                                        salAddbl.UpdateSaleMaster(selectedDate, dtc.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", decimal.Parse(txtRecAmount.Text), 0, "", Convert.ToDecimal(txtTotalAmount.Text), decimal.Parse(txtRecAmount.Text), userId, Convert.ToInt32(Session["ProductSaleid"].ToString()), dtInsertSale, Convert.ToInt32(dtInsertSale.Rows[i]["Product_Id"].ToString()));
                                    }
                                    else
                                    {
                                        lblmsg.Text = "Please Create Cash Subsidiary Account";
                                        return;
                                    }
                                }
                                else if (ddlPaymentMethod.SelectedValue == "2" && txtbankref.Text != "")
                                {
                                    DataTable dtc = servicesalebl.CheckCashSaleAccount("Bank");

                                    if (dtc.Rows.Count > 0)
                                    {
                                        salAddbl.UpdateSaleMaster(selectedDate, dtc.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, decimal.Parse(txtRecAmount.Text), "", Convert.ToDecimal(txtTotalAmount.Text), decimal.Parse(txtRecAmount.Text), userId, Convert.ToInt32(Session["ProductSaleid"].ToString()), dtInsertSale, Convert.ToInt32(dtInsertSale.Rows[i]["Product_Id"].ToString()));
                                    }
                                    else
                                    {
                                        lblmsg.Text = "Please Create Bank Subsidiary Account";
                                        return;
                                    }
                                }
                                else if (ddlPaymentMethod.SelectedValue == "3" && txtbankref.Text != "" && txtCash.Text != "" && txtBank.Text != "")
                                {
                                    decimal bank, cash, receive;
                                    bank = decimal.Parse(txtBank.Text);
                                    cash = decimal.Parse(txtCash.Text);
                                    receive = decimal.Parse(txtRecAmount.Text);
                                    if ((bank + cash) == receive)
                                    {

                                        DataTable dt1 = servicesalebl.CheckCashSaleAccount("Cash");
                                        DataTable dt2 = servicesalebl.CheckCashSaleAccount("Bank");

                                        if (dt1.Rows.Count > 0 && dt2.Rows.Count > 0)
                                        {
                                            salAddbl.UpdateSaleMaster(selectedDate, dt1.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtCash.Text), decimal.Parse(txtBank.Text), dt2.Rows[0]["Account_No"].ToString(), Convert.ToDecimal(txtTotalAmount.Text), decimal.Parse(txtRecAmount.Text), userId, Convert.ToInt32(Session["ProductSaleid"].ToString()), dtInsertSale, Convert.ToInt32(dtInsertSale.Rows[i]["Product_Id"].ToString()));
                                          
                                        }
                                        else
                                        {
                                            if (dt1.Rows.Count == 0)
                                            {
                                                lblmsg.Text = "Please Create Cash Subsidiary Account";
                                            }
                                            if (dt2.Rows.Count == 0)
                                            {
                                                lblmsg.Text = "Please Create Bank Subsidiary Account";
                                            }
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        lblRecAmountMessage.Text = "Received Amount must be equal to Cash and Bank Amount";
                                        return;
                                    }
                                }
                                else
                                {
                                    if (txtbankref.Text == "")
                                    {
                                        lblbankrefmsg.Visible = true;
                                        lblbankrefmsg.Text = "Please Insert Reference No";
                                    }
                                    if (txtBank.Text == "")
                                    {
                                        lblbankmsg.Visible = true;
                                        lblbankmsg.Text = "Please Insert Amount";
                                    }
                                    if (txtCash.Text == "")
                                    {
                                        lblcashmsg.Visible = true;
                                        lblcashmsg.Text = "Please Insert Amount";
                                    }
                                    return;
                                }

                            }
                            else
                            {
                                if (ddlPaymentMethod.SelectedValue == "1")
                                {
                                    DataTable dtc = servicesalebl.CheckCashSaleAccount("Cash");

                                    if (dtc.Rows.Count > 0)
                                    {
                                        salAddbl.UpdateMasterInsertDetail(selectedDate, dtc.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", decimal.Parse(txtRecAmount.Text), 0, "", Convert.ToDecimal(txtTotalAmount.Text), decimal.Parse(txtRecAmount.Text), userId, Convert.ToInt32(Session["ProductSaleid"].ToString()), dtInsertSale);
                                    }
                                    else
                                    {
                                        lblmsg.Text = "Please Create Cash Subsidiary Account";
                                        return;
                                    }
                                }
                                else if (ddlPaymentMethod.SelectedValue == "2" && txtbankref.Text != "")
                                {
                                    DataTable dtc = servicesalebl.CheckCashSaleAccount("Bank");

                                    if (dtc.Rows.Count > 0)
                                    {
                                        salAddbl.UpdateMasterInsertDetail(selectedDate, dtc.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, decimal.Parse(txtRecAmount.Text), "", Convert.ToDecimal(txtTotalAmount.Text), decimal.Parse(txtRecAmount.Text), userId, Convert.ToInt32(Session["ProductSaleid"].ToString()), dtInsertSale);
                                    }
                                    else
                                    {
                                        lblmsg.Text = "Please Create Bank Subsidiary Account";
                                        return;
                                    }
                                }
                                else if (ddlPaymentMethod.SelectedValue == "3" && txtbankref.Text != "" && txtCash.Text != "" && txtBank.Text != "")
                                {
                                    decimal bank, cash, receive;
                                    bank = decimal.Parse(txtBank.Text);
                                    cash = decimal.Parse(txtCash.Text);
                                    receive = decimal.Parse(txtRecAmount.Text);
                                    if ((bank + cash) == receive)
                                    {

                                        DataTable dt1 = servicesalebl.CheckCashSaleAccount("Cash");
                                        DataTable dt2 = servicesalebl.CheckCashSaleAccount("Bank");

                                        if (dt1.Rows.Count > 0 && dt2.Rows.Count > 0)
                                        {
                                            salAddbl.UpdateMasterInsertDetail(selectedDate, dt1.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtCash.Text), decimal.Parse(txtBank.Text), dt2.Rows[0]["Account_No"].ToString(), Convert.ToDecimal(txtTotalAmount.Text), decimal.Parse(txtRecAmount.Text), userId, Convert.ToInt32(Session["ProductSaleid"].ToString()), dtInsertSale);

                                        }
                                        else
                                        {
                                            if (dt1.Rows.Count == 0)
                                            {
                                                lblmsg.Text = "Please Create Cash Subsidiary Account";
                                            }
                                            if (dt2.Rows.Count == 0)
                                            {
                                                lblmsg.Text = "Please Create Bank Subsidiary Account";
                                            }
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        lblRecAmountMessage.Text = "Received Amount must be equal to Cash and Bank Amount";
                                        return;
                                    }
                                }
                                else
                                {
                                    if (txtbankref.Text == "")
                                    {
                                        lblbankrefmsg.Visible = true;
                                        lblbankrefmsg.Text = "Please Insert Reference No";
                                    }
                                    if (txtBank.Text == "")
                                    {
                                        lblbankmsg.Visible = true;
                                        lblbankmsg.Text = "Please Insert Amount";
                                    }
                                    if (txtCash.Text == "")
                                    {
                                        lblcashmsg.Visible = true;
                                        lblcashmsg.Text = "Please Insert Amount";
                                    }
                                    return;
                                }
                            }
                        }
                        reset();
                        lblmsg.Text = "Record Updated Successfully";
                    }
                    else
                    {
                        if (Convert.ToDecimal(txtTotalAmount.Text) > 0)
                        {
                            if (ddlPaymentMethod.SelectedValue == "1")
                            {
                                DataTable dtc = servicesalebl.CheckCashSaleAccount("Cash");

                                if (dtc.Rows.Count > 0)
                                {
                                    salAddbl.DeleteSaleProduct(selectedDate, dtc.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", decimal.Parse(txtRecAmount.Text), 0, "", Convert.ToDecimal(txtTotalAmount.Text), decimal.Parse(txtRecAmount.Text), userId, Convert.ToInt32(Session["ProductSaleid"].ToString()), (DataTable)Session["dtinsertProdSale"]);
                                }
                                else
                                {
                                    lblmsg.Text = "Please Create Cash Subsidiary Account";
                                    return;
                                }
                            }
                            else if (ddlPaymentMethod.SelectedValue == "2" && txtbankref.Text != "")
                            {
                                DataTable dtc = servicesalebl.CheckCashSaleAccount("Bank");

                                if (dtc.Rows.Count > 0)
                                {
                                    salAddbl.DeleteSaleProduct(selectedDate, dtc.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, decimal.Parse(txtRecAmount.Text), "", Convert.ToDecimal(txtTotalAmount.Text), decimal.Parse(txtRecAmount.Text), userId, Convert.ToInt32(Session["ProductSaleid"].ToString()), (DataTable)Session["dtinsertProdSale"]);
                                }
                                else
                                {
                                    lblmsg.Text = "Please Create Bank Subsidiary Account";
                                    return;
                                }
                            }
                            else if (ddlPaymentMethod.SelectedValue == "3" && txtbankref.Text != "" && txtCash.Text != "" && txtBank.Text != "")
                            {
                                decimal bank, cash, receive;
                                bank = decimal.Parse(txtBank.Text);
                                cash = decimal.Parse(txtCash.Text);
                                receive = decimal.Parse(txtRecAmount.Text);
                                if ((bank + cash) == receive)
                                {

                                    DataTable dt1 = servicesalebl.CheckCashSaleAccount("Cash");
                                    DataTable dt2 = servicesalebl.CheckCashSaleAccount("Bank");

                                    if (dt1.Rows.Count > 0 && dt2.Rows.Count > 0)
                                    {
                                        salAddbl.DeleteSaleProduct(selectedDate, dt1.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtCash.Text), decimal.Parse(txtBank.Text), dt2.Rows[0]["Account_No"].ToString(), Convert.ToDecimal(txtTotalAmount.Text), decimal.Parse(txtRecAmount.Text), userId, Convert.ToInt32(Session["ProductSaleid"].ToString()), (DataTable)Session["dtinsertProdSale"]);

                                    }
                                    else
                                    {
                                        if (dt1.Rows.Count == 0)
                                        {
                                            lblmsg.Text = "Please Create Cash Subsidiary Account";
                                        }
                                        if (dt2.Rows.Count == 0)
                                        {
                                            lblmsg.Text = "Please Create Bank Subsidiary Account";
                                        }
                                        return;
                                    }
                                }
                                else
                                {
                                    lblRecAmountMessage.Text = "Received Amount must be equal to Cash and Bank Amount";
                                    return;
                                }
                            }
                            else
                            {
                                if (txtbankref.Text == "")
                                {
                                    lblbankrefmsg.Visible = true;
                                    lblbankrefmsg.Text = "Please Insert Reference No";
                                }
                                if (txtBank.Text == "")
                                {
                                    lblbankmsg.Visible = true;
                                    lblbankmsg.Text = "Please Insert Amount";
                                }
                                if (txtCash.Text == "")
                                {
                                    lblcashmsg.Visible = true;
                                    lblcashmsg.Text = "Please Insert Amount";
                                }
                                return;
                            }

                            reset();
                            lblmsg.Text = "Record Updated Successfully";
                        }
                        else
                        {
                            if (ddlPaymentMethod.SelectedValue == "1")
                            {
                                DataTable dtc = servicesalebl.CheckCashSaleAccount("Cash");

                                if (dtc.Rows.Count > 0)
                                {
                                    salAddbl.DeleteSaleProduct(selectedDate, dtc.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", decimal.Parse(txtRecAmount.Text), 0, "", Convert.ToDecimal(txtTotalAmount.Text), decimal.Parse(txtRecAmount.Text), userId, Convert.ToInt32(Session["ProductSaleid"].ToString()), (DataTable)Session["dtinsertProdSale"]);
                                    salAddbl.DeleteSaleMaster(Convert.ToInt32(Session["ProductSaleid"].ToString()));
                                    salAddbl.DeleteSaleDetail(Convert.ToInt32(Session["ProductSaleid"].ToString()));
                                }
                                else
                                {
                                    lblmsg.Text = "Please Create Cash Subsidiary Account";
                                    return;
                                }
                            }
                            else if (ddlPaymentMethod.SelectedValue == "2" && txtbankref.Text != "")
                            {
                                DataTable dtc = servicesalebl.CheckCashSaleAccount("Bank");

                                if (dtc.Rows.Count > 0)
                                {
                                    salAddbl.DeleteSaleProduct(selectedDate, dtc.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, decimal.Parse(txtRecAmount.Text), "", Convert.ToDecimal(txtTotalAmount.Text), decimal.Parse(txtRecAmount.Text), userId, Convert.ToInt32(Session["ProductSaleid"].ToString()), (DataTable)Session["dtinsertProdSale"]);
                                    salAddbl.DeleteSaleMaster(Convert.ToInt32(Session["ProductSaleid"].ToString()));
                                    salAddbl.DeleteSaleDetail(Convert.ToInt32(Session["ProductSaleid"].ToString()));
                                }
                                else
                                {
                                    lblmsg.Text = "Please Create Bank Subsidiary Account";
                                    return;
                                }
                            }
                            else if (ddlPaymentMethod.SelectedValue == "3" && txtbankref.Text != "" && txtCash.Text != "" && txtBank.Text != "")
                            {
                                decimal bank, cash, receive;
                                bank = decimal.Parse(txtBank.Text);
                                cash = decimal.Parse(txtCash.Text);
                                receive = decimal.Parse(txtRecAmount.Text);
                                if ((bank + cash) == receive)
                                {

                                    DataTable dt1 = servicesalebl.CheckCashSaleAccount("Cash");
                                    DataTable dt2 = servicesalebl.CheckCashSaleAccount("Bank");

                                    if (dt1.Rows.Count > 0 && dt2.Rows.Count > 0)
                                    {
                                        salAddbl.DeleteSaleProduct(selectedDate, dt1.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtCash.Text), decimal.Parse(txtBank.Text), dt2.Rows[0]["Account_No"].ToString(), Convert.ToDecimal(txtTotalAmount.Text), decimal.Parse(txtRecAmount.Text), userId, Convert.ToInt32(Session["ProductSaleid"].ToString()), (DataTable)Session["dtinsertProdSale"]);
                                        salAddbl.DeleteSaleMaster(Convert.ToInt32(Session["ProductSaleid"].ToString()));
                                        salAddbl.DeleteSaleDetail(Convert.ToInt32(Session["ProductSaleid"].ToString()));

                                    }
                                    else
                                    {
                                        if (dt1.Rows.Count == 0)
                                        {
                                            lblmsg.Text = "Please Create Cash Subsidiary Account";
                                        }
                                        if (dt2.Rows.Count == 0)
                                        {
                                            lblmsg.Text = "Please Create Bank Subsidiary Account";
                                        }
                                        return;
                                    }
                                }
                                else
                                {
                                    lblRecAmountMessage.Text = "Received Amount must be equal to Cash and Bank Amount";
                                    return;
                                }
                            }
                            else
                            {
                                if (txtbankref.Text == "")
                                {
                                    lblbankrefmsg.Visible = true;
                                    lblbankrefmsg.Text = "Please Insert Reference No";
                                }
                                if (txtBank.Text == "")
                                {
                                    lblbankmsg.Visible = true;
                                    lblbankmsg.Text = "Please Insert Amount";
                                }
                                if (txtCash.Text == "")
                                {
                                    lblcashmsg.Visible = true;
                                    lblcashmsg.Text = "Please Insert Amount";
                                }
                                return;
                            }
                            reset();
                            lblmsg.Text = "Record Updated Successfully";
                        }

                    }

                }
                else
                {
                    if (txtCustomerName.Text == "")
                    {
                        lblCustomerNameMsg.Text = "Please Enter Customer Name";
                    }
                    if (txtRecAmount.Text == "")
                    {
                        lblRecAmountMessage.Visible = true;
                        lblRecAmountMessage.Text = "Please Insert Received Amount";
                    }
                    if (decimal.TryParse(txtRecAmount.Text, out decimal num1) && num1 < 1)
                    {
                        lblRecAmountMessage.Visible = true;
                        lblRecAmountMessage.Text = "Please Insert Valid Received Amount";
                    }
                    if (ddlbranch.SelectedValue == "0")
                    {
                        lblBranchErrMsg.Visible = true;
                        lblBranchErrMsg.Text = "Please Select Branch";
                    }
                    if (dtSaleDate.Text == "")
                    {
                        lbldtSaleDateMsg.Visible = true;
                        lbldtSaleDateMsg.Text = "Please Select a Date";
                    }
                    if (txtPhone.Text == "")
                    {
                        lblPhoneMsg.Visible = true;
                        lblPhoneMsg.Text = "Please Insert Phone No";
                    }
                    return;
                }
                
            }
        }

        public void GetMasterDataForEdit()
        {
            DataTable dt = salAddbl.GetMasterDataForEdit(Convert.ToInt32(Session["ProductSaleid"].ToString()));
            if (dt.Rows.Count > 0)
            {
                txtCustomerName.Text = dt.Rows[0]["Customer_Name"].ToString();
                txtPhone.Text = dt.Rows[0]["Customer_Mobile"].ToString();
                txtTotalAmount.Text = dt.Rows[0]["Total_Amount"].ToString();
                txtRecAmount.Text = dt.Rows[0]["Receive_Amount"].ToString();
                dtSaleDate.Text = Convert.ToDateTime(dt.Rows[0]["Sale_Date"]).ToString("yyyy-MM-dd");
                ddlPaymentMethod.SelectedValue = dt.Rows[0]["PaymentMethod_Id"].ToString();
                txtbankref.Text = dt.Rows[0]["Reference_No"].ToString();
                if (txtbankref.Text != "")
                {
                    divreferenceNobank.Visible = true;
                    txtbankref.Enabled = true;
                }
                GetBranch();
                ddlbranch.SelectedValue = dt.Rows[0]["Branch_Id"].ToString();
                txtCash.Text = dt.Rows[0]["Cash_Amount"].ToString();
                txtBank.Text = dt.Rows[0]["Bank_Amount"].ToString();
                txtCustomerName.Enabled = false;
                txtPhone.Enabled = false;
                ddlPaymentMethod.Enabled = false;
                divgrdSale.Visible = true;
                masteramountsdiv.Visible = true;
                if(ddlPaymentMethod.SelectedValue == "3")
                {
                    divreferenceNobank.Visible = true;
                    txtbankref.Enabled = true;
                    divpaymentboth.Visible = true;                    
                }
                
                // Handle Customer Source for Edit mode
                // Get customer details including source
                CommonDAL commonDal = new CommonDAL();
                DataTable dtCust = servicesalebl.GetCustomer(txtPhone.Text);
                if (dtCust != null && dtCust.Rows.Count > 0)
                {
                    if (dtCust.Rows[0]["Customer_Source_Id"] != DBNull.Value)
                    {
                        // Customer has source - Auto-fill and DISABLE
                        int sourceId = Convert.ToInt32(dtCust.Rows[0]["Customer_Source_Id"]);
                        GetCustomerSource(sourceId);
                        ddlCustomerSource.SelectedValue = sourceId.ToString();
                        ddlCustomerSource.Enabled = false;
                    }
                    else
                    {
                        // Customer has NULL source - ENABLE dropdown (optional selection)
                        GetCustomerSource();
                        ddlCustomerSource.SelectedValue = "0";
                        ddlCustomerSource.Enabled = true;
                    }
                }
                
                string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
            }            
        }

        public void GetDetailDataForEdit()
        {
            DataTable dt = salAddbl.GetDetailDataForEdit(Convert.ToInt32(Session["ProductSaleid"].ToString()));
            if (dt.Rows.Count > 0)
            {

                grdSale.DataSource = Session["fromdb"] = dt;
                grdSale.DataBind();
                Session["dtinsertProdSale"] = Session["fromdb"];
                txtcostprod.Text = string.Empty;
                //GetProductCost(dt);
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            reset();
            divgrdSale.Visible=false;
            divreferenceNobank.Visible = false;
            divpaymentboth.Visible = false;
            masteramountsdiv.Visible = false;

        }
        protected void btnList_Click(object sender, EventArgs e)
        {
            Response.Redirect("ProductSaleViewForm.aspx");
        }

        public void GetProductCost(DataTable dtp) //not using right now
        {
            lblBranchErrMsg.Text = string.Empty;
            if(ddlbranch.SelectedValue != "0") {
                DataTable dt1 = dtp;
                if (dt1 != null && dt1.Rows.Count > 0)
                {

                    decimal totalAmount = 0;
                    for (int i = 0; i < dt1.Rows.Count; i++)
                    {
                        int productId = Convert.ToInt32(dt1.Rows[i]["Product_Id"]);
                        int qty = Convert.ToInt32(dt1.Rows[i]["Qty"]);
                        DataTable dt2 = salAddbl.GetProductCost(productId, Convert.ToInt32(ddlbranch.SelectedValue));

                        if (dt2 != null && dt2.Rows.Count > 0)
                        {
                            decimal result = Convert.ToDecimal(dt2.Rows[0]["Sale_Price"]);
                            totalAmount += (result * qty);
                        }
                    }
                    decimal txtcostbox = 0;
                    if (txtcostprod.Text != "")
                    {
                        txtcostbox = decimal.Parse(txtcostprod.Text);
                        txtcostprod.Text = string.Empty;
                    }
                    txtcostprod.Text = (txtcostbox + totalAmount).ToString("F2");
                    if (txtcostprod.Text != "")
                    {
                        //divTotalCost.Visible = true;
                        divTotalCost.Visible = false;
                    }
                }
                else
                {
                    txtcostprod.Text = string.Empty;
                }
            }
            else
            {
                lblBranchErrMsg.Text = "Please Select Branch";
                return;
            }
            
        }

    }
}