using MiddleLayer;
using System;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class AddCustomerForm : System.Web.UI.Page
    {
        CustomerInsertBL insertcustomer = new CustomerInsertBL();
        ExecutiveCustomerBL execbl = new ExecutiveCustomerBL();
        private int userId;
        private int CustId;
        private string BranchId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //GetRole();
                GetDate();
                GetCustomerCode();
                GetBranch();
                BindCustomerCategory();
                GetCustomerSource();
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
            if (!IsPostBack)
            {
                if (Session["CustId"] != null && !string.IsNullOrEmpty(Session["CustId"].ToString()))
                {
                    lblheading.Text = "Edit Customer";
                    CustId = Convert.ToInt32(Session["CustId"]);
                    ViewState["CustId"] = CustId;
                    FillCustomerForm();
                }
            }
            else
            {
                CustId = Convert.ToInt32(ViewState["CustId"]);
            }
        }

        public void GetCustomerCode()
        {
            string currentCode = insertcustomer.GetCustomerCode();
            int currentcodeno = int.Parse(currentCode) + 1;
            string newCustomercode = currentcodeno.ToString("000000");
            txtCustCode.Text = newCustomercode;
        }

        public void GetBranch()
        {
            try
            {
                DataTable dt = insertcustomer.GetBranch();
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

        public void GetDate()
        {
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            this.dtRegDate.Text = userTime.Date.ToString("yyyy-MM-dd");
        }

        private void BindCustomerCategory()
        {
            try
            {
                DataTable dt = execbl.GetCustomerCategory();
                DataRow dr = dt.NewRow();
                dr["CategoryName"] = "Please Select";
                dr["CustomerCategoryId"] = 0;
                dt.Rows.InsertAt(dr, 0);

                ddlCustomerCategory.DataSource = dt;
                ddlCustomerCategory.DataTextField = "CategoryName";
                ddlCustomerCategory.DataValueField = "CustomerCategoryId";
                ddlCustomerCategory.DataBind();
            }
            catch
            {
                // If category table isn't deployed yet, keep UI usable
                ddlCustomerCategory.Items.Clear();
                ddlCustomerCategory.Items.Add(new ListItem("Regular", "0"));
            }
        }

        protected void ddlCustomerCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblCategoryMsg.Visible = false;
            lblExecutiveQrMsg.Visible = false;
            pnlExecutiveAssign.Visible = false;

            if (ddlCustomerCategory.SelectedItem == null)
                return;

            if (ddlCustomerCategory.SelectedItem.Text.Equals("Executive", StringComparison.OrdinalIgnoreCase))
            {
                bool isEditMode = (ViewState["CustId"] != null && Convert.ToInt32(ViewState["CustId"]) > 0);
                if (isEditMode)
                {
                    LoadExecutiveProfileForEdit(Convert.ToInt32(ViewState["CustId"]));
                }
                else
                {
                    DataTable dt = execbl.GetUnusedExecutiveQrs(GetEffectiveBranchId(Session), 500);
                    DataRow dr = dt.NewRow();
                    dr["QrCode"] = "Please Select";
                    dr["QrId"] = 0;
                    dt.Rows.InsertAt(dr, 0);

                    EnsureExecutiveQrDropDownDisplayColumn(dt);
                    ddlExecutiveQr.DataSource = dt;
                    ddlExecutiveQr.DataTextField = "QrDisplay";
                    ddlExecutiveQr.DataValueField = "QrId";
                    ddlExecutiveQr.DataBind();

                    pnlExecutiveAssign.Visible = true;
                }
            }
        }

        /// <summary>
        /// Load Customer Source dropdown from database
        /// </summary>
        /// <param name="existingSourceId">For Edit mode: include existing source even if inactive</param>
        public void GetCustomerSource(int? existingSourceId = null)
        {
            try
            {
                DataTable dt = insertcustomer.GetCustomerSource(existingSourceId);
                ddlCustomerSource.DataSource = dt;
                ddlCustomerSource.DataTextField = "Source_Name";
                ddlCustomerSource.DataValueField = "Source_Id";
                ddlCustomerSource.DataBind();
                ddlCustomerSource.Items.Insert(0, new ListItem("Please Select", "0"));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetCustomerSource Error: " + ex.Message);
            }
        }

        public bool InsertCustomer()
        {
            int CustBranchId = Convert.ToInt32(ddlbranch.SelectedValue);
            DateTime CustRegdt = DateTime.Parse(dtRegDate.Text);
            string CustCode = txtCustCode.Text;
            string CustName = txtCustName.Text;
            string CustSOWO = txtSOWO.Text;
            string CustCnic = txtCNICNo.Text;
            string CustMob = txtMobNo.Text;
            int CustSourceId = Convert.ToInt32(ddlCustomerSource.SelectedValue);

            try
            {
                bool isExecutive = (ddlCustomerCategory.SelectedItem != null
                    && ddlCustomerCategory.SelectedItem.Text.Equals("Executive", StringComparison.OrdinalIgnoreCase));
                long selectedQrId = 0;
                if (isExecutive)
                {
                    if (ddlExecutiveQr.SelectedValue == null || !long.TryParse(ddlExecutiveQr.SelectedValue, out selectedQrId) || selectedQrId <= 0)
                    {
                        lblExecutiveQrMsg.Visible = true;
                        lblExecutiveQrMsg.Text = "Please select an UNUSED Executive QR before saving.";
                        return false;
                    }
                }

                DataTable res = insertcustomer.InsertCustomer(CustCode, CustName, CustSOWO, CustMob, CustCnic, CustRegdt, CustBranchId, userId, CustSourceId);

                if (isExecutive && selectedQrId > 0)
                {
                    DataTable dtNew = insertcustomer.FilterCustMob(0, CustMob);
                    if (dtNew == null || dtNew.Rows.Count == 0)
                    {
                        lblExecutiveQrMsg.Visible = true;
                        lblExecutiveQrMsg.Text = "Customer saved but QR assignment could not be completed (customer id not resolved).";
                        return false;
                    }
                    int newCustomerId = Convert.ToInt32(dtNew.Rows[0]["Customer_Id"]);

                    try
                    {
                        execbl.AssignQrToCustomer(newCustomerId, selectedQrId, userId);
                    }
                    catch (Exception exAssign)
                    {
                        lblExecutiveQrMsg.Visible = true;
                        string dbMsg = exAssign.Message;
                        if (dbMsg.IndexOf("already assigned", StringComparison.OrdinalIgnoreCase) >= 0
                            || dbMsg.IndexOf("not Unused", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            lblExecutiveQrMsg.Text = "Selected QR was already assigned by another user. Please choose another UNUSED QR and try again.";
                        }
                        else
                        {
                            lblExecutiveQrMsg.Text = "Executive QR assignment failed: " + dbMsg;
                        }
                        System.Diagnostics.Debug.WriteLine("Executive QR assign failed: " + dbMsg);
                        return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void FillCustomerForm()
        {
            DataTable dt = insertcustomer.FilterCustomer(CustId);
            int newcustomercode;
            try
            {
                foreach (DataRow row in dt.Rows)
                {
                    newcustomercode = Convert.ToInt32(row["Customer_Code"].ToString());
                    txtCustCode.Text = newcustomercode.ToString("000000");
                    txtCustName.Text = row["Customer_Name"].ToString();
                    txtSOWO.Text = row["S/O_W/O"].ToString();
                    txtMobNo.Text = row["Mobile_No"].ToString();
                    txtCNICNo.Text = row["Customer_CNIC"].ToString();
                    dtRegDate.Text = Convert.ToDateTime(row["Registration_Date"]).ToString("yyyy-MM-dd");
                    ddlbranch.SelectedValue = row["Branch_Id"].ToString();

                    if (dt.Columns.Contains("CustomerCategoryId") && row["CustomerCategoryId"] != DBNull.Value)
                    {
                        string catId = row["CustomerCategoryId"].ToString();
                        if (ddlCustomerCategory.Items.FindByValue(catId) != null)
                        {
                            ddlCustomerCategory.SelectedValue = catId;
                        }
                    }

                    if (row["Customer_Source_Id"] != DBNull.Value)
                    {
                        int sourceId = Convert.ToInt32(row["Customer_Source_Id"]);
                        GetCustomerSource(sourceId);
                        ddlCustomerSource.SelectedValue = sourceId.ToString();
                        ddlCustomerSource.Enabled = false;
                    }
                    else
                    {
                        GetCustomerSource();
                        ddlCustomerSource.SelectedValue = "0";
                        ddlCustomerSource.Enabled = true;
                    }
                }

                LoadExecutiveProfileForEdit(CustId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void LoadExecutiveProfileForEdit(int customerId)
        {
            pnlExecutiveAssign.Visible = false;

            if (ddlCustomerCategory.SelectedItem == null) return;
            if (!ddlCustomerCategory.SelectedItem.Text.Equals("Executive", StringComparison.OrdinalIgnoreCase)) return;

            pnlExecutiveAssign.Visible = true;

            try
            {
                DataTable dtUnused = execbl.GetUnusedExecutiveQrs(GetEffectiveBranchId(Session), 500);

                DataTable dtProfile = execbl.GetExecutiveProfileByCustomerId(customerId);
                if (dtProfile != null && dtProfile.Rows.Count > 0)
                {
                    DataRow profile = dtProfile.Rows[0];
                    long currentQrId = Convert.ToInt64(profile["QrId"]);
                    string currentQrCode = Convert.ToString(profile["QrCode"]);

                    DataRow drCurrent = dtUnused.NewRow();
                    drCurrent["QrCode"] = currentQrCode;
                    drCurrent["QrId"] = currentQrId;
                    dtUnused.Rows.InsertAt(drCurrent, 0);

                    ViewState["ExecCurrentQrId"] = currentQrId;
                }
                else
                {
                    DataRow dr = dtUnused.NewRow();
                    dr["QrCode"] = "Please Select";
                    dr["QrId"] = 0;
                    dtUnused.Rows.InsertAt(dr, 0);
                }

                EnsureExecutiveQrDropDownDisplayColumn(dtUnused);
                ddlExecutiveQr.DataSource = dtUnused;
                ddlExecutiveQr.DataTextField = "QrDisplay";
                ddlExecutiveQr.DataValueField = "QrId";
                ddlExecutiveQr.DataBind();
            }
            catch
            {
                // Executive tables may not be deployed yet
            }
        }

        public bool UpdateCustomer()
        {
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            DateTime CustRegdt = DateTime.Parse(dtRegDate.Text);
            DateTime ModifyTime = userTime.Date;
            int CustBranchId = Convert.ToInt32(ddlbranch.SelectedValue);
            string CustCode = txtCustCode.Text;
            string CustName = txtCustName.Text;
            string CustSOWO = txtSOWO.Text;
            string CustCnic = txtCNICNo.Text;
            string CustMob = txtMobNo.Text;

            try
            {
                int Cust_Id = CustId;
                insertcustomer.UpdateCustomer(Cust_Id, CustCode, CustName, CustSOWO, CustMob, CustCnic, CustRegdt, CustBranchId, userId, ModifyTime);

                bool isExecutive = (ddlCustomerCategory.SelectedItem != null
                    && ddlCustomerCategory.SelectedItem.Text.Equals("Executive", StringComparison.OrdinalIgnoreCase));

                if (isExecutive)
                {
                    DataTable dtProfile = execbl.GetExecutiveProfileByCustomerId(Cust_Id);
                    bool hasProfile = (dtProfile != null && dtProfile.Rows.Count > 0);

                    long selectedQrId = 0;
                    if (ddlExecutiveQr.SelectedValue != null)
                        long.TryParse(ddlExecutiveQr.SelectedValue, out selectedQrId);

                    if (!hasProfile && selectedQrId <= 0)
                    {
                        lblExecutiveQrMsg.Visible = true;
                        lblExecutiveQrMsg.Text = "Please select an Executive QR to assign.";
                        return false;
                    }

                    if (selectedQrId > 0)
                    {
                        long currentQrId = 0;
                        if (ViewState["ExecCurrentQrId"] != null)
                            currentQrId = Convert.ToInt64(ViewState["ExecCurrentQrId"]);

                        if (selectedQrId != currentQrId)
                        {
                            try
                            {
                                execbl.AssignQrToCustomer(Cust_Id, selectedQrId, userId);
                            }
                            catch (Exception exAssign)
                            {
                                lblExecutiveQrMsg.Visible = true;
                                string dbMsg = exAssign.Message;
                                if (dbMsg.IndexOf("already assigned", StringComparison.OrdinalIgnoreCase) >= 0
                                    || dbMsg.IndexOf("not Unused", StringComparison.OrdinalIgnoreCase) >= 0)
                                {
                                    lblExecutiveQrMsg.Text = "Selected QR was already assigned. Please choose another UNUSED QR.";
                                }
                                else
                                {
                                    lblExecutiveQrMsg.Text = "Executive QR assignment failed: " + dbMsg;
                                }
                                System.Diagnostics.Debug.WriteLine("Executive QR assign (update) failed: " + dbMsg);
                                return false;
                            }
                        }
                    }
                }
                else
                {
                    try
                    {
                        execbl.UnassignCustomer(Cust_Id, userId);
                    }
                    catch (Exception exDown)
                    {
                        lblCategoryMsg.Visible = true;
                        lblCategoryMsg.Text = "Failed to remove Executive status: " + exDown.Message;
                        System.Diagnostics.Debug.WriteLine("Executive downgrade failed: " + exDown.Message);
                        return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void ResetForm()
        {
            txtCustName.Text = "";
            txtSOWO.Text = "";
            txtMobNo.Text = "";
            txtCNICNo.Text = "";
            Session["CustId"] = "";
            Session["PageMode"] = "A";
            GetCustomerCode();

            GetCustomerSource();
            ddlCustomerSource.SelectedValue = "0";
            ddlCustomerSource.Enabled = true;
            lblCustomerSourceError.Visible = false;
            lblCustomerSourceError.Text = "";

            if (ddlCustomerCategory.Items.Count > 0)
                ddlCustomerCategory.SelectedIndex = 0;
            pnlExecutiveAssign.Visible = false;
            lblExecutiveQrMsg.Visible = false;
            lblCategoryMsg.Visible = false;
            ViewState["ExecCurrentQrId"] = null;

            if ((string)Session["PageMode"] != "U")
            {
                lblheading.Text = "Add Customer";
            }
        }

        protected void btnList_Click(object sender, EventArgs e)
        {
            ViewState["CustId"] = "";
            Session["CustId"] = "";
            Response.Redirect("CustomerViewForm.aspx");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblmsg.Visible = false;
            lblCustomerSourceError.Visible = false;

            if (Page.IsValid)
            {
                try
                {
                    if (Session["PageMode"].ToString() == "A")
                    {
                        if (ddlCustomerSource.SelectedValue == "0" || string.IsNullOrEmpty(ddlCustomerSource.SelectedValue))
                        {
                            lblCustomerSourceError.Text = "Please Select Customer Source";
                            lblCustomerSourceError.Visible = true;
                            return;
                        }

                        if (ddlbranch.SelectedValue != "0")
                        {
                            if (InsertCustomer())
                            {
                                lblmsg.Visible = true;
                                lblmsg.Text = "Customer Register Successfully";
                                ResetForm();
                            }
                        }
                        else
                        {
                            lblmsg.Text = "Please Fill All Fields";
                        }
                    }
                    else if (Session["PageMode"].ToString() == "U")
                    {
                        if (ddlbranch.SelectedValue != "0")
                        {
                            if (UpdateCustomer())
                            {
                                if (ddlCustomerSource.Enabled && ddlCustomerSource.SelectedValue != "0" && !string.IsNullOrEmpty(ddlCustomerSource.SelectedValue))
                                {
                                    int selectedSourceId = Convert.ToInt32(ddlCustomerSource.SelectedValue);
                                    insertcustomer.UpdateCustomerSource(CustId, selectedSourceId, userId);
                                    System.Diagnostics.Debug.WriteLine($"Updated customer source: CustomerId={CustId}, SourceId={selectedSourceId}");
                                }

                                lblmsg.Visible = true;
                                lblmsg.Text = "Customer Updated Successfully";
                                ResetForm();
                            }
                        }
                        else
                        {
                            if (ddlbranch.SelectedValue.Equals("0"))
                            {
                                lblBranchErr.Text = "Please Select Branch";
                            }
                            lblmsg.Text = "Please Fill All Fields";
                        }
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtCustName.Text = "";
            txtSOWO.Text = "";
            txtMobNo.Text = "";
            txtCNICNo.Text = "";
            lblmsg.Visible = false;

            if (ddlCustomerCategory.Items.Count > 0)
                ddlCustomerCategory.SelectedIndex = 0;
            pnlExecutiveAssign.Visible = false;
            lblExecutiveQrMsg.Visible = false;
            lblCategoryMsg.Visible = false;

            if ((string)Session["PageMode"] != "U")
            {
                lblheading.Text = "Add Customer";
                ddlCustomerSource.SelectedValue = "0";
                ddlCustomerSource.Enabled = true;
                lblCustomerSourceError.Visible = false;
                lblCustomerSourceError.Text = "";
            }
        }

        protected void dtValidatorMob_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (Session["PageMode"].ToString() == "A")
            {
                string custMob = txtMobNo.Text.Trim();
                DataTable dt = insertcustomer.FilterCustMob(0, custMob);
                if (dt.Rows.Count > 0)
                {
                    dtValidatorMob.IsValid = false;
                    dtValidatorMob.ErrorMessage = "Mobile No Already Exist";
                    dtValidatorMob.Display = ValidatorDisplay.Dynamic;
                    args.IsValid = false;
                }
                else
                {
                    args.IsValid = true;
                }
            }
            else if (Session["PageMode"].ToString() == "U")
            {
                string custMob = txtMobNo.Text.Trim();
                int Cust_Id = CustId;
                DataTable dt = insertcustomer.FilterCustMob(Cust_Id, "");
                if (dt.AsEnumerable().Any(row => row.Field<string>("Mobile_No") == custMob))
                {
                    args.IsValid = true;
                }
                else
                {
                    DataTable dt1 = insertcustomer.FilterCustMob(0, custMob);
                    if (dt1.Rows.Count > 0)
                    {
                        dtValidatorMob.IsValid = false;
                        dtValidatorMob.ErrorMessage = "Mobile No Already Exist";
                        dtValidatorMob.Display = ValidatorDisplay.Dynamic;
                        args.IsValid = false;
                    }
                    else { args.IsValid = true; }
                }
            }
        }

        protected void dtValidatorCNIC_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (Session["PageMode"].ToString() == "A")
            {
                string custCnic = txtCNICNo.Text.Trim();
                if (custCnic == "") { return; }
                DataTable dt = insertcustomer.FilterCustCNIC(0, custCnic);
                if (dt.Rows.Count > 0)
                {
                    dtValidatorCNIC.IsValid = false;
                    dtValidatorCNIC.ErrorMessage = "CNIC Already Exist";
                    dtValidatorCNIC.Display = ValidatorDisplay.Dynamic;
                    args.IsValid = false;
                }
                else
                {
                    args.IsValid = true;
                }
            }
            else if (Session["PageMode"].ToString() == "U")
            {
                string custCnic = txtCNICNo.Text.Trim();
                int Cust_Id = CustId;
                DataTable dt = insertcustomer.FilterCustCNIC(Cust_Id, "");
                if (dt.AsEnumerable().Any(row => row.Field<string>("Customer_CNIC") == custCnic))
                {
                    args.IsValid = true;
                }
                else
                {
                    DataTable dt1 = insertcustomer.FilterCustCNIC(0, custCnic);
                    if (dt1.Rows.Count > 0)
                    {
                        dtValidatorCNIC.IsValid = false;
                        dtValidatorCNIC.ErrorMessage = "CNIC Already Exist";
                        dtValidatorCNIC.Display = ValidatorDisplay.Dynamic;
                        args.IsValid = false;
                    }
                    else { args.IsValid = true; }
                }
            }
        }
    }
}
