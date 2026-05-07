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
    public partial class AddOpeningForm : System.Web.UI.Page
    {
        AddOpenFormBL addopenbl = new AddOpenFormBL();
        private string BranchId;
        private int userId;
        private int Openid;
        char PageMode;
        protected void Page_Load(object sender, EventArgs e)
        {
            PageMode = Convert.ToChar(Session["PageMode"]);
            if (!Page.IsPostBack)
            {
                GetBranch();
            }
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];

                if (Session["UserBranch"].ToString() == "0") //added due to FS-573
                {
                    if (!IsPostBack)
                    {
                        ddlbranch.Enabled = true;
                    }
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
                    GetOpeningCode();
                }
                else
                {
                    lblheading.Text = "Edit Product Adjustment";
                    GetDataForEdit();
                }
            }

        }
        public void GetBranch()
        {
            try
            {
                DataTable dt = addopenbl.GetBranch();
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

        public void GetProducts()
        {
            DataTable products = addopenbl.GetProducts();
            grdPro.DataSource = products;
            grdPro.DataBind();
        }

        public void GetOpeningCode()
        {
            txtCode.Text = addopenbl.GetOpeningCode();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (ddlsearchby.SelectedValue == "1")
            {
                DataTable dtpro = addopenbl.GetProductFilter(txtSearch.Text, "");
                grdPro.DataSource = dtpro;
                grdPro.DataBind();
            }
            else if (ddlsearchby.SelectedValue == "2")
            {
                DataTable dtpro = addopenbl.GetProductFilter("", txtSearch.Text);
                grdPro.DataSource = dtpro;
                grdPro.DataBind();
            }
            else
            {
                GetProducts();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            GetProducts();
            txtSearch.Text = string.Empty;
            ddlsearchby.SelectedIndex = 0;
        }

        protected void chkSelect_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox chkSelect = (CheckBox)sender;
            GridViewRow row = (GridViewRow)chkSelect.NamingContainer;
            Label lblProductCode = (Label)row.FindControl("lblProductCode");
            Label lblProductName = (Label)row.FindControl("lblProductName");

            if (chkSelect.Checked)
            {

                txtProductCode.Text = lblProductCode.Text;
                //Session["checkedCategoryId"] = 
                txtProductName.Text = lblProductName.Text;
                // Uncheck all other checkboxes in the GridView
                foreach (GridViewRow gridViewRow in grdPro.Rows)
                {
                    if (gridViewRow != row)
                    {
                        CheckBox otherCheckbox = (CheckBox)gridViewRow.FindControl("chkSelect");
                        otherCheckbox.Checked = false;
                    }
                }
            }
            else
            {
                txtProductCode.Text = "";
                txtProductName.Text = "";
            }
        }

        public void Reset()
        {
            txtProductCode.Text = string.Empty;
            txtProductName.Text = string.Empty;
            txtQty.Text = "0";
            txtQtyOut.Text = "0";
            ddlOpeningin.SelectedIndex = 0;
            lblMessage.Text = string.Empty;
            lblOpeninginMessage.Text = string.Empty;
            lblProductCodeMessage.Text = string.Empty;
            lblProductNameMessage.Text = string.Empty;
            lblQtyMessage.Text = string.Empty;
            lblQtyOutMessage.Text = string.Empty;
            if (BranchId == "0")
            {
                ddlbranch.Enabled = true;
            }
            lblBranchErrMsg.Text = string.Empty;
            PageMode = ' ';
            if (PageMode != 'U')
            {
                lblheading.Text = "Add Product Adjustment";
            }
            ddlinout.Enabled = true;
            ddlinout.SelectedIndex = 0;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblProductCodeMessage.Text = "";
            lblProductNameMessage.Text = "";
            lblQtyMessage.Text = "";
            lblOpeninginMessage.Text = "";
            lblstockinoutMessage.Text = "";
            lblQtyOutMessage.Text = "";
            lblBranchErrMsg.Text = string.Empty;
            if (PageMode != 'U')
            {
                if (txtProductCode.Text != "" && txtProductName.Text != "" && txtQty.Text != "" && ddlOpeningin.SelectedIndex != 0 && txtQtyOut.Text != "" && ddlinout.SelectedIndex != 0 && ddlbranch.SelectedValue != "0")
                {
                    if (ddlinout.SelectedValue == "1")
                    {

                        if (txtQty.Text == "0")
                        {
                            lblQtyMessage.Text = "Please Insert Quantity Greater Than 0";
                            return;
                        }

                        if (ddlOpeningin.SelectedValue == "1")
                        {

                            int proid = addopenbl.GetProductid(txtProductCode.Text);
                            addopenbl.SaveOpening(txtCode.Text, proid, Convert.ToDecimal(txtQty.Text), 1, Convert.ToInt32(ddlbranch.SelectedValue), userId, 0);//added ddlbranch due to FS - 573
                            Reset();
                            GetOpeningCode();
                            lblMessage.Text = "Record Save Successfully";


                        }
                        else
                        {
                            int proid = addopenbl.GetProductid(txtProductCode.Text);
                            addopenbl.SaveOpening(txtCode.Text, proid, Convert.ToDecimal(txtQty.Text), 2, Convert.ToInt32(ddlbranch.SelectedValue), userId, 0);//added ddlbranch due to FS - 573
                            Reset();
                            GetOpeningCode();
                            lblMessage.Text = "Record Save Successfully";

                        }
                    }

                    if (ddlinout.SelectedValue == "2")
                    {
                        int Productid = addopenbl.GetProductid(txtProductCode.Text);
                        DataTable Bal = addopenbl.GetStockFromInUse(Productid, 0,Convert.ToInt32(ddlbranch.SelectedValue));//added ddlbranch due to FS - 573
                        DataTable bal1 = addopenbl.GetStockFromMasterStock(Productid, Convert.ToInt32(ddlbranch.SelectedValue));//added ddlbranch due to FS - 573


                        if (txtQtyOut.Text == "0")
                        {
                            lblQtyOutMessage.Text = "Please Insert Quantity Greater Than 0";
                            return;
                        }
                        if (ddlOpeningin.SelectedValue == "1")
                        {
                            if (Convert.ToDecimal(bal1.Rows[0]["Balance"].ToString()) < Convert.ToDecimal(txtQtyOut.Text))
                            {
                                lblQtyOutMessage.Text = "Please Insert Quantity Less Than Remaining Stock:" + bal1.Rows[0]["Balance"].ToString();
                                return;
                            }
                            int proid = addopenbl.GetProductid(txtProductCode.Text);
                            addopenbl.SaveOpening(txtCode.Text, proid, 0, 1, Convert.ToInt32(ddlbranch.SelectedValue), userId, Convert.ToDecimal(txtQtyOut.Text));//added ddlbranch due to FS - 573
                            Reset();
                            GetOpeningCode();
                            lblMessage.Text = "Record Save Successfully";

                        }
                        else
                        {
                            if (Convert.ToDecimal(Bal.Rows[0]["Bal"].ToString()) < Convert.ToDecimal(txtQtyOut.Text))
                            {
                                lblQtyOutMessage.Text = "Please Insert Quantity Less Than or Equal To Remaining Qty:" + Bal.Rows[0]["Bal"].ToString();
                                return;
                            }
                            int proid = addopenbl.GetProductid(txtProductCode.Text);
                            addopenbl.SaveOpening(txtCode.Text, proid, 0, 2, Convert.ToInt32(ddlbranch.SelectedValue), userId, Convert.ToDecimal(txtQtyOut.Text));//added ddlbranch due to FS - 573
                            Reset();
                            GetOpeningCode();
                            lblMessage.Text = "Record Save Successfully";
                        }
                    }

                }
                else
                {
                    if (txtProductCode.Text == "")
                    {
                        lblProductCodeMessage.Text = "Please Select Product First";
                    }
                    if (txtProductName.Text == "")
                    {
                        lblProductNameMessage.Text = "Please Select Product First";
                    }
                    if (txtQty.Text == "")
                    {
                        lblQtyMessage.Text = "Please Insert Quantity";
                    }
                    if (txtQty.Text == "0" && ddlinout.SelectedValue == "1")
                    {
                        lblQtyMessage.Text = "Please Insert Quantity Greater Than 0";
                    }
                    if (ddlOpeningin.SelectedIndex == 0)
                    {
                        lblOpeninginMessage.Text = "Please Select Opening In Options";
                    }
                    if (ddlinout.SelectedValue == "0")
                    {
                        lblstockinoutMessage.Text = "Please Select Stock In Or Out";
                    }
                    if (txtQtyOut.Text == "")
                    {
                        lblQtyOutMessage.Text = "Please Insert Qty";
                    }
                    if (txtQtyOut.Text == "0" && ddlinout.SelectedValue == "2")
                    {
                        lblQtyOutMessage.Text = "Please Insert Quantity Greater Than 0";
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
                if (txtProductCode.Text != "" && txtProductName.Text != "" && txtQty.Text != "" && ddlOpeningin.SelectedIndex != 0 && ddlbranch.SelectedValue != "0")
                {
                    int Productid = addopenbl.GetProductid(txtProductCode.Text);
                    DataTable Bal = addopenbl.GetStockFromInUse(Productid, 0, Convert.ToInt32(ddlbranch.SelectedValue));//added ddlbranch due to FS - 573
                    DataTable bal1 = addopenbl.GetStockFromMasterStock(Productid, Convert.ToInt32(ddlbranch.SelectedValue));//added ddlbranch due to FS - 573
                    if (ddlinout.SelectedValue == "2" )
                    {
                        if (ddlOpeningin.SelectedValue == "1")
                        {
                            if (Convert.ToDecimal(bal1.Rows[0]["Balance"].ToString()) < Convert.ToDecimal(txtQtyOut.Text))
                            {
                                lblQtyOutMessage.Text = "Please Insert Quantity Less Than Remaining Stock:" + bal1.Rows[0]["Balance"].ToString();
                                return;
                            }
                        }

                        if (ddlOpeningin.SelectedValue == "2")
                        {
                            if (Convert.ToDecimal(Bal.Rows[0]["Bal"].ToString()) < Convert.ToDecimal(txtQtyOut.Text))
                            {
                                lblQtyOutMessage.Text = "Please Insert Quantity Less Than or Equal To Remaining Qty:" + Bal.Rows[0]["Bal"].ToString();
                                return;
                            }
                        }
                    }

                    //int proid = addopenbl.GetProductid(txtProductCode.Text);
                    addopenbl.UpdateData(Convert.ToDecimal(txtQty.Text), userId, Convert.ToInt32(Session["Openid"].ToString()), Convert.ToDecimal(txtQtyOut.Text));
                    Reset();
                    GetOpeningCode();
                    lblMessage.Text = "Record Update Successfully";
                    Session.Remove("PageMode");

                }
                else
                {
                    if (txtProductCode.Text == "")
                    {
                        lblProductCodeMessage.Text = "Please Select Product First";
                    }
                    if (txtProductName.Text == "")
                    {
                        lblProductNameMessage.Text = "Please Select Product First";
                    }
                    if (txtQty.Text == "")
                    {
                        lblQtyMessage.Text = "Please Insert Quantity";
                    }
                    if (txtQty.Text == "0")
                    {
                        lblQtyMessage.Text = "Please Insert Quantity Greater Than 0";
                    }
                    if (ddlOpeningin.SelectedIndex == 0)
                    {
                        lblOpeninginMessage.Text = "Please Select Opening In Options";
                    }
                    if (ddlbranch.SelectedValue == "0")
                    {
                        lblBranchErrMsg.Text = "Please Select Branch";
                    }
                    return;
                }
            }

        }

        public void GetDataForEdit()
        {
            // Check if Session["Openid"] exists and is not null
            if (Session["Openid"] == null)
            {
                lblMessage.Text = "Error: Opening ID not found. Please select a record to edit.";
                return;
            }

            int openid;
            // Safely convert Session["Openid"] to int
            if (!int.TryParse(Session["Openid"].ToString(), out openid))
            {
                lblMessage.Text = "Error: Invalid Opening ID.";
                return;
            }

            DataTable dt = addopenbl.GetDataForEdit(openid);
            
            // Check if DataTable is null or empty
            if (dt == null || dt.Rows.Count == 0)
            {
                lblMessage.Text = "Error: No data found for the selected record.";
                return;
            }

            txtCode.Text = dt.Rows[0]["Opening_No"].ToString();
            txtProductCode.Text = dt.Rows[0]["Product_Code"].ToString();
            txtProductName.Text = dt.Rows[0]["Product_Name"].ToString();
            txtQty.Text = dt.Rows[0]["Qty"].ToString();
            txtQtyOut.Text = dt.Rows[0]["Qty_Out"].ToString();
            ddlOpeningin.SelectedValue = dt.Rows[0]["Opening_In"].ToString();
            ddlbranch.SelectedValue = dt.Rows[0]["Branch"].ToString();
            ddlbranch.Enabled = false;
            ddlOpeningin.Enabled = false;
            if (Convert.ToDecimal(txtQty.Text) == 0 && Convert.ToDecimal(txtQtyOut.Text) > 0 )
            {
                ddlinout.SelectedValue = "2";
                ddlinout.Enabled = false;
                txtQtyOut.Enabled = true;
            }
            if (Convert.ToDecimal(txtQty.Text) > 0 && Convert.ToDecimal(txtQtyOut.Text) == 0)
            {
                ddlinout.SelectedValue = "1";
                ddlinout.Enabled = false;
                txtQty.Enabled = true;
            }

        }

        protected void btnList_Click(object sender, EventArgs e)
        {
            Session.Remove("PageMode");
            Response.Redirect("OpeningViewForm.aspx");
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            if(BranchId == "0")
            {
                ddlbranch.Enabled = true;
            }
            Session.Remove("PageMode");
            Reset();
            GetOpeningCode();
            GetProducts();

        }

        protected void ddlinout_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlinout.SelectedValue == "1")
            {
                txtQty.Enabled = true;
                txtQtyOut.Enabled = false;
                txtQtyOut.Text = "0";
            }
            else if (ddlinout.SelectedValue == "2")
            {
                txtQtyOut.Enabled = true;
                txtQty.Enabled = false;
                txtQty.Text = "0";
            }
            else
            {
                txtQty.Enabled = false;
                txtQtyOut.Enabled = false;
                txtQty.Text = "0";
                txtQtyOut.Text = "0";
            }
        }
    }
}