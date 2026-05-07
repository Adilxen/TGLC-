using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MiddleLayer;
namespace Salon_Portal
{
    public partial class AddProductReceiving : System.Web.UI.Page
    {
        AddReceivingFormBL addrecbl = new AddReceivingFormBL();
        int ProductId;
        DataTable products;
        decimal ProductAmt;
        private int userId;
        private string BranchId;
        char PageMode;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                GetBranch();
                
            }

            if (ddlType.SelectedValue == "1")
            {
                ddlProductName.Enabled = false;
                txtProductCode.Enabled = false;
                //txtQty.Enabled = false;
                //txtPrice.Enabled = false;
                //txtexpdate.Enabled = false;
                txtbarcode.Enabled = true;

                txtbarcode.Focus();

            }
            else
            {
                ddlProductName.Enabled = true;
                txtProductCode.Enabled = true;
                txtQty.Enabled = true;
                txtPrice.Enabled = true;
                txtexpdate.Enabled = true;
                txtbarcode.Enabled = false;
            }

            PageMode = Convert.ToChar(Session["PageMode"]);
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];
                //BranchId = (string)Session["UserBranch"];

                if (Session["UserBranch"].ToString() == "0")
                {
                    divBranch.Visible = true;
                    ddlbranch.Enabled = true;
                }
                else
                {
                    divBranch.Visible = false;
                    BranchId = (string)Session["UserBranch"];
                    ddlbranch.SelectedValue = Convert.ToString(BranchId);
                }

            }
            if (!Page.IsPostBack)
            {
                //GetBranch();
                if (PageMode != 'U')
                {
                    GetProducts();
                    GetVendor();
                }
                else
                {
                    lblheading.Text = "Edit Product Receiving";
                    GetProducts();
                    GetMasterDataForEdit();
                    GetReceivingProducts();
                }
            }
        }
        public void GetBranch()
        {
            try
            {
                DataTable dt = addrecbl.GetBranch();
                if (dt != null)
                {
                    // Create a new row for the "Please select" option
                    DataRow dr = dt.NewRow();
                    dr["Branch_Name"] = "Please Select An Option";
                    dr["Id"] = 0;

                    // Insert the new row at the top of the DataTable
                    dt.Rows.InsertAt(dr, 0);

                    ddlbranch.DataSource = dt;
                    ddlbranch.DataTextField = "Branch_Name";
                    ddlbranch.DataValueField = "Id";
                    ddlbranch.DataBind();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void GetVendor()
        {
            DataTable dt = addrecbl.GetVendor();
            if (dt != null)
            {
                DataRow dr = dt.NewRow();
                dr["Vendor_Name"] = "Please Select Vendor";
                dr["Vendor_Id"] = "0";
                dt.Rows.InsertAt(dr, 0);
                ddlVendor.DataSource = dt;
                ddlVendor.DataTextField = "Vendor_Name";
                ddlVendor.DataValueField = "Vendor_Id";
                ddlVendor.DataBind();
            }
        }
        public void GetProducts()
        {
            DataTable dt = addrecbl.GetProducts();
            if (dt != null)
            {
                DataRow dr = dt.NewRow();
                dr["Product_Name"] = "Please Select Product";
                dr["Product_Id"] = "0";
                dt.Rows.InsertAt(dr, 0);
                ddlProductName.DataSource = dt;
                ddlProductName.DataValueField = "Product_Id";
                ddlProductName.DataTextField = "Product_Name";
                ddlProductName.DataBind();
            }
        }
        
        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
            /*txtProductName.Text = string.Empty*/; // Shahzeb added this line to remove previously added results if user select invalid number 
            ddlProductName.SelectedIndex = 0;
            DataTable dt = addrecbl.GetProductDetail(txtProductCode.Text);
            if (dt != null && dt.Rows.Count > 0)
            {
                lblProductMessage.Visible = false;

                //txtProductName.Text = dt.Rows[0]["Product_Name"].ToString();
                ddlProductName.SelectedValue = dt.Rows[0]["Product_Id"].ToString();
            }
            else
            {
                lblProductMessage.Visible = true;
                lblProductMessage.Text = "Product Code Does Not Exist";
                //added this line because when a user enter code which doesn't exist the validation error shows but when user click on Add button no validation error shows there, pages seems like not responding.
                txtProductCode.Text = string.Empty;
                return;
            }
        }
        protected void ddlProductName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProductName.SelectedIndex > 0)
            {
                DataTable dt = addrecbl.GetProductCode(Convert.ToInt32(ddlProductName.SelectedValue));
                if (dt != null && dt.Rows.Count > 0)
                {
                    txtProductCode.Text = dt.Rows[0]["Product_Code"].ToString();
                }
            }
        }

        DataTable GetTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("Product_Id");
            table.Columns.Add("Product_Code");
            table.Columns.Add("Product_Name");
            table.Columns.Add("Qty");
            table.Columns.Add("Price");
            table.Columns.Add("Amount");
            table.Columns.Add("ExpDate");
            table.Columns.Add("IsNew");
            return table;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            //lblPriceMessage.Visible = false;
            lblVendorMessage.Visible = false;
            lblProductMessage.Visible = false;
            lblProductNameMessage.Visible = false;
            lblQtyMessage.Visible = false;
            lblBillNoMessage.Visible = false;
            lblBranchErr.Visible = false;
            lblexpmessage.Visible = false;

            if (ddlProductName.SelectedIndex != 0)
            {
                DataTable dt = addrecbl.GetProductPrice(txtProductCode.Text);
                if (dt != null && dt.Rows.Count > 0)
                {
                    if (!string.IsNullOrEmpty(txtPrice.Text))
                    {
                        if (Convert.ToDecimal(txtPrice.Text) < Convert.ToDecimal(dt.Rows[0]["Min_Price"].ToString()) || Convert.ToDecimal(txtPrice.Text) > Convert.ToDecimal(dt.Rows[0]["Max_Price"].ToString()))
                        {
                            if (Convert.ToDecimal(txtPrice.Text) < Convert.ToDecimal(dt.Rows[0]["Min_Price"].ToString()))
                            {
                                lblPriceMessage.Visible = true;
                                lblPriceMessage.Text = "Price should be greater than " + Convert.ToDecimal(dt.Rows[0]["Min_Price"].ToString()) + " and Less than " + Convert.ToDecimal(dt.Rows[0]["Max_Price"].ToString());
                            }
                            if (Convert.ToDecimal(txtPrice.Text) > Convert.ToDecimal(dt.Rows[0]["Max_Price"].ToString()))
                            {
                                lblPriceMessage.Visible = true;
                                lblPriceMessage.Text = "Price should be greater than " + Convert.ToDecimal(dt.Rows[0]["Min_Price"].ToString()) + " and Less than " + Convert.ToDecimal(dt.Rows[0]["Max_Price"].ToString());
                            }
                            return;
                        }
                        else
                        {
                            lblPriceMessage.Visible = false;
                        }
                    }
                    else
                    {
                        lblPriceMessage.Visible = true;
                        lblPriceMessage.Text = "Price should be greater than " + Convert.ToDecimal(dt.Rows[0]["Min_Price"].ToString()) + " and Less than " + Convert.ToDecimal(dt.Rows[0]["Max_Price"].ToString());
                    }
                }
                else
                {
                    lblPriceMessage.Visible = true;
                    lblPriceMessage.Text = "Product price information not found. Please select a valid product.";
                    return;
                }
            }
            else
            {
                return;
            }

            if (ddlVendor.SelectedValue != "0" && txtProductCode.Text != "" && /*txtProductName.Text != ""*/ ddlProductName.SelectedValue != "0" && txtQty.Text != "" && txtQty.Text != "0" && txtBill.Text != "" && txtPrice.Text != "" && txtPrice.Text != "0" && lblPriceMessage.Visible != true && ddlbranch.SelectedValue !="0" /*&& txtexpdate.Text != ""*/)
            {
                if (Session["dtinsertproduct"] == null)
                {
                    products = GetTable();
                }
                else
                {
                    products = (DataTable)Session["dtinsertproduct"];


                    //if (products.Rows.Count > 0)
                    //{

                    //    for (int i = 0; i < products.Rows.Count; i++)
                    //    {
                    //        string ProductCode = products.Rows[i]["Product_Code"].ToString();
                    //        if (ProductCode == txtProductCode.Text)
                    //        {
                    //            lblerror.Text = "Duplicate data cannot be Added.";
                    //            return;
                    //        }
                    //    }
                    //}
                }
                DataTable dt = addrecbl.GetProductDetail(txtProductCode.Text);
                if (dt != null && dt.Rows.Count > 0)
                {
                    ProductId = Convert.ToInt32(dt.Rows[0]["Product_Id"].ToString());
                    decimal ProductPrice = Convert.ToDecimal(txtPrice.Text);
                    int Qty = Convert.ToInt32(txtQty.Text);
                    ProductAmt = ProductPrice * Qty;
                    lblerror.Text = string.Empty;
                    // Store ExpDate as DBNull when not provided so DAL can pass NULL to DB
                    object expVal = string.IsNullOrWhiteSpace(txtexpdate.Text) ? (object)DBNull.Value : (object)txtexpdate.Text;
                    products.Rows.Add(ProductId, txtProductCode.Text, /*txtProductName.Text*/ ddlProductName.SelectedItem.Text, txtQty.Text, txtPrice.Text, ProductAmt, expVal, 1);
                }
                else
                {
                    lblProductMessage.Visible = true;
                    lblProductMessage.Text = "Product not found. Please enter a valid product code.";
                    return;
                }
                grdRec.DataSource = products;
                grdRec.DataBind();
                decimal totalAmount = products.AsEnumerable()
                       .Sum(row => Convert.ToDecimal(row["Amount"]));
                txtTotalAmt.Text = totalAmount.ToString();
                UpdatePaidAmount();  // Recalculate Paid Amount when products are added
                Session["dtinsertproduct"] = products;
                ddlVendor.Enabled = false;
                txtProductCode.Text = string.Empty;
                //txtProductName.Text = string.Empty;
                ddlProductName.SelectedIndex = 0;
                txtPrice.Text = string.Empty;
                txtQty.Text = string.Empty;
                txtBill.Enabled = false;
                txtbarcode.Text = string.Empty;
            }
            else
            {
                if (ddlVendor.SelectedValue == "0")
                {
                    lblVendorMessage.Visible = true;
                    lblVendorMessage.Text = "Please Select Vendor";
                }
                if (txtProductCode.Text == "")
                {
                    lblProductMessage.Visible = true;
                    lblProductMessage.Text = "Please Insert Product Code";
                }
                if (/*txtProductName.Text == ""*/ ddlProductName.SelectedIndex == 0 && txtProductCode.Text != "")
                {
                    lblProductMessage.Visible = true;
                    lblProductMessage.Text = "Product Code Does Not Exist";
                }
                if (txtQty.Text == "")
                {
                    lblQtyMessage.Visible = true;
                    lblQtyMessage.Text = "Please Insert Qty";
                }
                if (txtQty.Text == "0")
                {
                    lblQtyMessage.Visible = true;
                    lblQtyMessage.Text = "Please Insert Greater Than 0";
                }
                if (txtBill.Text == "")
                {
                    lblBillNoMessage.Visible = true;
                    lblBillNoMessage.Text = "Please Insert Bill No";
                }

                //if (txtexpdate.Text == "")
                //{
                //    lblexpmessage.Visible = true;
                //    lblexpmessage.Text = "Please Select Expiry Date";
                //}
                //if (txtPrice.Text == "")
                //{
                //    lblPriceMessage.Visible = true;
                //    lblPriceMessage.Text = "Please Insert Price";
                //}
                else if (txtPrice.Text == "0")
                {
                    lblPriceMessage.Visible = true;
                    lblPriceMessage.Text = "Please Insert Greater Than 0";
                }
                //else if(lblPriceMessage.Visible == true) {
                //    txtPrice.Text = string.Empty;
                //    lblPriceMessage.Visible = false;
                //}
                if (ddlbranch.SelectedValue == "0")
                {
                    lblBranchErr.Visible = true;
                    lblBranchErr.Text = "Please Select Branch";
                }

                

                return;
            }
            
        }       
        
        protected void grdRec_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int rowIndex = e.RowIndex;
                DataTable dt = (DataTable)Session["dtinsertproduct"];
                if (dt != null && dt.Rows.Count > rowIndex)
                {
                    dt.Rows[rowIndex].Delete();
                    dt.AcceptChanges(); // commit the deletion to the DataTable
                    grdRec.DataSource = dt;
                    Session["dtinsertproduct"] = dt;
                    grdRec.DataBind();
                    decimal totalAmount = dt.AsEnumerable()
           .Sum(row => Convert.ToDecimal(row["Amount"]));
                    txtTotalAmt.Text = totalAmount.ToString();
                    UpdatePaidAmount();  // Recalculate Paid Amount when products are deleted
                }
                else
                {
                    lblmsg.Text = "Product list is empty or invalid.";
                    lblmsg.ForeColor = System.Drawing.Color.Red;
                }

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public void reset()
        {
            Session.Remove("dtinsertproduct");
            Session.Remove("fromdb");
            ddlVendor.Enabled = true;
            txtProductCode.Text = string.Empty;
            //txtProductName.Text = string.Empty;
            ddlProductName.SelectedIndex = 0;
            txtQty.Text = string.Empty;
            txtPrice.Text = string.Empty;
            txtBill.Text = string.Empty;
            txtBill.Enabled = true;
            txtTotalAmt.Text = string.Empty;
            txtDiscount.Text = string.Empty;
            txtPaidAmount.Text = string.Empty;
            lblVendorMessage.Visible = false;
            lblProductMessage.Visible = false;
            lblProductNameMessage.Visible = false;
            lblQtyMessage.Visible = false;
            lblBillNoMessage.Visible = false;
            lblPriceMessage.Visible = false;
            lblDiscountMessage.Visible = false;
            lblDiscountMessage.Text = "";
            lblBranchErr.Visible = false;
            lblerror.Visible = false;
            lblmsg.Text = string.Empty;
            grdRec.DataSource = null;
            grdRec.DataBind();
            ddlVendor.SelectedIndex = 0;
            txtexpdate.Text = string.Empty;

            PageMode = ' ';
            if (PageMode != 'U')
            {
                lblheading.Text = "Add Product Receiving";
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (PageMode != 'U')
            {
                if (grdRec.Rows.Count > 0)
                {
                    try
                    {
                        DataTable dtInsertProducts = new DataTable();
                        dtInsertProducts = (DataTable)Session["dtinsertproduct"];
                        if (dtInsertProducts == null || dtInsertProducts.Rows.Count == 0)
                        {
                            lblmsg.Text = "No products found to save. Please add products first.";
                            lblmsg.ForeColor = System.Drawing.Color.Red;
                            return;
                        }

                        // Validate total amount
                        if (string.IsNullOrEmpty(txtTotalAmt.Text) || !decimal.TryParse(txtTotalAmt.Text, out decimal totalAmount))
                        {
                            lblmsg.Text = "Invalid Total Amount.";
                            lblmsg.ForeColor = System.Drawing.Color.Red;
                            return;
                        }

                        // Normalize discount input
                        string discountValue = string.IsNullOrEmpty(txtDiscount.Text) ? "0" : txtDiscount.Text.Trim();

                        // Validate discount and compute discountAmount
                        decimal discountAmount = 0m;
                        if (!string.IsNullOrEmpty(discountValue) && discountValue != "0")
                        {
                            if (discountValue.EndsWith("%", StringComparison.OrdinalIgnoreCase))
                            {
                                string percentStr = discountValue.Substring(0, discountValue.Length - 1).Trim();
                                if (!decimal.TryParse(percentStr, out decimal percent))
                                {
                                    lblDiscountMessage.Visible = true;
                                    lblDiscountMessage.Text = "Invalid discount percentage.";
                                    lblmsg.ForeColor = System.Drawing.Color.Red;
                                    return;
                                }
                                if (percent < 0 || percent > 100)
                                {
                                    lblDiscountMessage.Visible = true;
                                    lblDiscountMessage.Text = "Discount percent must be between 0 and 100.";
                                    lblmsg.ForeColor = System.Drawing.Color.Red;
                                    return;
                                }
                                discountAmount = Math.Round((totalAmount * percent) / 100m, 2);
                            }
                            else
                            {
                                if (!decimal.TryParse(discountValue, out decimal amt))
                                {
                                    lblDiscountMessage.Visible = true;
                                    lblDiscountMessage.Text = "Invalid discount amount.";
                                    lblmsg.ForeColor = System.Drawing.Color.Red;
                                    return;
                                }
                                if (amt < 0)
                                {
                                    lblDiscountMessage.Visible = true;
                                    lblDiscountMessage.Text = "Discount cannot be negative.";
                                    lblmsg.ForeColor = System.Drawing.Color.Red;
                                    return;
                                }
                                discountAmount = Math.Round(amt, 2);
                            }
                        }

                        // Discount must not exceed total
                        if (discountAmount > totalAmount)
                        {
                            lblDiscountMessage.Visible = true;
                            lblDiscountMessage.Text = "Discount cannot exceed Total Amount.";
                            lblmsg.ForeColor = System.Drawing.Color.Red;
                            return;
                        }

                        // Compute expected paid amount
                        decimal expectedPaid = Math.Round(totalAmount - discountAmount, 2);

                        // If user provided paid amount, verify it matches expected
                        decimal paidAmount = 0m;
                        if (!string.IsNullOrEmpty(txtPaidAmount.Text))
                        {
                            if (!decimal.TryParse(txtPaidAmount.Text, out paidAmount))
                            {
                                lblmsg.Text = "Invalid Paid Amount.";
                                lblmsg.ForeColor = System.Drawing.Color.Red;
                                return;
                            }
                            // Allow small rounding tolerance
                            if (Math.Abs(paidAmount - expectedPaid) > 0.01m)
                            {
                                lblmsg.Text = $"Paid Amount does not match calculated amount (Total - Discount). Calculated: {expectedPaid:N2}, Provided: {paidAmount:N2}. Please verify the amounts.";
                                lblmsg.ForeColor = System.Drawing.Color.Red;
                                return;
                            }
                        }
                        else
                        {
                            paidAmount = expectedPaid;
                        }

                        addrecbl.SaveRecMaster(Convert.ToInt32(ddlVendor.SelectedValue), totalAmount, discountValue, paidAmount, txtBill.Text, Convert.ToInt32(ddlbranch.SelectedValue), userId, dtInsertProducts);
                        Session.Remove("dtinsertproduct");
                        ddlVendor.Enabled = true;
                        reset();
                        lblmsg.Text = "Record Saved Successfully";
                    }
                    catch (Exception ex)
                    {
                        // Show detailed error message including inner exception
                        string errorMsg = ex.Message;
                        if (ex.InnerException != null)
                        {
                            errorMsg += " | " + ex.InnerException.Message;
                        }
                        lblmsg.Text = errorMsg;
                        lblmsg.ForeColor = System.Drawing.Color.Red;
                        Debug.WriteLine("Error :" + ex);
                    }

                }
                else
                {
                    lblmsg.Text = "Please Add Products";
                }
            }
            else
            {
                try
                {
                    DataTable dtInsertProducts = new DataTable();
                    dtInsertProducts = (DataTable)Session["dtinsertproduct"];
                    if (dtInsertProducts == null)
                    {
                        lblmsg.Text = "Product data not found. Please reload the page.";
                        lblmsg.ForeColor = System.Drawing.Color.Red;
                        return;
                    }
                    DataView dvInserProduct = new DataView(dtInsertProducts);
                    dvInserProduct.RowFilter = "IsNew = 1";
                    dtInsertProducts = dvInserProduct.ToTable();
                    if (dtInsertProducts.Rows.Count > 0)
                    {
                        // Validate totals and discount before database updates (same logic as create)
                        if (string.IsNullOrEmpty(txtTotalAmt.Text) || !decimal.TryParse(txtTotalAmt.Text, out decimal totalAmount))
                        {
                            lblmsg.Text = "Invalid Total Amount.";
                            lblmsg.ForeColor = System.Drawing.Color.Red;
                            return;
                        }

                        string discountValue = string.IsNullOrEmpty(txtDiscount.Text) ? "0" : txtDiscount.Text.Trim();
                        decimal discountAmount = CalculateDiscountAmount(discountValue, totalAmount);

                        if (discountAmount < 0)
                        {
                            lblDiscountMessage.Visible = true;
                            lblDiscountMessage.Text = "Discount cannot be negative.";
                            lblmsg.ForeColor = System.Drawing.Color.Red;
                            return;
                        }

                        if (discountAmount > totalAmount)
                        {
                            lblDiscountMessage.Visible = true;
                            lblDiscountMessage.Text = "Discount cannot exceed Total Amount.";
                            lblmsg.ForeColor = System.Drawing.Color.Red;
                            return;
                        }

                        decimal expectedPaid = Math.Round(totalAmount - discountAmount, 2);
                        decimal paidAmount = 0m;
                        if (!string.IsNullOrEmpty(txtPaidAmount.Text) && !decimal.TryParse(txtPaidAmount.Text, out paidAmount))
                        {
                            lblmsg.Text = "Invalid Paid Amount.";
                            lblmsg.ForeColor = System.Drawing.Color.Red;
                            return;
                        }
                        if (!string.IsNullOrEmpty(txtPaidAmount.Text) && Math.Abs(paidAmount - expectedPaid) > 0.01m)
                        {
                            lblmsg.Text = $"Paid Amount does not match calculated amount (Total - Discount). Calculated: {expectedPaid:N2}, Provided: {paidAmount:N2}. Please verify the amounts.";
                            lblmsg.ForeColor = System.Drawing.Color.Red;
                            return;
                        }

                        for (int i = 0; i < dtInsertProducts.Rows.Count; i++)
                        {
                            DataTable dt = addrecbl.CheckDataForUpdate(Convert.ToInt32(Session["receivingid"].ToString()), Convert.ToInt32(dtInsertProducts.Rows[i]["Product_Id"].ToString()));
                            if (dt != null && dt.Rows.Count > 0)
                            {
                                addrecbl.UpdateReciving(totalAmount, discountValue, expectedPaid, userId, Convert.ToInt32(Session["receivingid"].ToString()), dtInsertProducts, Convert.ToInt32(dtInsertProducts.Rows[i]["Product_Id"].ToString()));
                                
                            }
                            else
                            {
                                addrecbl.UpdateInsertReciving(totalAmount, discountValue, expectedPaid, userId, Convert.ToInt32(Session["receivingid"].ToString()), dtInsertProducts);
                                //Session.Remove("dtinsertproduct");
                            }

                        }
                        reset();
                        lblmsg.Text = "Record Updated Successfully";
                    }
                    else
                    {
                        decimal paidAmount = string.IsNullOrEmpty(txtPaidAmount.Text) ? 0 : Convert.ToDecimal(txtPaidAmount.Text);
                        string discountValue = string.IsNullOrEmpty(txtDiscount.Text) ? "0" : txtDiscount.Text.Trim();
                        if (Convert.ToDecimal(txtTotalAmt.Text) > 0)
                        {
                            addrecbl.DeleteRecProduct(Convert.ToDecimal(txtTotalAmt.Text), discountValue, paidAmount, userId, Convert.ToInt32(Session["receivingid"].ToString()), (DataTable)Session["dtinsertproduct"]);
                            reset();
                            lblmsg.Text = "Record Updated Successfully";
                        }
                        else
                        {
                            addrecbl.DeleteRecProduct(Convert.ToDecimal(txtTotalAmt.Text), discountValue, paidAmount, userId, Convert.ToInt32(Session["receivingid"].ToString()), (DataTable)Session["dtinsertproduct"]);
                            addrecbl.DeleteRecMaster(Convert.ToInt32(Session["receivingid"].ToString()));
                            addrecbl.DeleteRecDetail(Convert.ToInt32(Session["receivingid"].ToString()));       
                            reset();
                            lblmsg.Text = "Record Updated Successfully";
                        }

                    }
                }
                catch (Exception ex)
                {
                    // Show detailed error message including inner exception
                    string errorMsg = ex.Message;
                    if (ex.InnerException != null)
                    {
                        errorMsg += " | " + ex.InnerException.Message;
                    }
                    lblmsg.Text = errorMsg;
                    lblmsg.ForeColor = System.Drawing.Color.Red;
                }
            }

        }

        public void GetMasterDataForEdit()
        {
            DataTable dt = addrecbl.GetMasterDataForEdit(Convert.ToInt32(Session["receivingid"].ToString()));
            if (dt != null && dt.Rows.Count > 0)
            {
                GetVendor();
                ddlVendor.SelectedValue = dt.Rows[0]["Vendor_Id"].ToString();
                txtTotalAmt.Text = dt.Rows[0]["Total_Amount"].ToString();
                txtBill.Text = dt.Rows[0]["Bill_No"].ToString();
                txtDiscount.Text = dt.Rows[0]["Discount_Value"].ToString();
                txtPaidAmount.Text = dt.Rows[0]["Paid_Amount"].ToString();
                ddlVendor.Enabled = false;
                txtBill.Enabled = false;
            }
            else
            {
                lblmsg.Text = "Master data not found for this receiving record.";
                lblmsg.ForeColor = System.Drawing.Color.Red;
            }
        }

        public void GetReceivingProducts()
        {
            DataTable dt = addrecbl.GetReceivingProducts(Convert.ToInt32(Session["receivingid"].ToString()));
            if (dt != null && dt.Rows.Count > 0)
            {
                grdRec.DataSource = Session["fromdb"] = dt;
                grdRec.DataBind();
                Session["dtinsertproduct"] = Session["fromdb"];
            }
        }

        /// <summary>
        /// Calculate discount amount from user input (fixed amount or percentage)
        /// </summary>
        /// <param name="discountValue">User input: "5000" or "10%"</param>
        /// <param name="totalAmount">Total amount to calculate percentage from</param>
        /// <returns>Calculated discount amount in Rs.</returns>
        private decimal CalculateDiscountAmount(string discountValue, decimal totalAmount)
        {
            if (string.IsNullOrEmpty(discountValue) || discountValue.Trim() == "0")
                return 0;
            
            string discountInput = discountValue.Trim();
            
            try
            {
                // Check if percentage
                if (discountInput.EndsWith("%", StringComparison.OrdinalIgnoreCase))
                {
                    // Remove % sign
                    string percentStr = discountInput.Substring(0, discountInput.Length - 1).Trim();
                    
                    if (decimal.TryParse(percentStr, out decimal percent))
                    {
                        // Validate percentage range (0-100)
                        if (percent < 0 || percent > 100)
                            return 0;
                        
                        // Calculate: (Total * Percent) / 100
                        decimal discountAmount = (totalAmount * percent) / 100;
                        return Math.Round(discountAmount, 2);
                    }
                }
                else
                {
                    // Fixed amount
                    if (decimal.TryParse(discountInput, out decimal amount))
                    {
                        // Validate: amount should be positive
                        if (amount < 0)
                            return 0;
                        
                        return Math.Round(amount, 2);
                    }
                }
            }
            catch
            {
                return 0;
            }
            
            return 0; // Invalid input
        }

        /// <summary>
        /// Update Paid Amount field based on Total Amount and Discount
        /// </summary>
        private void UpdatePaidAmount()
        {
            lblDiscountMessage.Visible = false;
            lblDiscountMessage.Text = "";
            
            if (string.IsNullOrEmpty(txtTotalAmt.Text))
            {
                txtPaidAmount.Text = "";
                return;
            }
            
            try
            {
                decimal totalAmount = Convert.ToDecimal(txtTotalAmt.Text);
                string discountValue = string.IsNullOrEmpty(txtDiscount.Text) ? "0" : txtDiscount.Text.Trim();
                
                decimal discountAmount = CalculateDiscountAmount(discountValue, totalAmount);
                
                // Validation: Discount cannot exceed Total Amount
                if (discountAmount > totalAmount)
                {
                    lblDiscountMessage.Visible = true;
                    lblDiscountMessage.Text = "Discount cannot exceed Total Amount";
                    txtPaidAmount.Text = "";
                    return;
                }
                
                // Validation: Discount cannot be negative
                if (discountAmount < 0)
                {
                    lblDiscountMessage.Visible = true;
                    lblDiscountMessage.Text = "Discount cannot be negative";
                    txtPaidAmount.Text = "";
                    return;
                }
                
                // Calculate Paid Amount = Total - Discount
                decimal paidAmount = totalAmount - discountAmount;
                txtPaidAmount.Text = paidAmount.ToString("N2");
            }
            catch (Exception ex)
            {
                lblDiscountMessage.Visible = true;
                lblDiscountMessage.Text = "Invalid discount value";
                txtPaidAmount.Text = "";
            }
        }

        protected void btnList_Click(object sender, EventArgs e)
        {
            Session.Remove("receivingid");
            Session.Remove("dtinsertproduct");
            Session.Remove("fromdb");
            Session.Remove("PageMode");
            Response.Redirect("~/ProductReceivingView.aspx");
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Session.Remove("receivingid");
            Session.Remove("PageMode");
            reset();
            
        }

        protected void txtbarcode_TextChanged(object sender, EventArgs e)
            {

            lblbrerror.Text = "";

            DataTable dtbarcode = addrecbl.GetProductbyBarcode(Convert.ToString(txtbarcode.Text));

            if (dtbarcode != null && dtbarcode.Rows.Count > 0)
            {
                ddlProductName.SelectedValue = dtbarcode.Rows[0][0].ToString();
                txtProductCode.Text = dtbarcode.Rows[0][1].ToString();
                txtQty.Text = "1";
                txtPrice.Text = dtbarcode.Rows[0][10].ToString(); // Fixed: Unit_Price is at index 10, not 9
                txtTotalAmt.Text = txtPrice.Text;
            }
            else
            {
                lblbrerror.Visible = true;
                lblbrerror.Text = "Barcode Not Found or Product not Approved";
            }
        }

        protected void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            UpdatePaidAmount();
        }
    }
}