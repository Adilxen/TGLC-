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
    public partial class ProductApproval : System.Web.UI.Page
    {
        ProductApprovalBAL proapprovebal = new ProductApprovalBAL();
        private int userId;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null)
            {
                userId = (int)Session["User_Id"];
            }

            if (!Page.IsPostBack)
            {
                GetProductForApproval();
            }
        }

        public void GetProductForApproval()
        {
            DataTable dt = proapprovebal.AdminGetProductsForApproval(); ;
            if (dt != null && dt.Rows.Count > 0)
            {
                grdProduct.DataSource = dt;
                grdProduct.DataBind();
            }
            else
            {
                grdProduct.DataSource = dt;
                grdProduct.DataBind();
                lblNoRecordsFound.Visible = true;
                lblNoRecordsFound.Text = "Sorry! No Records Found";
            }
        }

        protected void grdProduct_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Edit")
            {
                // Get the index of the selected row
                int rowIndex = Convert.ToInt32(e.CommandArgument);

                // Get the HiddenField control in the selected row
                HiddenField hdnProductId = grdProduct.Rows[rowIndex].FindControl("hdnProductId") as HiddenField;

                if (hdnProductId != null)
                {
                    // Get the value of the HiddenField
                    int ProductId = Convert.ToInt32(hdnProductId.Value);
                    proapprovebal.ProductApprove(ProductId);
                    Response.Redirect("ProductApproval.aspx");
                }
            }
        }
    }
}