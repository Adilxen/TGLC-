using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using MiddleLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace Salon_Portal
{
    public partial class ProductCatViewForm : System.Web.UI.Page
    {
        ProductCatViewBL ProductCatBLobj = new ProductCatViewBL();
        ProductCatDeleteBL ProdCatDelBLobj = new ProductCatDeleteBL();
        private int userId;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null)
            {
                userId = (int)Session["User_Id"];
            }
            if (!Page.IsPostBack)
            {
                GetServiceCat();
            }
            if (!IsPostBack)
            {
                GetPageNo();
            }
        }
        public void GetServiceCat()
        {
            DataTable dt = ProductCatBLobj.AdminGetProductCat();
            if (dt != null && dt.Rows.Count > 0)
            {
                grdPCategory.DataSource = dt;
                grdPCategory.DataBind();
            }
            else
            {
                grdPCategory.DataSource = dt;
                grdPCategory.DataBind();
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
            }
        }
        public void GetPageNo()
        {
            ddlPageNo.Items.Clear();
            lblRecordCount.Text = "Record Count: ";
            DataTable dt = ProductCatBLobj.AdminGetProductCat();
            if (dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0][6].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
                int RecordCount = Convert.ToInt32(dt.Rows[0][5].ToString());
                lblRecordCount.Text += " " + RecordCount.ToString();
            }
            else
            {
                ListItem item = new ListItem("1", "1");
                ddlPageNo.Items.Add(item);
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
            }
        }
        public DataTable GetPageNoFilter()
        {
            String PageNo = ddlPageNo.SelectedValue;
            ddlPageNo.Items.Clear();
            lblRecordCount.Text = "Record Count: ";
            String NoofRecord = drpNoofRecord.SelectedValue;
            DataTable dt = ProductCatBLobj.FilterCategory1(Convert.ToInt32(PageNo), Convert.ToInt32(NoofRecord));
            if (dt != null && dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0][6].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
                // Restore the selected value
                ddlPageNo.SelectedValue = PageNo;

                int RecordCount = Convert.ToInt32(dt.Rows[0][5].ToString());
                lblRecordCount.Text += " " + RecordCount.ToString();
                return dt;
            }
            else
            {
                ListItem item = new ListItem("1", "1");
                ddlPageNo.Items.Add(item);
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
                return dt;
            }
        }
        public void ResetSearch()
        {
            drpSearchby.SelectedIndex = 0;
            txtSearch.Text = "";
            lblNoRecordsFound.Visible = false;
            GetServiceCat();
        }
        public void ResetPagination()
        {
            ddlPageNo.SelectedValue = "1";
            drpNoofRecord.SelectedValue = "10";
        }
        public void GetPageNoOnSearch(DataTable dt)
        {
            ddlPageNo.Items.Clear();
            lblRecordCount.Text = "Record Count: ";
            if (dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0][6].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
                int RecordCount = Convert.ToInt32(dt.Rows[0][5].ToString());
                lblRecordCount.Text += " " + RecordCount.ToString();
            }
            else
            {
                ListItem item = new ListItem("1", "1");
                ddlPageNo.Items.Add(item);
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
            }
        }
        protected void grdPCategory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Edit")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                HiddenField hdnCategoryId = grdPCategory.Rows[rowIndex].FindControl("hdnCategoryId") as HiddenField;
                if (hdnCategoryId != null)
                {
                    int CategoryId = Convert.ToInt32(hdnCategoryId.Value);
                    Session["PageMode"] = "U";
                    Session["ProdCatId"] = CategoryId;
                    Response.Redirect("~/AddProductCatForm.aspx");
                }
            }
        }
        protected void grdPCategory_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int CategoryId = Convert.ToInt32(grdPCategory.DataKeys[e.RowIndex].Value);
                DataTable dt = ProdCatDelBLobj.DeleteProductCat(CategoryId, userId);
                if (dt.Rows.Count > 0)
                {
                    //This one is running till 19/06/2023 6:33 PM
                    //string script = "alert('Unable to Delete!');";
                    //ClientScript.RegisterStartupScript(this.GetType(), "ShowAlert", script, true);


                    //string script = "window.onload = function() { alert('Unable to Delete!'); };";
                    //ClientScript.RegisterClientScriptBlock(this.GetType(), "popup", script, true);

                    //ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", script, true);

                    //Trying this on Deployment on 19/06/2023 6:35 PM
                    //ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", "swal('Unable to Delete','', 'warning')", true);
                    ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", "swal({ title: 'Unable to Delete', icon: 'warning', button: 'OK', className: 'swal-theme' })", true);
                    return;
                }
                //ResetPagination();
                GetPageNo();
                ResetSearch();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void ddlPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (drpSearchby.SelectedValue == "1")
            {
                dt = ProductCatBLobj.FilterCategory(txtSearch.Text, Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdPCategory.DataSource = dt;
                grdPCategory.DataBind();
            }
            else if (drpSearchby.SelectedValue == "0")
            {
                //ResetSearch();
                drpSearchby.SelectedIndex = 0;
                txtSearch.Text = "";
                lblNoRecordsFound.Visible = false;

                grdPCategory.DataSource = GetPageNoFilter();
                grdPCategory.DataBind();
            }
        }

        protected void drpNoofRecord_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (drpSearchby.SelectedValue == "1")
            {
                dt = ProductCatBLobj.FilterCategory(txtSearch.Text, Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdPCategory.DataSource = dt;
                grdPCategory.DataBind();
                GetPageNoOnSearch(dt);
            }
            else if (drpSearchby.SelectedValue == "0")
            {
                ResetSearch();
                ddlPageNo.SelectedValue = "1";
                grdPCategory.DataSource = GetPageNoFilter();
                grdPCategory.DataBind();
            }
        }
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (drpSearchby.SelectedValue == "0")
            {
                dt = ProductCatBLobj.FilterCategory("", Convert.ToInt32(1), Convert.ToInt32(10));
                grdPCategory.DataSource = dt;
                grdPCategory.DataBind();
                ResetPagination();
                GetPageNo();
            }
            if (drpSearchby.SelectedValue == "1")
            {
                dt = ProductCatBLobj.FilterCategory(txtSearch.Text, Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdPCategory.DataSource = dt;
                grdPCategory.DataBind();
                ResetPagination();
                GetPageNoOnSearch(dt);
            }
            if (grdPCategory.Rows.Count == 0)
            {
                ResetPagination();
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
                lblRecordCount.Text = "Record Count: ";
            }
            else
            {
                lblNoRecordsFound.Visible = false;
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ResetPagination();
            ResetSearch();
            GetPageNo();
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Session["ProdCatId"] = "";
            Session["PageMode"] = "A";
            Response.Redirect("AddProductCatForm.aspx");
        }
    }
}