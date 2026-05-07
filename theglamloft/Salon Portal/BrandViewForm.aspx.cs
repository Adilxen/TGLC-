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
    public partial class BrandViewForm : System.Web.UI.Page
    {
        BrandViewBL BrandBLobj = new BrandViewBL();
        BrandDeleteBL BrandDelBLobj = new BrandDeleteBL();
        private int userId;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null)
            {
                userId = (int)Session["User_Id"];
            }
            if (!Page.IsPostBack)
            {
                GetBrands();
            }
            if (!IsPostBack)
            {
                GetPageNo();
            }
        }
        public void GetBrands()
        {
            DataTable dt = BrandBLobj.AdminGetBrands();
            if (dt != null && dt.Rows.Count > 0)
            {
                grdBrand.DataSource = dt;
                grdBrand.DataBind();
            }
            else
            {
                grdBrand.DataSource = dt;
                grdBrand.DataBind();
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
            }
        }
        public void GetPageNo()
        {
            ddlPageNo.Items.Clear();
            lblRecordCount.Text = "Record Count: ";
            DataTable dt = BrandBLobj.AdminGetBrands();
            if (dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0][5].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
                int RecordCount = Convert.ToInt32(dt.Rows[0][4].ToString());
                lblRecordCount.Text += " " + RecordCount.ToString();
            }
            else
            {//this condition added later need to unit test
                ListItem item = new ListItem("1", "1");
                ddlPageNo.Items.Add(item);
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
            }
        }
        public DataTable GetPageNoFilter()
        {
            string PageNo = ddlPageNo.SelectedValue;
            ddlPageNo.Items.Clear();
            lblRecordCount.Text = "Record Count: ";
            string NoofRecord = drpNoofRecord.SelectedValue;
            DataTable dt = BrandBLobj.FilterBrand1(Convert.ToInt32(PageNo), Convert.ToInt32(NoofRecord));
            if (dt != null && dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0][5].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
                // Restore the selected value
                ddlPageNo.SelectedValue = PageNo;

                int RecordCount = Convert.ToInt32(dt.Rows[0][4].ToString());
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
            GetBrands();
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
                int Page = Convert.ToInt32(dt.Rows[0][5].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());
                    ddlPageNo.Items.Add(item);
                }
                int RecordCount = Convert.ToInt32(dt.Rows[0][4].ToString());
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
        protected void grdBrand_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Edit")
            {
                int rowIndex = Convert.ToInt32(e.CommandArgument);
                HiddenField hdnBrandId = grdBrand.Rows[rowIndex].FindControl("hdnBrandId") as HiddenField;

                if (hdnBrandId != null)
                {
                    int BrandId = Convert.ToInt32(hdnBrandId.Value);
                    Session["PageMode"] = "U";
                    Session["BrandId"] = BrandId;
                    Response.Redirect("~/AddBrandForm.aspx");
                }
            }
        }

        protected void grdBrand_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int BrandId = Convert.ToInt32(grdBrand.DataKeys[e.RowIndex].Value);
            DataTable dt = BrandDelBLobj.DeleteBrand(BrandId, userId);
            if (dt.Rows.Count > 0)
            {
                //This one is running till 21/06/2023 4:43 PM, on local its working but on Stage its not.
                //string script = "window.onload = function() { alert('Unable to Delete!'); };";
                //ScriptManager.RegisterStartupScript(this, this.GetType(), "popup", script, true);


                //Trying this on Local on 21/06/2023 4:54 PM
                ClientScript.RegisterClientScriptBlock(this.GetType(), "alert", "swal({ title: 'Unable to Delete', icon: 'warning', button: 'OK'  })", true);
                return;
            }
            GetPageNo();
            ResetSearch();
            ResetPagination();

        }

        protected void ddlPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (drpSearchby.SelectedValue == "1")
            {
                dt = BrandBLobj.FilterBrand(txtSearch.Text, Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdBrand.DataSource = dt;
                grdBrand.DataBind();
            }
            else if (drpSearchby.SelectedValue == "0")
            {
                //ResetSearch();
                drpSearchby.SelectedIndex = 0;
                txtSearch.Text = "";
                lblNoRecordsFound.Visible = false;
                grdBrand.DataSource = GetPageNoFilter();
                grdBrand.DataBind();
            }
        }

        protected void drpNoofRecord_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (drpSearchby.SelectedValue == "1")
            {
                dt = BrandBLobj.FilterBrand(txtSearch.Text, Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdBrand.DataSource = dt;
                grdBrand.DataBind();
                GetPageNoOnSearch(dt);
            }
            else if (drpSearchby.SelectedValue == "0")
            {
                ResetSearch();
                ddlPageNo.SelectedValue = "1";
                grdBrand.DataSource = GetPageNoFilter();
                grdBrand.DataBind();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (drpSearchby.SelectedValue == "0")
            {
                dt = BrandBLobj.FilterBrand("", Convert.ToInt32(1), Convert.ToInt32(10));
                grdBrand.DataSource = dt;
                grdBrand.DataBind();
                ResetPagination();
                GetPageNo();
            }
            if (drpSearchby.SelectedValue == "1")
            {
                dt = BrandBLobj.FilterBrand(txtSearch.Text, Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdBrand.DataSource = dt;
                grdBrand.DataBind();
                ResetPagination();
                GetPageNoOnSearch(dt);
            }
            if (grdBrand.Rows.Count == 0)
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
            Session["BrandId"] = "";
            Session["PageMode"] = "A";
            Response.Redirect("AddBrandForm.aspx");
        }
    }
}