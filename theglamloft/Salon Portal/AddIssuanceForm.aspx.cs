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
    public partial class AddIssuanceForm : System.Web.UI.Page
    {
        IssuanceAddBL issueaddbl = new IssuanceAddBL();
        ProductViewBL productviewbl = new ProductViewBL();
        AddServiceSaleBL getservperson = new AddServiceSaleBL();
        private int userId;
        private string BranchId;
        char PageMode;
        DataTable Issuance;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                ddlType.SelectedValue = "2"; // Manual default mode
                GetBranch();
                GetProductLookup();
            }
            PageMode = Convert.ToChar(Session["PageMode"]);
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];
                ddlIssuedBy.SelectedValue = Convert.ToString(userId);
                ddlIssuedBy.Enabled = false;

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
                if (PageMode != 'U')
                {
                    GetProducts();
                    GetUsers();
                    GetServicePerson();
                    Session.Remove("dtinsertproduct");

                }
                else
                {
                    lblheading.Text = "Edit Issuance";
                    GetProducts();
                }
            }

            ApplyEntryTypeUI();
        }

        private bool IsBarcodeMode()
        {
            return ddlType.SelectedValue == "1";
        }

        private void ApplyEntryTypeUI()
        {
            if (IsBarcodeMode())
            {
                SetBarcodeMode();
            }
            else
            {
                SetManualMode();
            }
        }

        private void SetManualMode()
        {
            divManualLookup.Visible = true;
            divBarcode.Visible = false;
            txtbarcode.Enabled = false;
            txtProdCode.Enabled = true;
            lblbrerror.Visible = false;
            lblbrerror.Text = string.Empty;
        }

        private void SetBarcodeMode()
        {
            divManualLookup.Visible = false;
            divBarcode.Visible = true;
            txtbarcode.Enabled = true;
            txtProdCode.Enabled = false;
            lblbrerror.Visible = false;
            lblbrerror.Text = string.Empty;
            txtbarcode.Focus();
        }

        private void ClearProductSelection()
        {
            txtProdCode.Text = string.Empty;
            ddlProductName.SelectedIndex = 0;
            txtBrandName.Text = string.Empty;
            txtCategoryName.Text = string.Empty;
            txtAvailableStock.Text = string.Empty;
            txtQty.Text = string.Empty;
        }

        private string GetValueOrEmpty(DataRow row, string columnName)
        {
            if (row == null || row.Table == null || !row.Table.Columns.Contains(columnName) || row[columnName] == DBNull.Value)
            {
                return string.Empty;
            }

            return row[columnName].ToString();
        }

        public void GetBranch()
        {
            try
            {
                DataTable dt = issueaddbl.GetBranch();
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
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void GetProductLookup()
        {
            DataTable dt = productviewbl.AdminGetProducts();
            if (dt != null && dt.Rows.Count > 0)
            {
                grdProduct.DataSource = dt;
                grdProduct.DataBind();
                //UpdatePanel1.Update();
            }
            else
            {
                grdProduct.DataSource = dt;
                grdProduct.DataBind();
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
                //UpdatePanel1.Update();
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (drpsearchby.SelectedValue == "1")
            {
                dt = productviewbl.FilterProduct("", "", "", txtSearch.Text, Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdProduct.DataSource = dt;
                grdProduct.DataBind();
            }
            else if (drpsearchby.SelectedValue == "2")
            {
                dt = productviewbl.FilterProduct(txtSearch.Text, "", "", "", Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdProduct.DataSource = dt;
                grdProduct.DataBind();
            }
            else if (drpsearchby.SelectedValue == "0")
            {
                drpsearchby.SelectedIndex = 0;
                txtSearch.Text = "";
                lblNoRecordsFound.Visible = false;
                grdProduct.DataSource = productviewbl.FilterProduct("","","","",Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdProduct.DataBind();
            }
            if (grdProduct.Rows.Count == 0)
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
            GetProductLookup();
            drpsearchby.SelectedIndex = 0;
        }

        protected void ddlType_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblBranchErr.Text = string.Empty;
            lblbrerror.Visible = false;
            lblbrerror.Text = string.Empty;
            txtbarcode.Text = string.Empty;
            ClearProductSelection();
            ApplyEntryTypeUI();
        }

        protected void chkSelect_CheckedChanged(object sender, EventArgs e)
        {
            lblBranchErr.Text = string.Empty; //added this due to 560
            RadioButton chkSelect = (RadioButton)sender;
            GridViewRow row = (GridViewRow)chkSelect.NamingContainer;
            Label lblProdCode = (Label)row.FindControl("lblProdCode");
            Label lblProdName = (Label)row.FindControl("lblProdName");
            Label lblBrandName = (Label)row.FindControl("lblBrandName");
            Label lblCategoryName = (Label)row.FindControl("lblCategoryName");
            HiddenField hdnProductId = (HiddenField)row.FindControl("hdnProductId");
            if(ddlbranch.SelectedValue == "0") //added this due to 560
            {
                lblBranchErr.Text = "Please Select Branch";
                chkSelect.Checked = false;
                return;
            }
            if (chkSelect.Checked)
            {

                txtProdCode.Text = lblProdCode.Text;
                txtBrandName.Text = lblBrandName.Text;
                txtCategoryName.Text = lblCategoryName.Text;
                ddlProductName.SelectedValue = hdnProductId.Value;
                if(hdnProductId.Value != null)
                {
                    DataTable dtprod = issueaddbl.GetProductStock(Convert.ToInt32(hdnProductId.Value), Convert.ToInt32(ddlbranch.SelectedValue)); //adding ddlbranch due to 560 instead of BranchId
                    txtAvailableStock.Text =  dtprod.Rows[0]["Balance"].ToString();
                }
                ViewState["ProductId"] = Convert.ToInt32(hdnProductId.Value);
                // Uncheck all other RadioButtons in the GridView
                foreach (GridViewRow gridViewRow in grdProduct.Rows)
                {
                    if (gridViewRow != row)
                    {
                        RadioButton otherCheckbox = (RadioButton)gridViewRow.FindControl("chkSelect");
                        otherCheckbox.Checked = false;
                    }
                }
            }
            UpdatePanel1.Update();
        }     


        protected void btnClear_Click(object sender, EventArgs e)
        {
            //txtCategory.Text = "";
        }
        public void GetUsers()//for Issued By Dropdown
        {
            DataTable dt = issueaddbl.GetUsers();
            DataRow dr = dt.NewRow();
            dr["User_Name"] = "Please Select";
            dr["User_Id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            ddlIssuedBy.DataSource = dt;
            ddlIssuedBy.DataTextField = "User_Name";
            ddlIssuedBy.DataValueField = "User_Id";
            ddlIssuedBy.DataBind();
        }
        public void GetServicePerson()
        {
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            //DateTime currentDate = DateTime.Today;
            DateTime currentDate = userTime;
            DataTable dt = getservperson.GetServicePerson(Convert.ToInt32(ddlbranch.SelectedValue), currentDate);
            DataRow dr = dt.NewRow();
            dr["Employee_Name"] = "Please Select";
            dr["Employee_Id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            ddlIssuedTo.DataSource = dt;
            ddlIssuedTo.DataTextField = "Employee_Name";
            ddlIssuedTo.DataValueField = "Employee_Id";
            ddlIssuedTo.DataBind();
        }

        public void GetProducts()
        {
            DataTable dt = issueaddbl.GetProducts();
            DataRow dr = dt.NewRow();
            dr["Product_Name"] = "";
            dr["Product_Id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            ddlProductName.DataSource = dt;
            ddlProductName.DataValueField = "Product_Id";
            ddlProductName.DataTextField = "Product_Name";
            ddlProductName.DataBind();
        }

        protected void txtProductCode_TextChanged(object sender, EventArgs e)
        {
            ddlProductName.SelectedIndex = 0;
            DataTable dt = issueaddbl.GetProductDetail(txtProdCode.Text);
            if (dt.Rows.Count > 0)
            {
                lblProCodMessage.Visible = false;
                ddlProductName.SelectedValue = dt.Rows[0]["Product_Id"].ToString();
                txtCategoryName.Text = GetValueOrEmpty(dt.Rows[0], "Category_Name");
                txtBrandName.Text = GetValueOrEmpty(dt.Rows[0], "BrandName");
            }
            else
            {
                lblProCodMessage.Visible = true;
                lblProCodMessage.Text = "Product Code Does Not Exist";
                txtProdCode.Text = string.Empty;
                return;
            }
        }
        protected void ddlProductName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlProductName.SelectedIndex > 0)
            {
                DataTable dt = issueaddbl.GetProductCode(Convert.ToInt32(ddlProductName.SelectedValue));
                if (dt.Rows.Count > 0)
                {
                    txtProdCode.Text = dt.Rows[0]["Product_Code"].ToString();
                    txtCategoryName.Text = GetValueOrEmpty(dt.Rows[0], "Category_Name");
                    txtBrandName.Text = GetValueOrEmpty(dt.Rows[0], "BrandName");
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
            //table.Columns.Add("Remaining_Stock");
            table.Columns.Add("IsNew");
            return table;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            lblProCodMessage.Text = "";
            lblAvailStockMsg.Text = "";
            lblQtyMessage.Text = "";
            lblIssuedToMsg.Text = "";
            lblbrerror.Visible = false;
            lblbrerror.Text = string.Empty;

            if (IsBarcodeMode() && string.IsNullOrWhiteSpace(txtbarcode.Text))
            {
                lblbrerror.Visible = true;
                lblbrerror.Text = "Please scan or enter barcode";
                return;
            }

            if (txtProdCode.Text != "" && ddlProductName.Text != "" && txtBrandName.Text != "" && txtCategoryName.Text != "" & ddlIssuedTo.SelectedValue != "0" && txtQty.Text != "" && txtAvailableStock.Text != "0.00" && txtQty.Text != "0")
            {
                decimal qty, availableStock;
                if (decimal.TryParse(txtQty.Text, out qty) && decimal.TryParse(txtAvailableStock.Text, out availableStock))
                {
                    if (qty > availableStock)
                    {
                        lblQtyMessage.Text = "Please Insert Quantity Equal or Less Than Stock";
                        return;
                    }

                    if (Session["dtinsertproduct"] == null)
                    {
                        Issuance = GetTable();
                    }
                    else
                    {
                        Issuance = (DataTable)Session["dtinsertproduct"];
                        if (Issuance.Rows.Count > 0)
                        {
                            for (int i = 0; i < Issuance.Rows.Count; i++)
                            {
                                string ProductCode = Issuance.Rows[i]["Product_Code"].ToString();
                                if (ProductCode == txtProdCode.Text)
                                {
                                    lblerror.Text = "Duplicate Data Cannot be Added.";
                                    return;
                                }
                            }
                        }
                    }
                    divgrdProd.Visible = true;
                    Issuance.Rows.Add(ddlProductName.SelectedValue, txtProdCode.Text, ddlProductName.SelectedItem, txtQty.Text, 1);
                    grdIssue.DataSource = Issuance;
                    grdIssue.DataBind();
                    Session["dtinsertproduct"] = Issuance;
                    ddlIssuedTo.Enabled= false;

                    txtProdCode.Text = string.Empty;
                    ddlProductName.SelectedIndex = 0;
                    txtBrandName.Text = string.Empty;
                    txtCategoryName.Text = string.Empty;
                    txtAvailableStock.Text = string.Empty;
                    txtQty.Text = string.Empty;
                    txtbarcode.Text = string.Empty;
                    if (IsBarcodeMode())
                    {
                        txtbarcode.Focus();
                    }


                }
            }
            else
            {
                if (txtProdCode.Text == "")
                {
                    lblProCodMessage.Text = "Please Select Product";
                    return;
                }
                else if (txtAvailableStock.Text == "0.00")
                {
                    lblAvailStockMsg.Text = "Current Stock is 0";
                }
                else if (txtQty.Text == "")
                {
                    lblQtyMessage.Text = "Please Insert Quantity";
                }
                else if (txtQty.Text == "0")
                {
                    lblQtyMessage.Text = "Please Insert Quantity Greater Than 0";
                }
                else if (ddlIssuedTo.SelectedIndex == 0)
                {
                    lblIssuedToMsg.Text = "Please Select Employee Name";
                }
            }
        }

        protected void grdIssue_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int rowindex = e.RowIndex;
                DataTable dt = (DataTable)Session["dtinsertproduct"];
                dt.Rows[rowindex].Delete();
                dt.AcceptChanges();
                grdIssue.DataSource = dt;
                Session["dtinsertproduct"] = dt;
                grdIssue.DataBind();
            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (grdIssue.Rows.Count > 0)
            {
                DataTable dtInsertProducts = new DataTable();
                dtInsertProducts = (DataTable)Session["dtinsertproduct"];
                issueaddbl.SaveIssuanceMsater(Convert.ToInt32(ddlIssuedBy.SelectedValue), Convert.ToInt32(ddlIssuedTo.SelectedValue), Convert.ToInt32(ddlbranch.SelectedValue), dtInsertProducts);
                reset();
                lblmsg.Text = "Record Saved Successfully";
            }
            else
            {
                lblerror.Text = "Please Add Products";
                return;
            }
        }

        public void reset()
        {
            Session.Remove("dtinsertproduct");
            ddlType.SelectedValue = "2";
            txtQty.Text = string.Empty;
            ddlIssuedTo.Enabled = true;
            ddlIssuedTo.SelectedIndex = 0;
            txtProdCode.Text = string.Empty;
            ddlProductName.SelectedIndex = 0;
            txtBrandName.Text = string.Empty;
            txtCategoryName.Text = string.Empty;
            txtAvailableStock.Text = string.Empty;
            txtbarcode.Text = string.Empty;
            lblbrerror.Visible = false;
            lblbrerror.Text = string.Empty;
            grdIssue.DataSource = null;
            grdIssue.DataBind();
            ApplyEntryTypeUI();
            PageMode = ' ';
            if (PageMode != 'U')
            {
                lblheading.Text = "Add Issuance";
            }
        }

        protected void btnClear_Click1(object sender, EventArgs e)
        {
            reset();
        }

        protected void btnList_Click(object sender, EventArgs e)
        {
            Response.Redirect("IssuanceViewForm.aspx");
        }

        protected void ddlbranch_SelectedIndexChanged(object sender, EventArgs e) //added this due to 560
        {
            if(ddlProductName != null)
            {
                ddlProductName.SelectedValue = "0";
            }
            txtProdCode.Text = string.Empty;
            txtBrandName.Text = string.Empty;
            txtCategoryName.Text = string.Empty;
            txtAvailableStock.Text = string.Empty;
            txtbarcode.Text = string.Empty;
            lblbrerror.Visible = false;
            lblbrerror.Text = string.Empty;
            GetServicePerson();
            if (ddlIssuedTo != null)
            {
                ddlIssuedTo.SelectedValue = "0";
                ddlIssuedTo.Enabled = true;
            }
            grdIssue.DataSource = null; 
            grdIssue.DataBind();
            Session.Remove("dtinsertproduct");
        }

        protected void txtbarcode_TextChanged(object sender, EventArgs e)
        {
            try
            {
                lblbrerror.Visible = false;
                lblbrerror.Text = string.Empty;
                lblProCodMessage.Text = string.Empty;
                lblAvailStockMsg.Text = string.Empty;

                if (string.IsNullOrWhiteSpace(txtbarcode.Text))
                {
                    ClearProductSelection();
                    return;
                }

                if (string.IsNullOrWhiteSpace(ddlbranch.SelectedValue) || ddlbranch.SelectedValue == "0")
                {
                    lblBranchErr.Text = "Please Select Branch";
                    ClearProductSelection();
                    return;
                }

                DataTable dtBarcode = issueaddbl.GetProductbyBarcode(txtbarcode.Text.Trim());
                if (dtBarcode == null || dtBarcode.Rows.Count == 0)
                {
                    lblbrerror.Visible = true;
                    lblbrerror.Text = "Barcode not found or product not approved";
                    ClearProductSelection();
                    return;
                }

                DataRow productRow = dtBarcode.Rows[0];
                if (!dtBarcode.Columns.Contains("Product_Id") || !dtBarcode.Columns.Contains("Product_Code"))
                {
                    lblbrerror.Visible = true;
                    lblbrerror.Text = "Unable to read product details. Please contact support.";
                    ClearProductSelection();
                    return;
                }

                string productId = GetValueOrEmpty(productRow, "Product_Id");
                if (string.IsNullOrWhiteSpace(productId))
                {
                    lblbrerror.Visible = true;
                    lblbrerror.Text = "Unable to read product details. Please contact support.";
                    ClearProductSelection();
                    return;
                }

                ListItem selectedProduct = ddlProductName.Items.FindByValue(productId);
                if (selectedProduct == null)
                {
                    lblbrerror.Visible = true;
                    lblbrerror.Text = "Product is not available in current issuance list";
                    ClearProductSelection();
                    return;
                }

                ddlProductName.SelectedValue = productId;
                txtProdCode.Text = GetValueOrEmpty(productRow, "Product_Code");
                txtCategoryName.Text = GetValueOrEmpty(productRow, "Category_Name");
                txtBrandName.Text = GetValueOrEmpty(productRow, "BrandName");
                lblBranchErr.Text = string.Empty;

                DataTable dtStock = issueaddbl.GetProductStock(Convert.ToInt32(productId), Convert.ToInt32(ddlbranch.SelectedValue));
                if (dtStock != null && dtStock.Rows.Count > 0 && dtStock.Columns.Contains("Balance"))
                {
                    txtAvailableStock.Text = dtStock.Rows[0]["Balance"].ToString();
                }
                else
                {
                    txtAvailableStock.Text = "0.00";
                }

                txtQty.Focus();
            }
            catch (Exception)
            {
                lblbrerror.Visible = true;
                lblbrerror.Text = "Unable to read product details. Please contact support.";
                ClearProductSelection();
            }
        }
    }
}