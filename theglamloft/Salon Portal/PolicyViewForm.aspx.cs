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
    public partial class PolicyViewForm : System.Web.UI.Page
    {
        PolicyViewFormBL pvfbl = new PolicyViewFormBL();
        private string BranchId;
        private int userId;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];
                BranchId = (string)Session["UserBranch"];
            }

            if (!Page.IsPostBack)
            {
                GetData();
                GetPageNo();
                GetTotalRecords();
            }
        }


        public void GetData()
        {
            DataTable dt = pvfbl.GetPolicyData(Convert.ToInt32(BranchId));
            grdPolicy.DataSource = dt;
            grdPolicy.DataBind();
        }

        public void GetPageNo()
        {
            ddlPageNo.Items.Clear();
            DataTable dt = pvfbl.GetPolicyData(Convert.ToInt32(BranchId));
            if (dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0][10].ToString());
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
                lblNoRecordsFound.Visible = true;
                grdPolicy.DataSource = null;
                grdPolicy.DataBind();
            }
        }

        public void GetTotalRecords()
        {
            DataTable dt = pvfbl.GetPolicyData(Convert.ToInt32(BranchId));
            if (dt.Rows.Count > 0)
            {
                lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][9].ToString();
            }
            else
            {
                return;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdPolicy.DataSource = pvfbl.PolicySearchFilter(0, txtSearch.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdPolicy.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdPolicy.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][9].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][10].ToString());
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
                    grdPolicy.DataSource = null;
                    grdPolicy.DataBind();
                    return;
                }
            }
            else
            {
                grdPolicy.DataSource = pvfbl.PolicySearchFilter(0, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                DataTable dt = (DataTable)grdPolicy.DataSource;
                if (dt.Rows.Count > 0)
                {
                    grdPolicy.DataBind();
                    lblRecordCount.Text = "Total Records: " + "" + dt.Rows[0][9].ToString();
                    ddlPageNo.Items.Clear();
                    int Page = Convert.ToInt32(dt.Rows[0][10].ToString());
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
                    grdPolicy.DataSource = null;
                    grdPolicy.DataBind();
                    return;
                }
            }
        }


        public void GetPageNoFilter()
        {
            if (drpSearchby.SelectedValue == "1")
            {
                ddlPageNo.Items.Clear();
                DataTable dt = pvfbl.PolicySearchFilter(0, txtSearch.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][10].ToString());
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
                ddlPageNo.Items.Clear();
                DataTable dt = pvfbl.PolicySearchFilter(0, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                int Page = Convert.ToInt32(dt.Rows[0][10].ToString());
                for (int i = 1; i <= Page; i++)
                {
                    // Create a new ListItem object with the page number as the text and value
                    ListItem item = new ListItem(i.ToString(), i.ToString());

                    // Add the new ListItem object to the DropDownList
                    ddlPageNo.Items.Add(item);
                }
            }
        }

        protected void ddlPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdPolicy.DataSource = pvfbl.PolicySearchFilter(0, txtSearch.Text, Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdPolicy.DataBind();
                
            }
            else
            {
                grdPolicy.DataSource = pvfbl.PolicySearchFilter(0, "", Convert.ToInt32(BranchId), Convert.ToInt32(ddlPageNo.SelectedValue), Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdPolicy.DataBind();
           
            }
        }

        protected void drpNoofRecord_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "1")
            {
                grdPolicy.DataSource = pvfbl.PolicySearchFilter(0, txtSearch.Text, Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdPolicy.DataBind();
                GetPageNoFilter();
            }
            else
            {
                grdPolicy.DataSource = pvfbl.PolicySearchFilter(0, "", Convert.ToInt32(BranchId), 1, Convert.ToInt32(drpNoofRecord.SelectedValue));
                grdPolicy.DataBind();
                GetPageNoFilter();
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            drpSearchby.SelectedIndex = 0;
            txtSearch.Text = "";
            GetData();
            GetPageNo();
            GetTotalRecords();
            drpNoofRecord.SelectedIndex = 0;
            ddlPageNo.SelectedIndex = 0;
            lblNoRecordsFound.Visible = false; //added due to FS - 565
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Session.Remove("PageMode");
            Response.Redirect("AddPolicyForm.aspx");
        }

        protected void grdPolicy_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int PolicyId = Convert.ToInt32(grdPolicy.DataKeys[e.RowIndex].Value);
            pvfbl.DeletePolicy(PolicyId, Convert.ToInt32(userId));
            DataTable dt = pvfbl.GetPolicyDataForEmployeeid(PolicyId);
            pvfbl.DeleteEmployeeInOutTime(Convert.ToInt32(dt.Rows[0]["Employee_Id"].ToString()));
            GetData();
            GetPageNo();
            GetTotalRecords();
        }

        protected void grdPolicy_RowEditing(object sender, GridViewEditEventArgs e)
        {
            grdPolicy.EditIndex = e.NewEditIndex;
            Session["PageMode"] = Convert.ToChar("U");
            Session["policyid"] = ((HiddenField)grdPolicy.Rows[e.NewEditIndex].Cells[0].FindControl("hdnPolicyid")).Value;
            Response.Redirect("AddPolicyForm.aspx");
        }
    }
}