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
    public partial class Deals : System.Web.UI.Page
    {
        DealViewBL dealbl = new DealViewBL();
        DealInsertBL insertdealbl = new DealInsertBL();
        private int userId;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null)
            {
                userId = (int)Session["User_Id"];
            }

            if (!IsPostBack)
            {
                GetDeal();
                GetPageNo();
                GetTotalRecords();
            }

        }

        public void GetDeal()
        {
            grdDeal.DataSource = dealbl.GetDeal();
            grdDeal.DataBind();
        }

        public void GetPageNo()
        {
            DataTable dt = dealbl.GetDeal();
            if (dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0][7].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    // Create a new ListItem object with the page number as the text and value
                    ListItem item = new ListItem(i.ToString(), i.ToString());

                    // Add the new ListItem object to the DropDownList
                    ddlPageNo.Items.Add(item);
                }
            }
            else
            {
                lblPageNo.Visible = true;
                grdDeal.DataSource = null;
                grdDeal.DataBind();
            }
        }

        public void GetTotalRecords()
        {
            DataTable dt = dealbl.GetDeal();
            if (dt.Rows.Count > 0)
            {
                lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][6].ToString();
            }
            else
            {
                return;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (drpsearchby.SelectedValue == "1")
            {
                grdDeal.DataSource = dealbl.SearchFilterDeal(txtSearch.Text, 0, Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdDeal.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdDeal.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][6].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][7].ToString());
                    for (int i = 1; i <= Page; i++)
                    {
                        // Create a new ListItem object with the page number as the text and value
                        ListItem item = new ListItem(i.ToString(), i.ToString());

                        // Add the new ListItem object to the DropDownList
                        ddlPageNo.Items.Add(item);
                        lblNoRecordsFound.Visible = false;
                    }
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    grdDeal.DataSource = null;
                    grdDeal.DataBind();
                    return;
                }
            }
            else if (drpsearchby.SelectedValue == "2")
            {
                if (txtSearch.Text == "Monthly" || txtSearch.Text == "One Time" || txtSearch.Text == "monthly" || txtSearch.Text == "one time")
                {
                    if (txtSearch.Text == "Monthly" || txtSearch.Text == "monthly")
                    {
                        txtSearch.Text = "1";
                    }
                    if (txtSearch.Text == "One Time" || txtSearch.Text == "one time")
                    {
                        txtSearch.Text = "2";
                    }
                }
                else
                {
                    txtSearch.Text = "3";
                }
                grdDeal.DataSource = dealbl.SearchFilterDeal("", Convert.ToInt32(txtSearch.Text), Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdDeal.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdDeal.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][6].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][7].ToString());
                    for (int i = 1; i <= Page; i++)
                    {
                        // Create a new ListItem object with the page number as the text and value
                        ListItem item = new ListItem(i.ToString(), i.ToString());

                        // Add the new ListItem object to the DropDownList
                        ddlPageNo.Items.Add(item);
                        lblNoRecordsFound.Visible = false;
                    }
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    grdDeal.DataSource = null;
                    grdDeal.DataBind();
                    return;
                }
            }
            else
            {
                grdDeal.DataSource = dealbl.SearchFilterDeal("", 0, Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdDeal.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdDeal.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][6].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][7].ToString());
                    for (int i = 1; i <= Page; i++)
                    {
                        // Create a new ListItem object with the page number as the text and value
                        ListItem item = new ListItem(i.ToString(), i.ToString());

                        // Add the new ListItem object to the DropDownList
                        ddlPageNo.Items.Add(item);
                        lblNoRecordsFound.Visible = false;
                    }
                }
                else
                {
                    lblNoRecordsFound.Visible = true;
                    grdDeal.DataSource = null;
                    grdDeal.DataBind();
                    return;
                }
            }
        }

        protected void ddlPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpsearchby.SelectedValue == "1")
            {
                grdDeal.DataSource = dealbl.SearchFilterDeal(txtSearch.Text, 0, Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdDeal.DataBind();
            }
            else if (drpsearchby.SelectedValue == "2")
            {
                if (txtSearch.Text == "Monthly" || txtSearch.Text == "One Time" || txtSearch.Text == "monthly" || txtSearch.Text == "one time")
                {
                    if (txtSearch.Text == "Monthly" || txtSearch.Text == "monthly")
                    {
                        txtSearch.Text = "1";
                    }
                    if (txtSearch.Text == "One Time" || txtSearch.Text == "one time")
                    {
                        txtSearch.Text = "2";
                    }
                }
                else
                {
                    txtSearch.Text = "3";
                }
                grdDeal.DataSource = dealbl.SearchFilterDeal("", Convert.ToInt32(txtSearch.Text), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdDeal.DataBind();
            }
            else
            {
                grdDeal.DataSource = dealbl.SearchFilterDeal("", 0, Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdDeal.DataBind();
            }
        }

        public void GetPageNoFilter()
        {
            if (drpsearchby.SelectedValue == "1")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = dealbl.SearchFilterDeal(txtSearch.Text, 0, Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][7].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());

                    // Add the new ListItem object to the DropDownList
                    ddlPageNo.Items.Add(item);
                }
            }
            else if (drpsearchby.SelectedValue == "2")
            {
                if (txtSearch.Text == "Monthly" || txtSearch.Text == "One Time" || txtSearch.Text == "monthly" || txtSearch.Text == "one time")
                {
                    if (txtSearch.Text == "Monthly" || txtSearch.Text == "monthly")
                    {
                        txtSearch.Text = "1";
                    }
                    if (txtSearch.Text == "One Time" || txtSearch.Text == "one time")
                    {
                        txtSearch.Text = "2";
                    }
                }
                else
                {
                    txtSearch.Text = "3";
                }
                ddlPageNo.Items.Clear();
                DataTable dt = dealbl.SearchFilterDeal("", Convert.ToInt32(txtSearch.Text), Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][7].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());

                    // Add the new ListItem object to the DropDownList
                    ddlPageNo.Items.Add(item);
                }
            }
            else
            {
                ddlPageNo.Items.Clear();
                DataTable dt = dealbl.SearchFilterDeal("", 0, Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][7].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    ListItem item = new ListItem(i.ToString(), i.ToString());

                    // Add the new ListItem object to the DropDownList
                    ddlPageNo.Items.Add(item);
                }
            }
        }

        protected void drpNoofRecord_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpsearchby.SelectedValue == "1")
            {
                grdDeal.DataSource = dealbl.SearchFilterDeal(txtSearch.Text, 0, Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdDeal.DataBind();
                GetPageNoFilter();
            }
            else if (drpsearchby.SelectedValue == "2")
            {
                if (txtSearch.Text == "Monthly" || txtSearch.Text == "One Time" || txtSearch.Text == "monthly" || txtSearch.Text == "one time")
                {
                    if (txtSearch.Text == "Monthly" || txtSearch.Text == "monthly")
                    {
                        txtSearch.Text = "1";
                    }
                    if (txtSearch.Text == "One Time" || txtSearch.Text == "one time")
                    {
                        txtSearch.Text = "2";
                    }
                }
                else
                {
                    txtSearch.Text = "3";
                }
                grdDeal.DataSource = dealbl.SearchFilterDeal("", Convert.ToInt32(txtSearch.Text), Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdDeal.DataBind();
                GetPageNoFilter();
            }
            else
            {
                grdDeal.DataSource = dealbl.SearchFilterDeal("", 0, Convert.ToInt32(1), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdDeal.DataBind();
                GetPageNoFilter();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            drpsearchby.SelectedIndex = 0;
            txtSearch.Text = string.Empty;
            ddlPageNo.Items.Clear();
            GetDeal();
            GetPageNo();
            GetTotalRecords();
            lblNoRecordsFound.Visible = false;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Session.Remove("DealType");
            Session.Remove("PageMode");
            Response.Redirect("InsertDealFrom.aspx");
        }

        //protected void grdDeal_RowCommand(object sender, GridViewCommandEventArgs e)
        //{
        //    if (e.CommandName == "Edit")
        //    {
        //        int rowindex = Convert.ToInt32(e.CommandArgument);
        //        HiddenField hdnDealid = grdDeal.Rows[rowindex].FindControl("hdnDealid") as HiddenField;

        //        if (hdnDealid != null)
        //        {
        //            int dealid = Convert.ToInt32(hdnDealid.Value);
        //            Session["serviceid"] = dealid;
        //            Session["PageMode"] = Convert.ToChar("U");
        //            Response.Redirect("InsertDealFrom.aspx");
        //        }
        //    }
        //}


        protected void grdDeal_RowEditing(object sender, GridViewEditEventArgs e)
        {
            //grdDeal.EditIndex = e.NewEditIndex;
            //Session["PageMode"] = Convert.ToChar("U");
            //Session["serviceid"] = ((HiddenField)grdDeal.Rows[e.NewEditIndex].Cells[0].FindControl("hdnDealid")).Value;
            //Response.Redirect("InsertDealFrom.aspx");

            grdDeal.EditIndex = e.NewEditIndex;
            Session["PageMode"] = Convert.ToChar("U");
            GridViewRow row = grdDeal.Rows[e.NewEditIndex];
            HiddenField hdnDealid = (HiddenField)row.FindControl("hdnDealid");
            if (hdnDealid != null)
            {
                Session["serviceid"] = hdnDealid.Value;
            }
            Response.Redirect("InsertDealFrom.aspx");
        }

        protected void grdDeal_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                int dealid = Convert.ToInt32(grdDeal.DataKeys[e.RowIndex].Value);

                // Delete the record with the specified employeeId
                insertdealbl.DeleteDeal(dealid, userId);

                // Reload the GridView
                //GetProducts();
                GetDeal();
                GetPageNo();
                GetPageNoFilter();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }

}