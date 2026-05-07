using MiddleLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Diagnostics;
using System.Globalization;
using System.IO.Packaging;
using System.Linq;
using System.Net.Http;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Security.Principal;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Http.Results;
using System.Web.Script.Serialization;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;
using static Salon_Portal.Common.Cls_Common;
using static System.Data.Entity.Infrastructure.Design.Executor;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace Salon_Portal
{
    public partial class AddServiceSale : System.Web.UI.Page
    {
        AddServiceSaleBL servicesalebl = new AddServiceSaleBL();
        private readonly ExecutiveCustomerBL execbl = new ExecutiveCustomerBL();
        CustomerInsertBL CustomerBl = new CustomerInsertBL();
        AddSubsidiaryFormBL addsubbl = new AddSubsidiaryFormBL();
        string key;
        string MasterCode;
        string ControlCode;
        string NewAccount;
        private string BranchId;
        private int userId;
        DataTable sale;
        char PageMode;
        DataTable Products;
        DataTable Master;
        int seatid;
        string SeatId;
        int seatIdMaster;
        DateTime startTime;
        int branch;
        string servicediscountamount;
        DataTable Appointmentservicetable;
        decimal bankcharges;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Session.Remove("fromdb");
                txtReminingCredit.Text = "0";
                txtPoints.Text = "0";
                rbBookingNo_CheckedChanged(sender, e);
                bankcharges = servicesalebl.TaxCharges("Bank Charges");
                //dtSaleDate.Attributes["min"] = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
                //dtSaleDate.Attributes["max"] = DateTime.Now.ToString("yyyy-MM-dd");

                TimeZoneInfo pstTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Pacific Standard Time");
                TimeZoneInfo pktTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time");
                // Convert current time to PST
                DateTime currentTimePST = TimeZoneInfo.ConvertTime(DateTime.Now, pstTimeZone);
                // Convert PST time to PKT time directly
                DateTime currentTimePKT = TimeZoneInfo.ConvertTime(currentTimePST, pktTimeZone);
                // Calculate the minimum and maximum dates in PKT
                DateTime minDatePKT = currentTimePST.AddHours(12).AddDays(-1); // Add 5 hours for PKT
                DateTime maxDatePKT = currentTimePST.AddHours(12);
                // Set the attributes
                dtSaleDate.Attributes["min"] = minDatePKT.ToString("yyyy-MM-dd");
                dtSaleDate.Attributes["max"] = maxDatePKT.ToString("yyyy-MM-dd");

                // Set the minimum and maximum date values
                //dtSaleDate.Attributes["min"] = DateTime.Now.AddDays(-1).ToString("yyyy-MM-dd");
                //dtSaleDate.Attributes["max"] = DateTime.Now.ToString("yyyy-MM-dd");
            }
            if (!Page.IsPostBack)
            {
                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                dtSaleDate.Text = userTime.ToString("yyyy-MM-dd");
                GetBranch();
                GetPaymentMethod(); //HH:mm:ss tt
                DataTable dt = servicesalebl.GetCustomerName(branch);
                grdCus.DataSource = dt;
                grdCus.DataBind();

            }

            if (Request.QueryString["ditaes"] != null)
            {
                SeatId = Request.QueryString["ditaes"].ToString();
                
                // Priority 1: Set session variables from new query string format (for fast navigation)
                if (Request.QueryString["branch"] != null && Request.QueryString["seatid"] != null)
                {
                    int queryBranch = 0;
                    int querySeatId = 0;
                    if (int.TryParse(Request.QueryString["branch"], out queryBranch) && 
                        int.TryParse(Request.QueryString["seatid"], out querySeatId))
                    {
                        Session["seatbranch"] = queryBranch;
                        Session["seatid"] = querySeatId;
                        Session.Remove("PageMode");
                        Session.Remove("dtinsertsale");
                        Session.Remove("dtinsertproducts");
                    }
                }
                
                // Priority 2: Use session variables if available (most reliable)
                if (Session["seatbranch"] != null && Session["seatid"] != null)
                {
                    branch = (int)Session["seatbranch"];
                    seatIdMaster = (int)Session["seatid"];
                    seatid = seatIdMaster; // Use session seatid instead of parsing ditaes
                }
                else
                {
                    // Priority 3: Fallback to parsing ditaes (old format - may be concatenated)
                    // Note: Old format ditaes=seatid+branch is problematic, but try to parse as integer
                    // This will only work correctly if ditaes contains only seatid (not concatenated)
                    if (int.TryParse(Request.QueryString["ditaes"], out int parsedSeatId))
                    {
                        seatid = parsedSeatId;
                        seatIdMaster = parsedSeatId;
                    }
                }
                
                //PageMode = Convert.ToChar(Session["PageMode" + seatid]);
                if (Convert.ToChar(Session["PageMode" + seatid]) == 'E')
                {
                    if (!IsPostBack)
                    {
                        if (Session["SeatM_" + seatid] != null || Session["SeatS_" + seatid] != null || Session["SeatP_" + seatid] != null)
                        {
                            if (Session["SeatM_" + seatid] != null)
                            {
                                DataTable dtM = (DataTable)Session["SeatM_" + seatid];
                                GetCustomerType();
                                ddlCustomer.SelectedValue = dtM.Rows[0]["Customer_Type"].ToString();
                                string phoneNo = dtM.Rows[0]["Customer_PhoneNo"].ToString();
                                if (phoneNo == "N/A")
                                {
                                    txtPhone.Text = phoneNo;
                                    txtPhone.Enabled = false;
                                    btnDefaultPhone.Enabled = false;
                                    ddlCustomer.Enabled = false;
                                }
                                else
                                {
                                    if (dtM.Rows[0]["Customer_Type"].ToString() == "2")
                                    {
                                        txtPhone.Text = phoneNo;
                                        txtPhone.Enabled = false;
                                        txtRegCustomerName.Enabled = false;
                                        ddlCustomer.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                    }
                                    else
                                    {
                                        txtPhone.Text = phoneNo;
                                        txtRegCustomerName.Enabled = true;
                                        ddlCustomer.Enabled = false;
                                    }

                                }
                                lblstartTime.Text = dtM.Rows[0]["Start_Time"].ToString();
                                txtRegCustomerName.Text = dtM.Rows[0]["Customer_Name"].ToString();
                                txtTotalAmount.Text = dtM.Rows[0]["Total_Amount"].ToString();
                                dtSaleDate.Text = Convert.ToDateTime(dtM.Rows[0]["Sale_Date"]).ToString("yyyy-MM-dd");
                                txtRecAmount.Text = dtM.Rows[0]["Receive_Amount"].ToString();
                                ddlbranch.SelectedValue = dtM.Rows[0]["Branch_Id"].ToString();
                                GetService();
                                ddlService.SelectedValue = dtM.Rows[0]["Service_Id"].ToString();
                                txtPrice.Text = dtM.Rows[0]["Price"].ToString();
                                GetServicePerson();
                                ddlServicePerson.SelectedValue = dtM.Rows[0]["Service_Person_Id"].ToString();
                                GetPaymentMethod();
                                ddlPaymentMethod.SelectedValue = dtM.Rows[0]["PaymentMethod_Id"].ToString();
                                txtbankref.Text = dtM.Rows[0]["Reference_No"].ToString();
                                //code merge
                                txtAppointment.Text = dtM.Rows[0]["Appointment_No"].ToString();
                                txtAdvAmount.Text = dtM.Rows[0]["Advance_Amount"].ToString();
                                txtPoints.Text = dtM.Rows[0]["Points"].ToString();
                                txtredeempoint.Text = dtM.Rows[0]["RedeemPoints"].ToString();
                                txtqr.Text = dtM.Rows[0]["QRCode"].ToString();
                                if (Convert.ToInt32(dtM.Rows[0]["QR"].ToString()) > 0)
                                {
                                    rbqr.Checked = true;
                                }
                                else
                                {
                                    rbmanual.Checked = true;
                                }
                                if (txtAppointment.Text != "")
                                {
                                    string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                    Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                }


                                if (dtM.Rows[0]["PaymentMethod_Id"].ToString() == "2")
                                {
                                    divreferenceNobank.Visible = true;
                                }
                                else if (dtM.Rows[0]["PaymentMethod_Id"].ToString() == "3")
                                {
                                    divreferenceNobank.Visible = true;
                                    divpaymentboth.Visible = true;
                                    txtCash.Text = dtM.Rows[0]["Cash_Amount"].ToString();
                                    txtBank.Text = dtM.Rows[0]["Bank_Amount"].ToString();
                                }
                                else if (dtM.Rows[0]["PaymentMethod_Id"].ToString() == "4")
                                {
                                    lblRecAmount.Text = "Net Receivable Amount";
                                }
                                else if (dtM.Rows[0]["PaymentMethod_Id"].ToString() == "5")
                                {
                                    divcreditcash.Visible = true;
                                    txtcrcash.Text = dtM.Rows[0]["Cash_Amount"].ToString();
                                    txtcrcredit.Text = dtM.Rows[0]["Bank_Amount"].ToString();
                                    lblRecAmount.Text = "Total Amount";
                                }
                                else if (dtM.Rows[0]["PaymentMethod_Id"].ToString() == "6")
                                {
                                    divreferenceNobank.Visible = true;
                                    divcreditbank.Visible = true;
                                    txtcrbank.Text = dtM.Rows[0]["Bank_Amount"].ToString();
                                    txtcrcredit1.Text = dtM.Rows[0]["Credit_Amount"].ToString();
                                    lblRecAmount.Text = "Total Amount";
                                }
                                else if (dtM.Rows[0]["PaymentMethod_Id"].ToString() == "7")
                                {
                                    divreferenceNobank.Visible = true;
                                    divcashbankcredit.Visible = true;
                                    txtcrcash1.Text = dtM.Rows[0]["Cash_Amount"].ToString();
                                    txtcrbank1.Text = dtM.Rows[0]["Bank_Amount"].ToString();
                                    txtcrcredit2.Text = dtM.Rows[0]["Credit_Amount"].ToString();
                                    lblRecAmount.Text = "Total Amount";
                                }
                            }
                            if (Session["SeatS_" + seatid] != null)
                            {
                                DataTable dtS = (DataTable)Session["SeatS_" + seatid];
                                if (dtS.Rows.Count > 0)
                                {
                                    grdSale.DataSource = dtS;
                                    grdSale.DataBind();
                                    Session["dtinsertsale"] = dtS;
                                    masterdetail.Visible = true;
                                    masterButtonsDiv.Visible = true;
                                    masteramountsdiv.Visible = true;

                                    if (txtTotalAmount.Text == "0" || txtTotalAmount.Text == "")
                                    {
                                        decimal totalAmount = dtS.AsEnumerable()
                     .Sum(row => Convert.ToDecimal(row["Price"]));
                                        txtTotalAmount.Text = totalAmount.ToString();
                                    }
                                }

                            }
                            if (Session["SeatP_" + seatid] != null)
                            {
                                DataTable dtP = (DataTable)Session["SeatP_" + seatid];
                                if (dtP != null && dtP.Rows.Count > 0)
                                {
                                    ddlProducts.Enabled = true;
                                    DataTable dt = servicesalebl.GetProducts(Convert.ToInt32(ddlbranch.SelectedValue));
                                    DataRow dr = dt.NewRow();
                                    dr["Product_Name"] = "Please Select Products";
                                    dr["Product_Id"] = "0";
                                    dt.Rows.InsertAt(dr, 0);
                                    ddlProducts.DataSource = dt;
                                    ddlProducts.DataTextField = "Product_Name";
                                    ddlProducts.DataValueField = "Product_Id";
                                    ddlProducts.DataBind();

                                    grdPro.DataSource = dtP;
                                    grdPro.DataBind();
                                    Session["dtinsertproducts"] = dtP;
                                    masterproductdetail.Visible = true;
                                    masteramountsdiv.Visible = true;
                                    txtServiceName.Text = dtP.Rows[0]["Service_Name"].ToString();

                                    decimal totalAmount = 0;
                                    for (int i = 0; i < dtP.Rows.Count; i++)
                                    {
                                        int productId = Convert.ToInt32(dtP.Rows[i]["Product_Id"]);
                                        int noofuse = Convert.ToInt32(dtP.Rows[i]["No_Of_Use"]);
                                        DataTable dt2 = servicesalebl.GetProductCost(productId, Convert.ToInt32(ddlbranch.SelectedValue));

                                        if (dt2 != null && dt2.Rows.Count > 0)
                                        {
                                            decimal result = Convert.ToDecimal(dt2.Rows[0]["Result"]);
                                            totalAmount += (result * noofuse);
                                        }
                                    }
                                    txtcostprod.Text = totalAmount.ToString("F2");
                                    if (txtcostprod.Text != "")
                                    {
                                        divTotalCost.Visible = true;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            //if (txtAppointment.Text != "")
            //{
            //    string script = "<script>document.getElementById('" + btnAppointLookup.ClientID + "').disabled = true;</script>";
            //    Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
            //}
            //else
            //{
            //    string script = "<script>document.getElementById('" + btnAppointLookup.ClientID + "').disabled = false;</script>";
            //    Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
            //}

            //if (!IsPostBack)
            //{
            //    // Set the minimum and maximum date values
            //    dtSaleDate.Attributes["min"] = DateTime.Today.AddDays(-1).ToString("yyyy-MM-dd");
            //    dtSaleDate.Attributes["max"] = DateTime.Today.ToString("yyyy-MM-dd");
            //}
            //if (!Page.IsPostBack)
            //{
            //    dtSaleDate.Text = DateTime.Now.Date.ToString("yyyy-MM-dd");
            //    GetBranch();
            //    GetPaymentMethod();
            //}

            PageMode = Convert.ToChar(Session["PageMode"]);
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];

                if (Session["UserBranch"].ToString() == "0")
                {
                    if (Session["seatbranch"] != null)
                    {
                        int branchid = (int)Session["seatbranch"];
                        ddlbranch.SelectedValue = Convert.ToString(branchid);
                    }
                    //ddlbranch.Enabled = true;
                }
                else
                {
                    BranchId = (string)Session["UserBranch"];
                    ddlbranch.SelectedValue = Convert.ToString(BranchId);
                }
            }

            if (!Page.IsPostBack)
            {
                GetAppointmentLookup();
                GetBookingLookup();
                if (PageMode != 'U')
                {
                    GetCustomerType();
                    if (ddlCustomer.SelectedItem.Value == "1")
                    {
                        // Remove last four items if needed
                        while (ddlPaymentMethod.Items.Count > 4)
                        {
                            ddlPaymentMethod.Items.RemoveAt(ddlPaymentMethod.Items.Count - 1);
                        }
                        GetService();
                        GetServicePerson();
                        if (Session["SeatM_" + seatid] != null || Session["SeatS_" + seatid] != null || Session["SeatP_" + seatid] != null)
                        {
                            if (Session["SeatM_" + seatid] == null)
                            {
                                if (Session["SeatS_" + seatid] != null)
                                {
                                    Session["SeatS_" + seatid] = null;
                                }
                                if (Session["SeatP_" + seatid] != null)
                                {
                                    Session["SeatP_" + seatid] = null;
                                }
                            }
                        }
                    }
                    else if (ddlCustomer.SelectedItem.Value == "2" || ddlCustomer.SelectedItem.Value == "3")
                    {
                        GetService();
                        GetServicePerson();
                        if (Session["SeatM_" + seatid] != null || Session["SeatS_" + seatid] != null || Session["SeatP_" + seatid] != null)
                        {
                            if (Session["SeatM_" + seatid] == null)
                            {
                                if (Session["SeatS_" + seatid] != null)
                                {
                                    Session["SeatS_" + seatid] = null;
                                }
                                if (Session["SeatP_" + seatid] != null)
                                {
                                    Session["SeatP_" + seatid] = null;
                                }
                            }
                        }
                    }
                    else
                    {
                        lblheading.Text = "Service Sale";
                        GetMasterDataForEdit();
                        GetService();
                        GetServicePersonEdit();// yahan pr function change krna hy allpersons dikhany hongy deleted bhi
                        GetDetailDataForEdit();
                        GetServiceProducts();

                        btnSave.Enabled = false;
                        btnClear.Enabled = false;
                        btnClose.Enabled = false;
                        btnAdd.Enabled = false;
                        btnadd1.Enabled = false;
                    }
                }
                else
                {
                    lblheading.Text = "Service Sale";
                    GetMasterDataForEdit();
                    GetService();
                    GetServicePersonEdit();// yahan pr function change krna hy allpersons dikhany hongy deleted bhi
                    GetDetailDataForEdit();
                    GetServiceProducts();

                    btnSave.Enabled = false;
                    btnClear.Enabled = false;
                    btnClose.Enabled = false;
                    btnAdd.Enabled = false;
                    btnadd1.Enabled = false;
                }
            }

            ApplyPaymentSectionVisibility();

        }


        private void LogKv(string key, object val)
        {
            Debug.WriteLine($"[btnSave_Click] {key}: {val}");
        }

        private void LogTable(string label, DataTable dt)
        {
            if (dt == null)
            {
                Debug.WriteLine($"[btnSave_Click] {label}: NULL");
                return;
            }
            Debug.WriteLine($"[btnSave_Click] {label}: Rows={dt.Rows.Count}, Cols={dt.Columns.Count}");
            // Columns
            var cols = string.Join(", ", dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName));
            Debug.WriteLine($"[btnSave_Click] {label}::Columns => {cols}");
            // Rows (all)
            for (int r = 0; r < dt.Rows.Count; r++)
            {
                var pairs = new List<string>();
                foreach (DataColumn c in dt.Columns)
                {
                    var v = dt.Rows[r][c.ColumnName];
                    pairs.Add($"{c.ColumnName}={v}");
                }
                Debug.WriteLine($"[btnSave_Click] {label}::Row[{r}] => {string.Join(" | ", pairs)}");
            }
        }

        private bool HasSelectedServiceOrDealRows()
        {
            try
            {
                DataTable saleRows = Session["SeatS_" + seatid] as DataTable;
                return saleRows != null && saleRows.Rows.Count > 0;
            }
            catch
            {
                return false;
            }
        }

        private void ApplyPaymentSectionVisibility()
        {
            bool showPaymentSection = HasSelectedServiceOrDealRows();
            masteramountsdiv.Visible = showPaymentSection;
            if (showPaymentSection)
            {
                if (!string.IsNullOrWhiteSpace(hdnExecCustomerId.Value))
                {
                    pnlExecutiveDiscountPayment.Visible = true;
                }
            }
            else
            {
                // Discount/payment sections must stay hidden until at least one service/deal line exists.
                pnlExecutiveDiscountPayment.Visible = false;
            }
        }
        public void GetServicePersonEdit()
        {
            DataTable dt = servicesalebl.GetServicePersonEdit(Convert.ToInt32(ddlbranch.SelectedValue));

            DataRow dr = dt.NewRow();
            dr["Employee_Name"] = "Please Select Person";
            dr["Employee_Id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            ddlServicePerson.DataSource = dt;
            ddlServicePerson.DataTextField = "Employee_Name";
            ddlServicePerson.DataValueField = "Employee_Id";
            ddlServicePerson.DataBind();
        }
        public void GetCustomerType()
        {
            ddlCustomer.DataSource = servicesalebl.GetCustomerType();
            ddlCustomer.DataTextField = "Customer_Type_Name";
            ddlCustomer.DataValueField = "Customer_Type_Id";
            ddlCustomer.DataBind();
        }

        public void GetBranch()
        {
            DataTable dt = servicesalebl.GetBranch();
            DataRow dr = dt.NewRow();
            dr["Branch_Name"] = "Please Select An Option";
            dr["Id"] = 0;
            dt.Rows.InsertAt(dr, 0);
            ddlbranch.DataSource = dt;
            ddlbranch.DataTextField = "Branch_Name";
            ddlbranch.DataValueField = "Id";
            ddlbranch.DataBind();
        }

        public void GetService()
        {
            DataTable dt = servicesalebl.GetService();
            DataRow dr = dt.NewRow();
            dr["Service_Name"] = "Please Select Service";
            dr["Service_Id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            ddlService.DataSource = dt;
            ddlService.DataTextField = "Service_Name";
            ddlService.DataValueField = "Service_Id";
            ddlService.DataBind();
        }
        public string GetCustomerCode()
        {
            string currentCode = servicesalebl.GetCustomerCode();
            int currentcodeno = int.Parse(currentCode) + 1;
            string newCustomercode = currentcodeno.ToString("000000");
            return newCustomercode;
        }

        protected void ddlCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlCustomer.SelectedValue == "3")
            {
                btnLookup.Visible = false;
                btnlookup1.Visible = true;
                DataTable dt = servicesalebl.GetEmployeesForSale(branch);
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
                GetPaymentMethod();
                while (ddlPaymentMethod.Items.Count > 7) // You want to remove the last seven items
                {
                    ddlPaymentMethod.Items.RemoveAt(ddlPaymentMethod.Items.Count - 1);
                }

                Session["autoormanual"] = "0";

            }
            else if (ddlCustomer.SelectedValue == "1")
            {
                GetPaymentMethod();
                while (ddlPaymentMethod.Items.Count > 3) // You want to remove the last seven items
                {
                    ddlPaymentMethod.Items.RemoveAt(ddlPaymentMethod.Items.Count - 1);
                }
            }
            else
            {
                btnLookup.Visible = true;
                btnlookup1.Visible = false;
                DataTable dt = servicesalebl.GetCustomerName(branch);
                grdCus.DataSource = dt;
                grdCus.DataBind();
                GetPaymentMethod();
            }
        }

        protected void txtPhone_TextChanged(object sender, EventArgs e)
        {
            lblPhoneMessage.Visible = false;
            string regexPattern = @"^\+92\d{10}$";
            string mobilenumber = txtPhone.Text;
            if (Regex.IsMatch(mobilenumber, regexPattern))
            {
                DataTable dt = servicesalebl.GetCustomer(txtPhone.Text);
                if (dt.Rows.Count > 0)
                {
                    txtRegCustomerName.Text = dt.Rows[0]["Customer_Name"].ToString();
                    txtRegCustomerName.Enabled = false;
                    ddlCustomer.SelectedValue = "2";
                    ddlCustomer.Enabled = false;
                    btnDefaultPhone.Enabled = false;
                    
                    // Set Customer Points and Remaining Credit
                    int customerId = Convert.ToInt32(dt.Rows[0]["Customer_Id"].ToString());
                    txtPoints.Text = Convert.ToString(servicesalebl.GetRemPoints(customerId));
                    decimal remCredit = servicesalebl.GetRemCredit(customerId, 0);
                    txtReminingCredit.Text = remCredit.ToString();
                    
                    // Reload all payment methods for Registered customer
                    GetPaymentMethod();
                }
                else
                {
                    //if the phoneNo entered is not available in database
                    txtRegCustomerName.Text = string.Empty;
                    lblPhoneMessage.Visible = true;
                    lblPhoneMessage.Text = "This Phone No is not Registered";
                    ddlCustomer.SelectedValue = "1";
                    txtRegCustomerName.Enabled = true;
                    ddlCustomer.Enabled = false;
                    btnDefaultPhone.Enabled = true;
                    txtPoints.Text = "0";
                    txtReminingCredit.Text = "0";
                    return;

                }
            }
            else
            {
                txtRegCustomerName.Text = string.Empty;
                lblPhoneMessage.Visible = true;
                lblPhoneMessage.Text = "Please Insert Mobile No as +92xxxxxxxxxx";
                return;
            }
        }

        protected void ddlService_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlService.SelectedValue != "0")
            {
                DataTable dt = servicesalebl.GetServicePrice(Convert.ToInt32(ddlService.SelectedValue));
                if (dt.Rows.Count > 0)
                {
                    txtPrice.Text = dt.Rows[0]["Service_Price"].ToString();
                }
            }
        }


        DataTable GetTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("Service_Id");
            table.Columns.Add("Service_Name");
            table.Columns.Add("Price");
            table.Columns.Add("Service_Person_Id");
            table.Columns.Add("Employee_Name");
            table.Columns.Add("Total_Points");
            table.Columns.Add("Discounted_Price");
            table.Columns.Add("IsNew");
            return table;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            lblCustomerNameMessage.Visible = false;
            lblServiceMessage.Visible = false;
            lblPhoneMessage.Visible = false;
            lblPersonMessage.Visible = false;
            txttipamount.Text = "0";
            if (ddlCustomer.SelectedValue == "1" || ddlCustomer.SelectedValue == "3")
            {
                lblerror.Visible = false;
                string regexPattern = @"^\+92\d{10}$";
                string mobilenumber = txtPhone.Text;
                //if (Regex.IsMatch(mobilenumber, regexPattern) || mobilenumber == "N/A")
                //{
                if (/*txtRegCustomerName.Text != "" && ddlService.SelectedValue != "0" &&*/ ddlServicePerson.SelectedValue != "0")
                {
                    if (Session["SeatS_" + seatid] == null)
                    {
                        sale = GetTable();
                    }
                    else
                    {
                        sale = (DataTable)Session["SeatS_" + seatid];
                        if (sale.Rows.Count > 0)
                        {
                            for (int i = 0; i < sale.Rows.Count; i++)
                            {
                                int Serviceid = Convert.ToInt32(sale.Rows[i]["Service_Id"].ToString());
                                if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                {
                                    lblerror.Visible = true;
                                    lblerror.Text = "Duplicate data cannot be Added.";
                                    return;
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (txtRegCustomerName.Text == "")
                    {
                        lblCustomerNameMessage.Visible = true;
                        lblCustomerNameMessage.Text = "Please Insert Customer Name";
                    }
                    if (ddlService.SelectedValue == "0")
                    {
                        lblServiceMessage.Visible = true;
                        lblServiceMessage.Text = "Please Select Services";
                    }
                    if (ddlServicePerson.SelectedValue == "0")
                    {
                        lblPersonMessage.Visible = true;
                        lblPersonMessage.Text = "Please Select Service Person";
                    }
                    return;
                }
                //}
                //else
                //{
                //    lblPhoneMessage.Visible = true;
                //    lblPhoneMessage.Text = "Please Insert Mobile No as +92xxxxxxxxxx";
                //    return;
                //}
            }
            else
            {
                lblPhoneMessage.Visible = false;
                lblerror.Visible = false;
                lblPersonMessage.Visible = false;

                string regexPattern = @"^\+92\d{10}$";
                string mobilenumber = txtPhone.Text;
                if (Regex.IsMatch(mobilenumber, regexPattern))
                {
                    DataTable dt = servicesalebl.GetCustomer(txtPhone.Text);
                    if (dt.Rows.Count > 0)
                    {
                        txtRegCustomerName.Text = dt.Rows[0]["Customer_Name"].ToString();
                    }
                    else
                    {
                        //if the phoneNo entered is not available in database
                        txtRegCustomerName.Text = string.Empty;
                        lblPhoneMessage.Visible = true;
                        lblPhoneMessage.Text = "This Phone No is not Registered";
                        return;
                    }
                }
                else
                {
                    txtRegCustomerName.Text = string.Empty;
                    lblPhoneMessage.Visible = true;
                    lblPhoneMessage.Text = "Please Insert Mobile No as +92xxxxxxxxxx";
                    return;
                }

                if (txtPhone.Text != "" && ddlService.SelectedValue != "0" && ddlServicePerson.SelectedValue != "0")
                {
                    if (Session["SeatS_" + seatid] == null)
                    {
                        sale = GetTable();
                    }
                    else
                    {
                        sale = (DataTable)Session["SeatS_" + seatid];
                        if (sale.Rows.Count > 0)
                        {
                            for (int i = 0; i < sale.Rows.Count; i++)
                            {
                                int Serviceid = Convert.ToInt32(sale.Rows[i]["Service_Id"].ToString());
                                if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                {
                                    lblerror.Visible = true;
                                    lblerror.Text = "Duplicate data cannot be Added.";
                                    return;
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (txtPhone.Text == "")
                    {
                        lblPhoneMessage.Visible = true;
                        lblPhoneMessage.Text = "Please Insert Phone No";
                    }
                    if (ddlService.SelectedValue == "0")
                    {
                        lblServiceMessage.Visible = true;
                        lblServiceMessage.Text = "Please Select Services";
                    }
                    if (ddlServicePerson.SelectedValue == "0")
                    {
                        lblPersonMessage.Visible = true;
                        lblPersonMessage.Text = "Please Select Service Person";
                    }
                    return;
                }
            }
            masterdetail.Visible = true;
            masteramountsdiv.Visible = true;
            masterButtonsDiv.Visible = true;
            sale.Rows.Add(ddlService.SelectedValue, ddlService.SelectedItem, txtPrice.Text, ddlServicePerson.SelectedValue, ddlServicePerson.SelectedItem, servicesalebl.GetServiceTotalPoints(ddlService.SelectedValue), servicesalebl.GetServiceDiscountPrice(ddlService.SelectedValue), 1);
            grdSale.DataSource = sale;
            grdSale.DataBind();
            decimal totalAmount = sale.AsEnumerable()
                     .Sum(row => Convert.ToDecimal(row["Price"]));
            txtTotalAmount.Text = totalAmount.ToString();
            RecalcBookingAmountsAfterLineItemsChanged();

            int totalpoints = sale.AsEnumerable()
                .Sum(row => Convert.ToInt32(row["Total_Points"]));
            txtredeempoint.Text = totalpoints.ToString();

            Session["validatecoins"] = totalpoints;

            decimal discountamt = sale.AsEnumerable()
.Sum(row => Convert.ToDecimal(row["Discounted_Price"]));
            Session["ServiceDiscountAmount"] = discountamt.ToString();

            txttipamount.Enabled = false;

            if (ddlPaymentMethod.SelectedValue == "9")
            {
                txtRecAmount.Text = Session["ServiceDiscountAmount"] != null ? Session["ServiceDiscountAmount"].ToString() : "0";
            }


            if (txtcostprod.Text != "")
            {
                divTotalCost.Visible = true;
            }
            Session["SeatS_" + seatid] = sale;
            ddlCustomer.Enabled = true;
            //txtCustomerName.Enabled = false;
            txtRegCustomerName.Enabled = true;
            txtPhone.Enabled = true;
            lblerror.Text = string.Empty;
            GetServiceDetail();
            ddlService.SelectedValue = "0";
            ddlServicePerson.SelectedValue = "0";
            txtPrice.Text = string.Empty;


            btnSave_Click(sender, e);
            ApplyPaymentSectionVisibility();
        }

        protected void grdSale_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                lblgrdEditmsg.Visible = false;
                lblerror.Visible = false;
                int rowIndex = e.RowIndex;
                DataTable dt = (DataTable)Session["SeatS_" + seatid];
                DataTable dtexistdata = new DataTable();
                if (Session["SeatP_" + seatid] != null)
                {
                    dtexistdata = (DataTable)Session["SeatP_" + seatid];
                    if (dtexistdata != null && dtexistdata.Rows.Count > 0)
                    {
                        int serviceid = Convert.ToInt32(dt.Rows[rowIndex]["Service_Id"]);
                        foreach (DataRow row in dtexistdata.Rows)
                        {
                            int existserviceid = Convert.ToInt32(row["Service_Id"]);
                            if (existserviceid == serviceid)
                            {
                                lblerror.Visible = true;
                                lblerror.Text = "Please Delete Service's Product First";
                                return;
                            }
                        }
                    }
                }
                dt.Rows[rowIndex].Delete();
                dt.AcceptChanges(); // commit the deletion to the DataTable
                grdSale.DataSource = dt;
                Session["SeatS_" + seatid] = dt;
                grdSale.DataBind();
                decimal totalAmount = dt.AsEnumerable()
       .Sum(row => Convert.ToDecimal(row["Price"]));
                txtTotalAmount.Text = totalAmount.ToString();
                RecalcBookingAmountsAfterLineItemsChanged();
                if (txtcostprod.Text != "")
                {
                    divTotalCost.Visible = true;
                }
                if (dt.Rows.Count < 1)
                {
                    masterdetail.Visible = false;
                    masterproductdetail.Visible = false;
                    masteramountsdiv.Visible = false;
                    masterButtonsDiv.Visible = false;
                }

                ApplyPaymentSectionVisibility();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        DataTable GetTableMaster()
        {
            DataTable table = new DataTable();
            table.Columns.Add("Start_Time");
            table.Columns.Add("Customer_Type");
            table.Columns.Add("Customer_Id");
            table.Columns.Add("Customer_Name");
            table.Columns.Add("Customer_PhoneNo");
            table.Columns.Add("Customer_Code");
            table.Columns.Add("Account_No");
            table.Columns.Add("Branch_Id");
            table.Columns.Add("Service_Id");
            table.Columns.Add("Price");
            table.Columns.Add("Total_Amount");
            table.Columns.Add("Insert_User");
            table.Columns.Add("Service_Person_Id");
            table.Columns.Add("Receive_Amount");
            table.Columns.Add("Sale_Date");
            table.Columns.Add("PaymentMethod_Id");
            table.Columns.Add("Reference_No");
            table.Columns.Add("Cash_Amount");
            table.Columns.Add("Bank_Amount"); //Also use for Credit Amount
            table.Columns.Add("Credit_Amount"); //Also use for Credit Amount
            table.Columns.Add("AccountNoBank");
            table.Columns.Add("Appointment_No");//code merge
            table.Columns.Add("Advance_Amount");
            table.Columns.Add("Points");
            table.Columns.Add("RedeemPoints");
            table.Columns.Add("IsNew");
            table.Columns.Add("QRCode");
            table.Columns.Add("QR");
            table.Columns.Add("Manual");
            return table;
        }
        // 🔧 DEBUG HELPERS
        // Add at top of file if missing:
        // using System.Diagnostics;
        // using System.Web.Script.Serialization;

        private string GetKeyByCoaId(string coaId)
        {
            switch (coaId)
            {
                case "1": return "AA";
                case "2": return "AC";
                case "3": return "AL";
                case "4": return "AI";
                case "5": return "AE";
                default: return string.Empty;
            }
        }

        protected void CustomerRegister(object sender, EventArgs e)
        {
            try
            {
                // 🔹 Get session values safely
                DateTime formattedDate = TimeZoneHelper.ConvertToUserTimeZone(DateTime.Now).Date;

                string agentName = Session["AgentName"]?.ToString() ?? string.Empty;
                string agentPhone = Session["agentPhone"]?.ToString() ?? string.Empty;
                int branchId = Session["UserBranch"] != null ? Convert.ToInt32(Session["UserBranch"]) : 0;
                int userId = Session["User_Id"] != null ? Convert.ToInt32(Session["User_Id"]) : 0;
                string referralCode = Session["referralCode"]?.ToString() ?? string.Empty;

                Debug.WriteLine($"Agent Name: {agentName}, Phone: {agentPhone}, BranchId: {branchId}, UserId: {userId} , referralCode:{referralCode}");

                // 🔹 STEP 1: Get last sale
                DataTable lastSale = servicesalebl.GetLastSaleMasterData();

                if (lastSale != null && lastSale.Rows.Count > 0)
                {
                    DataRow saleRow = lastSale.Rows[0];
                    int lastServiceId = Convert.ToInt32(saleRow["Service_Id"]);
                    decimal lastSaleAmount = Convert.ToDecimal(saleRow["Receive_Amount"]);
                    string saleNo = saleRow["Service_No"].ToString();

                    Debug.WriteLine($"✅ Last Sale Found: Service_Id={lastServiceId}, SaleNo={saleNo}, Amount={lastSaleAmount}");

                    // 🔹 STEP 2: Apply referral code
                    DataTable referralResult = servicesalebl.UseReferralCode(
                        referralCode,
                        txtPhone.Text,
                        1, // CompanyId
                        lastSaleAmount,
                        userId,
                        lastServiceId.ToString()
                    );

                    if (referralResult != null && referralResult.Rows.Count > 0)
                    {
                        DataRow refRow = referralResult.Rows[0];

                        // 🧩 Safe column reading
                        string GetVal(string col) =>
                            referralResult.Columns.Contains(col) ? refRow[col]?.ToString() ?? string.Empty : string.Empty;

                        string success = GetVal("Success");
                        string message = GetVal("Message");
                        string agentId = GetVal("AgentId");
                        string referralId = GetVal("ReferralId");
                        string commission = GetVal("Commission");
                        string points = GetVal("PointsEarned");
                        string discountRate = GetVal("CustomerDiscountRate");

                        Debug.WriteLine("✅ Referral Code Applied Successfully:");
                        Debug.WriteLine($"   Success: {success}");
                        Debug.WriteLine($"   Message: {message}");
                        Debug.WriteLine($"   AgentId: {agentId}");
                        Debug.WriteLine($"   ReferralId: {referralId}");
                        Debug.WriteLine($"   Commission: {commission}");
                        Debug.WriteLine($"   Points Earned: {points}");
                        Debug.WriteLine($"   Discount Rate: {discountRate}");
                    }
                    else
                    {
                        Debug.WriteLine("⚠️ UseReferralCode returned no data or unexpected columns.");
                    }
                }
                else
                {
                    Debug.WriteLine("⚠️ No last sale record found. Skipping referral code usage.");
                }

                // 🔹 STEP 3: Generate subaccount code
                string code = addsubbl.GetCode();
                string newCode = (code == "000")
                    ? "001"
                    : (int.Parse(code) + 1).ToString("D3");

                // 🔹 STEP 4: Check if customer already exists
                DataTable exist = servicesalebl.GetCustomer(agentPhone);
                if (exist.Rows.Count > 0)
                {
                    Debug.WriteLine("⚠️ This customer is already registered.");


                }
                else
                {
                    // 🔹 STEP 5: Insert new customer
                    // Note: This is for referral agent registration - using Walk-in (Source_Id = 6) as default
                    string customerCode = GetCustomerCode();
                    int defaultSourceId = 6; // Walk-in source for referral agents
                    CustomerBl.InsertCustomer(customerCode, agentName, "", agentPhone, "", formattedDate, branchId, userId, defaultSourceId);
                    Debug.WriteLine($"✅ New customer inserted successfully: {customerCode}");


                }

                // 🔹 STEP 6: Get agent sub account details
                DataTable accountDetail = servicesalebl.GetAgentSubAccountDetail();
                if (accountDetail == null || accountDetail.Rows.Count == 0)
                {
                    Debug.WriteLine("⚠️ No Agent Sub Account records found.");
                    return;
                }

                string controlAccountId = accountDetail.Rows[0]["Control_Account_Id"].ToString();
                Debug.WriteLine($"=== Agent Sub Account Detail ===");
                Debug.WriteLine($"ID: {controlAccountId}");

                // 🔹 STEP 7: Get COA Details
                DataTable coaDetail = addsubbl.GetDetailForAccountNo(Convert.ToInt32(controlAccountId));
                string key = string.Empty, masterCode = string.Empty, controlCode = string.Empty;

                if (coaDetail.Rows.Count > 0)
                {
                    string coaId = coaDetail.Rows[0]["COA_ID"].ToString();
                    masterCode = coaDetail.Rows[0]["Master_Account_Code"].ToString();
                    controlCode = coaDetail.Rows[0]["Control_Account_Code"].ToString();

                    key = GetKeyByCoaId(coaId);
                }

                // 🔹 STEP 8: Generate new account number
                DataTable lastAccount = addsubbl.GetLastAccountNo(Convert.ToInt32(controlAccountId));
                string newAccount = (lastAccount.Rows.Count > 0)
                    ? (int.Parse(lastAccount.Rows[0]["Account_No"].ToString()) + 1).ToString("D4")
                    : "0001";

                // 🔹 STEP 9: Check for duplication
                DataTable dupCheck = addsubbl.CheckDuplication(agentName);
                if (dupCheck.Rows.Count > 0)
                {
                    Debug.WriteLine($"⚠️ Account already exists for {agentName}");
                }
                else
                {
                    string accountNo = $"{key}{masterCode}{controlCode}{newAccount}";
                    addsubbl.SaveSubsidiaryAccount(newCode, agentName, Convert.ToInt32(controlAccountId), accountNo, userId);
                    Debug.WriteLine($"✅ Account Created Successfully: {accountNo}");
                    DataTable customer = servicesalebl.GetCustomer(agentPhone);
                    int customerId = Convert.ToInt32(customer.Rows[0]["Customer_Id"]);
                    addsubbl.UpdateCustomerAccountNo(accountNo, customerId);



                }

                Debug.WriteLine("✅ Customer registration completed successfully.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ Exception in CustomerRegister: {ex.Message}");
                throw;
            }
        }






        protected void btnSave_Click(object sender, EventArgs e)
        {
            //-------------------------------------------
            DataTable productlist = (DataTable)Session["SeatP_" + seatid];







            if (productlist != null && productlist.Rows.Count > 0)
            {
                for (int i = 0; i < productlist.Rows.Count; i++)
                {
                    int productid = Convert.ToInt32(productlist.Rows[i]["Product_id"].ToString());
                    int noofuse = Convert.ToInt32(productlist.Rows[i]["No_Of_Use"].ToString());

                    DataTable check = servicesalebl.checkproductstock(productid, noofuse, Convert.ToInt32(ddlbranch.SelectedValue));
                    if (check.Rows.Count > 0)
                    {
                        decimal bal = Convert.ToDecimal(check.Rows[0]["Bal"].ToString());
                        decimal actual = Convert.ToDecimal(check.Rows[0]["actualusage"].ToString());
                        if (bal < actual)
                        {
                            lblmsg.Text = "Product: " + check.Rows[0]["Product_Name"].ToString() + " Remaining Quantity Less Than Actual Usage";
                            lblerror.Text = "";
                            return;
                        }
                    }
                    else
                    {
                        lblmsg.Text = "Please Issue Product First";
                        lblErrorMsg.Text = "";
                        return;
                    }


                }
            }

            //--------------------------------------------------------
            lblErrorMsg.Text = string.Empty;
            bool confirmationValue = false;
            if (hdnConfirmationValue.Value != null && hdnConfirmationValue.Value != string.Empty || hdnConfirmationValue.Value != "")
            {
                confirmationValue = bool.Parse(hdnConfirmationValue.Value);
            }
            if (confirmationValue)
            {
                masterproductdetail.Visible = true;
                hdnConfirmationValue.Value = "false";
                return;
            }
            else
            {
                if (Session["SeatP_" + seatid] != null)
                {
                    DataTable dtInsProd = (DataTable)Session["SeatP_" + seatid];
                    foreach (DataRow row in dtInsProd.Rows)
                    {
                        decimal usageCost = Convert.ToDecimal(row["Product_Usage_Cost"]);
                        if (usageCost == 0)
                        {
                            lblErrorMsg.Visible = true;
                            lblErrorMsg.Text = "Please Receive Product First";

                        }
                    }
                }
                lblmsg.Text = string.Empty;
                lblRecAmountMessage.Visible = false;
                lblBranchErr.Visible = false;
                lbldtSaleDateMessage.Visible = false;
                lblerror1.Visible = false;
                lblerror.Visible = false;
                lblbankrefmsg.Visible = false;
                lblcashmsg.Visible = false;
                lblbankmsg.Visible = false;
                if (PageMode != 'U')
                {
                    DateTime serverTime = DateTime.Now;
                    DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                    if (rbqr.Checked)
                    {
                        Session["CheckAutoManual"] = "1";
                    }
                    else
                    {
                        Session["CheckAutoManual"] = "0";
                    }
                    if (Convert.ToInt32(ddlPaymentMethod.SelectedValue) <= 0)
                    {
                        lblPaymentMethodMessage.Text = "Please select payment method.";
                        lblPaymentMethodMessage.Visible = true;
                        return;
                    }

                    if (ddlbranch.SelectedValue != "0" && dtSaleDate.Text != "" /*&& txtPhone.Text != ""*/)
                    {


                        if (ddlPaymentMethod.SelectedValue == "1")
                        {
                            DataTable dt = servicesalebl.CheckCashSaleAccount("Cash");

                            if (dt.Rows.Count > 0)
                            {
                                if (ddlCustomer.SelectedValue == "1" || ddlCustomer.SelectedValue == "3")
                                {
                                    DataTable dtInsertSale = new DataTable();
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    if (txtPhone.Text == "N/A")
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", receiveAmount, 0, 0, "", txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                        //btnClose.Enabled = false;
                                    }
                                    else
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        string CustomerCode = GetCustomerCode();
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, CustomerCode, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", receiveAmount, 0, 0, "", txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        //code to merge
                                        txtRegCustomerName.Enabled = true;
                                        txtPhone.Enabled = true;
                                        btnDefaultPhone.Enabled = true;
                                        string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                    }
                                    ////btnClose.Enabled = false;
                                    lblmsg.Text = "Record Saved Successfully";
                                    Session.Remove("dtinsertsale");
                                    Session.Remove("dtinsertproducts");
                                }
                                else
                                {
                                    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    DataTable dtInsertSale = new DataTable();
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    if (dt1.Rows.Count > 0)
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)// yahan pr Master session bhi check krwana hy
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", receiveAmount, 0, 0, "", txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                        //btnClose.Enabled = false;
                                    }
                                }
                            }
                            else
                            {
                                lblmsg.Text = "Please Create Cash Subsidiary Account";
                                return;
                            }
                        }



                        else if (ddlPaymentMethod.SelectedValue == "2")
                        {
                            DataTable dt = servicesalebl.CheckCashSaleAccount("Bank");

                            if (dt.Rows.Count > 0)
                            {
                                if (ddlCustomer.SelectedValue == "1" || ddlCustomer.SelectedValue == "3")
                                {
                                    DataTable dtInsertSale = new DataTable();
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    if (txtPhone.Text == "N/A")
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, receiveAmount, 0, "", txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                        //btnClose.Enabled = false;
                                    }
                                    else
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        string CustomerCode = GetCustomerCode();
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, CustomerCode, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, receiveAmount, 0, "", txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                        //btnClose.Enabled = false;
                                    }
                                }
                                else
                                {
                                    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    DataTable dtInsertSale = new DataTable();
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    if (dt1.Rows.Count > 0)
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, receiveAmount, 0, "", txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                        //btnClose.Enabled = false;
                                    }
                                }
                            }
                            else
                            {
                                lblmsg.Text = "Please Create Cash Subsidiary Account";
                                return;
                            }
                        }
                        else if (ddlPaymentMethod.SelectedValue == "3")
                        {

                            DataTable dt = servicesalebl.CheckCashSaleAccount("Cash");
                            DataTable dt2 = servicesalebl.CheckCashSaleAccount("Bank");
                            if (dt.Rows.Count > 0)
                            {
                                if (ddlCustomer.SelectedValue == "1" || ddlCustomer.SelectedValue == "3")
                                {
                                    DataTable dtInsertSale = new DataTable();
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    if (txtPhone.Text == "N/A")
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtCash.Text) ? Convert.ToDecimal(txtCash.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtBank.Text) ? Convert.ToDecimal(txtBank.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, cashAmount, bankAmount, 0, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script1 = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script1);
                                        //btnClose.Enabled = false;
                                    }
                                    else
                                    {
                                        string CustomerCode = GetCustomerCode();
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtCash.Text) ? Convert.ToDecimal(txtCash.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtBank.Text) ? Convert.ToDecimal(txtBank.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, CustomerCode, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, cashAmount, bankAmount, 0, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                    }
                                    lblmsg.Text = "Record Saved Successfully";
                                    Session.Remove("dtinsertsale");
                                    Session.Remove("dtinsertproducts");
                                    //code to merge
                                    txtRegCustomerName.Enabled = false;
                                    txtPhone.Enabled = false;
                                    btnDefaultPhone.Enabled = false;
                                    string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                    Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                    //btnClose.Enabled = false;
                                }
                                else
                                {
                                    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    DataTable dtInsertSale = new DataTable();
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    if (dt1.Rows.Count > 0)
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtCash.Text) ? Convert.ToDecimal(txtCash.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtBank.Text) ? Convert.ToDecimal(txtBank.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, cashAmount, bankAmount, 0, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                        //btnClose.Enabled = false;
                                    }
                                }
                            }
                            else
                            {
                                lblmsg.Text = "Please Create Cash Sale Subsidiary Account";
                                return;
                            }

                        }
                        else if (ddlPaymentMethod.SelectedValue == "4")
                        {
                            DataTable dt = servicesalebl.CheckCashSaleAccount("Sales Receivable");

                            if (dt.Rows.Count > 0)
                            {
                                if (ddlCustomer.SelectedValue == "1" || ddlCustomer.SelectedValue == "3")
                                {
                                    DataTable dtInsertSale = new DataTable();
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    if (txtPhone.Text == "N/A")
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", receiveAmount, 0, 0, "", txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                        //btnClose.Enabled = false;
                                    }
                                    else
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        string CustomerCode = GetCustomerCode();
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, CustomerCode, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", receiveAmount, 0, 0, "", txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                    }
                                    ////btnClose.Enabled = false;
                                    lblmsg.Text = "Record Saved Successfully";
                                    Session.Remove("dtinsertsale");
                                    Session.Remove("dtinsertproducts");
                                }
                                else
                                {
                                    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    DataTable dtInsertSale = new DataTable();
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    if (dt1.Rows.Count > 0)
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)// yahan pr Master session bhi check krwana hy
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", receiveAmount, 0, 0, "", txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                        //btnClose.Enabled = false;
                                    }
                                }
                            }
                            else
                            {
                                lblmsg.Text = "Please Create Cash Subsidiary Account";
                                return;
                            }
                        }


                        else if (ddlPaymentMethod.SelectedValue == "5")
                        {

                            DataTable dt = servicesalebl.CheckCashSaleAccount("Cash");
                            DataTable dt2 = servicesalebl.CheckCashSaleAccount("Sales Receivable");
                            if (dt.Rows.Count > 0)
                            {
                                if (ddlCustomer.SelectedValue == "1" || ddlCustomer.SelectedValue == "3")
                                {
                                    DataTable dtInsertSale = new DataTable();
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    if (txtPhone.Text == "N/A")
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtcrcash.Text) ? Convert.ToDecimal(txtcrcash.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtcrcredit.Text) ? Convert.ToDecimal(txtcrcredit.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, cashAmount, bankAmount, 0, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script1 = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script1);
                                        //btnClose.Enabled = false;
                                    }
                                    else
                                    {
                                        string CustomerCode = GetCustomerCode();
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtcrcash.Text) ? Convert.ToDecimal(txtcrcash.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtcrcredit.Text) ? Convert.ToDecimal(txtcrcredit.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, CustomerCode, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, cashAmount, bankAmount, 0, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                    }
                                    lblmsg.Text = "Record Saved Successfully";
                                    Session.Remove("dtinsertsale");
                                    Session.Remove("dtinsertproducts");
                                    //code to merge
                                    txtRegCustomerName.Enabled = false;
                                    txtPhone.Enabled = false;
                                    btnDefaultPhone.Enabled = false;
                                    string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                    Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                    //btnClose.Enabled = false;
                                }
                                else
                                {
                                    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    DataTable dtInsertSale = new DataTable();
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    if (dt1.Rows.Count > 0)
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtcrcash.Text) ? Convert.ToDecimal(txtcrcash.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtcrcredit.Text) ? Convert.ToDecimal(txtcrcredit.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, cashAmount, bankAmount, 0, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                        //btnClose.Enabled = false;
                                    }
                                }
                            }
                            else
                            {
                                lblmsg.Text = "Please Create Cash Sale Subsidiary Account";
                                return;
                            }

                        }

                        else if (ddlPaymentMethod.SelectedValue == "6")
                        {

                            DataTable dt = servicesalebl.CheckCashSaleAccount("Bank");
                            DataTable dt2 = servicesalebl.CheckCashSaleAccount("Sales Receivable");
                            if (dt.Rows.Count > 0)
                            {
                                if (ddlCustomer.SelectedValue == "1" || ddlCustomer.SelectedValue == "3")
                                {
                                    DataTable dtInsertSale = new DataTable();
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    if (txtPhone.Text == "N/A")
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtcrbank.Text) ? Convert.ToDecimal(txtcrbank.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtcrcredit1.Text) ? Convert.ToDecimal(txtcrcredit1.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, cashAmount, bankAmount, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script1 = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script1);
                                        //btnClose.Enabled = false;
                                    }
                                    else
                                    {
                                        string CustomerCode = GetCustomerCode();
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtcrbank.Text) ? Convert.ToDecimal(txtcrbank.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtcrcredit1.Text) ? Convert.ToDecimal(txtcrcredit1.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, CustomerCode, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, cashAmount, bankAmount, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                    }
                                    lblmsg.Text = "Record Saved Successfully";
                                    Session.Remove("dtinsertsale");
                                    Session.Remove("dtinsertproducts");
                                    //code to merge
                                    txtRegCustomerName.Enabled = false;
                                    txtPhone.Enabled = false;
                                    btnDefaultPhone.Enabled = false;
                                    string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                    Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                    //btnClose.Enabled = false;
                                }
                                else
                                {
                                    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    DataTable dtInsertSale = new DataTable();
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    if (dt1.Rows.Count > 0)
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtcrbank.Text) ? Convert.ToDecimal(txtcrbank.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtcrcredit1.Text) ? Convert.ToDecimal(txtcrcredit1.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, cashAmount, bankAmount, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                        //btnClose.Enabled = false;
                                    }
                                }
                            }
                            else
                            {
                                lblmsg.Text = "Please Create Cash Sale Subsidiary Account";
                                return;
                            }

                        }
                        else if (ddlPaymentMethod.SelectedValue == "7")
                        {

                            DataTable dt = servicesalebl.CheckCashSaleAccount("cash");
                            DataTable dt2 = servicesalebl.CheckCashSaleAccount("bank");
                            DataTable dt3 = servicesalebl.CheckCashSaleAccount("Sales Receivable");
                            if (dt.Rows.Count > 0)
                            {
                                if (ddlCustomer.SelectedValue == "1" || ddlCustomer.SelectedValue == "3")
                                {
                                    DataTable dtInsertSale = new DataTable();
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    if (txtPhone.Text == "N/A")
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtcrcash1.Text) ? Convert.ToDecimal(txtcrcash1.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtcrbank1.Text) ? Convert.ToDecimal(txtcrbank1.Text) : 0;
                                        decimal creditAmount = !string.IsNullOrEmpty(txtcrcredit2.Text) ? Convert.ToDecimal(txtcrcredit2.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, cashAmount, bankAmount, creditAmount, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script1 = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script1);
                                        //btnClose.Enabled = false;
                                    }
                                    else
                                    {
                                        string CustomerCode = GetCustomerCode();
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtcrcash1.Text) ? Convert.ToDecimal(txtcrcash1.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtcrbank1.Text) ? Convert.ToDecimal(txtcrbank1.Text) : 0;
                                        decimal creditAmount = !string.IsNullOrEmpty(txtcrcredit2.Text) ? Convert.ToDecimal(txtcrcredit2.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, CustomerCode, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, cashAmount, bankAmount, creditAmount, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                    }
                                    lblmsg.Text = "Record Saved Successfully";
                                    Session.Remove("dtinsertsale");
                                    Session.Remove("dtinsertproducts");
                                    //code to merge
                                    txtRegCustomerName.Enabled = false;
                                    txtPhone.Enabled = false;
                                    btnDefaultPhone.Enabled = false;
                                    string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                    Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                    //btnClose.Enabled = false;
                                }
                                else
                                {
                                    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    DataTable dtInsertSale = new DataTable();
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    if (dt1.Rows.Count > 0)
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtcrcash1.Text) ? Convert.ToDecimal(txtcrcash1.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtcrbank1.Text) ? Convert.ToDecimal(txtcrbank1.Text) : 0;
                                        decimal creditAmount = !string.IsNullOrEmpty(txtcrcredit2.Text) ? Convert.ToDecimal(txtcrcredit2.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, cashAmount, bankAmount, creditAmount, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                        //btnClose.Enabled = false;
                                    }
                                }
                            }
                            else
                            {
                                lblmsg.Text = "Please Create Cash Sale Subsidiary Account";
                                return;
                            }

                        }
                        else if (ddlPaymentMethod.SelectedValue == "8")
                        {
                            DataTable dt = servicesalebl.CheckCashSaleAccount("cash");
                            DataTable dt2 = servicesalebl.CheckCashSaleAccount("bank");
                            DataTable dt3 = servicesalebl.CheckCashSaleAccount("Sales Receivable");
                            if (dt.Rows.Count > 0)
                            {
                                if (ddlCustomer.SelectedValue == "1" || ddlCustomer.SelectedValue == "3")
                                {
                                    DataTable dtInsertSale = new DataTable();
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    if (txtPhone.Text == "N/A")
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtcrcash1.Text) ? Convert.ToDecimal(txtcrcash1.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtcrbank1.Text) ? Convert.ToDecimal(txtcrbank1.Text) : 0;
                                        decimal creditAmount = !string.IsNullOrEmpty(txtcrcredit2.Text) ? Convert.ToDecimal(txtcrcredit2.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, cashAmount, bankAmount, creditAmount, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script1 = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script1);
                                        //btnClose.Enabled = false;
                                    }
                                    else
                                    {
                                        string CustomerCode = GetCustomerCode();
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtcrcash1.Text) ? Convert.ToDecimal(txtcrcash1.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtcrbank1.Text) ? Convert.ToDecimal(txtcrbank1.Text) : 0;
                                        decimal creditAmount = !string.IsNullOrEmpty(txtcrcredit2.Text) ? Convert.ToDecimal(txtcrcredit2.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, CustomerCode, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, cashAmount, bankAmount, creditAmount, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                    }
                                    lblmsg.Text = "Record Saved Successfully";
                                    Session.Remove("dtinsertsale");
                                    Session.Remove("dtinsertproducts");
                                    //code to merge
                                    txtRegCustomerName.Enabled = false;
                                    txtPhone.Enabled = false;
                                    btnDefaultPhone.Enabled = false;
                                    string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                    Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                    //btnClose.Enabled = false;
                                }
                                else
                                {
                                    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    DataTable dtInsertSale = new DataTable();
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    if (dt1.Rows.Count > 0)
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtcrcash1.Text) ? Convert.ToDecimal(txtcrcash1.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtcrbank1.Text) ? Convert.ToDecimal(txtcrbank1.Text) : 0;
                                        decimal creditAmount = !string.IsNullOrEmpty(txtcrcredit2.Text) ? Convert.ToDecimal(txtcrcredit2.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, cashAmount, bankAmount, creditAmount, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                        //btnClose.Enabled = false;
                                    }
                                }
                            }
                            else
                            {
                                lblmsg.Text = "Please Create Cash Sale Subsidiary Account";
                                return;
                            }
                        }

                        else if (ddlPaymentMethod.SelectedValue == "9")
                        {
                            DataTable dt = servicesalebl.CheckCashSaleAccount("cash");
                            DataTable dt2 = servicesalebl.CheckCashSaleAccount("bank");
                            DataTable dt3 = servicesalebl.CheckCashSaleAccount("Sales Receivable");
                            if (dt.Rows.Count > 0)
                            {
                                if (ddlCustomer.SelectedValue == "1" || ddlCustomer.SelectedValue == "3")
                                {
                                    DataTable dtInsertSale = new DataTable();
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    if (txtPhone.Text == "N/A")
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtcrcash1.Text) ? Convert.ToDecimal(txtcrcash1.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtcrbank1.Text) ? Convert.ToDecimal(txtcrbank1.Text) : 0;
                                        decimal creditAmount = !string.IsNullOrEmpty(txtcrcredit2.Text) ? Convert.ToDecimal(txtcrcredit2.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, cashAmount, bankAmount, creditAmount, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script1 = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script1);
                                        //btnClose.Enabled = false;
                                    }
                                    else
                                    {
                                        string CustomerCode = GetCustomerCode();
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtcrcash1.Text) ? Convert.ToDecimal(txtcrcash1.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtcrbank1.Text) ? Convert.ToDecimal(txtcrbank1.Text) : 0;
                                        decimal creditAmount = !string.IsNullOrEmpty(txtcrcredit2.Text) ? Convert.ToDecimal(txtcrcredit2.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, CustomerCode, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, cashAmount, bankAmount, creditAmount, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                    }
                                    lblmsg.Text = "Record Saved Successfully";
                                    Session.Remove("dtinsertsale");
                                    Session.Remove("dtinsertproducts");
                                    //code to merge
                                    txtRegCustomerName.Enabled = false;
                                    txtPhone.Enabled = false;
                                    btnDefaultPhone.Enabled = false;
                                    string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                    Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                    //btnClose.Enabled = false;
                                }
                                else
                                {
                                    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    DataTable dtInsertSale = new DataTable();
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    if (dt1.Rows.Count > 0)
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtcrcash1.Text) ? Convert.ToDecimal(txtcrcash1.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtcrbank1.Text) ? Convert.ToDecimal(txtcrbank1.Text) : 0;
                                        decimal creditAmount = !string.IsNullOrEmpty(txtcrcredit2.Text) ? Convert.ToDecimal(txtcrcredit2.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, cashAmount, bankAmount, creditAmount, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                        //btnClose.Enabled = false;
                                    }
                                }
                            }
                            else
                            {
                                lblmsg.Text = "Please Create Cash Sale Subsidiary Account";
                                return;
                            }
                        }
                        else if (ddlPaymentMethod.SelectedValue == "10")
                        {
                            DataTable dt = servicesalebl.CheckCashSaleAccount("cash");
                            DataTable dt2 = servicesalebl.CheckCashSaleAccount("bank");
                            DataTable dt3 = servicesalebl.CheckCashSaleAccount("Sales Receivable");
                            if (dt.Rows.Count > 0)
                            {
                                if (ddlCustomer.SelectedValue == "1" || ddlCustomer.SelectedValue == "3")
                                {
                                    DataTable dtInsertSale = new DataTable();
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    if (txtPhone.Text == "N/A")
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtcrcash1.Text) ? Convert.ToDecimal(txtcrcash1.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtcrbank1.Text) ? Convert.ToDecimal(txtcrbank1.Text) : 0;
                                        decimal creditAmount = !string.IsNullOrEmpty(txtcrcredit2.Text) ? Convert.ToDecimal(txtcrcredit2.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, cashAmount, bankAmount, creditAmount, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script1 = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script1);
                                        //btnClose.Enabled = false;
                                    }
                                    else
                                    {
                                        string CustomerCode = GetCustomerCode();
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtcrcash1.Text) ? Convert.ToDecimal(txtcrcash1.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtcrbank1.Text) ? Convert.ToDecimal(txtcrbank1.Text) : 0;
                                        decimal creditAmount = !string.IsNullOrEmpty(txtcrcredit2.Text) ? Convert.ToDecimal(txtcrcredit2.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, CustomerCode, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, cashAmount, bankAmount, creditAmount, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                    }
                                    lblmsg.Text = "Record Saved Successfully";
                                    Session.Remove("dtinsertsale");
                                    Session.Remove("dtinsertproducts");
                                    //code to merge
                                    txtRegCustomerName.Enabled = false;
                                    txtPhone.Enabled = false;
                                    btnDefaultPhone.Enabled = false;
                                    string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                    Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                    //btnClose.Enabled = false;
                                }
                                else
                                {
                                    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    DataTable dtInsertSale = new DataTable();
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    if (dt1.Rows.Count > 0)
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        if (Convert.ToChar(Session["PageMode" + seatid]) != 'E' && Session["SeatM_" + seatid] == null)
                                        {
                                            lblstartTime.Text = userTime.ToString();
                                        }
                                        decimal totalAmount = !string.IsNullOrEmpty(txtTotalAmount.Text) ? Convert.ToDecimal(txtTotalAmount.Text) : 0;
                                        decimal receiveAmount = !string.IsNullOrEmpty(txtRecAmount.Text) ? Convert.ToDecimal(txtRecAmount.Text) : 0;
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        decimal cashAmount = !string.IsNullOrEmpty(txtcrcash1.Text) ? Convert.ToDecimal(txtcrcash1.Text) : 0;
                                        decimal bankAmount = !string.IsNullOrEmpty(txtcrbank1.Text) ? Convert.ToDecimal(txtcrbank1.Text) : 0;
                                        decimal creditAmount = !string.IsNullOrEmpty(txtcrcredit2.Text) ? Convert.ToDecimal(txtcrcredit2.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        Master.Rows.Add(lblstartTime.Text, Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToInt32(ddlService.SelectedValue), txtPrice.Text, totalAmount, userId, Convert.ToInt32(ddlServicePerson.SelectedValue), receiveAmount, /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, cashAmount, bankAmount, creditAmount, dt2.Rows[0]["Account_No"].ToString(), txtAppointment.Text, advanceAmount, txtPoints.Text, txtredeempoint.Text, 1, txtqr.Text, Convert.ToInt32(Session["CheckAutoManual"].ToString()), Convert.ToInt32(Session["CheckAutoManual"].ToString()));
                                        Session["SeatM_" + seatid] = Master;
                                        Session["SeatS_" + seatid] = dtInsertSale;
                                        Session["SeatP_" + seatid] = dtInsertProduct;
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        //code to merge
                                        txtRegCustomerName.Enabled = false;
                                        txtPhone.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                                        //btnClose.Enabled = false;
                                    }
                                }
                            }
                            else
                            {
                                lblmsg.Text = "Please Create Cash Sale Subsidiary Account";
                                return;
                            }
                        }
                        else
                        {
                            if (txtRecAmount.Text == "")
                            {
                                lblRecAmountMessage.Text = "Please Insert Received Amount";
                                lblRecAmountMessage.Visible = true;
                            }
                            decimal receivedAmount = ParseMoney(txtRecAmount.Text);
                            if (receivedAmount < 0)
                            {
                                lblRecAmountMessage.Visible = true;
                                lblRecAmountMessage.Text = "Please Insert Valid Received Amount";
                            }
                            if (ddlbranch.SelectedValue == "0")
                            {
                                lblBranchErr.Visible = true;
                                lblBranchErr.Text = "Please Select Branch";
                            }
                            if (dtSaleDate.Text == "")
                            {
                                lbldtSaleDateMessage.Visible = true;
                                lbldtSaleDateMessage.Text = "Please Select a Date";
                            }
                            if (txtPhone.Text == "")
                            {
                                lblPhoneMessage.Visible = true;
                                lblPhoneMessage.Text = "Please Insert Phone No";
                            }
                            return;
                        }


                    }

                }
            }

        }

        public void GetMasterDataForEdit()
        {
            DataTable dt = servicesalebl.GetMasterDataForEdit(Convert.ToInt32(Session["serviceid"].ToString()));
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows[0]["Customer_Type"].ToString() == "1")
                {
                    GetCustomerType();
                    ddlCustomer.SelectedValue = dt.Rows[0]["Customer_Type"].ToString();
                    /*txtCustomerName.Text*/
                    txtRegCustomerName.Text = dt.Rows[0]["Customer_Name"].ToString();
                    txtTotalAmount.Text = dt.Rows[0]["Total_Amount"].ToString();
                    dtSaleDate.Text = Convert.ToDateTime(dt.Rows[0]["Sale_Date"]).ToString("yyyy-MM-dd");
                    txtRecAmount.Text = dt.Rows[0]["Receive_Amount"].ToString();
                    ddlCustomer.Enabled = false;
                    /*txtCustomerName*/
                    txtRegCustomerName.Enabled = false;
                    dtSaleDate.Enabled = false;
                    txtRecAmount.Enabled = false;
                    masteramountsdiv.Visible = true;
                    btnDefaultPhone.Enabled = false;
                    DataTable dt1 = servicesalebl.GetBranch(dt.Rows[0]["Branch"].ToString());
                    //if (dt.Rows.Count > 0)
                    //{
                    //    txtBranch.Text = dt1.Rows[0]["Branch_Name"].ToString();
                    //}
                    ddlbranch.SelectedValue = dt1.Rows[0]["Id"].ToString();
                    GetServicePersonEdit();//added this to show on view even if employee is deleted.
                    ddlServicePerson.SelectedValue = dt.Rows[0]["Service_Person_Id"].ToString();
                    ddlPaymentMethod.SelectedValue = dt.Rows[0]["PaymentMethod_Id"].ToString();
                    txtbankref.Text = dt.Rows[0]["Reference_No"].ToString();
                    if (txtbankref.Text != "")
                    {
                        divreferenceNobank.Visible = true;
                        txtbankref.Enabled = false;
                    }
                    if (dt.Rows[0]["PaymentMethod_Id"].ToString() == "2")
                    {
                        divreferenceNobank.Visible = true;
                    }
                    else if (dt.Rows[0]["PaymentMethod_Id"].ToString() == "3")
                    {
                        txtCash.Text = dt.Rows[0]["Cash_Amount"].ToString();
                        txtBank.Text = dt.Rows[0]["Bank_Amount"].ToString();
                        txtCash.Enabled = false;
                        txtBank.Enabled = false;
                        divreferenceNobank.Visible = true;
                        divpaymentboth.Visible = true;
                    }
                    else if (dt.Rows[0]["PaymentMethod_Id"].ToString() == "4")
                    {
                        lblRecAmount.Text = "Net Receivable Amount";
                    }
                    else if (dt.Rows[0]["PaymentMethod_Id"].ToString() == "5")
                    {
                        txtcrcash.Text = dt.Rows[0]["Cash_Amount"].ToString();
                        txtcrcredit.Text = dt.Rows[0]["Credit_Amount"].ToString();
                        txtcrcash.Enabled = false;
                        txtcrcredit.Enabled = false;
                        divcreditcash.Visible = true;
                        lblRecAmount.Text = "Total Amount";
                    }
                    else if (dt.Rows[0]["PaymentMethod_Id"].ToString() == "6")
                    {
                        txtcrbank.Text = dt.Rows[0]["Bank_Amount"].ToString();
                        txtcrcredit1.Text = dt.Rows[0]["Credit_Amount"].ToString();
                        txtcrbank.Enabled = false;
                        txtcrcredit1.Enabled = false;
                        divreferenceNobank.Visible = true;
                        divcreditbank.Visible = true;
                        lblRecAmount.Text = "Total Amount";
                    }
                    else if (dt.Rows[0]["PaymentMethod_Id"].ToString() == "7")
                    {
                        txtcrcash1.Text = dt.Rows[0]["Cash_Amount"].ToString();
                        txtcrbank1.Text = dt.Rows[0]["Bank_Amount"].ToString();
                        txtcrcredit2.Text = dt.Rows[0]["Credit_Amount"].ToString();
                        txtcrcash1.Enabled = false;
                        txtcrbank1.Enabled = false;
                        txtcrcredit2.Enabled = false;
                        divreferenceNobank.Visible = true;
                        divcashbankcredit.Visible = true;
                        lblRecAmount.Text = "Total Amount";
                    }
                    //codemerge
                    txtAppointment.Text = dt.Rows[0]["AppointmentNo"].ToString();
                    txtAdvAmount.Text = dt.Rows[0]["Advance_Amount"].ToString();
                    if (txtAppointment.Text != "")
                    {
                        string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                    }
                }
                else
                {
                    GetCustomerType();
                    ddlCustomer.SelectedValue = dt.Rows[0]["Customer_Type"].ToString();
                    ddlCustomer_SelectedIndexChanged(null, EventArgs.Empty);
                    txtRegCustomerName.Text = dt.Rows[0]["Customer_Name"].ToString();
                    if (Convert.ToBoolean(dt.Rows[0]["IsEmployee"].ToString()))
                    {
                        DataTable dt3 = servicesalebl.GetEmployeePhone(Convert.ToInt32(dt.Rows[0]["Customer_id"].ToString()));
                        txtPhone.Text = dt3.Rows[0]["Phone_No"].ToString();
                        ddlCustomer.SelectedValue = "3";
                    }
                    else
                    {
                        DataTable dt2 = servicesalebl.GetUserPhone(Convert.ToInt32(dt.Rows[0]["Customer_id"].ToString()));
                        txtPhone.Text = dt2.Rows[0]["Mobile_No"].ToString();
                    }
                    txtTotalAmount.Text = dt.Rows[0]["Total_Amount"].ToString();
                    dtSaleDate.Text = Convert.ToDateTime(dt.Rows[0]["Sale_Date"]).ToString("yyyy-MM-dd");
                    txtRecAmount.Text = dt.Rows[0]["Receive_Amount"].ToString();
                    DataTable dt1 = servicesalebl.GetBranch(dt.Rows[0]["Branch"].ToString());
                    //if (dt.Rows.Count > 0)
                    //{
                    //    txtBranch.Text = dt1.Rows[0]["Branch_Name"].ToString();
                    //}
                    ddlbranch.SelectedValue = dt1.Rows[0]["Id"].ToString();
                    GetServicePersonEdit();//added this to show on view even if employee is deleted.
                    ddlServicePerson.SelectedValue = dt.Rows[0]["Service_Person_Id"].ToString();
                    ddlPaymentMethod.SelectedValue = dt.Rows[0]["PaymentMethod_Id"].ToString();
                    txtbankref.Text = dt.Rows[0]["Reference_No"].ToString();
                    if (txtbankref.Text != "")
                    {
                        divreferenceNobank.Visible = true;
                        txtbankref.Enabled = false;
                    }
                    if (dt.Rows[0]["PaymentMethod_Id"].ToString() == "2")
                    {
                        divreferenceNobank.Visible = true;
                    }
                    else if (dt.Rows[0]["PaymentMethod_Id"].ToString() == "3")
                    {
                        txtCash.Text = dt.Rows[0]["Cash_Amount"].ToString();
                        txtBank.Text = dt.Rows[0]["Bank_Amount"].ToString();
                        txtCash.Enabled = false;
                        txtBank.Enabled = false;
                        divreferenceNobank.Visible = true;
                        divpaymentboth.Visible = true;
                    }
                    else if (dt.Rows[0]["PaymentMethod_Id"].ToString() == "4")
                    {
                        lblRecAmount.Text = "Net Receivable Amount";
                    }
                    else if (dt.Rows[0]["PaymentMethod_Id"].ToString() == "5")
                    {
                        txtcrcash.Text = dt.Rows[0]["Cash_Amount"].ToString();
                        txtcrcredit.Text = dt.Rows[0]["Credit_Amount"].ToString();
                        txtcrcash.Enabled = false;
                        txtcrcredit.Enabled = false;
                        divcreditcash.Visible = true;
                        lblRecAmount.Text = "Total Amount";
                    }
                    else if (dt.Rows[0]["PaymentMethod_Id"].ToString() == "6")
                    {
                        txtcrbank.Text = dt.Rows[0]["Bank_Amount"].ToString();
                        txtcrcredit1.Text = dt.Rows[0]["Credit_Amount"].ToString();
                        txtcrbank.Enabled = false;
                        txtcrcredit1.Enabled = false;
                        divreferenceNobank.Visible = true;
                        divcreditbank.Visible = true;
                        lblRecAmount.Text = "Total Amount";
                    }
                    else if (dt.Rows[0]["PaymentMethod_Id"].ToString() == "7")
                    {
                        txtcrcash1.Text = dt.Rows[0]["Cash_Amount"].ToString();
                        txtcrbank1.Text = dt.Rows[0]["Bank_Amount"].ToString();
                        txtcrcredit2.Text = dt.Rows[0]["Credit_Amount"].ToString();
                        txtcrcash1.Enabled = false;
                        txtcrbank1.Enabled = false;
                        txtcrcredit2.Enabled = false;
                        divreferenceNobank.Visible = true;
                        divcashbankcredit.Visible = true;
                        lblRecAmount.Text = "Total Amount";
                    }
                    //code merge
                    txtAppointment.Text = dt.Rows[0]["AppointmentNo"].ToString();
                    txtAdvAmount.Text = dt.Rows[0]["Advance_Amount"].ToString();
                    if (txtAppointment.Text != "")
                    {
                        string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
                        Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
                    }

                    ddlCustomer.Enabled = false;
                    txtPhone.Enabled = false;
                    dtSaleDate.Enabled = false;
                    txtRecAmount.Enabled = false;
                    btnDefaultPhone.Enabled = false;
                    masteramountsdiv.Visible = true;
                }
            }
        }

        public void GetDetailDataForEdit()
        {
            DataTable dt = servicesalebl.GetDetailDataForEdit(Convert.ToInt32(Session["serviceid"].ToString()));
            if (dt.Rows.Count > 0)
            {
                grdSale.DataSource = Session["fromdb"] = dt;
                grdSale.DataBind();
                Session["dtinsertsale"] = Session["fromdb"];
                masterdetail.Visible = true;
                //will remove this if not needed btndiv
                masterButtonsDiv.Visible = true;

                // Disable the buttons in the GridView
                foreach (GridViewRow row in grdSale.Rows)
                {
                    LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                    LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;

                    if (lnkDelete != null)
                    {
                        lnkDelete.Enabled = false;

                        lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                    }

                    if (lnkSelect != null)
                    {
                        lnkSelect.Enabled = false;
                    }
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtBookingNo.Enabled = false; // Booking No uses lookup now
            txtBookingNo.Text = string.Empty;
            btnBookingLookup.Disabled = false; // Enable booking lookup button
            txtqr.Enabled = false;
            txtmid.Enabled = false;
            rbBookingNo.Checked = true;
            rbmanual.Checked = false;
            rbqr.Checked = false;
            ddlCustomer.Enabled = true;
            txtRegCustomerName.Text = string.Empty;
            txtRegCustomerName.Enabled = false; // Customer Name disabled - auto-fill from Booking
            txtRecAmount.Enabled = true;
            txtPhone.Text = string.Empty;
            txtPhone.Enabled = false; // Customer Phone disabled - auto-fill from Booking
            btnLookup.Disabled = true; // Customer lookup disabled
            ddlService.SelectedIndex = 0;
            txtTotalAmount.Text = string.Empty;
            txtRecAmount.Text = string.Empty;
            txtServiceName.Text = string.Empty;
            ddlService.Enabled = true;
            ddlServicePerson.SelectedIndex = 0;
            grdPro.DataSource = null;
            grdPro.DataBind();
            txtPrice.Text = string.Empty;
            masterproductdetail.Visible = false;
            masterdetail.Visible = false;
            masterButtonsDiv.Visible = false;
            masteramountsdiv.Visible = false;
            lblmsg.Text = string.Empty;
            lblErrorMsg.Text = string.Empty;
            lblCustomerNameMessage.Text = string.Empty;
            lblServiceMessage.Text = string.Empty;
            lblPersonMessage.Text = string.Empty;
            lblPhoneMessage.Text = string.Empty;
            //added this lines due to FS - 198
            btnSave.Enabled = true;
            btnAdd.Enabled = true;
            btnClose.Enabled = true;//code merge
            txtAppointment.Text = string.Empty;
            txtAdvAmount.Text = string.Empty;

            btnadd1.Enabled = true;
            btnDefaultPhone.Enabled = false; // Default phone button disabled - no manual customer entry
            lblgrdEditmsg.Visible = false;

            divreferenceNobank.Visible = false;
            divpaymentboth.Visible = false;
            ddlPaymentMethod.SelectedValue = "1";
            txtbankref.Text = string.Empty;
            txtBank.Text = string.Empty;
            txtCash.Text = string.Empty;
            lblbankrefmsg.Visible = false;
            lblbankmsg.Visible = false;
            lblcashmsg.Visible = false;

            divcreditcash.Visible = false;
            divcreditbank.Visible = false;
            divcashbankcredit.Visible = false;

            txtcrcash.Text = string.Empty;
            txtBank.Text = string.Empty;
            txtcrcredit.Text = string.Empty;
            txtcrcash1.Text = string.Empty;
            txtcrbank.Text = string.Empty;
            txtcrbank1.Text = string.Empty;
            txtcrcredit1.Text = string.Empty;
            txtcrcredit2.Text = string.Empty;
            //added later 11/10/23
            lblcrcashmsg.Visible = false;
            lblcrcreditmsg.Visible = false;
            lblcrbankmsg.Visible = false;
            lblcrcredit1msg.Visible = false;
            lblcrbank1msg.Visible = false;
            lblcrcash1msg.Visible = false;
            lblcrcredit2msg.Visible = false;

            grdSale.DataSource = null;
            grdSale.DataBind();

            txtmid.Text = "";
            txtPoints.Text = "0";
            txtqr.Text = "";
            txtExecQr.Text = "";
            ClearExecutiveSaleState();
            Session.Remove("SelectedBookingNo");
            SetBookingFlatDiscountLock(false);

            Session.Remove("SeatM_" + seatid);
            Session.Remove("SeatS_" + seatid);
            Session.Remove("SeatP_" + seatid);
            Session.Remove("PageMode");
            Session.Remove("PageMode" + seatid);
            Session.Remove("dtinsertsale");
            Session.Remove("fromdb");
            Session.Remove("dtinsertproducts");
            Session.Remove("autoormanual");
            string script = "<script>document.getElementById('" + btnAppointLookup.ClientID + "').disabled = false; document.getElementById('" + btnBookingLookup.ClientID + "').disabled = false;</script>";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
            txtReminingCredit.Text = string.Empty;

            PageMode = ' ';
            if (PageMode != 'U')
            {
                lblheading.Text = "Add Service Sale";
            }

            ApplyPaymentSectionVisibility();
        }

        protected void btnList_Click(object sender, EventArgs e)
        {
            Session.Remove("fromdb");
            Session.Remove("PageMode");
            Session.Remove("PageMode" + seatid);
            Session.Remove("dtinsertsale");
            Session.Remove("dtinsertproducts");
            if (PageMode != 'U')
            {
                Response.Redirect("Home.aspx");
            }
            else
            {
                Response.Redirect("ServiceSaleViewForm.aspx");
            }

        }

        public void GetServicePerson()
        {
            DataTable dt = servicesalebl.GetServicePerson(Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDateTime(dtSaleDate.Text));
            DataRow dr = dt.NewRow();
            dr["Employee_Name"] = "Please Select Person";
            dr["Employee_Id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            ddlServicePerson.DataSource = dt;
            ddlServicePerson.DataTextField = "Employee_Name";
            ddlServicePerson.DataValueField = "Employee_Id";
            ddlServicePerson.DataBind();
        }

        protected void grdSale_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            ddlProducts.Enabled = true;
            DataTable dt = servicesalebl.GetProducts(Convert.ToInt32(ddlbranch.SelectedValue));
            DataRow dr = dt.NewRow();
            dr["Product_Name"] = "Please Select Products";
            dr["Product_Id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            ddlProducts.DataSource = dt;
            ddlProducts.DataTextField = "Product_Name";
            ddlProducts.DataValueField = "Product_Id";
            ddlProducts.DataBind();
            if (e.CommandName == "Select")
            {
                masterproductdetail.Visible = true;
                // Get the LinkButton that triggered the event
                LinkButton lnkSelect = (LinkButton)e.CommandSource;

                // Get the GridView row that contains the LinkButton
                GridViewRow row = (GridViewRow)lnkSelect.NamingContainer;

                // Get the row index
                int rowIndex = row.RowIndex;

                // Find the HiddenField control in the selected row
                HiddenField hdnSerId = (HiddenField)row.FindControl("hdnSerId");

                // Retrieve the value of the hidden column
                int serviceId = Convert.ToInt32(hdnSerId.Value);
                Session["ServiceId"] = serviceId;
                DataTable dt2 = servicesalebl.GetServiceName(serviceId);
                txtServiceName.Text = dt2.Rows[0]["Service_Name"].ToString();
            }
            btnSave_Click(sender, e);
        }
        public void GetServiceDetail()
        {
            ddlProducts.Enabled = true;
            DataTable dt = servicesalebl.GetProducts(Convert.ToInt32(ddlbranch.SelectedValue));
            DataRow dr = dt.NewRow();
            dr["Product_Name"] = "Please Select Products";
            dr["Product_Id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            ddlProducts.DataSource = dt;
            ddlProducts.DataTextField = "Product_Name";
            ddlProducts.DataValueField = "Product_Id";
            ddlProducts.DataBind();
            txtServiceName.Text = ddlService.SelectedItem.Text;
            masterproductdetail.Visible = true;
            if (ddlService.SelectedValue != "0")
            {
                Session["ServiceId"] = Convert.ToInt32(ddlService.SelectedValue);
                DataTable dt1 = servicesalebl.GetServiceDetail(Convert.ToInt32(ddlService.SelectedValue));
                if (dt1 != null && dt1.Rows.Count > 0)
                {

                    decimal totalAmount = 0;
                    for (int i = 0; i < dt1.Rows.Count; i++)
                    {
                        int productId = Convert.ToInt32(dt1.Rows[i]["Product_Id"]);
                        int noofuse = Convert.ToInt32(dt1.Rows[i]["No_Of_Use"]);
                        DataTable dt2 = servicesalebl.GetProductCost(productId, Convert.ToInt32(ddlbranch.SelectedValue));

                        if (dt2 != null && dt2.Rows.Count > 0)
                        {
                            decimal result = Convert.ToDecimal(dt2.Rows[0]["Result"]);
                            totalAmount += (result * noofuse);
                            dt1.Rows[i]["Product_Usage_Cost"] = (result * noofuse).ToString("F2");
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
                        divTotalCost.Visible = true;
                    }
                    DataTable dtexistdata = new DataTable();
                    if (Session["SeatP_" + seatid] != null)
                    {
                        dtexistdata = (DataTable)Session["SeatP_" + seatid];

                        foreach (DataRow sourceRow in dt1.Rows)
                        {
                            // Create a new row with the same schema as dtDestination
                            DataRow newRow = dtexistdata.NewRow();
                            // Import the data from the source row to the new row
                            newRow.ItemArray = sourceRow.ItemArray;
                            // Add the new row to dtDestination
                            dtexistdata.Rows.Add(newRow);
                            dt1 = dtexistdata;
                        }
                    }

                    Session["SeatP_" + seatid] = dt1;
                    grdPro.DataSource = dt1;
                    grdPro.DataBind();

                }
                else
                {
                    if (dt1.Rows.Count == 0 && Session["SeatP_" + seatid] != null)
                    {
                        grdPro.DataSource = (DataTable)Session["SeatP_" + seatid];
                        grdPro.DataBind();
                    }
                    else
                    {
                        masterproductdetail.Visible = false;
                    }
                }
            }

        }
        DataTable GetTableProducts()
        {
            DataTable table = new DataTable();
            table.Columns.Add("Service_Id");
            table.Columns.Add("Service_Name");
            table.Columns.Add("Product_Id");
            table.Columns.Add("Product_Name");
            table.Columns.Add("No_Of_Use");
            table.Columns.Add("Product_Usage_Cost");
            table.Columns.Add("IsNew");
            return table;
        }

        protected void btnadd1_Click(object sender, EventArgs e)
        {
            lblServiceNameMessage.Visible = false;
            lblProductMessage.Visible = false;
            lblUseMessage.Visible = false;
            lblerror1.Visible = false;
            lblerror.Visible = false;
            lblgrdEditmsg.Visible = false;

            if (txtServiceName.Text != "" && ddlProducts.SelectedValue != "0" && txtUse.Text != "" && ddlProducts.SelectedValue != "" && int.TryParse(txtUse.Text, out int num) && num >= 1)
            {
                if (Session["SeatP_" + seatid] == null)
                {
                    Products = GetTableProducts();
                }
                else
                {
                    Products = (DataTable)Session["SeatP_" + seatid];
                    if (Products.Rows.Count > 0)
                    {
                        for (int i = 0; i < Products.Rows.Count; i++)
                        {
                            int productid = Convert.ToInt32(Products.Rows[i]["Product_Id"].ToString());
                            string servicename = Products.Rows[i]["Service_Name"].ToString();
                            if (productid == Convert.ToInt32(ddlProducts.SelectedValue) && servicename == txtServiceName.Text.Trim())
                            {
                                lblerror1.Visible = true;
                                lblerror1.Text = "Duplicate data cannot be Added.";
                                return;
                            }
                        }
                    }
                }
                DataTable finaltable = new DataTable();
                finaltable = GetTableProducts();
                finaltable.Rows.Add(Session["ServiceId"].ToString(), txtServiceName.Text, ddlProducts.SelectedValue, ddlProducts.SelectedItem, txtUse.Text, 0.00, 1);
                if (finaltable != null && finaltable.Rows.Count > 0)
                {
                    decimal totalAmt = 0;
                    decimal totalAmount = 0;
                    if (txtcostprod.Text != "")
                    {
                        totalAmt = decimal.Parse(txtcostprod.Text);
                        totalAmount = totalAmt;
                    }

                    for (int i = 0; i < finaltable.Rows.Count; i++)
                    {
                        int productId = Convert.ToInt32(finaltable.Rows[i]["Product_Id"]);
                        int noofuse = Convert.ToInt32(finaltable.Rows[i]["No_Of_Use"]);
                        DataTable dt2 = servicesalebl.GetProductCost(productId, Convert.ToInt32(ddlbranch.SelectedValue));

                        if (dt2 != null && dt2.Rows.Count > 0)
                        {
                            decimal result = Convert.ToDecimal(dt2.Rows[0]["Result"]);
                            totalAmount += (result * noofuse);
                            finaltable.Rows[i]["Product_Usage_Cost"] = (result * noofuse).ToString("F2");
                        }
                    }
                    txtcostprod.Text = totalAmount.ToString("F2");
                    if (txtcostprod.Text != "")
                    {
                        divTotalCost.Visible = true;
                    }
                    DataRow newRow = Products.NewRow();
                    DataRow sourceRow = finaltable.Rows[0];
                    newRow.ItemArray = sourceRow.ItemArray;
                    Products.Rows.Add(newRow);
                    grdPro.DataSource = Products;
                    grdPro.DataBind();
                    Session["SeatP_" + seatid] = Products;
                }
                ddlProducts.SelectedIndex = 0;
                txtUse.Text = string.Empty;
            }
            else
            {
                if (txtServiceName.Text == "")
                {
                    lblServiceNameMessage.Visible = true;
                    lblServiceNameMessage.Text = "Please Select Service";
                }
                if (ddlProducts.SelectedValue == "0" || ddlProducts.SelectedValue == "")
                {
                    lblProductMessage.Visible = true;
                    lblProductMessage.Text = "Please Select Products";
                }
                if (txtUse.Text == "")
                {
                    lblUseMessage.Visible = true;
                    lblUseMessage.Text = "Please Insert No of Use";
                }
                if (int.TryParse(txtUse.Text, out int num1) && num1 < 1)
                {
                    lblUseMessage.Visible = true;
                    lblUseMessage.Text = "Please Insert Valid No of Use";
                }
                return;
            }

            btnSave_Click(sender, e);
        }

        protected void grdPro_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            try
            {
                lblgrdEditmsg.Visible = false;
                lblerror.Visible = false;
                int rowIndex = e.RowIndex;
                DataTable dt = (DataTable)Session["SeatP_" + seatid];
                dt.Rows[rowIndex].Delete();
                dt.AcceptChanges(); // commit the deletion to the DataTable
                grdPro.DataSource = dt;
                Session["SeatP_" + seatid] = dt;
                decimal totalCost = dt.AsEnumerable()
       .Sum(row => Convert.ToDecimal(row["Product_Usage_Cost"]));
                txtcostprod.Text = totalCost.ToString();
                if (txtcostprod.Text != "")
                {
                    if (txtcostprod.Text == "0")
                    {
                        divTotalCost.Visible = false;
                    }
                    else
                    {
                        divTotalCost.Visible = true;
                    }
                }
                grdPro.DataBind();
            }
            catch (Exception ex)
            {

                throw ex;
            }

            btnSave_Click(sender, e);
        }

        public void GetPaymentMethod()
        {
            DataTable dt = servicesalebl.GetPaymentMethod();
            ddlPaymentMethod.DataSource = dt;
            ddlPaymentMethod.DataTextField = "PaymentMethod_Name";
            ddlPaymentMethod.DataValueField = "PaymentMethod_Id";
            ddlPaymentMethod.DataBind();

            // 🔹 Add default item at the top
            ddlPaymentMethod.Items.Insert(0, new ListItem("Select a Method", "0"));
        }

        public void GetServiceProducts()
        {
            DataTable dt = servicesalebl.GetServiceProducts(Convert.ToInt32(Session["serviceid"].ToString()));
            if (dt.Rows.Count > 0)
            {
                grdPro.DataSource = Session["fromdb1"] = dt;
                grdPro.DataBind();
                Session["dtinsertproducts"] = Session["fromdb1"];
                masterproductdetail.Visible = true;
                // Disable the buttons in the GridView
                foreach (GridViewRow row in grdPro.Rows)
                {
                    LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;

                    if (lnkDelete != null)
                    {
                        lnkDelete.Enabled = false;
                        lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                    }

                    LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                    if (lnkEdit != null)
                    {
                        lnkEdit.Enabled = false;
                        lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                    }

                }
                if (dt != null && dt.Rows.Count > 0)
                {

                    decimal totalAmount = 0;
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        int productId = Convert.ToInt32(dt.Rows[i]["Product_Id"]);
                        int noofuse = Convert.ToInt32(dt.Rows[i]["No_Of_Use"]);
                        DataTable dt2 = servicesalebl.GetProductCost(productId, Convert.ToInt32(ddlbranch.SelectedValue));

                        if (dt2 != null && dt2.Rows.Count > 0)
                        {
                            decimal result = Convert.ToDecimal(dt2.Rows[0]["Result"]);
                            totalAmount += (result * noofuse);
                        }
                    }
                    txtcostprod.Text = totalAmount.ToString("F2");
                    if (txtcostprod.Text != "")
                    {
                        divTotalCost.Visible = true;
                    }
                }
            }

        }

        protected void btnDefaultPhone_Click(object sender, EventArgs e)
        {
            txtPhone.Text = "N/A";
            txtPhone.Enabled = false;
            ddlCustomer.Enabled = false;
            ddlCustomer.SelectedValue = "1";
            txtRegCustomerName.Text = "";
            txtRegCustomerName.Enabled = true;
            txtAppointment.Text = string.Empty;//code merge
            txtAdvAmount.Text = string.Empty;
            Session["autoormanual"] = "0";
        }

        protected void grdPro_RowEditing(object sender, GridViewEditEventArgs e)
        {
            lblgrdEditmsg.Visible = false;
            grdPro.EditIndex = e.NewEditIndex;
            grdPro.DataSource = (DataTable)Session["SeatP_" + seatid];
            grdPro.DataBind();


        }
        protected void grdPro_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            lblgrdEditmsg.Visible = false;
            GridViewRow row = grdPro.Rows[e.RowIndex];
            string productId = ((HiddenField)row.FindControl("hdnProductId")).Value;
            TextBox txtNoOfUse = (TextBox)row.FindControl("txtNoOfUse");
            int rowIndex = e.RowIndex;

            if (int.TryParse(txtNoOfUse.Text, out int num1) && num1 < 1)
            {
                lblgrdEditmsg.Visible = true;
                lblgrdEditmsg.Text = "Please Insert Valid No of Use";
                e.Cancel = true;
            }
            else
            {



                DataTable dtProducts = (DataTable)Session["SeatP_" + seatid];
                if (dtProducts != null && rowIndex < dtProducts.Rows.Count)
                {
                    dtProducts.Rows[rowIndex]["No_Of_Use"] = txtNoOfUse.Text;
                    int noOfUseValue = Convert.ToInt32(txtNoOfUse.Text);

                    DataTable dt2 = servicesalebl.GetProductCost(Convert.ToInt32(productId), Convert.ToInt32(ddlbranch.SelectedValue));

                    if (dt2 != null && dt2.Rows.Count > 0)
                    {
                        decimal result = Convert.ToDecimal(dt2.Rows[0]["Result"]);
                        decimal productUsageCost = result * noOfUseValue;
                        dtProducts.Rows[rowIndex]["Product_Usage_Cost"] = productUsageCost.ToString("F2");
                    }
                    decimal totalCost = dtProducts.AsEnumerable()
           .Sum(row1 => Convert.ToDecimal(row1["Product_Usage_Cost"]));
                    txtcostprod.Text = totalCost.ToString();
                    if (txtcostprod.Text != "")
                    {
                        divTotalCost.Visible = true;
                    }
                }

                grdPro.EditIndex = -1;

                grdPro.DataSource = Session["SeatP_" + seatid] = dtProducts;
                grdPro.DataBind();

            }

            btnSave_Click(sender, e);
        }

        protected void grdPro_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            lblgrdEditmsg.Visible = false;
            grdPro.EditIndex = -1;
            grdPro.DataSource = (DataTable)Session["SeatP_" + seatid];
            grdPro.DataBind();
        }

        protected void ddlPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblRecAmount.Text = "Received Amount";

            if (ddlPaymentMethod.SelectedValue == "1")
            {
                txttipamount.Enabled = false;
                txttipamount.Text = "0";
            }

            if (ddlPaymentMethod.SelectedValue == "2")
            {
                divreferenceNobank.Visible = true;
                divpaymentboth.Visible = false;
                //added later
                divcreditcash.Visible = false;
                divcreditbank.Visible = false;
                divcashbankcredit.Visible = false;
                txtredeempoint.Visible = false;
                txttipamount.Enabled = true;
            }
            else if (ddlPaymentMethod.SelectedValue == "3")
            {
                divreferenceNobank.Visible = true;
                divpaymentboth.Visible = true;
                txtRecAmount.Enabled = false; // auto-calculated
                //added later
                divcreditcash.Visible = false;
                divcreditbank.Visible = false;
                divcashbankcredit.Visible = false;
                txtredeempoint.Visible = false;
                txttipamount.Enabled = true;
            }
            else if (ddlPaymentMethod.SelectedValue == "4")
            {
                lblRecAmount.Text = "Net Receivable Amount";
                divpaymentboth.Visible = false;
                divreferenceNobank.Visible = false;
                divcreditcash.Visible = false;
                divcreditbank.Visible = false;
                divcashbankcredit.Visible = false;
                txtredeempoint.Visible = false;
                txttipamount.Enabled = false;
                txttipamount.Text = "0";
            }
            else if (ddlPaymentMethod.SelectedValue == "5")
            {
                divcreditcash.Visible = true;
                //added later
                divcreditbank.Visible = false;
                divcashbankcredit.Visible = false;
                lblRecAmount.Text = "Total Amount";
                divreferenceNobank.Visible = false;
                divpaymentboth.Visible = false;
                txtredeempoint.Visible = false;
                txttipamount.Enabled = false;
                txttipamount.Text = "0";
            }
            else if (ddlPaymentMethod.SelectedValue == "6")
            {
                divreferenceNobank.Visible = true;
                divcreditbank.Visible = true;
                //added later
                divcreditcash.Visible = false;
                divcashbankcredit.Visible = false;
                lblRecAmount.Text = "Total Amount";
                divpaymentboth.Visible = false;
                txtredeempoint.Visible = false;
                txttipamount.Enabled = true;

            }
            else if (ddlPaymentMethod.SelectedValue == "7")
            {
                divreferenceNobank.Visible = true;
                divcashbankcredit.Visible = true;
                //added later
                divcreditcash.Visible = false;
                divcreditbank.Visible = false;
                lblRecAmount.Text = "Total Amount";
                divpaymentboth.Visible = false;
                txtredeempoint.Visible = false;
                txttipamount.Enabled = true;
            }
            else if (ddlPaymentMethod.SelectedValue == "8")
            {
                divpoint.Visible = true;
                divreferenceNobank.Visible = false;
                divcashbankcredit.Visible = false;
                divcreditcash.Visible = false;
                divcreditbank.Visible = false;
                lblRecAmount.Text = "Total Amount";
                divpaymentboth.Visible = false;
                txtredeempoint.Enabled = true;
                txtredeempoint.Visible = true;
                txtRecAmount.Text = "0";
                txtRecAmount.Enabled = false;
                txttipamount.Enabled = false;
                txttipamount.Text = "0";

            }
            else if (ddlPaymentMethod.SelectedValue == "9")
            {
                divpoint.Visible = true;
                divreferenceNobank.Visible = false;
                divcashbankcredit.Visible = false;
                divcreditcash.Visible = false;
                divcreditbank.Visible = false;
                lblRecAmount.Text = "Total Amount";
                divpaymentboth.Visible = false;
                txtredeempoint.Visible = true;
                txtredeempoint.Enabled = true;
                txtRecAmount.Enabled = true;
                
                // ✅ FIX: Ensure Customer Points are loaded (re-fetch if empty)
                int customerAvailablePoints = 0;
                if (string.IsNullOrEmpty(txtPoints.Text) || txtPoints.Text == "0")
                {
                    // Re-fetch customer points from DB if empty
                    if (!string.IsNullOrEmpty(txtPhone.Text) && txtPhone.Text != "N/A")
                    {
                        DataTable dtCustomer = servicesalebl.GetCustomer(txtPhone.Text);
                        if (dtCustomer != null && dtCustomer.Rows.Count > 0)
                        {
                            int customerId = Convert.ToInt32(dtCustomer.Rows[0]["Customer_Id"].ToString());
                            customerAvailablePoints = Convert.ToInt32(servicesalebl.GetRemPoints(customerId));
                            txtPoints.Text = customerAvailablePoints.ToString();
                        }
                    }
                }
                else
                {
                    int.TryParse(txtPoints.Text, out customerAvailablePoints);
                }
                
                // ✅ FIX: Calculate Service Total Points (with proper fallback)
                int serviceTotalPoints = 0;
                if (Session["validatecoins"] != null)
                {
                    serviceTotalPoints = Convert.ToInt32(Session["validatecoins"]);
                }
                else if (Session["SeatS_" + seatid] != null)
                {
                    DataTable saleTable = (DataTable)Session["SeatS_" + seatid];
                    if (saleTable != null && saleTable.Rows.Count > 0 && saleTable.Columns.Contains("Total_Points"))
                    {
                        serviceTotalPoints = saleTable.AsEnumerable()
                            .Sum(r => Convert.ToInt32(r["Total_Points"]));
                        Session["validatecoins"] = serviceTotalPoints;
                    }
                }
                
                // ✅ FIX: Calculate Redeem Points = MIN(Service Points, Customer Points)
                int maxRedeemablePoints = Math.Min(serviceTotalPoints, customerAvailablePoints);
                txtredeempoint.Text = maxRedeemablePoints.ToString();
                
                // ✅ FIX: Calculate Total Amount = Service Amount - Redeem Points
                decimal totalServiceAmount = 0;
                decimal.TryParse(txtTotalAmount.Text, out totalServiceAmount);
                decimal cashAmountAfterPoints = totalServiceAmount - maxRedeemablePoints;
                txtRecAmount.Text = cashAmountAfterPoints.ToString("0.##");
                Session["ServiceDiscountAmount"] = cashAmountAfterPoints.ToString();
                
                txttipamount.Enabled = false;
                txttipamount.Text = "0";
            }
            else if (ddlPaymentMethod.SelectedValue == "10")
            {
                divpoint.Visible = true;
                divreferenceNobank.Visible = false;
                divcashbankcredit.Visible = false;
                divcreditcash.Visible = false;
                divcreditbank.Visible = false;
                lblRecAmount.Text = "Total Amount";
                divpaymentboth.Visible = false;
                txtredeempoint.Visible = true;
                txtredeempoint.Enabled = true;
                txtRecAmount.Enabled = true;
                
                // ✅ FIX: Ensure Customer Points are loaded (re-fetch if empty)
                int customerAvailablePoints = 0;
                if (string.IsNullOrEmpty(txtPoints.Text) || txtPoints.Text == "0")
                {
                    // Re-fetch customer points from DB if empty
                    if (!string.IsNullOrEmpty(txtPhone.Text) && txtPhone.Text != "N/A")
                    {
                        DataTable dtCustomer = servicesalebl.GetCustomer(txtPhone.Text);
                        if (dtCustomer != null && dtCustomer.Rows.Count > 0)
                        {
                            int customerId = Convert.ToInt32(dtCustomer.Rows[0]["Customer_Id"].ToString());
                            customerAvailablePoints = Convert.ToInt32(servicesalebl.GetRemPoints(customerId));
                            txtPoints.Text = customerAvailablePoints.ToString();
                        }
                    }
                }
                else
                {
                    int.TryParse(txtPoints.Text, out customerAvailablePoints);
                }
                
                // ✅ FIX: Calculate Service Total Points (with proper fallback)
                int serviceTotalPoints = 0;
                if (Session["validatecoins"] != null)
                {
                    serviceTotalPoints = Convert.ToInt32(Session["validatecoins"]);
                }
                else if (Session["SeatS_" + seatid] != null)
                {
                    DataTable saleTable = (DataTable)Session["SeatS_" + seatid];
                    if (saleTable != null && saleTable.Rows.Count > 0 && saleTable.Columns.Contains("Total_Points"))
                    {
                        serviceTotalPoints = saleTable.AsEnumerable()
                            .Sum(r => Convert.ToInt32(r["Total_Points"]));
                        Session["validatecoins"] = serviceTotalPoints;
                    }
                }
                
                // ✅ FIX: Calculate Redeem Points = MIN(Service Points, Customer Points)
                int maxRedeemablePoints = Math.Min(serviceTotalPoints, customerAvailablePoints);
                txtredeempoint.Text = maxRedeemablePoints.ToString();
                
                // ✅ FIX: Calculate Total Amount = Service Amount - Redeem Points
                decimal totalServiceAmount = 0;
                decimal.TryParse(txtTotalAmount.Text, out totalServiceAmount);
                decimal cashAmountAfterPoints = totalServiceAmount - maxRedeemablePoints;
                txtRecAmount.Text = cashAmountAfterPoints.ToString("0.##");
                Session["ServiceDiscountAmount"] = cashAmountAfterPoints.ToString();
                
                txttipamount.Enabled = true;
            }
            else
            {
                divreferenceNobank.Visible = false;
                divpaymentboth.Visible = false;
                divcreditcash.Visible = false;
                divcreditbank.Visible = false;
                divcashbankcredit.Visible = false;
                divpoint.Visible = false;
            }

            btnSave_Click(sender, e);
        }// ----------------------------------------------------------
         // 🔹 Function: ValidateFinalAmount()
         // Purpose: Confirm that the received amount(s) match remaining amount
         // ----------------------------------------------------------
        private decimal ParseMoney(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return 0m;
            }

            decimal parsed;
            if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.CurrentCulture, out parsed))
            {
                return parsed;
            }

            if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out parsed))
            {
                return parsed;
            }

            return 0m;
        }

        /// <summary>Currency amounts: 2 decimal places, away from zero (no ad-hoc epsilon).</summary>
        private static decimal RoundMoney(decimal value)
        {
            return Math.Round(value, 2, MidpointRounding.AwayFromZero);
        }

        /// <summary>True when nothing is left to collect after rounding to currency (≤ 0).</summary>
        private static bool IsNotOwingMoney(decimal amount)
        {
            return RoundMoney(amount) <= 0m;
        }

        private static bool MoneyMatchesRounded(decimal a, decimal b)
        {
            return RoundMoney(a) == RoundMoney(b);
        }

        private static bool ReceivedCoversPayable(decimal received, decimal payable)
        {
            return RoundMoney(received) >= RoundMoney(payable);
        }

        private decimal GetEffectiveAfterDiscountAmount()
        {
            decimal afterDiscount = ParseMoney(txtAfterDiscount.Text);
            if (afterDiscount <= 0)
            {
                afterDiscount = ParseMoney(txtTotalAmount.Text);
            }

            return afterDiscount < 0 ? 0 : afterDiscount;
        }

        private decimal GetEffectiveRemainingAmount()
        {
            decimal effectiveAfterDiscount = GetEffectiveAfterDiscountAmount();
            decimal advanceReceived = ParseMoney(txtAdvanceReceived.Text);
            decimal calculatedRemaining = effectiveAfterDiscount - advanceReceived;
            decimal rounded = RoundMoney(calculatedRemaining);
            return rounded > 0m ? rounded : 0m;
        }

        private void RefreshRemainingFromDiscountAndAdvance()
        {
            decimal remaining = GetEffectiveRemainingAmount();
            txtRemaining.Text = remaining.ToString("N2");
            lblRemaining.Visible = remaining > 0;
            txtRemaining.Visible = remaining > 0;
        }

        /// <summary>
        /// When booking lines change after load, keep after-discount / remaining in sync with advance.
        /// Also re-enable payment inputs if balance is no longer covered (e.g. DB Remaining was stale).
        /// </summary>
        private void RecalcBookingAmountsAfterLineItemsChanged()
        {
            if (!rbBookingNo.Checked || string.IsNullOrWhiteSpace(txtBookingNo.Text))
                return;

            if (string.IsNullOrWhiteSpace(txtDiscount.Text.Trim()))
            {
                decimal total = ParseMoney(txtTotalAmount.Text);
                txtAfterDiscount.Text = total.ToString("N2");
                RefreshRemainingFromDiscountAndAdvance();
            }
            else
            {
                txtDiscount_TextChanged(txtDiscount, EventArgs.Empty);
            }

            SyncBookingPartialPaymentControls();
        }

        /// <summary>
        /// Align payment control enabled state with whether any balance remains after advance.
        /// </summary>
        private void SyncBookingPartialPaymentControls()
        {
            if (!rbBookingNo.Checked || string.IsNullOrWhiteSpace(txtBookingNo.Text))
                return;

            decimal rem = GetEffectiveRemainingAmount();
            decimal advance = ParseMoney(txtAdvanceReceived.Text);
            bool coveredByAdvance = advance > 0 && IsNotOwingMoney(rem);

            if (coveredByAdvance)
            {
                ddlPaymentMethod.SelectedValue = "0";
                txtRecAmount.Text = "0.00";
                txtBank.Text = "0.00";
                txtbankref.Text = "0000000";
                txtCash.Text = "0.00";
                ddlPaymentMethod.Enabled = false;
                txtCash.Enabled = false;
                txtBank.Enabled = false;
                txtRecAmount.Enabled = false;
                txtbankref.Enabled = false;
                txttipamount.Enabled = false;
            }
            else
            {
                ddlPaymentMethod.Enabled = true;
                txtCash.Enabled = true;
                txtBank.Enabled = true;
                txtbankref.Enabled = true;

                // Do not call ddlPaymentMethod_SelectedIndexChanged here — it ends with btnSave_Click.
                // Re-apply only enable flags so existing payment methods (cash vs split vs points) stay correct.
                string v = ddlPaymentMethod.SelectedValue ?? "0";
                txtRecAmount.Enabled = (v != "3" && v != "8");
                bool tipAllowed = (v == "2" || v == "3" || v == "6" || v == "7" || v == "10");
                txttipamount.Enabled = tipAllowed;
            }
        }

        private bool ValidateFinalAmount()
        {
            try
            {
                decimal remaining = GetEffectiveRemainingAmount();
                decimal recAmount = ParseMoney(txtRecAmount.Text);
                decimal cash = ParseMoney(txtCash.Text);
                decimal bank = ParseMoney(txtBank.Text);

                // ✅ Safe get payment method text (avoid null when nothing selected)
                string method = (ddlPaymentMethod.SelectedItem != null)
                    ? ddlPaymentMethod.SelectedItem.Text.Trim().ToLower()
                    : "";

                decimal payable = remaining;

                // ✅ Check for fully paid booking first (before payable calculation)
                decimal advanceReceived = ParseMoney(txtAdvanceReceived.Text);
                bool isFullyPaid = (IsNotOwingMoney(remaining) && advanceReceived > 0);
                
                // ✅ Fully paid/adjusted bookings: skip validation
                if (isFullyPaid || payable <= 0)
                {
                    lblRecAmountMessage.Visible = false;
                    lblPaymentMethodMessage.Visible = false;
                    return true;
                }

                // ----------------------------
                // CASE 1️⃣ Cash + Bank (both)
                // ----------------------------
                if (method.Contains("both"))
                {
                    decimal totalSplit = cash + bank;

                    if (totalSplit <= 0)
                    {
                        lblPaymentMethodMessage.Text = "Please enter Cash or Bank amount.";
                        lblPaymentMethodMessage.Visible = true;
                        return false;
                    }

                    // ✅ Minimum validation: Cash + Bank should be at least equal to Payable Amount
                    // ✅ Maximum allowed: No limit (zyada receiving allowed)
                    if (!ReceivedCoversPayable(totalSplit, payable))
                    {
                        lblPaymentMethodMessage.Text =
                            $"Cash + Bank ({totalSplit:N2}) should be at least equal to Payable Amount ({payable:N2}).";
                        lblPaymentMethodMessage.Visible = true;
                        return false;
                    }

                    lblPaymentMethodMessage.Visible = false;
                    return true;
                }

                // ----------------------------
                // ✅ NEW CASE: Points/Cash or Points/Bank (1 point = 1 rupee)
                // ----------------------------
                else if (method.Contains("points"))
                {
                    decimal redeemPoints = 0;
                    decimal.TryParse(txtredeempoint.Text, out redeemPoints);

                    // Points + Cash = Payable (1 point = 1 rupee)
                    decimal totalReceived = recAmount + redeemPoints;

                    if (totalReceived <= 0)
                    {
                        lblRecAmountMessage.Text = "Please enter Amount or Redeem Points.";
                        lblRecAmountMessage.Visible = true;
                        return false;
                    }

                    // ✅ Minimum validation: Cash + Points should be at least equal to Payable Amount
                    // ✅ Maximum allowed: No limit (zyada receiving allowed)
                    if (!ReceivedCoversPayable(totalReceived, payable))
                    {
                        lblRecAmountMessage.Text =
                            $"Cash ({recAmount:N2}) + Points ({redeemPoints:N0}) = {totalReceived:N2} should be at least equal to Payable Amount ({payable:N2}).";
                        lblRecAmountMessage.Visible = true;
                        return false;
                    }

                    lblRecAmountMessage.Visible = false;
                    return true;
                }

                // ----------------------------
                // CASE 2️⃣ Single method (cash / bank) - WITHOUT points
                // ----------------------------
                else if (method.Contains("cash") || method.Contains("bank"))
                {
                    if (recAmount <= 0)
                    {
                        lblRecAmountMessage.Text = "Please enter Received Amount.";
                        lblRecAmountMessage.Visible = true;
                        return false;
                    }

                    // ✅ Minimum validation: Received Amount should be at least equal to Payable Amount
                    // ✅ Maximum allowed: No limit (zyada receiving allowed)
                    if (!ReceivedCoversPayable(recAmount, payable))
                    {
                        lblRecAmountMessage.Text =
                            $"Received Amount ({recAmount:N2}) should be at least equal to Payable Amount ({payable:N2}).";
                        lblRecAmountMessage.Visible = true;
                        return false;
                    }

                    lblRecAmountMessage.Visible = false;
                    return true;
                }

                // ----------------------------
                // CASE 3️⃣ Credit / Advance only
                // ----------------------------
                else if (method.Contains("credit") || method.Contains("advance"))
                {
                    return true;
                }

                lblPaymentMethodMessage.Text = "Invalid payment method selected.";
                lblPaymentMethodMessage.Visible = true;
                return false;
            }
            catch (Exception ex)
            {
                lblPaymentMethodMessage.Text = "Unable to validate payment amount. Please review payment values and try again.";
                lblPaymentMethodMessage.Visible = true;
                Debug.WriteLine("❌ Validation error in ValidateFinalAmount: " + ex);
                return false;
            }
        }



        private void RedirectToAfterSaleInvoice()
        {
            int serviceId = 0;
            int.TryParse(Convert.ToString(Session["ServiceId"], CultureInfo.InvariantCulture), out serviceId);
            if (serviceId > 0)
            {
                Session["Source"] = "FromSale";
                Session["InvoiceSendTriggerServiceId"] = serviceId.ToString(CultureInfo.InvariantCulture);
                Response.Redirect("AfterSaleInvoice.aspx?ServiceId=" + serviceId.ToString(CultureInfo.InvariantCulture));
                return;
            }

            Session.Remove("Source");
            Session.Remove("InvoiceSendTriggerServiceId");
            Response.Redirect("AfterSaleInvoice.aspx", false);
        }

        protected void btnClose_Click(object sender, EventArgs e)
        {
            // Keep booking number stable across postbacks and disabled textbox state.
            txtBookingNo.Text = ResolveBookingNoForSave();
            if (rbBookingNo.Checked && string.IsNullOrWhiteSpace(txtBookingNo.Text))
            {
                lblbookingNomsg.Visible = true;
                lblbookingNomsg.Text = "Please select a booking number before closing the sale.";
                return;
            }

            if (!ValidateFinalAmount())
            {
                // ❌ Validation failed → stop saving
                return;
            }

            // Executive requirement: enforce using latest DB eligibility at close/save time.
            DateTime execValidationSaleDate = DateTime.Now.Date;
            if (DateTime.TryParse(dtSaleDate.Text, out DateTime parsedSaleDateForExecValidation))
                execValidationSaleDate = parsedSaleDateForExecValidation.Date;

            if (!ValidateExecutiveDiscountBeforeClose(execValidationSaleDate))
                return;

            // Stage executive usage payload once; DAL will apply it for whichever save branch executes.
            StageExecutiveUsageForPendingSave(execValidationSaleDate);

            // Keep remaining aligned with discount/advance without changing gross total amount.
            RefreshRemainingFromDiscountAndAdvance();

            // ----------------------------------------------------------------------------------------
            //DataTable checkservice = (DataTable)Session["SeatS_" + seatid];
            //for (int i = 0; i < checkservice.Rows.Count; i++)
            //{
            //    int serid = Convert.ToInt32(checkservice.Rows[i]["Service_id"].ToString());
            //    DataTable sercheckpro = servicesalebl.ServiceCheckProducts(serid);
            //    if (sercheckpro.Rows.Count > 0)
            //    {
            //        DataTable checkissuance = servicesalebl.CheckIssuance(serid);
            //        if (checkissuance.Rows.Count == 0)
            //        {
            //            lblmsg.Text = "Please Issue Product First";
            //            lblErrorMsg.Text = "";
            //            return;
            //        }
            //    }
            //}

            DataTable productlist = (DataTable)Session["SeatP_" + seatid];
            if (productlist != null)
            {
                for (int i = 0; i < productlist.Rows.Count; i++)//code break here because the Session was null
                {
                    int productid = Convert.ToInt32(productlist.Rows[i]["Product_id"].ToString());
                    int noofuse = Convert.ToInt32(productlist.Rows[i]["No_Of_Use"].ToString());

                    DataTable check = servicesalebl.checkproductstock(productid, noofuse, Convert.ToInt32(ddlbranch.SelectedValue));
                    if (check.Rows.Count > 0)
                    {
                        decimal bal = Convert.ToDecimal(check.Rows[0]["Bal"].ToString());
                        decimal actual = Convert.ToDecimal(check.Rows[0]["actualusage"].ToString());
                        if (bal < actual)
                        {
                            lblmsg.Text = "Product: " + check.Rows[0]["Product_Name"].ToString() + " Remaining Quantity Less Than Actual Usage";
                            lblerror.Text = "";
                            return;
                        }
                    }
                    else
                    {
                        lblmsg.Text = "Please Issue Product First";
                        lblErrorMsg.Text = "";
                        return;
                    }
                }
            }


            lblErrorMsg.Text = string.Empty;
            bool confirmationValue = false;
            if (hdnConfirmationValue.Value != null && hdnConfirmationValue.Value != string.Empty || hdnConfirmationValue.Value != "")
            {
                confirmationValue = bool.Parse(hdnConfirmationValue.Value);
            }

            if (confirmationValue)
            {
                masterproductdetail.Visible = true;
                hdnConfirmationValue.Value = "false";
                return;
            }
            else
            {
                if (Session["SeatP_" + seatid] != null)
                {
                    DataTable dtInsProd = (DataTable)Session["SeatP_" + seatid];
                    foreach (DataRow row in dtInsProd.Rows)
                    {
                        decimal usageCost = Convert.ToDecimal(row["Product_Usage_Cost"]);

                        if (usageCost == 0)
                        {
                            lblmsg.Visible = true;
                            lblmsg.Text = "Please Receive Product First";
                            return;
                        }
                    }

                }
                lblmsg.Text = string.Empty;
                lblRecAmountMessage.Visible = false;
                lblBranchErr.Visible = false;
                lbldtSaleDateMessage.Visible = false;
                lblerror1.Visible = false;
                lblerror.Visible = false;
                lblbankrefmsg.Visible = false;
                lblcashmsg.Visible = false;
                lblbankmsg.Visible = false;
                //added later 11/10/23
                lblcrcashmsg.Visible = false;
                lblcrcreditmsg.Visible = false;
                lblcrbankmsg.Visible = false;
                lblcrcredit1msg.Visible = false;
                lblcrbank1msg.Visible = false;
                lblcrcash1msg.Visible = false;
                lblcrcredit2msg.Visible = false;
                lblredpointmsg.Visible = false;
                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                lblstartTime.Text = serverTime.ToString();

                if (PageMode != 'U')
                {

                    if (grdSale.Rows.Count > 0)
                    {
                        decimal remainingEffective = GetEffectiveRemainingAmount();
                        decimal advance = ParseMoney(txtAdvanceReceived.Text);

                        bool isFullyPaid = (IsNotOwingMoney(remainingEffective) && advance > 0);


                        // ✅ Cost validation (non-executive only): skip for fully paid bookings.
                        bool isExecutiveCustomer = !string.IsNullOrWhiteSpace(hdnExecCustomerId.Value);
                        if (!isExecutiveCustomer && !isFullyPaid && txtcostprod.Text != "")
                        {
                            decimal receiveamount = 0;
                            decimal costamount = 0;
                            if (decimal.TryParse(txtRecAmount.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out receiveamount) &&
                                decimal.TryParse(txtcostprod.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out costamount))
                            {
                                if (receiveamount <= costamount)
                                {
                                    lblmsg.Text = "Received Amount should be greater than Cost";
                                    return;
                                }
                            }
                        }
                        if (ddlPaymentMethod.SelectedValue == "0" && isFullyPaid)
                        {



                            DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                            DataTable dt2 = servicesalebl.GetEmployeeid(txtPhone.Text);

                            DataTable dtInsertSale = new DataTable();
                            DataTable dtInsertProduct = new DataTable();
                            dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                            dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                            DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                            if (dt1.Rows.Count > 0)
                            {
                                decimal advanceAmount = !string.IsNullOrEmpty(txtAdvanceReceived.Text) ? Convert.ToDecimal(txtAdvanceReceived.Text) : 0;
                                // log the all passing parameters while calling SaveSaleMaster method

                                int savedServiceId = servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, "", "", "", Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToDecimal(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", decimal.Parse(txtRecAmount.Text), 0, 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                lblmsg.Text = "Record Saved Successfully";
                                Session["Source"] = "FromSale";
                                Session["ServiceId"] = savedServiceId;
                                Session.Remove("dtinsertsale");
                                Session.Remove("dtinsertproducts");
                                List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                if (selectedSeats != null)
                                {
                                    if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                    {
                                        selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                    }
                                }
                                Session.Remove("SeatM_" + seatid);
                                Session.Remove("SeatS_" + seatid);
                                Session.Remove("SeatP_" + seatid);
                                Session.Remove("PageMode");
                                Session.Remove("PageMode" + seatid);
                                lblRecAmountMessage.Visible = false;
                                lbldtSaleDateMessage.Visible = false;

                                //added this lines due to FS - 198
                                btnSave.Enabled = false;
                                btnDefaultPhone.Enabled = false;
                                btnAdd.Enabled = false;
                                btnadd1.Enabled = false;
                                btnClose.Enabled = false;
                                // Disable the buttons in the GridView
                                foreach (GridViewRow row in grdSale.Rows)
                                {
                                    LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                    LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                    if (lnkDelete != null)
                                    {
                                        lnkDelete.Enabled = false;
                                        lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                    }
                                    if (lnkSelect != null)
                                    {
                                        lnkSelect.Enabled = false;
                                    }
                                }
                                // Disable the buttons in the GridView
                                foreach (GridViewRow row in grdPro.Rows)
                                {
                                    LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                    if (lnkDelete != null)
                                    {
                                        lnkDelete.Enabled = false;
                                        lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                    }
                                    LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                    if (lnkEdit != null)
                                    {
                                        lnkEdit.Enabled = false;
                                        lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                    }
                                }

                            }
                            if (dt2.Rows.Count > 0)
                            {
                                decimal advanceAmount = !string.IsNullOrEmpty(txtAdvanceReceived.Text) ? Convert.ToDecimal(txtAdvanceReceived.Text) : 0;
                                int savedServiceId = servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt2.Rows[0]["Employee_id"].ToString()), txtRegCustomerName.Text, "", "", "", Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToDecimal(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", decimal.Parse(txtRecAmount.Text), 0, 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 1, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                Session["Source"] = "FromSale";
                                Session["ServiceId"] = savedServiceId;
                                lblmsg.Text = "Record Saved Successfully";
                                Session.Remove("dtinsertsale");
                                Session.Remove("dtinsertproducts");
                                List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                if (selectedSeats != null)
                                {
                                    if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                    {
                                        selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                    }
                                }
                                Session.Remove("SeatM_" + seatid);
                                Session.Remove("SeatS_" + seatid);
                                Session.Remove("SeatP_" + seatid);
                                Session.Remove("PageMode");
                                Session.Remove("PageMode" + seatid);
                                lblRecAmountMessage.Visible = false;
                                lbldtSaleDateMessage.Visible = false;

                                //added this lines due to FS - 198
                                btnSave.Enabled = false;
                                btnDefaultPhone.Enabled = false;
                                btnAdd.Enabled = false;
                                btnadd1.Enabled = false;
                                btnClose.Enabled = false;
                                // Disable the buttons in the GridView
                                foreach (GridViewRow row in grdSale.Rows)
                                {
                                    LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                    LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                    if (lnkDelete != null)
                                    {
                                        lnkDelete.Enabled = false;
                                        lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                    }
                                    if (lnkSelect != null)
                                    {
                                        lnkSelect.Enabled = false;
                                    }
                                }
                                // Disable the buttons in the GridView
                                foreach (GridViewRow row in grdPro.Rows)
                                {
                                    LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                    if (lnkDelete != null)
                                    {
                                        lnkDelete.Enabled = false;
                                        lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                    }
                                    LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                    if (lnkEdit != null)
                                    {
                                        lnkEdit.Enabled = false;
                                        lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                    }
                                }
                            }



                            CustomerRegister(sender, e);
                            DateTime execUsageSaleDate = DateTime.Now;
                            DateTime.TryParse(dtSaleDate.Text, out execUsageSaleDate);
                            Debug.WriteLine("[SaleClose] redirect path A reached, checking executive usage before invoice.");
                            if (!EnsureExecutiveUsageRecordedBeforeInvoiceRedirect(userId, execUsageSaleDate))
                                return;
                            RedirectToAfterSaleInvoice();


                        }

                        if (ddlPaymentMethod.SelectedValue == "1")
                        {
                            DataTable dt = servicesalebl.CheckCashSaleAccount("Cash");

                            if (dt.Rows.Count > 0)
                            {
                                if (ddlCustomer.SelectedValue == "1")
                                {
                                    DataTable dtInsertSale = new DataTable();
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    if (txtPhone.Text == "N/A")
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvanceReceived.Text) ? Convert.ToDecimal(txtAdvanceReceived.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, "", "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToDecimal(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", decimal.Parse(txtRecAmount.Text), 0, 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                    }
                                    else
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvanceReceived.Text) ? Convert.ToDecimal(txtAdvanceReceived.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        string CustomerCode = GetCustomerCode();
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, CustomerCode, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToDecimal(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", decimal.Parse(txtRecAmount.Text), 0, 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                    }

                                    lblmsg.Text = "Record Saved Successfully";
                                    Session.Remove("dtinsertsale");
                                    Session.Remove("dtinsertproducts");
                                    List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                    if (selectedSeats != null)
                                    {
                                        if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                        {
                                            selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                        }
                                    }
                                    Session.Remove("SeatM_" + seatid);
                                    Session.Remove("SeatS_" + seatid);
                                    Session.Remove("SeatP_" + seatid);
                                    Session.Remove("PageMode");
                                    Session.Remove("PageMode" + seatid);
                                    lblRecAmountMessage.Visible = false;
                                    lbldtSaleDateMessage.Visible = false;

                                    //added this lines due to FS - 198
                                    btnSave.Enabled = false;
                                    btnAdd.Enabled = false;
                                    btnClose.Enabled = false;
                                    btnDefaultPhone.Enabled = false;
                                    btnadd1.Enabled = false;
                                    // Disable the buttons in the GridView
                                    foreach (GridViewRow row in grdSale.Rows)
                                    {
                                        LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                        LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                        if (lnkDelete != null)
                                        {
                                            lnkDelete.Enabled = false;
                                            lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                        }
                                        if (lnkSelect != null)
                                        {
                                            lnkSelect.Enabled = false;
                                        }
                                    }
                                    // Disable the buttons in the GridView
                                    foreach (GridViewRow row in grdPro.Rows)
                                    {
                                        LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                        if (lnkDelete != null)
                                        {
                                            lnkDelete.Enabled = false;
                                            lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                        }
                                        LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                        if (lnkEdit != null)
                                        {
                                            lnkEdit.Enabled = false;
                                            lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                        }
                                    }

                                    //if (ddlCustomer.SelectedValue == "1")
                                    //{
                                    //    try
                                    //    {
                                    //        using (HttpClient client = new HttpClient())
                                    //        {
                                    //            string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //            var requestData = new
                                    //            {
                                    //                number = txtPhone.Text,
                                    //                message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                isGroup = 0
                                    //            };

                                    //            string json = new JavaScriptSerializer().Serialize(requestData);
                                    //            var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //            HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //            string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //            // Optional: log or display this somewhere if needed
                                    //            // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //        }
                                    //    }
                                    //    catch (Exception ex)
                                    //    {
                                    //        // Optionally log error
                                    //        // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //    }
                                    //}

                                    //if (ddlCustomer.SelectedValue != "1")
                                    //{
                                    //    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    //    DataTable dtnonapp = servicesalebl.GetNonAppUsers(Convert.ToInt32(dt1.Rows[0]["Customer_Id"]));

                                    //    if (dtnonapp.Rows.Count > 0)
                                    //    {
                                    //        try
                                    //        {
                                    //            using (HttpClient client = new HttpClient())
                                    //            {
                                    //                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //                var requestData = new
                                    //                {
                                    //                    number = txtPhone.Text,
                                    //                    message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                    isGroup = 0
                                    //                };

                                    //                string json = new JavaScriptSerializer().Serialize(requestData);
                                    //                var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //                string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //                // Optional: log or display this somewhere if needed
                                    //                // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //            }
                                    //        }
                                    //        catch (Exception ex)
                                    //        {
                                    //            // Optionally log error
                                    //            // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //        }
                                    //    }
                                    //}

                                    CustomerRegister(sender, e);
                                    Session["Source"] = "FromSale";
                                    DateTime execUsageSaleDate = DateTime.Now;
                                    DateTime.TryParse(dtSaleDate.Text, out execUsageSaleDate);
                                    Debug.WriteLine("[SaleClose] redirect path B reached, checking executive usage before invoice.");
                                    if (!EnsureExecutiveUsageRecordedBeforeInvoiceRedirect(userId, execUsageSaleDate))
                                        return;
                                    RedirectToAfterSaleInvoice();
                                }
                                else
                                {
                                    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    DataTable dt2 = servicesalebl.GetEmployeeid(txtPhone.Text);

                                    DataTable dtInsertSale = new DataTable();
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                    if (dt1.Rows.Count > 0)
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvanceReceived.Text) ? Convert.ToDecimal(txtAdvanceReceived.Text) : 0;
                                        // log the all passing parameters while calling SaveSaleMaster method

                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToDecimal(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", decimal.Parse(txtRecAmount.Text), 0, 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                        if (selectedSeats != null)
                                        {
                                            if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                            {
                                                selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                            }
                                        }
                                        Session.Remove("SeatM_" + seatid);
                                        Session.Remove("SeatS_" + seatid);
                                        Session.Remove("SeatP_" + seatid);
                                        Session.Remove("PageMode");
                                        Session.Remove("PageMode" + seatid);
                                        lblRecAmountMessage.Visible = false;
                                        lbldtSaleDateMessage.Visible = false;

                                        //added this lines due to FS - 198
                                        btnSave.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        btnAdd.Enabled = false;
                                        btnadd1.Enabled = false;
                                        btnClose.Enabled = false;
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdSale.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            if (lnkSelect != null)
                                            {
                                                lnkSelect.Enabled = false;
                                            }
                                        }
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdPro.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                            if (lnkEdit != null)
                                            {
                                                lnkEdit.Enabled = false;
                                                lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                        }

                                    }
                                    if (dt2.Rows.Count > 0)
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvanceReceived.Text) ? Convert.ToDecimal(txtAdvanceReceived.Text) : 0;
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt2.Rows[0]["Employee_id"].ToString()), txtRegCustomerName.Text, "", "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToDecimal(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", decimal.Parse(txtRecAmount.Text), 0, 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 1, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                        if (selectedSeats != null)
                                        {
                                            if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                            {
                                                selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                            }
                                        }
                                        Session.Remove("SeatM_" + seatid);
                                        Session.Remove("SeatS_" + seatid);
                                        Session.Remove("SeatP_" + seatid);
                                        Session.Remove("PageMode");
                                        Session.Remove("PageMode" + seatid);
                                        lblRecAmountMessage.Visible = false;
                                        lbldtSaleDateMessage.Visible = false;

                                        //added this lines due to FS - 198
                                        btnSave.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        btnAdd.Enabled = false;
                                        btnadd1.Enabled = false;
                                        btnClose.Enabled = false;
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdSale.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            if (lnkSelect != null)
                                            {
                                                lnkSelect.Enabled = false;
                                            }
                                        }
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdPro.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                            if (lnkEdit != null)
                                            {
                                                lnkEdit.Enabled = false;
                                                lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                        }
                                    }

                                    //if (ddlCustomer.SelectedValue == "1")
                                    //{
                                    //    try
                                    //    {
                                    //        using (HttpClient client = new HttpClient())
                                    //        {
                                    //            string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //            var requestData = new
                                    //            {
                                    //                number = txtPhone.Text,
                                    //                message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                isGroup = 0
                                    //            };

                                    //            string json = new JavaScriptSerializer().Serialize(requestData);
                                    //            var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //            HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //            string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //            // Optional: log or display this somewhere if needed
                                    //            // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //        }
                                    //    }
                                    //    catch (Exception ex)
                                    //    {
                                    //        // Optionally log error
                                    //        // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //    }
                                    //}

                                    //if (ddlCustomer.SelectedValue != "1")
                                    //{
                                    //    DataTable dttgut = servicesalebl.GetCustomer(txtPhone.Text);
                                    //    DataTable dtnonapp = servicesalebl.GetNonAppUsers(Convert.ToInt32(dt1.Rows[0]["Customer_Id"]));

                                    //    if (dtnonapp.Rows.Count > 0)
                                    //    {
                                    //        try
                                    //        {
                                    //            using (HttpClient client = new HttpClient())
                                    //            {
                                    //                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //                var requestData = new
                                    //                {
                                    //                    number = txtPhone.Text,
                                    //                    message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                    isGroup = 0
                                    //                };

                                    //                string json = new JavaScriptSerializer().Serialize(requestData);
                                    //                var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //                string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //                // Optional: log or display this somewhere if needed
                                    //                // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //            }
                                    //        }
                                    //        catch (Exception ex)
                                    //        {
                                    //            // Optionally log error
                                    //            // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //        }
                                    //    }
                                    //}

                                    CustomerRegister(sender, e);
                                    RedirectToAfterSaleInvoice();
                                }
                            }
                            else
                            {
                                lblmsg.Text = "Please Create Cash Sale Subsidiary Account";
                                return;
                            }
                        }

                        else if (ddlPaymentMethod.SelectedValue == "2" && txtbankref.Text != "")
                        {
                            DataTable dt = servicesalebl.CheckCashSaleAccount("Bank");

                            if (dt.Rows.Count > 0)
                            {
                                if (ddlCustomer.SelectedValue == "1")
                                {
                                    DataTable dtInsertSale = new DataTable();
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                    if (txtPhone.Text == "N/A")
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvanceReceived.Text) ? Convert.ToDecimal(txtAdvanceReceived.Text) : 0;
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, "", "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToDecimal(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, decimal.Parse(txtRecAmount.Text), 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                    }
                                    else
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvanceReceived.Text) ? Convert.ToDecimal(txtAdvanceReceived.Text) : 0;
                                        string CustomerCode = GetCustomerCode();
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, CustomerCode, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToDecimal(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, decimal.Parse(txtRecAmount.Text), 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                    }
                                    lblmsg.Text = "Record Saved Successfully";
                                    Session.Remove("dtinsertsale");
                                    Session.Remove("dtinsertproducts");
                                    Session.Remove("SeatM_" + seatid);
                                    Session.Remove("SeatS_" + seatid);
                                    Session.Remove("SeatP_" + seatid);
                                    Session.Remove("PageMode");
                                    Session.Remove("PageMode" + seatid);
                                    lblRecAmountMessage.Visible = false;
                                    lbldtSaleDateMessage.Visible = false;

                                    //added this lines due to FS - 198
                                    btnSave.Enabled = false;
                                    btnClose.Enabled = false;
                                    btnAdd.Enabled = false;
                                    btnDefaultPhone.Enabled = false;
                                    btnadd1.Enabled = false;
                                    // Disable the buttons in the GridView
                                    foreach (GridViewRow row in grdSale.Rows)
                                    {
                                        LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                        LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                        if (lnkDelete != null)
                                        {
                                            lnkDelete.Enabled = false;
                                            lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                        }
                                        if (lnkSelect != null)
                                        {
                                            lnkSelect.Enabled = false;
                                        }
                                    }
                                    // Disable the buttons in the GridView
                                    foreach (GridViewRow row in grdPro.Rows)
                                    {
                                        LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                        if (lnkDelete != null)
                                        {
                                            lnkDelete.Enabled = false;
                                            lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                        }
                                        LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                        if (lnkEdit != null)
                                        {
                                            lnkEdit.Enabled = false;
                                            lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                        }
                                    }

                                    //if (ddlCustomer.SelectedValue == "1")
                                    //{
                                    //    try
                                    //    {
                                    //        using (HttpClient client = new HttpClient())
                                    //        {
                                    //            string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //            var requestData = new
                                    //            {
                                    //                number = txtPhone.Text,
                                    //                message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                isGroup = 0
                                    //            };

                                    //            string json = new JavaScriptSerializer().Serialize(requestData);
                                    //            var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //            HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //            string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //            // Optional: log or display this somewhere if needed
                                    //            // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //        }
                                    //    }
                                    //    catch (Exception ex)
                                    //    {
                                    //        // Optionally log error
                                    //        // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //    }
                                    //}

                                    //if (ddlCustomer.SelectedValue != "1")
                                    //{
                                    //    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    //    DataTable dtnonapp = servicesalebl.GetNonAppUsers(Convert.ToInt32(dt1.Rows[0]["Customer_Id"]));

                                    //    if (dtnonapp.Rows.Count > 0)
                                    //    {
                                    //        try
                                    //        {
                                    //            using (HttpClient client = new HttpClient())
                                    //            {
                                    //                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //                var requestData = new
                                    //                {
                                    //                    number = txtPhone.Text,
                                    //                    message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                    isGroup = 0
                                    //                };

                                    //                string json = new JavaScriptSerializer().Serialize(requestData);
                                    //                var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //                string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //                // Optional: log or display this somewhere if needed
                                    //                // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //            }
                                    //        }
                                    //        catch (Exception ex)
                                    //        {
                                    //            // Optionally log error
                                    //            // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //        }
                                    //    }
                                    //}


                                    CustomerRegister(sender, e);
                                    RedirectToAfterSaleInvoice();
                                }
                                else
                                {
                                    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    DataTable dt2 = servicesalebl.GetEmployeeid(txtPhone.Text);
                                    DataTable dtInsertSale = new DataTable();
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                    if (dt1.Rows.Count > 0)
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvanceReceived.Text) ? Convert.ToDecimal(txtAdvanceReceived.Text) : 0;
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToDecimal(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, decimal.Parse(txtRecAmount.Text), 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                        if (selectedSeats != null)
                                        {
                                            if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                            {
                                                selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                            }
                                        }
                                        Session.Remove("SeatM_" + seatid);
                                        Session.Remove("SeatS_" + seatid);
                                        Session.Remove("SeatP_" + seatid);
                                        Session.Remove("PageMode");
                                        Session.Remove("PageMode" + seatid);
                                        lblRecAmountMessage.Visible = false;
                                        lbldtSaleDateMessage.Visible = false;

                                        //added this lines due to FS - 198
                                        btnSave.Enabled = false;
                                        btnClose.Enabled = false;
                                        btnAdd.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        btnadd1.Enabled = false;

                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdSale.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            if (lnkSelect != null)
                                            {
                                                lnkSelect.Enabled = false;
                                            }
                                        }
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdPro.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                            if (lnkEdit != null)
                                            {
                                                lnkEdit.Enabled = false;
                                                lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                            }

                                        }
                                    }
                                    if (dt2.Rows.Count > 0)
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvanceReceived.Text) ? Convert.ToDecimal(txtAdvanceReceived.Text) : 0;
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt2.Rows[0]["Employee_id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToDecimal(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, decimal.Parse(txtRecAmount.Text), 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 1, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                        if (selectedSeats != null)
                                        {
                                            if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                            {
                                                selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                            }
                                        }
                                        Session.Remove("SeatM_" + seatid);
                                        Session.Remove("SeatS_" + seatid);
                                        Session.Remove("SeatP_" + seatid);
                                        Session.Remove("PageMode");
                                        Session.Remove("PageMode" + seatid);
                                        lblRecAmountMessage.Visible = false;
                                        lbldtSaleDateMessage.Visible = false;

                                        //added this lines due to FS - 198
                                        btnSave.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        btnAdd.Enabled = false;
                                        btnadd1.Enabled = false;
                                        btnClose.Enabled = false;
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdSale.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            if (lnkSelect != null)
                                            {
                                                lnkSelect.Enabled = false;
                                            }
                                        }
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdPro.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                            if (lnkEdit != null)
                                            {
                                                lnkEdit.Enabled = false;
                                                lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                        }
                                    }

                                    //if (ddlCustomer.SelectedValue == "1")
                                    //{
                                    //    try
                                    //    {
                                    //        using (HttpClient client = new HttpClient())
                                    //        {
                                    //            string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //            var requestData = new
                                    //            {
                                    //                number = txtPhone.Text,
                                    //                message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                isGroup = 0
                                    //            };

                                    //            string json = new JavaScriptSerializer().Serialize(requestData);
                                    //            var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //            HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //            string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //            // Optional: log or display this somewhere if needed
                                    //            // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //        }
                                    //    }
                                    //    catch (Exception ex)
                                    //    {
                                    //        // Optionally log error
                                    //        // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //    }
                                    //}

                                    //if (ddlCustomer.SelectedValue != "1")
                                    //{
                                    //    DataTable dtget = servicesalebl.GetCustomer(txtPhone.Text);
                                    //    DataTable dtnonapp = servicesalebl.GetNonAppUsers(Convert.ToInt32(dt1.Rows[0]["Customer_Id"]));

                                    //    if (dtnonapp.Rows.Count > 0)
                                    //    {
                                    //        try
                                    //        {
                                    //            using (HttpClient client = new HttpClient())
                                    //            {
                                    //                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //                var requestData = new
                                    //                {
                                    //                    number = txtPhone.Text,
                                    //                    message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                    isGroup = 0
                                    //                };

                                    //                string json = new JavaScriptSerializer().Serialize(requestData);
                                    //                var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //                string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //                // Optional: log or display this somewhere if needed
                                    //                // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //            }
                                    //        }
                                    //        catch (Exception ex)
                                    //        {
                                    //            // Optionally log error
                                    //            // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //        }
                                    //    }
                                    //}


                                    CustomerRegister(sender, e);
                                    RedirectToAfterSaleInvoice();
                                }
                            }
                            else
                            {
                                lblmsg.Text = "Please Create Cash Sale Subsidiary Account";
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

                                if (dt.Rows.Count > 0)
                                {
                                    if (ddlCustomer.SelectedValue == "1")
                                    {
                                        DataTable dtInsertSale = new DataTable();
                                        dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                        DataTable dtInsertProduct = new DataTable();
                                        dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        if (txtPhone.Text == "N/A")
                                        {
                                            decimal advanceAmount = !string.IsNullOrEmpty(txtAdvanceReceived.Text) ? Convert.ToDecimal(txtAdvanceReceived.Text) : 0;

                                            servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, "", "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToDecimal(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtCash.Text), decimal.Parse(txtBank.Text), 0, dt2.Rows[0]["Account_No"].ToString(), DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                        }
                                        else
                                        {
                                            decimal advanceAmount = !string.IsNullOrEmpty(txtAdvanceReceived.Text) ? Convert.ToDecimal(txtAdvanceReceived.Text) : 0;
                                            string CustomerCode = GetCustomerCode();

                                            servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, CustomerCode, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToDecimal(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtCash.Text), decimal.Parse(txtBank.Text), 0, dt2.Rows[0]["Account_No"].ToString(), DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                        }

                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                        if (selectedSeats != null)
                                        {
                                            if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                            {
                                                selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                            }
                                        }
                                        Session.Remove("SeatM_" + seatid);
                                        Session.Remove("SeatS_" + seatid);
                                        Session.Remove("SeatP_" + seatid);
                                        Session.Remove("PageMode");
                                        Session.Remove("PageMode" + seatid);
                                        lblRecAmountMessage.Visible = false;
                                        lbldtSaleDateMessage.Visible = false;

                                        //added this lines due to FS - 198
                                        btnSave.Enabled = false;
                                        btnAdd.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        btnadd1.Enabled = false;
                                        btnClose.Enabled = false;
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdSale.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            if (lnkSelect != null)
                                            {
                                                lnkSelect.Enabled = false;
                                            }
                                        }
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdPro.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                            if (lnkEdit != null)
                                            {
                                                lnkEdit.Enabled = false;
                                                lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                        }
                                        //if (ddlCustomer.SelectedValue == "1")
                                        //{
                                        //    try
                                        //    {
                                        //        using (HttpClient client = new HttpClient())
                                        //        {
                                        //            string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                        //            var requestData = new
                                        //            {
                                        //                number = txtPhone.Text,
                                        //                message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                        //                isGroup = 0
                                        //            };

                                        //            string json = new JavaScriptSerializer().Serialize(requestData);
                                        //            var content = new StringContent(json, Encoding.UTF8, "application/json");

                                        //            HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                        //            string responseBody = response.Content.ReadAsStringAsync().Result;

                                        //            // Optional: log or display this somewhere if needed
                                        //            // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                        //        }
                                        //    }
                                        //    catch (Exception ex)
                                        //    {
                                        //        // Optionally log error
                                        //        // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                        //    }
                                        //}

                                        //if (ddlCustomer.SelectedValue != "1")
                                        //{
                                        //    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                        //    DataTable dtnonapp = servicesalebl.GetNonAppUsers(Convert.ToInt32(dt1.Rows[0]["Customer_Id"]));

                                        //    if (dtnonapp.Rows.Count > 0)
                                        //    {
                                        //        try
                                        //        {
                                        //            using (HttpClient client = new HttpClient())
                                        //            {
                                        //                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                        //                var requestData = new
                                        //                {
                                        //                    number = txtPhone.Text,
                                        //                    message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                        //                    isGroup = 0
                                        //                };

                                        //                string json = new JavaScriptSerializer().Serialize(requestData);
                                        //                var content = new StringContent(json, Encoding.UTF8, "application/json");

                                        //                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                        //                string responseBody = response.Content.ReadAsStringAsync().Result;

                                        //                // Optional: log or display this somewhere if needed
                                        //                // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                        //            }
                                        //        }
                                        //        catch (Exception ex)
                                        //        {
                                        //            // Optionally log error
                                        //            // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                        //        }
                                        //    }
                                        //}

                                        CustomerRegister(sender, e);
                                        RedirectToAfterSaleInvoice();
                                    }
                                    else
                                    {
                                        DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                        DataTable dttttt2 = servicesalebl.GetEmployeeid(txtPhone.Text);
                                        DataTable dtInsertSale = new DataTable();
                                        DataTable dtInsertProduct = new DataTable();
                                        dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                        dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        if (dt1.Rows.Count > 0)
                                        {


                                            decimal advanceAmount = !string.IsNullOrEmpty(txtAdvanceReceived.Text) ? Convert.ToDecimal(txtAdvanceReceived.Text) : 0;

                                            servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToDecimal(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtCash.Text), decimal.Parse(txtBank.Text), 0, dt2.Rows[0]["Account_No"].ToString(), DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                            lblmsg.Text = "Record Saved Successfully";
                                            Session.Remove("dtinsertsale");
                                            Session.Remove("dtinsertproducts");
                                            Session.Remove("SeatM_" + seatid);
                                            Session.Remove("SeatS_" + seatid);
                                            Session.Remove("SeatP_" + seatid);
                                            List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                            if (selectedSeats != null)
                                            {
                                                if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                                {
                                                    selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                                }
                                            }
                                            Session.Remove("PageMode");
                                            Session.Remove("PageMode" + seatid);
                                            lblRecAmountMessage.Visible = false;
                                            lbldtSaleDateMessage.Visible = false;

                                            //added this lines due to FS - 198
                                            btnSave.Enabled = false;
                                            btnAdd.Enabled = false;
                                            btnDefaultPhone.Enabled = false;
                                            btnadd1.Enabled = false;
                                            btnClose.Enabled = false;

                                            // Disable the buttons in the GridView
                                            foreach (GridViewRow row in grdSale.Rows)
                                            {
                                                LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                                LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                                if (lnkDelete != null)
                                                {
                                                    lnkDelete.Enabled = false;
                                                    lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                                }
                                                if (lnkSelect != null)
                                                {
                                                    lnkSelect.Enabled = false;
                                                }
                                            }
                                            // Disable the buttons in the GridView
                                            foreach (GridViewRow row in grdPro.Rows)
                                            {
                                                LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                                if (lnkDelete != null)
                                                {
                                                    lnkDelete.Enabled = false;
                                                    lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                                }
                                                LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                                if (lnkEdit != null)
                                                {
                                                    lnkEdit.Enabled = false;
                                                    lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                                }

                                            }
                                        }
                                        if (dttttt2.Rows.Count > 0)
                                        {
                                            decimal advanceAmount = !string.IsNullOrEmpty(txtAdvanceReceived.Text) ? Convert.ToDecimal(txtAdvanceReceived.Text) : 0;
                                            servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dttttt2.Rows[0]["Employee_id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToDecimal(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtCash.Text), decimal.Parse(txtBank.Text), 0, dt2.Rows[0]["Account_No"].ToString(), DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 1, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                            lblmsg.Text = "Record Saved Successfully";
                                            Session.Remove("dtinsertsale");
                                            Session.Remove("dtinsertproducts");
                                            List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                            if (selectedSeats != null)
                                            {
                                                if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                                {
                                                    selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                                }
                                            }
                                            Session.Remove("SeatM_" + seatid);
                                            Session.Remove("SeatS_" + seatid);
                                            Session.Remove("SeatP_" + seatid);
                                            Session.Remove("PageMode");
                                            Session.Remove("PageMode" + seatid);
                                            lblRecAmountMessage.Visible = false;
                                            lbldtSaleDateMessage.Visible = false;

                                            //added this lines due to FS - 198
                                            btnSave.Enabled = false;
                                            btnDefaultPhone.Enabled = false;
                                            btnAdd.Enabled = false;
                                            btnadd1.Enabled = false;
                                            btnClose.Enabled = false;
                                            // Disable the buttons in the GridView
                                            foreach (GridViewRow row in grdSale.Rows)
                                            {
                                                LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                                LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                                if (lnkDelete != null)
                                                {
                                                    lnkDelete.Enabled = false;
                                                    lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                                }
                                                if (lnkSelect != null)
                                                {
                                                    lnkSelect.Enabled = false;
                                                }
                                            }
                                            // Disable the buttons in the GridView
                                            foreach (GridViewRow row in grdPro.Rows)
                                            {
                                                LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                                if (lnkDelete != null)
                                                {
                                                    lnkDelete.Enabled = false;
                                                    lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                                }
                                                LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                                if (lnkEdit != null)
                                                {
                                                    lnkEdit.Enabled = false;
                                                    lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                                }
                                            }

                                        }

                                        //if (ddlCustomer.SelectedValue == "1")
                                        //{
                                        //    try
                                        //    {
                                        //        using (HttpClient client = new HttpClient())
                                        //        {
                                        //            string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                        //            var requestData = new
                                        //            {
                                        //                number = txtPhone.Text,
                                        //                message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                        //                isGroup = 0
                                        //            };

                                        //            string json = new JavaScriptSerializer().Serialize(requestData);
                                        //            var content = new StringContent(json, Encoding.UTF8, "application/json");

                                        //            HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                        //            string responseBody = response.Content.ReadAsStringAsync().Result;

                                        //            // Optional: log or display this somewhere if needed
                                        //            // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                        //        }
                                        //    }
                                        //    catch (Exception ex)
                                        //    {
                                        //        // Optionally log error
                                        //        // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                        //    }
                                        //}

                                        //if (ddlCustomer.SelectedValue != "1")
                                        //{
                                        //    DataTable dtget = servicesalebl.GetCustomer(txtPhone.Text);
                                        //    DataTable dtnonapp = servicesalebl.GetNonAppUsers(Convert.ToInt32(dtget.Rows[0]["Customer_Id"]));

                                        //    if (dtnonapp.Rows.Count > 0)
                                        //    {
                                        //        try
                                        //        {
                                        //            using (HttpClient client = new HttpClient())
                                        //            {
                                        //                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                        //                var requestData = new
                                        //                {
                                        //                    number = txtPhone.Text,
                                        //                    message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                        //                    titisGrouple = 0
                                        //                };

                                        //                string json = new JavaScriptSerializer().Serialize(requestData);
                                        //                var content = new StringContent(json, Encoding.UTF8, "application/json");

                                        //                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                        //                string responseBody = response.Content.ReadAsStringAsync().Result;

                                        //                // Optional: log or display this somewhere if needed
                                        //                // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                        //            }
                                        //        }
                                        //        catch (Exception ex)
                                        //        {
                                        //            // Optionally log error
                                        //            // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                        //        }
                                        //    }
                                        //}

                                        CustomerRegister(sender, e);
                                        RedirectToAfterSaleInvoice();
                                    }
                                }
                                else
                                {
                                    lblmsg.Text = "Please Create Cash Sale Subsidiary Account";
                                    return;
                                }
                            }
                            else
                            {
                                lblErrorMsg.Text = "Received Amount must be equal to Cash and Bank Amount";
                                return;
                            }
                        }
                        else if (ddlPaymentMethod.SelectedValue == "4")
                        {
                            DataTable dt = servicesalebl.CheckCashSaleAccount("Sales Receivable");

                            if (dt.Rows.Count > 0)
                            {
                                if (ddlCustomer.SelectedValue == "1")
                                {
                                    DataTable dtInsertSale = new DataTable();
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    if (txtPhone.Text == "N/A")
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, "", "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", 0, 0, decimal.Parse(txtRecAmount.Text), "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                    }
                                    else
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        string CustomerCode = GetCustomerCode();
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, CustomerCode, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", 0, 0, decimal.Parse(txtRecAmount.Text), "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                    }

                                    lblmsg.Text = "Record Saved Successfully";
                                    Session.Remove("dtinsertsale");
                                    Session.Remove("dtinsertproducts");
                                    List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                    if (selectedSeats != null)
                                    {
                                        if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                        {
                                            selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                        }
                                    }
                                    Session.Remove("SeatM_" + seatid);
                                    Session.Remove("SeatS_" + seatid);
                                    Session.Remove("SeatP_" + seatid);
                                    Session.Remove("PageMode");
                                    Session.Remove("PageMode" + seatid);
                                    lblRecAmountMessage.Visible = false;
                                    lbldtSaleDateMessage.Visible = false;

                                    //added this lines due to FS - 198
                                    btnSave.Enabled = false;
                                    btnAdd.Enabled = false;
                                    btnClose.Enabled = false;
                                    btnDefaultPhone.Enabled = false;
                                    btnadd1.Enabled = false;
                                    // Disable the buttons in the GridView
                                    foreach (GridViewRow row in grdSale.Rows)
                                    {
                                        LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                        LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                        if (lnkDelete != null)
                                        {
                                            lnkDelete.Enabled = false;
                                            lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                        }
                                        if (lnkSelect != null)
                                        {
                                            lnkSelect.Enabled = false;
                                        }
                                    }
                                    // Disable the buttons in the GridView
                                    foreach (GridViewRow row in grdPro.Rows)
                                    {
                                        LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                        if (lnkDelete != null)
                                        {
                                            lnkDelete.Enabled = false;
                                            lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                        }
                                        LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                        if (lnkEdit != null)
                                        {
                                            lnkEdit.Enabled = false;
                                            lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                        }
                                    }

                                    //if (ddlCustomer.SelectedValue == "1")
                                    //{
                                    //    try
                                    //    {
                                    //        using (HttpClient client = new HttpClient())
                                    //        {
                                    //            string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //            var requestData = new
                                    //            {
                                    //                number = txtPhone.Text,
                                    //                message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                isGroup = 0
                                    //            };

                                    //            string json = new JavaScriptSerializer().Serialize(requestData);
                                    //            var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //            HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //            string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //            // Optional: log or display this somewhere if needed
                                    //            // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //        }
                                    //    }
                                    //    catch (Exception ex)
                                    //    {
                                    //        // Optionally log error
                                    //        // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //    }
                                    //}

                                    //if (ddlCustomer.SelectedValue != "1")
                                    //{
                                    //    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    //    DataTable dtnonapp = servicesalebl.GetNonAppUsers(Convert.ToInt32(dt1.Rows[0]["Customer_Id"]));

                                    //    if (dtnonapp.Rows.Count > 0)
                                    //    {
                                    //        try
                                    //        {
                                    //            using (HttpClient client = new HttpClient())
                                    //            {
                                    //                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //                var requestData = new
                                    //                {
                                    //                    number = txtPhone.Text,
                                    //                    message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                    isGroup = 0
                                    //                };

                                    //                string json = new JavaScriptSerializer().Serialize(requestData);
                                    //                var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //                string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //                // Optional: log or display this somewhere if needed
                                    //                // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //            }
                                    //        }
                                    //        catch (Exception ex)
                                    //        {
                                    //            // Optionally log error
                                    //            // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //        }
                                    //    }
                                    //}

                                    CustomerRegister(sender, e);
                                    RedirectToAfterSaleInvoice();
                                }
                                else
                                {
                                    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    DataTable dt2 = servicesalebl.GetEmployeeid(txtPhone.Text);
                                    DataTable dtInsertSale = new DataTable();
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                    if (dt1.Rows.Count > 0)
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", 0, 0, decimal.Parse(txtRecAmount.Text), "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                        if (selectedSeats != null)
                                        {
                                            if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                            {
                                                selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                            }
                                        }
                                        Session.Remove("SeatM_" + seatid);
                                        Session.Remove("SeatS_" + seatid);
                                        Session.Remove("SeatP_" + seatid);
                                        Session.Remove("PageMode");
                                        Session.Remove("PageMode" + seatid);
                                        lblRecAmountMessage.Visible = false;
                                        lbldtSaleDateMessage.Visible = false;

                                        //added this lines due to FS - 198
                                        btnSave.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        btnAdd.Enabled = false;
                                        btnadd1.Enabled = false;
                                        btnClose.Enabled = false;
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdSale.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            if (lnkSelect != null)
                                            {
                                                lnkSelect.Enabled = false;
                                            }
                                        }
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdPro.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                            if (lnkEdit != null)
                                            {
                                                lnkEdit.Enabled = false;
                                                lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                        }

                                        //DataTable chckcredit = servicesalebl.GetEmployeeServiceTotal(Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), 0);
                                        //if (chckcredit.Rows.Count > 0)
                                        //{
                                        //    servicesalebl.UpdateEmployeeCredit(Convert.ToDecimal(txtRecAmount.Text), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), 0);
                                        //}
                                        //else
                                        //{
                                        //    servicesalebl.InsertEmployeeCredit(Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), decimal.Parse(txtRecAmount.Text), 0, 0);
                                        //}

                                    }
                                    if (dt2.Rows.Count > 0)
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt2.Rows[0]["Employee_id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", 0, 0, decimal.Parse(txtRecAmount.Text), "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 1, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                        if (selectedSeats != null)
                                        {
                                            if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                            {
                                                selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                            }
                                        }
                                        Session.Remove("SeatM_" + seatid);
                                        Session.Remove("SeatS_" + seatid);
                                        Session.Remove("SeatP_" + seatid);
                                        Session.Remove("PageMode");
                                        Session.Remove("PageMode" + seatid);
                                        lblRecAmountMessage.Visible = false;
                                        lbldtSaleDateMessage.Visible = false;

                                        //added this lines due to FS - 198
                                        btnSave.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        btnAdd.Enabled = false;
                                        btnadd1.Enabled = false;
                                        btnClose.Enabled = false;
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdSale.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            if (lnkSelect != null)
                                            {
                                                lnkSelect.Enabled = false;
                                            }
                                        }
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdPro.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                            if (lnkEdit != null)
                                            {
                                                lnkEdit.Enabled = false;
                                                lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                        }
                                        //DataTable chckcredit = servicesalebl.GetEmployeeServiceTotal(Convert.ToInt32(dt2.Rows[0]["Employee_id"].ToString()), 1);
                                        //if (chckcredit.Rows.Count > 0)
                                        //{
                                        //    servicesalebl.UpdateEmployeeCredit(Convert.ToDecimal(txtRecAmount.Text), Convert.ToInt32(dt2.Rows[0]["Employee_id"].ToString()), 1);
                                        //}
                                        //else
                                        //{
                                        //    servicesalebl.InsertEmployeeCredit(Convert.ToInt32(dt2.Rows[0]["Employee_id"].ToString()), decimal.Parse(txtRecAmount.Text), 0, 1);
                                        //}
                                    }

                                    //if (ddlCustomer.SelectedValue == "1")
                                    //{
                                    //    try
                                    //    {
                                    //        using (HttpClient client = new HttpClient())
                                    //        {
                                    //            string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //            var requestData = new
                                    //            {
                                    //                number = txtPhone.Text,
                                    //                message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                isGroup = 0
                                    //            };

                                    //            string json = new JavaScriptSerializer().Serialize(requestData);
                                    //            var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //            HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //            string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //            // Optional: log or display this somewhere if needed
                                    //            // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //        }
                                    //    }
                                    //    catch (Exception ex)
                                    //    {
                                    //        // Optionally log error
                                    //        // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //    }
                                    //}

                                    //if (ddlCustomer.SelectedValue != "1")
                                    //{
                                    //    DataTable dtget = servicesalebl.GetCustomer(txtPhone.Text);
                                    //    DataTable dtnonapp = servicesalebl.GetNonAppUsers(Convert.ToInt32(dtget.Rows[0]["Customer_Id"]));

                                    //    if (dtnonapp.Rows.Count > 0)
                                    //    {
                                    //        try
                                    //        {
                                    //            using (HttpClient client = new HttpClient())
                                    //            {
                                    //                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //                var requestData = new
                                    //                {
                                    //                    number = txtPhone.Text,
                                    //                    message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                    isGroup = 0
                                    //                };

                                    //                string json = new JavaScriptSerializer().Serialize(requestData);
                                    //                var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //                string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //                // Optional: log or display this somewhere if needed
                                    //                // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //            }
                                    //        }
                                    //        catch (Exception ex)
                                    //        {
                                    //            // Optionally log error
                                    //            // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //        }
                                    //    }
                                    //}

                                    CustomerRegister(sender, e);
                                    RedirectToAfterSaleInvoice();
                                }
                            }
                            else
                            {
                                lblmsg.Text = "Please Create Cash Sale Subsidiary Account";
                                return;
                            }
                        }

                        else if (ddlPaymentMethod.SelectedValue == "5" && txtcrcash.Text != "" && txtcrcredit.Text != "")
                        {
                            decimal bank, cash, receive;
                            bank = decimal.Parse(txtcrcredit.Text);
                            cash = decimal.Parse(txtcrcash.Text);
                            receive = decimal.Parse(txtRecAmount.Text);
                            if ((bank + cash) == receive)
                            {

                                DataTable dt = servicesalebl.CheckCashSaleAccount("Cash");
                                DataTable dt2 = servicesalebl.CheckCashSaleAccount("Sales Receivable");

                                if (dt.Rows.Count > 0)
                                {
                                    if (ddlCustomer.SelectedValue == "1")
                                    {
                                        DataTable dtInsertSale = new DataTable();
                                        dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                        DataTable dtInsertProduct = new DataTable();
                                        dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        if (txtPhone.Text == "N/A")
                                        {
                                            decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                            servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, "", "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtcrcash.Text), 0, decimal.Parse(txtcrcredit.Text), dt2.Rows[0]["Account_No"].ToString(), DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                        }
                                        else
                                        {
                                            decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                            string CustomerCode = GetCustomerCode();
                                            servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, CustomerCode, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtcrcash.Text), 0, decimal.Parse(txtcrcredit.Text), dt2.Rows[0]["Account_No"].ToString(), DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                        }

                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                        if (selectedSeats != null)
                                        {
                                            if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                            {
                                                selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                            }
                                        }
                                        Session.Remove("SeatM_" + seatid);
                                        Session.Remove("SeatS_" + seatid);
                                        Session.Remove("SeatP_" + seatid);
                                        Session.Remove("PageMode");
                                        Session.Remove("PageMode" + seatid);
                                        lblRecAmountMessage.Visible = false;
                                        lbldtSaleDateMessage.Visible = false;

                                        //added this lines due to FS - 198
                                        btnSave.Enabled = false;
                                        btnAdd.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        btnadd1.Enabled = false;
                                        btnClose.Enabled = false;
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdSale.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            if (lnkSelect != null)
                                            {
                                                lnkSelect.Enabled = false;
                                            }
                                        }
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdPro.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                            if (lnkEdit != null)
                                            {
                                                lnkEdit.Enabled = false;
                                                lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                        }

                                        //if (ddlCustomer.SelectedValue == "1")
                                        //{
                                        //    try
                                        //    {
                                        //        using (HttpClient client = new HttpClient())
                                        //        {
                                        //            string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                        //            var requestData = new
                                        //            {
                                        //                number = txtPhone.Text,
                                        //                message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                        //                isGroup = 0
                                        //            };

                                        //            string json = new JavaScriptSerializer().Serialize(requestData);
                                        //            var content = new StringContent(json, Encoding.UTF8, "application/json");

                                        //            HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                        //            string responseBody = response.Content.ReadAsStringAsync().Result;

                                        //            // Optional: log or display this somewhere if needed
                                        //            // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                        //        }
                                        //    }
                                        //    catch (Exception ex)
                                        //    {
                                        //        // Optionally log error
                                        //        // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                        //    }
                                        //}

                                        //if (ddlCustomer.SelectedValue != "1")
                                        //{
                                        //    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                        //    DataTable dtnonapp = servicesalebl.GetNonAppUsers(Convert.ToInt32(dt1.Rows[0]["Customer_Id"]));

                                        //    if (dtnonapp.Rows.Count > 0)
                                        //    {
                                        //        try
                                        //        {
                                        //            using (HttpClient client = new HttpClient())
                                        //            {
                                        //                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                        //                var requestData = new
                                        //                {
                                        //                    number = txtPhone.Text,
                                        //                    message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                        //                    isGroup = 0
                                        //                };

                                        //                string json = new JavaScriptSerializer().Serialize(requestData);
                                        //                var content = new StringContent(json, Encoding.UTF8, "application/json");

                                        //                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                        //                string responseBody = response.Content.ReadAsStringAsync().Result;

                                        //                // Optional: log or display this somewhere if needed
                                        //                // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                        //            }
                                        //        }
                                        //        catch (Exception ex)
                                        //        {
                                        //            // Optionally log error
                                        //            // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                        //        }
                                        //    }
                                        //}

                                        CustomerRegister(sender, e);
                                        RedirectToAfterSaleInvoice();
                                    }
                                    else
                                    {
                                        DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                        DataTable dtt2 = servicesalebl.GetEmployeeid(txtPhone.Text);
                                        DataTable dtInsertSale = new DataTable();
                                        DataTable dtInsertProduct = new DataTable();
                                        dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                        dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        if (dt1.Rows.Count > 0)
                                        {
                                            decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                            servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtcrcash.Text), 0, decimal.Parse(txtcrcredit.Text), dt2.Rows[0]["Account_No"].ToString(), DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                            lblmsg.Text = "Record Saved Successfully";
                                            Session.Remove("dtinsertsale");
                                            Session.Remove("dtinsertproducts");
                                            Session.Remove("SeatM_" + seatid);
                                            Session.Remove("SeatS_" + seatid);
                                            Session.Remove("SeatP_" + seatid);
                                            List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                            if (selectedSeats != null)
                                            {
                                                if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                                {
                                                    selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                                }
                                            }
                                            Session.Remove("PageMode");
                                            Session.Remove("PageMode" + seatid);
                                            lblRecAmountMessage.Visible = false;
                                            lbldtSaleDateMessage.Visible = false;

                                            //added this lines due to FS - 198
                                            btnSave.Enabled = false;
                                            btnAdd.Enabled = false;
                                            btnDefaultPhone.Enabled = false;
                                            btnadd1.Enabled = false;
                                            btnClose.Enabled = false;

                                            // Disable the buttons in the GridView
                                            foreach (GridViewRow row in grdSale.Rows)
                                            {
                                                LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                                LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                                if (lnkDelete != null)
                                                {
                                                    lnkDelete.Enabled = false;
                                                    lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                                }
                                                if (lnkSelect != null)
                                                {
                                                    lnkSelect.Enabled = false;
                                                }
                                            }
                                            // Disable the buttons in the GridView
                                            foreach (GridViewRow row in grdPro.Rows)
                                            {
                                                LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                                if (lnkDelete != null)
                                                {
                                                    lnkDelete.Enabled = false;
                                                    lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                                }
                                                LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                                if (lnkEdit != null)
                                                {
                                                    lnkEdit.Enabled = false;
                                                    lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                                }

                                            }
                                            //DataTable chckcredit = servicesalebl.GetEmployeeServiceTotal(Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), 0);
                                            //if (chckcredit.Rows.Count > 0)
                                            //{
                                            //    servicesalebl.UpdateEmployeeCredit(Convert.ToDecimal(txtcrcredit.Text), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), 0);
                                            //}
                                            //else
                                            //{
                                            //    servicesalebl.InsertEmployeeCredit(Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), decimal.Parse(txtcrcredit.Text), 0, 0);
                                            //}
                                        }
                                        if (dtt2.Rows.Count > 0)
                                        {
                                            decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                            servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dtt2.Rows[0]["Employee_id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtcrcash.Text), 0, decimal.Parse(txtcrcredit.Text), dt2.Rows[0]["Account_No"].ToString(), DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 1, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                            lblmsg.Text = "Record Saved Successfully";
                                            Session.Remove("dtinsertsale");
                                            Session.Remove("dtinsertproducts");
                                            List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                            if (selectedSeats != null)
                                            {
                                                if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                                {
                                                    selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                                }
                                            }
                                            Session.Remove("SeatM_" + seatid);
                                            Session.Remove("SeatS_" + seatid);
                                            Session.Remove("SeatP_" + seatid);
                                            Session.Remove("PageMode");
                                            Session.Remove("PageMode" + seatid);
                                            lblRecAmountMessage.Visible = false;
                                            lbldtSaleDateMessage.Visible = false;

                                            //added this lines due to FS - 198
                                            btnSave.Enabled = false;
                                            btnDefaultPhone.Enabled = false;
                                            btnAdd.Enabled = false;
                                            btnadd1.Enabled = false;
                                            btnClose.Enabled = false;
                                            // Disable the buttons in the GridView
                                            foreach (GridViewRow row in grdSale.Rows)
                                            {
                                                LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                                LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                                if (lnkDelete != null)
                                                {
                                                    lnkDelete.Enabled = false;
                                                    lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                                }
                                                if (lnkSelect != null)
                                                {
                                                    lnkSelect.Enabled = false;
                                                }
                                            }
                                            // Disable the buttons in the GridView
                                            foreach (GridViewRow row in grdPro.Rows)
                                            {
                                                LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                                if (lnkDelete != null)
                                                {
                                                    lnkDelete.Enabled = false;
                                                    lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                                }
                                                LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                                if (lnkEdit != null)
                                                {
                                                    lnkEdit.Enabled = false;
                                                    lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                                }
                                            }
                                            //DataTable chckcredit = servicesalebl.GetEmployeeServiceTotal(Convert.ToInt32(dtt2.Rows[0]["Employee_id"].ToString()), 1);
                                            //if (chckcredit.Rows.Count > 0)
                                            //{
                                            //    servicesalebl.UpdateEmployeeCredit(Convert.ToDecimal(txtcrcredit.Text), Convert.ToInt32(dtt2.Rows[0]["Employee_id"].ToString()), 1);
                                            //}
                                            //else
                                            //{
                                            //    servicesalebl.InsertEmployeeCredit(Convert.ToInt32(dtt2.Rows[0]["Employee_id"].ToString()), decimal.Parse(txtcrcredit.Text), 0, 1);
                                            //}
                                        }

                                        //if (ddlCustomer.SelectedValue == "1")
                                        //{
                                        //    try
                                        //    {
                                        //        using (HttpClient client = new HttpClient())
                                        //        {
                                        //            string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                        //            var requestData = new
                                        //            {
                                        //                number = txtPhone.Text,
                                        //                message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                        //                isGroup = 0
                                        //            };

                                        //            string json = new JavaScriptSerializer().Serialize(requestData);
                                        //            var content = new StringContent(json, Encoding.UTF8, "application/json");

                                        //            HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                        //            string responseBody = response.Content.ReadAsStringAsync().Result;

                                        //            // Optional: log or display this somewhere if needed
                                        //            // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                        //        }
                                        //    }
                                        //    catch (Exception ex)
                                        //    {
                                        //        // Optionally log error
                                        //        // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                        //    }
                                        //}

                                        //if (ddlCustomer.SelectedValue != "1")
                                        //{
                                        //    DataTable dtget = servicesalebl.GetCustomer(txtPhone.Text);
                                        //    DataTable dtnonapp = servicesalebl.GetNonAppUsers(Convert.ToInt32(dtget.Rows[0]["Customer_Id"]));

                                        //    if (dtnonapp.Rows.Count > 0)
                                        //    {
                                        //        try
                                        //        {
                                        //            using (HttpClient client = new HttpClient())
                                        //            {
                                        //                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                        //                var requestData = new
                                        //                {
                                        //                    number = txtPhone.Text,
                                        //                    message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                        //                    isGroup = 0
                                        //                };

                                        //                string json = new JavaScriptSerializer().Serialize(requestData);
                                        //                var content = new StringContent(json, Encoding.UTF8, "application/json");

                                        //                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                        //                string responseBody = response.Content.ReadAsStringAsync().Result;

                                        //                // Optional: log or display this somewhere if needed
                                        //                // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                        //            }
                                        //        }
                                        //        catch (Exception ex)
                                        //        {
                                        //            // Optionally log error
                                        //            // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                        //        }
                                        //    }
                                        //}

                                        CustomerRegister(sender, e);
                                        RedirectToAfterSaleInvoice();
                                    }
                                }
                                else
                                {
                                    lblmsg.Text = "Please Create Sale Receivable Subsidiary Account";
                                    return;
                                }
                            }
                            else
                            {
                                lblErrorMsg.Text = "Total Amount must be equal to Cash and Credit Amount";
                                return;
                            }
                        }

                        else if (ddlPaymentMethod.SelectedValue == "6" && txtcrbank.Text != "" && txtcrcredit1.Text != "" && txtbankref.Text != "")
                        {
                            decimal bank, cash, receive;
                            bank = decimal.Parse(txtcrcredit1.Text);
                            cash = decimal.Parse(txtcrbank.Text);
                            receive = decimal.Parse(txtRecAmount.Text);
                            if ((bank + cash) == receive)
                            {

                                DataTable dt = servicesalebl.CheckCashSaleAccount("bank");
                                DataTable dt2 = servicesalebl.CheckCashSaleAccount("Sales Receivable");

                                if (dt.Rows.Count > 0)
                                {
                                    if (ddlCustomer.SelectedValue == "1")
                                    {
                                        DataTable dtInsertSale = new DataTable();
                                        dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                        DataTable dtInsertProduct = new DataTable();
                                        dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        if (txtPhone.Text == "N/A")
                                        {
                                            decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                            servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, "", "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, decimal.Parse(txtcrbank.Text), decimal.Parse(txtcrcredit1.Text), dt2.Rows[0]["Account_No"].ToString(), DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                        }
                                        else
                                        {
                                            decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                            string CustomerCode = GetCustomerCode();
                                            servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, CustomerCode, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, decimal.Parse(txtcrbank.Text), decimal.Parse(txtcrcredit1.Text), dt2.Rows[0]["Account_No"].ToString(), DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                        }

                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                        if (selectedSeats != null)
                                        {
                                            if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                            {
                                                selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                            }
                                        }
                                        Session.Remove("SeatM_" + seatid);
                                        Session.Remove("SeatS_" + seatid);
                                        Session.Remove("SeatP_" + seatid);
                                        Session.Remove("PageMode");
                                        Session.Remove("PageMode" + seatid);
                                        lblRecAmountMessage.Visible = false;
                                        lbldtSaleDateMessage.Visible = false;

                                        //added this lines due to FS - 198
                                        btnSave.Enabled = false;
                                        btnAdd.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        btnadd1.Enabled = false;
                                        btnClose.Enabled = false;
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdSale.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            if (lnkSelect != null)
                                            {
                                                lnkSelect.Enabled = false;
                                            }
                                        }
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdPro.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                            if (lnkEdit != null)
                                            {
                                                lnkEdit.Enabled = false;
                                                lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                        }

                                        //if (ddlCustomer.SelectedValue == "1")
                                        //{
                                        //    try
                                        //    {
                                        //        using (HttpClient client = new HttpClient())
                                        //        {
                                        //            string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                        //            var requestData = new
                                        //            {
                                        //                number = txtPhone.Text,
                                        //                message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                        //                isGroup = 0
                                        //            };

                                        //            string json = new JavaScriptSerializer().Serialize(requestData);
                                        //            var content = new StringContent(json, Encoding.UTF8, "application/json");

                                        //            HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                        //            string responseBody = response.Content.ReadAsStringAsync().Result;

                                        //            // Optional: log or display this somewhere if needed
                                        //            // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                        //        }
                                        //    }
                                        //    catch (Exception ex)
                                        //    {
                                        //        // Optionally log error
                                        //        // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                        //    }
                                        //}

                                        //if (ddlCustomer.SelectedValue != "1")
                                        //{
                                        //    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                        //    DataTable dtnonapp = servicesalebl.GetNonAppUsers(Convert.ToInt32(dt1.Rows[0]["Customer_Id"]));

                                        //    if (dtnonapp.Rows.Count > 0)
                                        //    {
                                        //        try
                                        //        {
                                        //            using (HttpClient client = new HttpClient())
                                        //            {
                                        //                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                        //                var requestData = new
                                        //                {
                                        //                    number = txtPhone.Text,
                                        //                    message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                        //                    isGroup = 0
                                        //                };

                                        //                string json = new JavaScriptSerializer().Serialize(requestData);
                                        //                var content = new StringContent(json, Encoding.UTF8, "application/json");

                                        //                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                        //                string responseBody = response.Content.ReadAsStringAsync().Result;

                                        //                // Optional: log or display this somewhere if needed
                                        //                // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                        //            }
                                        //        }
                                        //        catch (Exception ex)
                                        //        {
                                        //            // Optionally log error
                                        //            // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                        //        }
                                        //    }
                                        //}

                                        CustomerRegister(sender, e);
                                        RedirectToAfterSaleInvoice();
                                    }
                                    else
                                    {
                                        DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                        DataTable dttt2 = servicesalebl.GetEmployeeid(txtPhone.Text);
                                        DataTable dtInsertSale = new DataTable();
                                        DataTable dtInsertProduct = new DataTable();
                                        dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                        dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        if (dt1.Rows.Count > 0)
                                        {
                                            decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                            servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, decimal.Parse(txtcrbank.Text), decimal.Parse(txtcrcredit1.Text), dt2.Rows[0]["Account_No"].ToString(), DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                            lblmsg.Text = "Record Saved Successfully";
                                            Session.Remove("dtinsertsale");
                                            Session.Remove("dtinsertproducts");
                                            Session.Remove("SeatM_" + seatid);
                                            Session.Remove("SeatS_" + seatid);
                                            Session.Remove("SeatP_" + seatid);
                                            List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                            if (selectedSeats != null)
                                            {
                                                if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                                {
                                                    selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                                }
                                            }
                                            Session.Remove("PageMode");
                                            Session.Remove("PageMode" + seatid);
                                            lblRecAmountMessage.Visible = false;
                                            lbldtSaleDateMessage.Visible = false;

                                            //added this lines due to FS - 198
                                            btnSave.Enabled = false;
                                            btnAdd.Enabled = false;
                                            btnDefaultPhone.Enabled = false;
                                            btnadd1.Enabled = false;
                                            btnClose.Enabled = false;

                                            // Disable the buttons in the GridView
                                            foreach (GridViewRow row in grdSale.Rows)
                                            {
                                                LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                                LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                                if (lnkDelete != null)
                                                {
                                                    lnkDelete.Enabled = false;
                                                    lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                                }
                                                if (lnkSelect != null)
                                                {
                                                    lnkSelect.Enabled = false;
                                                }
                                            }
                                            // Disable the buttons in the GridView
                                            foreach (GridViewRow row in grdPro.Rows)
                                            {
                                                LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                                if (lnkDelete != null)
                                                {
                                                    lnkDelete.Enabled = false;
                                                    lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                                }
                                                LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                                if (lnkEdit != null)
                                                {
                                                    lnkEdit.Enabled = false;
                                                    lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                                }

                                            }
                                            //DataTable chckcredit = servicesalebl.GetEmployeeServiceTotal(Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), 0);
                                            //if (chckcredit.Rows.Count > 0)
                                            //{
                                            //    servicesalebl.UpdateEmployeeCredit(Convert.ToDecimal(txtcrcredit1.Text), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), 0);
                                            //}
                                            //else
                                            //{
                                            //    servicesalebl.InsertEmployeeCredit(Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), decimal.Parse(txtcrcredit1.Text), 0, 0);
                                            //}
                                        }
                                        if (dttt2.Rows.Count > 0)
                                        {
                                            decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                            servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dttt2.Rows[0]["Employee_id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, decimal.Parse(txtcrbank.Text), decimal.Parse(txtcrcredit1.Text), dt2.Rows[0]["Account_No"].ToString(), DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 1, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                            lblmsg.Text = "Record Saved Successfully";
                                            Session.Remove("dtinsertsale");
                                            Session.Remove("dtinsertproducts");
                                            List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                            if (selectedSeats != null)
                                            {
                                                if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                                {
                                                    selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                                }
                                            }
                                            Session.Remove("SeatM_" + seatid);
                                            Session.Remove("SeatS_" + seatid);
                                            Session.Remove("SeatP_" + seatid);
                                            Session.Remove("PageMode");
                                            Session.Remove("PageMode" + seatid);
                                            lblRecAmountMessage.Visible = false;
                                            lbldtSaleDateMessage.Visible = false;

                                            //added this lines due to FS - 198
                                            btnSave.Enabled = false;
                                            btnDefaultPhone.Enabled = false;
                                            btnAdd.Enabled = false;
                                            btnadd1.Enabled = false;
                                            btnClose.Enabled = false;
                                            // Disable the buttons in the GridView
                                            foreach (GridViewRow row in grdSale.Rows)
                                            {
                                                LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                                LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                                if (lnkDelete != null)
                                                {
                                                    lnkDelete.Enabled = false;
                                                    lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                                }
                                                if (lnkSelect != null)
                                                {
                                                    lnkSelect.Enabled = false;
                                                }
                                            }
                                            // Disable the buttons in the GridView
                                            foreach (GridViewRow row in grdPro.Rows)
                                            {
                                                LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                                if (lnkDelete != null)
                                                {
                                                    lnkDelete.Enabled = false;
                                                    lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                                }
                                                LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                                if (lnkEdit != null)
                                                {
                                                    lnkEdit.Enabled = false;
                                                    lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                                }
                                            }
                                            //DataTable chckcredit = servicesalebl.GetEmployeeServiceTotal(Convert.ToInt32(dttt2.Rows[0]["Employee_id"].ToString()), 1);
                                            //if (chckcredit.Rows.Count > 0)
                                            //{
                                            //    servicesalebl.UpdateEmployeeCredit(Convert.ToDecimal(txtcrcredit1.Text), Convert.ToInt32(dttt2.Rows[0]["Employee_id"].ToString()), 1);
                                            //}
                                            //else
                                            //{
                                            //    servicesalebl.InsertEmployeeCredit(Convert.ToInt32(dttt2.Rows[0]["Employee_id"].ToString()), decimal.Parse(txtcrcredit1.Text), 0, 1);
                                            //}
                                        }

                                        //if (ddlCustomer.SelectedValue == "1")
                                        //{
                                        //    try
                                        //    {
                                        //        using (HttpClient client = new HttpClient())
                                        //        {
                                        //            string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                        //            var requestData = new
                                        //            {
                                        //                number = txtPhone.Text,
                                        //                message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                        //                isGroup = 0
                                        //            };

                                        //            string json = new JavaScriptSerializer().Serialize(requestData);
                                        //            var content = new StringContent(json, Encoding.UTF8, "application/json");

                                        //            HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                        //            string responseBody = response.Content.ReadAsStringAsync().Result;

                                        //            // Optional: log or display this somewhere if needed
                                        //            // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                        //        }
                                        //    }
                                        //    catch (Exception ex)
                                        //    {
                                        //        // Optionally log error
                                        //        // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                        //    }
                                        //}

                                        //if (ddlCustomer.SelectedValue != "1")
                                        //{
                                        //    DataTable dtget = servicesalebl.GetCustomer(txtPhone.Text);
                                        //    DataTable dtnonapp = servicesalebl.GetNonAppUsers(Convert.ToInt32(dtget.Rows[0]["Customer_Id"]));

                                        //    if (dtnonapp.Rows.Count > 0)
                                        //    {
                                        //        try
                                        //        {
                                        //            using (HttpClient client = new HttpClient())
                                        //            {
                                        //                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                        //                var requestData = new
                                        //                {
                                        //                    number = txtPhone.Text,
                                        //                    message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                        //                    isGroup = "Fifty Shades"
                                        //                };

                                        //                string json = new JavaScriptSerializer().Serialize(requestData);
                                        //                var content = new StringContent(json, Encoding.UTF8, "application/json");

                                        //                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                        //                string responseBody = response.Content.ReadAsStringAsync().Result;

                                        //                // Optional: log or display this somewhere if needed
                                        //                // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                        //            }
                                        //        }
                                        //        catch (Exception ex)
                                        //        {
                                        //            // Optionally log error
                                        //            // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                        //        }
                                        //    }
                                        //}

                                        CustomerRegister(sender, e);
                                        RedirectToAfterSaleInvoice();
                                    }
                                }
                                else
                                {
                                    lblmsg.Text = "Please Create Sale Receivable Subsidiary Account";
                                    return;
                                }
                            }
                            else
                            {
                                lblErrorMsg.Text = "Total Amount must be equal to Credit and Bank Amount";
                                return;
                            }
                        }

                        else if (ddlPaymentMethod.SelectedValue == "7" && txtcrbank1.Text != "" && txtcrcash1.Text != "" && txtcrcredit2.Text != "" && txtbankref.Text != "")
                        {
                            decimal bank, cash, credit, receive;
                            bank = decimal.Parse(txtcrbank1.Text);
                            cash = decimal.Parse(txtcrcash1.Text);
                            credit = decimal.Parse(txtcrcredit2.Text);
                            receive = decimal.Parse(txtRecAmount.Text);
                            if ((bank + cash + credit) == receive)
                            {

                                DataTable dt = servicesalebl.CheckCashSaleAccount("bank");
                                DataTable dt2 = servicesalebl.CheckCashSaleAccount("Sales Receivable");

                                if (dt.Rows.Count > 0)
                                {
                                    if (ddlCustomer.SelectedValue == "1")
                                    {
                                        DataTable dtInsertSale = new DataTable();
                                        dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                        DataTable dtInsertProduct = new DataTable();
                                        dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        if (txtPhone.Text == "N/A")
                                        {
                                            decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                            servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, "", "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtcrcash1.Text), decimal.Parse(txtcrbank1.Text), decimal.Parse(txtcrcredit2.Text), dt2.Rows[0]["Account_No"].ToString(), DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                        }
                                        else
                                        {
                                            decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                            string CustomerCode = GetCustomerCode();
                                            servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, CustomerCode, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtcrcash1.Text), decimal.Parse(txtcrbank1.Text), decimal.Parse(txtcrcredit2.Text), dt2.Rows[0]["Account_No"].ToString(), DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                        }

                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                        if (selectedSeats != null)
                                        {
                                            if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                            {
                                                selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                            }
                                        }
                                        Session.Remove("SeatM_" + seatid);
                                        Session.Remove("SeatS_" + seatid);
                                        Session.Remove("SeatP_" + seatid);
                                        Session.Remove("PageMode");
                                        Session.Remove("PageMode" + seatid);
                                        lblRecAmountMessage.Visible = false;
                                        lbldtSaleDateMessage.Visible = false;

                                        //added this lines due to FS - 198
                                        btnSave.Enabled = false;
                                        btnAdd.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        btnadd1.Enabled = false;
                                        btnClose.Enabled = false;
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdSale.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            if (lnkSelect != null)
                                            {
                                                lnkSelect.Enabled = false;
                                            }
                                        }
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdPro.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                            if (lnkEdit != null)
                                            {
                                                lnkEdit.Enabled = false;
                                                lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                        }

                                        //if (ddlCustomer.SelectedValue == "1")
                                        //{
                                        //    try
                                        //    {
                                        //        using (HttpClient client = new HttpClient())
                                        //        {
                                        //            string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                        //            var requestData = new
                                        //            {
                                        //                number = txtPhone.Text,
                                        //                message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                        //                isGroup = 0
                                        //            };

                                        //            string json = new JavaScriptSerializer().Serialize(requestData);
                                        //            var content = new StringContent(json, Encoding.UTF8, "application/json");

                                        //            HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                        //            string responseBody = response.Content.ReadAsStringAsync().Result;

                                        //            // Optional: log or display this somewhere if needed
                                        //            // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                        //        }
                                        //    }
                                        //    catch (Exception ex)
                                        //    {
                                        //        // Optionally log error
                                        //        // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                        //    }
                                        //}

                                        //if (ddlCustomer.SelectedValue != "1")
                                        //{
                                        //    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                        //    DataTable dtnonapp = servicesalebl.GetNonAppUsers(Convert.ToInt32(dt1.Rows[0]["Customer_Id"]));

                                        //    if (dtnonapp.Rows.Count > 0)
                                        //    {
                                        //        try
                                        //        {
                                        //            using (HttpClient client = new HttpClient())
                                        //            {
                                        //                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                        //                var requestData = new
                                        //                {
                                        //                    number = txtPhone.Text,
                                        //                    message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                        //                    isGroup = 0
                                        //                };

                                        //                string json = new JavaScriptSerializer().Serialize(requestData);
                                        //                var content = new StringContent(json, Encoding.UTF8, "application/json");

                                        //                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                        //                string responseBody = response.Content.ReadAsStringAsync().Result;

                                        //                // Optional: log or display this somewhere if needed
                                        //                // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                        //            }
                                        //        }
                                        //        catch (Exception ex)
                                        //        {
                                        //            // Optionally log error
                                        //            // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                        //        }
                                        //    }
                                        //}

                                        CustomerRegister(sender, e);
                                        RedirectToAfterSaleInvoice();
                                    }
                                    else
                                    {
                                        DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                        DataTable dtttt2 = servicesalebl.GetEmployeeid(txtPhone.Text);
                                        DataTable dtInsertSale = new DataTable();
                                        DataTable dtInsertProduct = new DataTable();
                                        dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                        dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        if (dt1.Rows.Count > 0)
                                        {
                                            decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                            servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtcrcash1.Text), decimal.Parse(txtcrbank1.Text), decimal.Parse(txtcrcredit2.Text), dt2.Rows[0]["Account_No"].ToString(), DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                            lblmsg.Text = "Record Saved Successfully";
                                            Session.Remove("dtinsertsale");
                                            Session.Remove("dtinsertproducts");
                                            Session.Remove("SeatM_" + seatid);
                                            Session.Remove("SeatS_" + seatid);
                                            Session.Remove("SeatP_" + seatid);
                                            List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                            if (selectedSeats != null)
                                            {
                                                if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                                {
                                                    selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                                }
                                            }
                                            Session.Remove("PageMode");
                                            Session.Remove("PageMode" + seatid);
                                            lblRecAmountMessage.Visible = false;
                                            lbldtSaleDateMessage.Visible = false;

                                            //added this lines due to FS - 198
                                            btnSave.Enabled = false;
                                            btnAdd.Enabled = false;
                                            btnDefaultPhone.Enabled = false;
                                            btnadd1.Enabled = false;
                                            btnClose.Enabled = false;

                                            // Disable the buttons in the GridView
                                            foreach (GridViewRow row in grdSale.Rows)
                                            {
                                                LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                                LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                                if (lnkDelete != null)
                                                {
                                                    lnkDelete.Enabled = false;
                                                    lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                                }
                                                if (lnkSelect != null)
                                                {
                                                    lnkSelect.Enabled = false;
                                                }
                                            }
                                            // Disable the buttons in the GridView
                                            foreach (GridViewRow row in grdPro.Rows)
                                            {
                                                LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                                if (lnkDelete != null)
                                                {
                                                    lnkDelete.Enabled = false;
                                                    lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                                }
                                                LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                                if (lnkEdit != null)
                                                {
                                                    lnkEdit.Enabled = false;
                                                    lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                                }

                                            }
                                            //DataTable chckcredit = servicesalebl.GetEmployeeServiceTotal(Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), 0);
                                            //if (chckcredit.Rows.Count > 0)
                                            //{
                                            //    servicesalebl.UpdateEmployeeCredit(Convert.ToDecimal(txtcrcredit2.Text), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), 0);
                                            //}
                                            //else
                                            //{
                                            //    servicesalebl.InsertEmployeeCredit(Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), decimal.Parse(txtcrcredit2.Text), 0, 0);
                                            //}
                                        }
                                        if (dtttt2.Rows.Count > 0)
                                        {
                                            decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                            servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dtttt2.Rows[0]["Employee_id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtcrcash1.Text), decimal.Parse(txtcrbank1.Text), decimal.Parse(txtcrcredit2.Text), dt2.Rows[0]["Account_No"].ToString(), DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 1, 0, Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                            lblmsg.Text = "Record Saved Successfully";
                                            Session.Remove("dtinsertsale");
                                            Session.Remove("dtinsertproducts");
                                            List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                            if (selectedSeats != null)
                                            {
                                                if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                                {
                                                    selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                                }
                                            }
                                            Session.Remove("SeatM_" + seatid);
                                            Session.Remove("SeatS_" + seatid);
                                            Session.Remove("SeatP_" + seatid);
                                            Session.Remove("PageMode");
                                            Session.Remove("PageMode" + seatid);
                                            lblRecAmountMessage.Visible = false;
                                            lbldtSaleDateMessage.Visible = false;

                                            //added this lines due to FS - 198
                                            btnSave.Enabled = false;
                                            btnDefaultPhone.Enabled = false;
                                            btnAdd.Enabled = false;
                                            btnadd1.Enabled = false;
                                            btnClose.Enabled = false;
                                            // Disable the buttons in the GridView
                                            foreach (GridViewRow row in grdSale.Rows)
                                            {
                                                LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                                LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                                if (lnkDelete != null)
                                                {
                                                    lnkDelete.Enabled = false;
                                                    lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                                }
                                                if (lnkSelect != null)
                                                {
                                                    lnkSelect.Enabled = false;
                                                }
                                            }
                                            // Disable the buttons in the GridView
                                            foreach (GridViewRow row in grdPro.Rows)
                                            {
                                                LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                                if (lnkDelete != null)
                                                {
                                                    lnkDelete.Enabled = false;
                                                    lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                                }
                                                LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                                if (lnkEdit != null)
                                                {
                                                    lnkEdit.Enabled = false;
                                                    lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                                }
                                            }
                                            //DataTable chckcredit = servicesalebl.GetEmployeeServiceTotal(Convert.ToInt32(dtttt2.Rows[0]["Employee_id"].ToString()), 1);
                                            //if (chckcredit.Rows.Count > 0)
                                            //{
                                            //    servicesalebl.UpdateEmployeeCredit(Convert.ToDecimal(txtcrcredit2.Text), Convert.ToInt32(dtttt2.Rows[0]["Employee_id"].ToString()), 1);
                                            //}
                                            //else
                                            //{
                                            //    servicesalebl.InsertEmployeeCredit(Convert.ToInt32(dtttt2.Rows[0]["Employee_id"].ToString()), decimal.Parse(txtcrcredit2.Text), 0, 1);
                                            //}
                                        }

                                        //if (ddlCustomer.SelectedValue == "1")
                                        //{
                                        //    try
                                        //    {
                                        //        using (HttpClient client = new HttpClient())
                                        //        {
                                        //            string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                        //            var requestData = new
                                        //            {
                                        //                number = txtPhone.Text,
                                        //                message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                        //                isGroup = "Fifty Shades"
                                        //            };

                                        //            string json = new JavaScriptSerializer().Serialize(requestData);
                                        //            var content = new StringContent(json, Encoding.UTF8, "application/json");

                                        //            HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                        //            string responseBody = response.Content.ReadAsStringAsync().Result;

                                        //            // Optional: log or display this somewhere if needed
                                        //            // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                        //        }
                                        //    }
                                        //    catch (Exception ex)
                                        //    {
                                        //        // Optionally log error
                                        //        // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                        //    }
                                        //}

                                        //if (ddlCustomer.SelectedValue != "1")
                                        //{
                                        //    DataTable dtget = servicesalebl.GetCustomer(txtPhone.Text);
                                        //    DataTable dtnonapp = servicesalebl.GetNonAppUsers(Convert.ToInt32(dtget.Rows[0]["Customer_Id"]));

                                        //    if (dtnonapp.Rows.Count > 0)
                                        //    {
                                        //        try
                                        //        {
                                        //            using (HttpClient client = new HttpClient())
                                        //            {
                                        //                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                        //                var requestData = new
                                        //                {
                                        //                    number = txtPhone.Text,
                                        //                    message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                        //                    isGroup = 0
                                        //                };

                                        //                string json = new JavaScriptSerializer().Serialize(requestData);
                                        //                var content = new StringContent(json, Encoding.UTF8, "application/json");

                                        //                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                        //                string responseBody = response.Content.ReadAsStringAsync().Result;

                                        //                // Optional: log or display this somewhere if needed
                                        //                // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                        //            }
                                        //        }
                                        //        catch (Exception ex)
                                        //        {
                                        //            // Optionally log error
                                        //            // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                        //        }
                                        //    }
                                        //}

                                        CustomerRegister(sender, e);
                                        RedirectToAfterSaleInvoice();
                                    }
                                }
                                else
                                {
                                    lblmsg.Text = "Please Create Sale Receivable Subsidiary Account";
                                    return;
                                }
                            }
                            else
                            {
                                lblErrorMsg.Text = "Total Amount must be equal to Cash , Bank and Credit Amount";
                                return;
                            }
                        }
                        else if (ddlPaymentMethod.SelectedValue == "8" && txtredeempoint.Text != "")
                        {
                            if (Convert.ToInt32(txtredeempoint.Text) > Convert.ToInt32(txtPoints.Text))
                            {
                                lblredpointmsg.Visible = true;
                                lblredpointmsg.Text = "Insufficient Coins";
                                return;
                            }
                            else
                            {
                                lblredpointmsg.Visible = false;
                                lblredpointmsg.Text = "";
                            }
                            // Recalculate validatecoins from session DataTable if null
                            int validateCoins1 = 0;
                            if (Session["validatecoins"] != null)
                            {
                                validateCoins1 = Convert.ToInt32(Session["validatecoins"]);
                            }
                            else if (Session["SeatS_" + seatid] != null)
                            {
                                DataTable saleTable = (DataTable)Session["SeatS_" + seatid];
                                validateCoins1 = saleTable.AsEnumerable().Sum(row => Convert.ToInt32(row["Total_Points"]));
                                Session["validatecoins"] = validateCoins1;
                            }
                            
                            if (Convert.ToInt32(txtredeempoint.Text) > validateCoins1)
                            {
                                lblredpointmsg.Visible = true;
                                lblredpointmsg.Text = "Allow 75% coins for redeemption " + validateCoins1.ToString();
                                return;
                            }

                            DataTable dt = servicesalebl.CheckCashSaleAccount("Cash");

                            if (int.Parse(txtredeempoint.Text.Trim()) > int.Parse(txtPoints.Text.Trim()))
                            {
                                lblredpointmsg.Visible = true;
                                lblredpointmsg.Text = "Points Not Sufficent";
                                return;
                            }

                            if (dt.Rows.Count > 0)
                            {
                                if (ddlCustomer.SelectedValue == "1")
                                {
                                    DataTable dtInsertSale = new DataTable();
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    if (txtPhone.Text == "N/A")
                                    {
                                        if (Session["dtinsertMaster"] == null)
                                        {
                                            Master = GetTableMaster();
                                        }
                                        else
                                        {
                                            Master = (DataTable)Session["dtinsertMaster"];
                                            if (Master.Rows.Count > 0)
                                            {
                                                for (int i = 0; i < Master.Rows.Count; i++)
                                                {
                                                    int Serviceid = Convert.ToInt32(Master.Rows[i]["Service_Id"].ToString());
                                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                                    {
                                                        lblerror.Visible = true;
                                                        lblerror.Text = "Duplicate data cannot be Added.";
                                                        return;
                                                    }
                                                }
                                            }
                                        }
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, "", "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", decimal.Parse(txtRecAmount.Text), 0, 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, Convert.ToInt32(txtredeempoint.Text), Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                    }
                                    else
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                        string CustomerCode = GetCustomerCode();
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, CustomerCode, dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", decimal.Parse(txtRecAmount.Text), 0, 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, Convert.ToInt32(txtredeempoint.Text), Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                    }

                                    lblmsg.Text = "Record Saved Successfully";
                                    Session.Remove("dtinsertsale");
                                    Session.Remove("dtinsertproducts");
                                    List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                    if (selectedSeats != null)
                                    {
                                        if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                        {
                                            selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                        }
                                    }
                                    Session.Remove("SeatM_" + seatid);
                                    Session.Remove("SeatS_" + seatid);
                                    Session.Remove("SeatP_" + seatid);
                                    Session.Remove("PageMode");
                                    Session.Remove("PageMode" + seatid);
                                    lblRecAmountMessage.Visible = false;
                                    lbldtSaleDateMessage.Visible = false;

                                    //added this lines due to FS - 198
                                    btnSave.Enabled = false;
                                    btnAdd.Enabled = false;
                                    btnClose.Enabled = false;
                                    btnDefaultPhone.Enabled = false;
                                    btnadd1.Enabled = false;
                                    // Disable the buttons in the GridView
                                    foreach (GridViewRow row in grdSale.Rows)
                                    {
                                        LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                        LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                        if (lnkDelete != null)
                                        {
                                            lnkDelete.Enabled = false;
                                            lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                        }
                                        if (lnkSelect != null)
                                        {
                                            lnkSelect.Enabled = false;
                                        }
                                    }
                                    // Disable the buttons in the GridView
                                    foreach (GridViewRow row in grdPro.Rows)
                                    {
                                        LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                        if (lnkDelete != null)
                                        {
                                            lnkDelete.Enabled = false;
                                            lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                        }
                                        LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                        if (lnkEdit != null)
                                        {
                                            lnkEdit.Enabled = false;
                                            lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                        }
                                    }
                                    //if (ddlCustomer.SelectedValue == "1")
                                    //{
                                    //    try
                                    //    {
                                    //        using (HttpClient client = new HttpClient())
                                    //        {
                                    //            string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //            var requestData = new
                                    //            {
                                    //                number = txtPhone.Text,
                                    //                message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                isGroup = 0
                                    //            };

                                    //            string json = new JavaScriptSerializer().Serialize(requestData);
                                    //            var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //            HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //            string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //            // Optional: log or display this somewhere if needed
                                    //            // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //        }
                                    //    }
                                    //    catch (Exception ex)
                                    //    {
                                    //        // Optionally log error
                                    //        // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //    }
                                    //}

                                    //if (ddlCustomer.SelectedValue != "1")
                                    //{
                                    //    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    //    DataTable dtnonapp = servicesalebl.GetNonAppUsers(Convert.ToInt32(dt1.Rows[0]["Customer_Id"]));

                                    //    if (dtnonapp.Rows.Count > 0)
                                    //    {
                                    //        try
                                    //        {
                                    //            using (HttpClient client = new HttpClient())
                                    //            {
                                    //                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //                var requestData = new
                                    //                {
                                    //                    number = txtPhone.Text,
                                    //                    message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                    isGroup = 0
                                    //                };

                                    //                string json = new JavaScriptSerializer().Serialize(requestData);
                                    //                var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //                string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //                // Optional: log or display this somewhere if needed
                                    //                // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //            }
                                    //        }
                                    //        catch (Exception ex)
                                    //        {
                                    //            // Optionally log error
                                    //            // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //        }
                                    //    }
                                    //}

                                    CustomerRegister(sender, e);
                                    RedirectToAfterSaleInvoice();
                                }
                                else
                                {
                                    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    DataTable dt2 = servicesalebl.GetEmployeeid(txtPhone.Text);
                                    DataTable dtInsertSale = new DataTable();
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                    if (dt1.Rows.Count > 0)
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", decimal.Parse(txtRecAmount.Text), 0, 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, Convert.ToInt32(txtredeempoint.Text), Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                        if (selectedSeats != null)
                                        {
                                            if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                            {
                                                selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                            }
                                        }
                                        Session.Remove("SeatM_" + seatid);
                                        Session.Remove("SeatS_" + seatid);
                                        Session.Remove("SeatP_" + seatid);
                                        Session.Remove("PageMode");
                                        Session.Remove("PageMode" + seatid);
                                        lblRecAmountMessage.Visible = false;
                                        lbldtSaleDateMessage.Visible = false;

                                        //added this lines due to FS - 198
                                        btnSave.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        btnAdd.Enabled = false;
                                        btnadd1.Enabled = false;
                                        btnClose.Enabled = false;
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdSale.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            if (lnkSelect != null)
                                            {
                                                lnkSelect.Enabled = false;
                                            }
                                        }
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdPro.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                            if (lnkEdit != null)
                                            {
                                                lnkEdit.Enabled = false;
                                                lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                        }

                                    }
                                    if (dt2.Rows.Count > 0)
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt2.Rows[0]["Employee_id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), "", decimal.Parse(txtRecAmount.Text), 0, 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 1, Convert.ToInt32(txtredeempoint.Text), Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                        if (selectedSeats != null)
                                        {
                                            if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                            {
                                                selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                            }
                                        }
                                        Session.Remove("SeatM_" + seatid);
                                        Session.Remove("SeatS_" + seatid);
                                        Session.Remove("SeatP_" + seatid);
                                        Session.Remove("PageMode");
                                        Session.Remove("PageMode" + seatid);
                                        lblRecAmountMessage.Visible = false;
                                        lbldtSaleDateMessage.Visible = false;

                                        //added this lines due to FS - 198
                                        btnSave.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        btnAdd.Enabled = false;
                                        btnadd1.Enabled = false;
                                        btnClose.Enabled = false;
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdSale.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            if (lnkSelect != null)
                                            {
                                                lnkSelect.Enabled = false;
                                            }
                                        }
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdPro.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                            if (lnkEdit != null)
                                            {
                                                lnkEdit.Enabled = false;
                                                lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                        }
                                    }

                                    //if (ddlCustomer.SelectedValue == "1")
                                    //{
                                    //    try
                                    //    {
                                    //        using (HttpClient client = new
                                    //        HttpClient())
                                    //        {
                                    //            string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //            var requestData = new
                                    //            {
                                    //                number = txtPhone.Text,
                                    //                message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                isGroup = 0
                                    //            };

                                    //            string json = new JavaScriptSerializer().Serialize(requestData);
                                    //            var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //            HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //            string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //            // Optional: log or display this somewhere if needed
                                    //            // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //        }
                                    //    }
                                    //    catch (Exception ex)
                                    //    {
                                    //        // Optionally log error
                                    //        // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //    }
                                    //}

                                    //if (ddlCustomer.SelectedValue != "1")
                                    //{
                                    //    DataTable dtget = servicesalebl.GetCustomer(txtPhone.Text);
                                    //    DataTable dtnonapp = servicesalebl.GetNonAppUsers(Convert.ToInt32(dtget.Rows[0]["Customer_Id"]));

                                    //    if (dtnonapp.Rows.Count > 0)
                                    //    {
                                    //        try
                                    //        {
                                    //            using (HttpClient client = new HttpClient())
                                    //            {
                                    //                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //                var requestData = new
                                    //                {
                                    //                    number = txtPhone.Text,
                                    //                    message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                    isGroup = 0
                                    //                };

                                    //                string json = new JavaScriptSerializer().Serialize(requestData);
                                    //                var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //                string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //                // Optional: log or display this somewhere if needed
                                    //                // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //            }
                                    //        }
                                    //        catch (Exception ex)
                                    //        {
                                    //            // Optionally log error
                                    //            // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //        }
                                    //    }
                                    //}

                                    CustomerRegister(sender, e);
                                    RedirectToAfterSaleInvoice();
                                }

                            }
                            else
                            {
                                if (ddlPaymentMethod.SelectedValue == "2" /*&& txtbankref.Text != ""*/)
                                {
                                    if (txtbankref.Text == "")
                                    {
                                        lblbankrefmsg.Visible = true;
                                        lblbankrefmsg.Text = "Please Enter Bank Reference";
                                    }
                                }
                                if (ddlPaymentMethod.SelectedValue == "3" /*&& txtbankref.Text != "" && txtCash.Text != "" && txtBank.Text != ""*/)
                                {
                                    if (txtbankref.Text == "")
                                    {
                                        lblbankrefmsg.Visible = true;
                                        lblbankrefmsg.Text = "Please Enter Bank Reference";
                                    }
                                    if (txtCash.Text == "")
                                    {
                                        lblcashmsg.Visible = true;
                                        lblcashmsg.Text = "Please Enter Cash Amount";
                                    }
                                    if (txtBank.Text == "")
                                    {
                                        lblbankmsg.Visible = true;
                                        lblbankmsg.Text = "Please Enter Bank Amount";
                                    }
                                }
                                if (ddlPaymentMethod.SelectedValue == "5" /*&& txtcrcash.Text != "" && txtcrcredit.Text != ""*/)
                                {
                                    if (txtcrcash.Text == "")
                                    {
                                        lblcrcashmsg.Visible = true;
                                        lblcrcashmsg.Text = "Please Enter Cash Amount";
                                    }
                                    if (txtcrcredit.Text == "")
                                    {
                                        lblcrcreditmsg.Visible = true;
                                        lblcrcreditmsg.Text = "Please Enter Credit Amount";
                                    }
                                }
                                if (ddlPaymentMethod.SelectedValue == "6" /*&& txtcrbank.Text != "" && txtcrcredit1.Text != "" && txtbankref.Text != ""*/)
                                {
                                    if (txtcrbank.Text == "")
                                    {
                                        lblcrbankmsg.Visible = true;
                                        lblcrbankmsg.Text = "Please Enter Bank Amount";
                                    }
                                    if (txtcrcredit1.Text == "")
                                    {
                                        lblcrcredit1msg.Visible = true;
                                        lblcrcredit1msg.Text = "Please Enter Credit Amount";
                                    }
                                    if (txtbankref.Text == "")
                                    {
                                        lblbankrefmsg.Visible = true;
                                        lblbankrefmsg.Text = "Please Enter Bank Reference";
                                    }
                                }
                                if (ddlPaymentMethod.SelectedValue == "7" /*&& txtcrbank1.Text != "" && txtcrcash1.Text != "" && txtcrcredit2.Text != "" && txtbankref.Text != ""*/)
                                {
                                    if (txtcrbank1.Text == "")
                                    {
                                        lblcrbank1msg.Visible = true;
                                        lblcrbank1msg.Text = "Please Enter Bank Amount";
                                    }
                                    if (txtcrcash1.Text == "")
                                    {
                                        lblcrcash1msg.Visible = true;
                                        lblcrcash1msg.Text = "Please Enter Cash Amount";
                                    }
                                    if (txtcrcredit2.Text == "")
                                    {
                                        lblcrcredit2msg.Visible = true;
                                        lblcrcredit2msg.Text = "Please Enter Credit Amount";
                                    }
                                    if (txtbankref.Text == "")
                                    {
                                        lblbankrefmsg.Visible = true;
                                        lblbankrefmsg.Text = "Please Enter Bank Reference";
                                    }
                                }
                                if (ddlPaymentMethod.SelectedValue == "8")
                                {
                                    lblredpointmsg.Visible = true;
                                    lblredpointmsg.Text = "Please Insert Points";
                                }
                                //if (txtcrcredit1.Text == "")
                                //{
                                //    lblcrcredit1msg.Visible = true;
                                //    lblcrcredit1msg.Text = "Please Insert Amount";
                                //}
                                //if (txtcrbank.Text == "")
                                //{
                                //    lblcrbank1msg.Visible = true;
                                //    lblcrbank1msg.Text = "Please Insert Amount";
                                //}
                                return;
                            }
                        }
                        else if (ddlPaymentMethod.SelectedValue == "9" && txtredeempoint.Text != "" && txtRecAmount.Text != "")
                        {
                            DataTable dtt = servicesalebl.CheckCashSaleAccount("Cash");

                            if (Convert.ToInt32(txtredeempoint.Text) > Convert.ToInt32(txtPoints.Text))
                            {
                                lblredpointmsg.Visible = true;
                                lblredpointmsg.Text = "Insufficient Coins";
                                return;
                            }
                            else
                            {
                                lblredpointmsg.Visible = false;
                                lblredpointmsg.Text = "";
                            }

                            // Recalculate validatecoins from session DataTable if null
                            int validateCoins2 = 0;
                            if (Session["validatecoins"] != null)
                            {
                                validateCoins2 = Convert.ToInt32(Session["validatecoins"]);
                            }
                            else if (Session["SeatS_" + seatid] != null)
                            {
                                DataTable saleTable = (DataTable)Session["SeatS_" + seatid];
                                validateCoins2 = saleTable.AsEnumerable().Sum(row => Convert.ToInt32(row["Total_Points"]));
                                Session["validatecoins"] = validateCoins2;
                            }
                            
                            if (Convert.ToInt32(txtredeempoint.Text) > validateCoins2)
                            {
                                lblredpointmsg.Visible = true;
                                lblredpointmsg.Text = "Allow 75% coins for redeemption " + validateCoins2.ToString();
                                return;
                            }

                            if (dtt.Rows.Count > 0)
                            {
                                if (ddlCustomer.SelectedValue == "1")
                                {
                                    DataTable dtInsertSale = new DataTable();
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                    if (txtPhone.Text == "N/A")
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, "", "", dtt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtRecAmount.Text), 0, 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, Convert.ToInt32(txtredeempoint.Text), Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                    }
                                    else
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        string CustomerCode = GetCustomerCode();
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, CustomerCode, dtt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtRecAmount.Text), 0, 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, Convert.ToInt32(txtredeempoint.Text), Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                    }
                                    lblmsg.Text = "Record Saved Successfully";
                                    Session.Remove("dtinsertsale");
                                    Session.Remove("dtinsertproducts");
                                    Session.Remove("SeatM_" + seatid);
                                    Session.Remove("SeatS_" + seatid);
                                    Session.Remove("SeatP_" + seatid);
                                    Session.Remove("PageMode");
                                    Session.Remove("PageMode" + seatid);
                                    lblRecAmountMessage.Visible = false;
                                    lbldtSaleDateMessage.Visible = false;

                                    //added this lines due to FS - 198
                                    btnSave.Enabled = false;
                                    btnClose.Enabled = false;
                                    btnAdd.Enabled = false;
                                    btnDefaultPhone.Enabled = false;
                                    btnadd1.Enabled = false;
                                    // Disable the buttons in the GridView
                                    foreach (GridViewRow row in grdSale.Rows)
                                    {
                                        LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                        LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                        if (lnkDelete != null)
                                        {
                                            lnkDelete.Enabled = false;
                                            lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                        }
                                        if (lnkSelect != null)
                                        {
                                            lnkSelect.Enabled = false;
                                        }
                                    }
                                    // Disable the buttons in the GridView
                                    foreach (GridViewRow row in grdPro.Rows)
                                    {
                                        LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                        if (lnkDelete != null)
                                        {
                                            lnkDelete.Enabled = false;
                                            lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                        }
                                        LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                        if (lnkEdit != null)
                                        {
                                            lnkEdit.Enabled = false;
                                            lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                        }
                                    }

                                    //if (ddlCustomer.SelectedValue == "1")
                                    //{
                                    //    try
                                    //    {
                                    //        using (HttpClient client = new HttpClient())
                                    //        {
                                    //            string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //            var requestData = new
                                    //            {
                                    //                number = txtPhone.Text,
                                    //                message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                isGroup = 0
                                    //            };

                                    //            string json = new JavaScriptSerializer().Serialize(requestData);
                                    //            var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //            HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //            string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //            // Optional: log or display this somewhere if needed
                                    //            // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //        }
                                    //    }
                                    //    catch (Exception ex)
                                    //    {
                                    //        // Optionally log error
                                    //        // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //    }
                                    //}

                                    //if (ddlCustomer.SelectedValue != "1")
                                    //{
                                    //    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    //    DataTable dtnonapp = servicesalebl.GetNonAppUsers(Convert.ToInt32(dt1.Rows[0]["Customer_Id"]));

                                    //    if (dtnonapp.Rows.Count > 0)
                                    //    {
                                    //        try
                                    //        {
                                    //            using (HttpClient client = new HttpClient())
                                    //            {
                                    //                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //                var requestData = new
                                    //                {
                                    //                    number = txtPhone.Text,
                                    //                    message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                    isGroup = 0
                                    //                };

                                    //                string json = new JavaScriptSerializer().Serialize(requestData);
                                    //                var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //                string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //                // Optional: log or display this somewhere if needed
                                    //                // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //            }
                                    //        }
                                    //        catch (Exception ex)
                                    //        {
                                    //            // Optionally log error
                                    //            // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //        }
                                    //    }
                                    //}

                                    CustomerRegister(sender, e);
                                    RedirectToAfterSaleInvoice();
                                }
                                else
                                {
                                    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    DataTable dt2 = servicesalebl.GetEmployeeid(txtPhone.Text);
                                    DataTable dtInsertSale = new DataTable();
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                    if (dt1.Rows.Count > 0)
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dtt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtRecAmount.Text), 0, 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, Convert.ToInt32(txtredeempoint.Text), Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                        if (selectedSeats != null)
                                        {
                                            if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                            {
                                                selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                            }
                                        }
                                        Session.Remove("SeatM_" + seatid);
                                        Session.Remove("SeatS_" + seatid);
                                        Session.Remove("SeatP_" + seatid);
                                        Session.Remove("PageMode");
                                        Session.Remove("PageMode" + seatid);
                                        lblRecAmountMessage.Visible = false;
                                        lbldtSaleDateMessage.Visible = false;

                                        //added this lines due to FS - 198
                                        btnSave.Enabled = false;
                                        btnClose.Enabled = false;
                                        btnAdd.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        btnadd1.Enabled = false;

                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdSale.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            if (lnkSelect != null)
                                            {
                                                lnkSelect.Enabled = false;
                                            }
                                        }
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdPro.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                            if (lnkEdit != null)
                                            {
                                                lnkEdit.Enabled = false;
                                                lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                            }

                                        }
                                    }
                                    if (dt2.Rows.Count > 0)
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt2.Rows[0]["Employee_id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dtt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, decimal.Parse(txtRecAmount.Text), 0, 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 1, Convert.ToInt32(txtredeempoint.Text), Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                        if (selectedSeats != null)
                                        {
                                            if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                            {
                                                selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                            }
                                        }
                                        Session.Remove("SeatM_" + seatid);
                                        Session.Remove("SeatS_" + seatid);
                                        Session.Remove("SeatP_" + seatid);
                                        Session.Remove("PageMode");
                                        Session.Remove("PageMode" + seatid);
                                        lblRecAmountMessage.Visible = false;
                                        lbldtSaleDateMessage.Visible = false;

                                        //added this lines due to FS - 198
                                        btnSave.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        btnAdd.Enabled = false;
                                        btnadd1.Enabled = false;
                                        btnClose.Enabled = false;
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdSale.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            if (lnkSelect != null)
                                            {
                                                lnkSelect.Enabled = false;
                                            }
                                        }
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdPro.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                            if (lnkEdit != null)
                                            {
                                                lnkEdit.Enabled = false;
                                                lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                        }
                                    }

                                    //if (ddlCustomer.SelectedValue == "1")
                                    //{
                                    //    try
                                    //    {
                                    //        using (HttpClient client = new HttpClient())
                                    //        {
                                    //            string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //            var requestData = new
                                    //            {
                                    //                number = txtPhone.Text,
                                    //                message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                isGroup = 0
                                    //            };

                                    //            string json = new JavaScriptSerializer().Serialize(requestData);
                                    //            var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //            HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //            string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //            // Optional: log or display this somewhere if needed
                                    //            // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //        }
                                    //    }
                                    //    catch (Exception ex)
                                    //    {
                                    //        // Optionally log error
                                    //        // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //    }
                                    //}

                                    //if (ddlCustomer.SelectedValue != "1")
                                    //{
                                    //    DataTable dtget = servicesalebl.GetCustomer(txtPhone.Text);
                                    //    DataTable dtnonapp = servicesalebl.GetNonAppUsers(Convert.ToInt32(dtget.Rows[0]["Customer_Id"]));

                                    //    if (dtnonapp.Rows.Count > 0)
                                    //    {
                                    //        try
                                    //        {
                                    //            using (HttpClient client = new HttpClient())
                                    //            {
                                    //                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //                var requestData = new
                                    //                {
                                    //                    number = txtPhone.Text,
                                    //                    message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                    isGroup = 0
                                    //                };

                                    //                string json = new JavaScriptSerializer().Serialize(requestData);
                                    //                var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //                string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //                // Optional: log or display this somewhere if needed
                                    //                // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //            }
                                    //        }
                                    //        catch (Exception ex)
                                    //        {
                                    //            // Optionally log error
                                    //            // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //        }
                                    //    }
                                    //}

                                    CustomerRegister(sender, e);
                                    RedirectToAfterSaleInvoice();
                                }
                            }
                            else
                            {
                                lblmsg.Text = "Please Create Cash Sale Subsidiary Account";
                                return;
                            }
                        }

                        else if (ddlPaymentMethod.SelectedValue == "10" && txtredeempoint.Text != "" && txtRecAmount.Text != "")
                        {
                            DataTable dtt = servicesalebl.CheckCashSaleAccount("Bank");

                            if (Convert.ToInt32(txtredeempoint.Text) > Convert.ToInt32(txtPoints.Text))
                            {
                                lblredpointmsg.Visible = true;
                                lblredpointmsg.Text = "Insufficient Coins";
                                return;
                            }
                            else
                            {
                                lblredpointmsg.Visible = false;
                                lblredpointmsg.Text = "";
                            }

                            // Recalculate validatecoins from session DataTable if null
                            int validateCoins3 = 0;
                            if (Session["validatecoins"] != null)
                            {
                                validateCoins3 = Convert.ToInt32(Session["validatecoins"]);
                            }
                            else if (Session["SeatS_" + seatid] != null)
                            {
                                DataTable saleTable = (DataTable)Session["SeatS_" + seatid];
                                validateCoins3 = saleTable.AsEnumerable().Sum(row => Convert.ToInt32(row["Total_Points"]));
                                Session["validatecoins"] = validateCoins3;
                            }
                            
                            if (Convert.ToInt32(txtredeempoint.Text) > validateCoins3)
                            {
                                lblredpointmsg.Visible = true;
                                lblredpointmsg.Text = "Allow 75% coins for redeemption " + validateCoins3.ToString();
                                return;
                            }

                            if (dtt.Rows.Count > 0)
                            {
                                if (ddlCustomer.SelectedValue == "1")
                                {
                                    DataTable dtInsertSale = new DataTable();
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                    if (txtPhone.Text == "N/A")
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, "", "", dtt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, decimal.Parse(txtRecAmount.Text), 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, Convert.ToInt32(txtredeempoint.Text), Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                    }
                                    else
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        string CustomerCode = GetCustomerCode();
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), 0, txtRegCustomerName.Text, txtPhone.Text, CustomerCode, dtt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, decimal.Parse(txtRecAmount.Text), 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, Convert.ToInt32(txtredeempoint.Text), Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                    }
                                    lblmsg.Text = "Record Saved Successfully";
                                    Session.Remove("dtinsertsale");
                                    Session.Remove("dtinsertproducts");
                                    Session.Remove("SeatM_" + seatid);
                                    Session.Remove("SeatS_" + seatid);
                                    Session.Remove("SeatP_" + seatid);
                                    Session.Remove("PageMode");
                                    Session.Remove("PageMode" + seatid);
                                    lblRecAmountMessage.Visible = false;
                                    lbldtSaleDateMessage.Visible = false;

                                    //added this lines due to FS - 198
                                    btnSave.Enabled = false;
                                    btnClose.Enabled = false;
                                    btnAdd.Enabled = false;
                                    btnDefaultPhone.Enabled = false;
                                    btnadd1.Enabled = false;
                                    // Disable the buttons in the GridView
                                    foreach (GridViewRow row in grdSale.Rows)
                                    {
                                        LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                        LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                        if (lnkDelete != null)
                                        {
                                            lnkDelete.Enabled = false;
                                            lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                        }
                                        if (lnkSelect != null)
                                        {
                                            lnkSelect.Enabled = false;
                                        }
                                    }
                                    // Disable the buttons in the GridView
                                    foreach (GridViewRow row in grdPro.Rows)
                                    {
                                        LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                        if (lnkDelete != null)
                                        {
                                            lnkDelete.Enabled = false;
                                            lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                        }
                                        LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                        if (lnkEdit != null)
                                        {
                                            lnkEdit.Enabled = false;
                                            lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                        }
                                    }

                                    //if (ddlCustomer.SelectedValue == "1")
                                    //{
                                    //    try
                                    //    {
                                    //        using (HttpClient client = new HttpClient())
                                    //        {
                                    //            string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //            var requestData = new
                                    //            {
                                    //                number = txtPhone.Text,
                                    //                message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                isGroup = 0
                                    //            };

                                    //            string json = new JavaScriptSerializer().Serialize(requestData);
                                    //            var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //            HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //            string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //            // Optional: log or display this somewhere if needed
                                    //            // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //        }
                                    //    }
                                    //    catch (Exception ex)
                                    //    {
                                    //        // Optionally log error
                                    //        // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //    }
                                    //}

                                    //if (ddlCustomer.SelectedValue != "1")
                                    //{
                                    //    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    //    DataTable dtnonapp = servicesalebl.GetNonAppUsers(Convert.ToInt32(dt1.Rows[0]["Customer_Id"]));

                                    //    if (dtnonapp.Rows.Count > 0)
                                    //    {
                                    //        try
                                    //        {
                                    //            using (HttpClient client = new HttpClient())
                                    //            {
                                    //                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //                var requestData = new
                                    //                {
                                    //                    number = txtPhone.Text,
                                    //                    message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                    isGroup = 0
                                    //                };

                                    //                string json = new JavaScriptSerializer().Serialize(requestData);
                                    //                var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //                string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //                // Optional: log or display this somewhere if needed
                                    //                // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //            }
                                    //        }
                                    //        catch (Exception ex)
                                    //        {
                                    //            // Optionally log error
                                    //            // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //        }
                                    //    }
                                    //}

                                    CustomerRegister(sender, e);
                                    RedirectToAfterSaleInvoice();
                                }
                                else
                                {
                                    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                                    DataTable dt2 = servicesalebl.GetEmployeeid(txtPhone.Text);
                                    DataTable dtInsertSale = new DataTable();
                                    DataTable dtInsertProduct = new DataTable();
                                    dtInsertProduct = (DataTable)Session["SeatP_" + seatid];
                                    dtInsertSale = (DataTable)Session["SeatS_" + seatid];
                                    DateTime selectedDate = DateTime.Parse(dtSaleDate.Text).Date.Add(TimeZoneHelper.ConvertToUserTimeZone(DateTime.UtcNow).TimeOfDay);
                                    if (dt1.Rows.Count > 0)
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dtt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, decimal.Parse(txtRecAmount.Text), 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 0, Convert.ToInt32(txtredeempoint.Text), Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                        if (selectedSeats != null)
                                        {
                                            if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                            {
                                                selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                            }
                                        }
                                        Session.Remove("SeatM_" + seatid);
                                        Session.Remove("SeatS_" + seatid);
                                        Session.Remove("SeatP_" + seatid);
                                        Session.Remove("PageMode");
                                        Session.Remove("PageMode" + seatid);
                                        lblRecAmountMessage.Visible = false;
                                        lbldtSaleDateMessage.Visible = false;

                                        //added this lines due to FS - 198
                                        btnSave.Enabled = false;
                                        btnClose.Enabled = false;
                                        btnAdd.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        btnadd1.Enabled = false;

                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdSale.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            if (lnkSelect != null)
                                            {
                                                lnkSelect.Enabled = false;
                                            }
                                        }
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdPro.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                            if (lnkEdit != null)
                                            {
                                                lnkEdit.Enabled = false;
                                                lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                            }

                                        }
                                    }
                                    if (dt2.Rows.Count > 0)
                                    {
                                        decimal advanceAmount = !string.IsNullOrEmpty(txtAdvAmount.Text) ? Convert.ToDecimal(txtAdvAmount.Text) : 0;
                                        servicesalebl.SaveSaleMaster(Convert.ToInt32(ddlCustomer.SelectedValue), Convert.ToInt32(dt2.Rows[0]["Employee_id"].ToString()), txtRegCustomerName.Text, txtPhone.Text, "", dtt.Rows[0]["Account_No"].ToString(), Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtTotalAmount.Text), GetDiscountAmount(), userId, Convert.ToInt32(ddlServicePerson.SelectedValue), Convert.ToInt32(txtRecAmount.Text), /*DateTime.Parse(dtSaleDate.Text)*/ selectedDate, Convert.ToInt32(ddlPaymentMethod.SelectedValue), txtbankref.Text, 0, decimal.Parse(txtRecAmount.Text), 0, "", DateTime.Parse(lblstartTime.Text), userTime, txtAppointment.Text, advanceAmount, dtInsertSale, dtInsertProduct, 1, Convert.ToInt32(txtredeempoint.Text), Convert.ToDecimal(txttipamount.Text), Convert.ToInt32(Session["autoormanual"].ToString()), txtBookingNo.Text);
                                        lblmsg.Text = "Record Saved Successfully";
                                        Session.Remove("dtinsertsale");
                                        Session.Remove("dtinsertproducts");
                                        List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                                        if (selectedSeats != null)
                                        {
                                            if (selectedSeats.Contains("SessionSeat_" + seatIdMaster))
                                            {
                                                selectedSeats.Remove("SessionSeat_" + seatIdMaster);
                                            }
                                        }
                                        Session.Remove("SeatM_" + seatid);
                                        Session.Remove("SeatS_" + seatid);
                                        Session.Remove("SeatP_" + seatid);
                                        Session.Remove("PageMode");
                                        Session.Remove("PageMode" + seatid);
                                        lblRecAmountMessage.Visible = false;
                                        lbldtSaleDateMessage.Visible = false;

                                        //added this lines due to FS - 198
                                        btnSave.Enabled = false;
                                        btnDefaultPhone.Enabled = false;
                                        btnAdd.Enabled = false;
                                        btnadd1.Enabled = false;
                                        btnClose.Enabled = false;
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdSale.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            LinkButton lnkSelect = row.FindControl("lnkSelect") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            if (lnkSelect != null)
                                            {
                                                lnkSelect.Enabled = false;
                                            }
                                        }
                                        // Disable the buttons in the GridView
                                        foreach (GridViewRow row in grdPro.Rows)
                                        {
                                            LinkButton lnkDelete = row.FindControl("lnkDelete") as LinkButton;
                                            if (lnkDelete != null)
                                            {
                                                lnkDelete.Enabled = false;
                                                lnkDelete.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                            LinkButton lnkEdit = row.FindControl("lnkEdit") as LinkButton;

                                            if (lnkEdit != null)
                                            {
                                                lnkEdit.Enabled = false;
                                                lnkEdit.OnClientClick = null; // Remove the OnClientClick event handler
                                            }
                                        }
                                    }

                                    //if (ddlCustomer.SelectedValue == "1")
                                    //{
                                    //    try
                                    //    {
                                    //        using (HttpClient client = new HttpClient())
                                    //        {
                                    //            string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //            var requestData = new
                                    //            {
                                    //                number = txtPhone.Text,
                                    //                message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                isGroup = 0
                                    //            };

                                    //            string json = new JavaScriptSerializer().Serialize(requestData);
                                    //            var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //            HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //            string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //            // Optional: log or display this somewhere if needed
                                    //            // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //        }
                                    //    }
                                    //    catch (Exception ex)
                                    //    {
                                    //        // Optionally log error
                                    //        // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //    }
                                    //}

                                    //if (ddlCustomer.SelectedValue != "1")
                                    //{
                                    //    DataTable dtget = servicesalebl.GetCustomer(txtPhone.Text);
                                    //    DataTable dtnonapp = servicesalebl.GetNonAppUsers(Convert.ToInt32(dtget.Rows[0]["Customer_Id"]));

                                    //    if (dtnonapp.Rows.Count > 0)
                                    //    {
                                    //        try
                                    //        {
                                    //            using (HttpClient client = new HttpClient())
                                    //            {
                                    //                string apiUrl = "https://bull-organic-quickly.ngrok-free.app/sessions/fiftyshades/send-message";

                                    //                var requestData = new
                                    //                {
                                    //                    number = txtPhone.Text,
                                    //                    message = $"Dear {txtRegCustomerName.Text}, Thanks for using our services!\nKindly download our app '50 Shades' from the links below:\n\nAndroid:\nhttps://play.google.com/store/apps/details?id=com.fiftyshades&pcampaignid=web_share\niOS:\nhttps://apps.apple.com/pk/app/fifty-shades/id6740182338\n\nThank you!",
                                    //                    isGroup = 0
                                    //                };

                                    //                string json = new JavaScriptSerializer().Serialize(requestData);
                                    //                var content = new StringContent(json, Encoding.UTF8, "application/json");

                                    //                HttpResponseMessage response = client.PostAsync(apiUrl, content).Result;

                                    //                string responseBody = response.Content.ReadAsStringAsync().Result;

                                    //                // Optional: log or display this somewhere if needed
                                    //                // lblmsg.Text += $"<br/>SMS Response: {response.StatusCode}";
                                    //            }
                                    //        }
                                    //        catch (Exception ex)
                                    //        {
                                    //            // Optionally log error
                                    //            // lblmsg.Text += $"<br/>SMS sending failed: {ex.Message}";
                                    //        }
                                    //    }
                                    //}

                                    CustomerRegister(sender, e);
                                    RedirectToAfterSaleInvoice();
                                }
                            }
                            else
                            {
                                lblmsg.Text = "Please Create Cash Sale Subsidiary Account";
                                return;
                            }
                        }

                        else
                        {
                            if (txtRecAmount.Text == "")
                            {
                                lblRecAmountMessage.Visible = true;
                                lblRecAmountMessage.Text = "Please Insert Received Amount";
                            }
                            decimal receivedAmount = ParseMoney(txtRecAmount.Text);
                            if (ddlPaymentMethod.SelectedValue == "4")
                            {
                                if (receivedAmount < 1)
                                {
                                    lblRecAmountMessage.Visible = true;
                                    lblRecAmountMessage.Text = "Please Insert Valid Net Receivable Amount";
                                }
                            }
                            if (ddlPaymentMethod.SelectedValue == "8" || ddlPaymentMethod.SelectedValue == "9" || ddlPaymentMethod.SelectedValue == "10")
                            {
                                if (int.Parse(txtredeempoint.Text.Trim()) > int.Parse(txtPoints.Text.Trim()))
                                {
                                    lblredpointmsg.Visible = true;
                                    lblredpointmsg.Text = "Please Insert valid Points";
                                }
                            }
                            else
                            {
                                if (receivedAmount < 1)
                                {
                                    lblRecAmountMessage.Visible = true;
                                    lblRecAmountMessage.Text = "Please Insert Valid Received Amount";
                                }
                            }
                            if (ddlbranch.SelectedValue == "0")
                            {
                                lblBranchErr.Visible = true;
                                lblBranchErr.Text = "Please Select Branch";
                            }
                            if (dtSaleDate.Text == "")
                            {
                                lbldtSaleDateMessage.Visible = true;
                                lbldtSaleDateMessage.Text = "Please Select a Date";
                            }
                            if (txtPhone.Text == "")
                            {
                                lblPhoneMessage.Visible = true;
                                lblPhoneMessage.Text = "Please Insert Phone No";
                            }
                            if (lblstartTime.Text == "")
                            {
                                lblmsg.Text = "Please Save Records First";
                            }
                            return;
                        }
                    }
                    else
                    {

                        lblmsg.Text = "Please Add Records";
                        return;
                    }


                }
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            DataTable dt = servicesalebl.GetCustomerNameSearch(txtSearch.Text, branch);
            grdCus.DataSource = dt;
            grdCus.DataBind();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = "";
            DataTable dt = servicesalebl.GetCustomerName(branch);
            grdCus.DataSource = dt;
            grdCus.DataBind();

        }

        protected void chkSelect_CheckedChanged(object sender, EventArgs e)
        {
            ddlCustomer.Enabled = false;
            txtPhone.Enabled = false;
            txtRegCustomerName.Enabled = false;
            ddlCustomer.SelectedIndex = 1;
            CheckBox chkSelect = (CheckBox)sender;
            GridViewRow row = (GridViewRow)chkSelect.NamingContainer;
            Label lblCusName = (Label)row.FindControl("lblCusName");
            Label lblmobile = (Label)row.FindControl("lblmobile");


            if (chkSelect.Checked)
            {

                txtRegCustomerName.Text = lblCusName.Text;
                //Session["checkedCategoryId"] = 
                txtPhone.Text = lblmobile.Text;
                // Uncheck all other checkboxes in the GridView
                foreach (GridViewRow gridViewRow in grdCus.Rows)
                {
                    if (gridViewRow != row)
                    {
                        CheckBox otherCheckbox = (CheckBox)gridViewRow.FindControl("chkSelect");
                        otherCheckbox.Checked = false;
                    }
                }
                GetPaymentMethod();
            }
            else
            {
                txtPhone.Text = "";
                txtPhone.Text = "";
            }

            if (ddlCustomer.SelectedValue == "1")
            {
                txtReminingCredit.Text = "0";
            }
            else if (ddlCustomer.SelectedValue == "2")
            {
                DataTable dtcus = servicesalebl.GetCustomer(txtPhone.Text);
                if (dtcus.Rows.Count > 0)
                {
                    int customerId = Convert.ToInt32(dtcus.Rows[0]["Customer_Id"].ToString());
                    decimal rem = servicesalebl.GetRemCredit(customerId, 0);
                    txtReminingCredit.Text = rem.ToString();
                    txtPoints.Text = Convert.ToString(servicesalebl.GetRemPoints(customerId));
                }

            }
            else
            {
                DataTable dtcus = servicesalebl.GetEmployeeid(txtPhone.Text);
                if (dtcus.Rows.Count > 0)
                {
                    int employeeId = Convert.ToInt32(dtcus.Rows[0]["Employee_Id"].ToString());
                    decimal rem = servicesalebl.GetRemCredit(employeeId, 1);
                    txtReminingCredit.Text = rem.ToString();
                    txtPoints.Text = "0"; // Employees don't have points
                }
            }
        }
        //code merge
        public void GetAppointmentLookup()
        {
            DataTable dt = servicesalebl.AdminGetAppointment(Convert.ToInt32(ddlbranch.SelectedValue), dtSaleDate.Text);
            if (dt != null && dt.Rows.Count > 0)
            {
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
                //UpdatePanel1.Update();
            }
            else
            {
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
                lblNoRecAppoint.Visible = true;
                lblNoRecAppoint.Text = "Sorry! No Records Found";
                //UpdatePanel1.Update();
            }
        }
        protected void btnSearchAppoint_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (drpsearchby.SelectedValue == "0")
            {
                dt = servicesalebl.FilterCustomer("", "", "", Convert.ToInt32(BranchId), dtSaleDate.Text, Convert.ToInt32(1), Convert.ToInt32(10));
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
            }
            if (drpsearchby.SelectedValue == "1")
            {
                dt = servicesalebl.FilterCustomer(txtSearchAppoint.Text, "", "", Convert.ToInt32(BranchId), dtSaleDate.Text, Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
            }
            else if (drpsearchby.SelectedValue == "2")
            {
                dt = servicesalebl.FilterCustomer("", txtSearchAppoint.Text, "", Convert.ToInt32(BranchId), dtSaleDate.Text, Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
            }
            else if (drpsearchby.SelectedValue == "3")
            {
                dt = servicesalebl.FilterCustomer("", "", txtSearchAppoint.Text, Convert.ToInt32(BranchId), dtSaleDate.Text, Convert.ToInt32(1), Convert.ToInt32(99999999));
                grdCustomer.DataSource = dt;
                grdCustomer.DataBind();
            }
            if (grdCustomer.Rows.Count == 0)
            {

                lblNoRecAppoint.Visible = true;
                lblNoRecAppoint.Text = "Sorry! No Records Found";
            }
            else
            {
                lblNoRecAppoint.Visible = false;
            }
        }

        protected void btnResetAppoint_Click(object sender, EventArgs e)
        {
            txtSearchAppoint.Text = "";
            lblNoRecAppoint.Visible = false;
            GetAppointmentLookup();
            drpsearchby.SelectedIndex = 0;
        }

        protected void chkSelectAppoint_CheckedChanged(object sender, EventArgs e)
        {
            string appointmentid;

            masterdetail.Visible = false;
            masteramountsdiv.Visible = false;
            masterButtonsDiv.Visible = false;
            txtServiceName.Text = string.Empty;
            txtTotalAmount.Text = string.Empty;
            txtcostprod.Text = string.Empty;
            Session.Remove("SeatP_" + seatid);
            Session.Remove("SeatP_" + seatid);
            grdPro.DataSource = null;
            grdPro.DataBind();
            grdSale.DataSource = null;
            grdSale.DataBind();
            RadioButton chkSelectAppoint = (RadioButton)sender;
            GridViewRow row = (GridViewRow)chkSelectAppoint.NamingContainer;
            Label lblAppointmentNo = (Label)row.FindControl("lblAppointmentNo");
            Label lblAdvanceAmount = (Label)row.FindControl("lblAdvanceAmount");
            Label lblCustName = (Label)row.FindControl("lblCustName");
            Label lblCustPhoneNo = (Label)row.FindControl("lblCustPhoneNo");
            HiddenField hdnCustomerId = (HiddenField)row.FindControl("hdnCustomerId");
            HiddenField hdnAppointmentId = (HiddenField)row.FindControl("hdnAppointmentId");
            Session["hdnCustomerId"] = Convert.ToInt32(hdnCustomerId.Value);
            Session["hdnAppointmentId"] = Convert.ToInt32(hdnAppointmentId.Value);
            if (chkSelectAppoint.Checked)
            {
                string script1 = "<script>document.getElementById('" + btnAppointLookup.ClientID + "').disabled = true;</script>";
                Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script1);
                //DataTable dt = servicesalebl.GetAppointmentServices(lblAppointmentNo.Text);

                //txtRegCustomerName.Text = lblCustName.Text;
                //txtPhone.Text = lblCustPhoneNo.Text;
                //txtAppointment.Text = lblAppointmentNo.Text;
                //txtAdvAmount.Text = lblAdvanceAmount.Text;
                appointmentid = Session["hdnAppointmentId"].ToString();

                DataTable dt = servicesalebl.AppointmentDetails(Convert.ToInt32(appointmentid));
                if (dt.Rows[0]["Service_Person_Id"] != DBNull.Value && Convert.ToInt32(dt.Rows[0]["Service_Person_Id"]) != 0)
                {
                    foreach (DataRow roww in dt.Rows)
                    {
                        string serviceproviderid = roww["Service_Person_Id"].ToString();

                        bool existsinDropDown = ddlServicePerson.Items
                            .Cast<ListItem>()
                            .Any(Item => Item.Value == serviceproviderid);

                        if (existsinDropDown)
                        {
                            ddlServicePerson.SelectedValue = serviceproviderid;
                        }
                        else
                        {
                            lblPersonMessage.Visible = true;
                            lblPersonMessage.Text = "Service Provider Not Available";
                            return;
                        }

                        if (Session["SeatS_" + seatid] == null)
                        {
                            sale = GetTable();
                        }
                        else
                        {
                            sale = (DataTable)Session["SeatS_" + seatid];
                            if (sale.Rows.Count > 0)
                            {
                                for (int i = 0; i < sale.Rows.Count; i++)
                                {
                                    int Serviceid = Convert.ToInt32(sale.Rows[i]["Service_Id"].ToString());
                                    if (Serviceid == Convert.ToInt32(ddlService.SelectedValue))
                                    {
                                        lblerror.Visible = true;
                                        lblerror.Text = "Duplicate data cannot be Added.";
                                        return;
                                    }
                                }
                            }
                        }

                        Appointmentservicetable = GetTable();
                        foreach (DataRow row2 in dt.Rows)
                        {
                            Appointmentservicetable.ImportRow(row2);
                        }

                        decimal totalAmount = Appointmentservicetable.AsEnumerable()
                    .Sum(r => Convert.ToDecimal(r["Price"]));
                        txtTotalAmount.Text = totalAmount.ToString();


                        int totalpoints = Appointmentservicetable.AsEnumerable()
                .Sum(rr => Convert.ToInt32(rr["Total_Points"]));
                        txtredeempoint.Text = totalpoints.ToString();

                        Session["validatecoins"] = totalpoints;


                        txtRegCustomerName.Text = lblCustName.Text;
                        txtPhone.Text = lblCustPhoneNo.Text;
                        txtAppointment.Text = lblAppointmentNo.Text;
                        txtAdvAmount.Text = lblAdvanceAmount.Text;
                        grdSale.DataSource = Appointmentservicetable;
                        grdSale.DataBind();
                        masterdetail.Visible = true;
                        masteramountsdiv.Visible = true;
                        masterButtonsDiv.Visible = true;
                        lblPersonMessage.Visible = false;
                        lblPersonMessage.Text = "";
                        rbmanual.Checked = true;
                        txtmid.Enabled = true;
                        txtqr.Enabled = false;
                        txtqr.Text = "";
                        Session["autoormanual"] = "0";


                        DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                        if (dt1 != null && dt1.Rows.Count > 0)
                        {
                            int customerId = Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString());
                            txtPoints.Text = Convert.ToString(servicesalebl.GetRemPoints(customerId));
                            decimal remCredit = servicesalebl.GetRemCredit(customerId, 0);
                            txtReminingCredit.Text = remCredit.ToString();
                        }

                        GetPaymentMethod();
                        ddlCustomer.SelectedValue = "2";
                        //if (ddlCustomer.SelectedItem.Value == "1")
                        //{
                        //    while (ddlPaymentMethod.Items.Count > 3) // You want to remove the last four items
                        //    {
                        //        ddlPaymentMethod.Items.RemoveAt(ddlPaymentMethod.Items.Count - 1);
                        //    }
                        //}

                        Session["SeatS_" + seatid] = Appointmentservicetable;



                    }
                }
                txtRegCustomerName.Text = lblCustName.Text;
                txtPhone.Text = lblCustPhoneNo.Text;
                txtAppointment.Text = lblAppointmentNo.Text;
                txtAdvAmount.Text = lblAdvanceAmount.Text;
                ddlServicePerson.Focus();

                // Uncheck all other RadioButtons in the GridView
                foreach (GridViewRow gridViewRow in grdCustomer.Rows)
                {
                    if (gridViewRow != row)
                    {
                        RadioButton otherCheckbox = (RadioButton)gridViewRow.FindControl("chkSelectAppoint");
                        otherCheckbox.Checked = false;
                    }
                }
            }
            txtRegCustomerName.Enabled = false;
            txtPhone.Enabled = false;
            ddlCustomer.SelectedValue = "2";
            ddlCustomer.Enabled = false;
            btnDefaultPhone.Enabled = false;
            string script = "<script>document.getElementById('" + btnLookup.ClientID + "').disabled = true;</script>";
            Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableButtonScript", script);
        }

        protected void ddlServicePerson_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (txtAppointment.Text != "")
            {
                DataTable dt = servicesalebl.GetAppointmentServices(txtAppointment.Text);
                masterdetail.Visible = true;
                masteramountsdiv.Visible = true;
                masterButtonsDiv.Visible = true;

                if (dt.Rows.Count > 0)
                {
                    sale = GetTable();
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        sale.Rows.Add(dt.Rows[i]["Service_Id"].ToString(), dt.Rows[i]["Service_Name"].ToString(), dt.Rows[i]["Price"], ddlServicePerson.SelectedValue, ddlServicePerson.SelectedItem, 1);
                        grdSale.DataSource = sale;
                        grdSale.DataBind();
                        decimal totalAmount = sale.AsEnumerable()
                                 .Sum(row => Convert.ToDecimal(row["Price"]));
                        txtTotalAmount.Text = totalAmount.ToString();
                        if (txtcostprod.Text != "")
                        {
                            divTotalCost.Visible = true;
                        }
                        Session["SeatS_" + seatid] = sale;
                        GetServiceDetail(Convert.ToInt32(dt.Rows[i]["Service_Id"].ToString()), dt.Rows[i]["Service_Name"].ToString());
                    }
                }

            }
            //ddlServicePerson.SelectedValue = "0";
        }
        public void GetServiceDetail(int ServiceId, string ServiceName)//it will be called in case of appointment
        {
            ddlProducts.Enabled = true;
            DataTable dt = servicesalebl.GetProducts(Convert.ToInt32(ddlbranch.SelectedValue));
            DataRow dr = dt.NewRow();
            dr["Product_Name"] = "Please Select Products";
            dr["Product_Id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            ddlProducts.DataSource = dt;
            ddlProducts.DataTextField = "Product_Name";
            ddlProducts.DataValueField = "Product_Id";
            ddlProducts.DataBind();
            txtServiceName.Text = ServiceName;
            masterproductdetail.Visible = true;
            if (ServiceId != 0)
            {
                Session["ServiceId"] = ServiceId;
                DataTable dt1 = servicesalebl.GetServiceDetail(ServiceId);
                if (dt1 != null && dt1.Rows.Count > 0)
                {

                    decimal totalAmount = 0;
                    for (int i = 0; i < dt1.Rows.Count; i++)
                    {
                        int productId = Convert.ToInt32(dt1.Rows[i]["Product_Id"]);
                        int noofuse = Convert.ToInt32(dt1.Rows[i]["No_Of_Use"]);
                        DataTable dt2 = servicesalebl.GetProductCost(productId, Convert.ToInt32(ddlbranch.SelectedValue));

                        if (dt2 != null && dt2.Rows.Count > 0)
                        {
                            decimal result = Convert.ToDecimal(dt2.Rows[0]["Result"]);
                            totalAmount += (result * noofuse);
                            dt1.Rows[i]["Product_Usage_Cost"] = (result * noofuse).ToString("F2");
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
                        divTotalCost.Visible = true;
                    }
                    DataTable dtexistdata = new DataTable();
                    if (Session["SeatP_" + seatid] != null)
                    {
                        dtexistdata = (DataTable)Session["SeatP_" + seatid];

                        foreach (DataRow sourceRow in dt1.Rows)
                        {
                            // Create a new row with the same schema as dtDestination
                            DataRow newRow = dtexistdata.NewRow();
                            // Import the data from the source row to the new row
                            newRow.ItemArray = sourceRow.ItemArray;
                            // Add the new row to dtDestination
                            dtexistdata.Rows.Add(newRow);
                            dt1 = dtexistdata;
                        }
                    }

                    Session["SeatP_" + seatid] = dt1;
                    grdPro.DataSource = dt1;
                    grdPro.DataBind();
                }
                else
                {
                    if (dt1.Rows.Count == 0 && Session["SeatP_" + seatid] != null)
                    {
                        grdPro.DataSource = (DataTable)Session["SeatP_" + seatid];
                        grdPro.DataBind();
                    }
                    else
                    {
                        masterproductdetail.Visible = false;
                    }
                }
            }

        }

        protected void btnsearch1_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            if (ddlsearchby.SelectedValue == "1")
            {
                dt = servicesalebl.GetEmployeeFilter(txtsearch1.Text, "", "", branch);
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
            }

            else if (ddlsearchby.SelectedValue == "2")
            {
                dt = servicesalebl.GetEmployeeFilter("", txtsearch1.Text, "", branch);
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
            }
            else if (ddlsearchby.SelectedValue == "3")
            {
                dt = servicesalebl.GetEmployeeFilter("", "", txtsearch1.Text, branch);
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
            }
            else
            {
                dt = servicesalebl.GetEmployeeFilter("", "", "", branch);
                grdEmployee.DataSource = dt;
                grdEmployee.DataBind();
            }
        }

        protected void btnreset1_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            ddlsearchby.SelectedIndex = 0;
            txtsearch1.Text = "";
            dt = servicesalebl.GetEmployeeFilter("", "", "", branch);
            grdEmployee.DataSource = dt;
            grdEmployee.DataBind();

        }

        protected void chkSelect_CheckedChanged1(object sender, EventArgs e)
        {
            ddlCustomer.Enabled = false;
            txtPhone.Enabled = false;
            txtRegCustomerName.Enabled = false;
            ddlCustomer.SelectedIndex = 2;
            CheckBox chkSelect = (CheckBox)sender;
            GridViewRow row = (GridViewRow)chkSelect.NamingContainer;
            Label lblEmpName = (Label)row.FindControl("lblEmpName");
            Label lblEmpPhoneNo = (Label)row.FindControl("lblEmpPhoneNo");


            if (chkSelect.Checked)
            {

                txtRegCustomerName.Text = lblEmpName.Text;
                //Session["checkedCategoryId"] = 
                txtPhone.Text = lblEmpPhoneNo.Text;
                // Uncheck all other checkboxes in the GridView
                foreach (GridViewRow gridViewRow in grdCus.Rows)
                {
                    if (gridViewRow != row)
                    {
                        CheckBox otherCheckbox = (CheckBox)gridViewRow.FindControl("chkSelect");
                        otherCheckbox.Checked = false;
                    }
                }
                if (ddlCustomer.SelectedValue == "3")
                {
                    DataTable dtcus = servicesalebl.GetEmployeeid(txtPhone.Text);
                    decimal rem = servicesalebl.GetRemCredit(Convert.ToInt32(dtcus.Rows[0]["Employee_Id"].ToString()), 1);
                    txtReminingCredit.Text = rem.ToString();
                }
            }
            else
            {
                txtPhone.Text = "";
                txtPhone.Text = "";
            }
        }

        protected void dtSaleDate_TextChanged(object sender, EventArgs e)
        {
            // Preserve user-edited financial/payment state before date-change refresh.
            string keepDiscount = txtDiscount.Text;
            bool keepDiscountEnabled = txtDiscount.Enabled;
            string keepExecDiscountType = ddlExecDiscountType != null ? ddlExecDiscountType.SelectedValue : string.Empty;
            string keepPaymentMethod = ddlPaymentMethod != null ? ddlPaymentMethod.SelectedValue : string.Empty;
            bool keepPaymentMethodEnabled = ddlPaymentMethod != null && ddlPaymentMethod.Enabled;
            string keepRecAmount = txtRecAmount.Text;
            string keepCash = txtCash.Text;
            string keepBank = txtBank.Text;
            string keepBankRef = txtbankref.Text;
            string keepTip = txttipamount.Text;
            bool keepRecAmountEnabled = txtRecAmount.Enabled;
            bool keepCashEnabled = txtCash.Enabled;
            bool keepBankEnabled = txtBank.Enabled;
            bool keepBankRefEnabled = txtbankref.Enabled;
            bool keepTipEnabled = txttipamount.Enabled;

            string selectedBookingNo = ResolveBookingNoForSave();

            txtAppointment.Text = string.Empty;
            txtAdvAmount.Text = string.Empty;
            btnDefaultPhone.Enabled = true;
            GetServicePerson();
            GetAppointmentLookup();
            GetBookingLookup();

            // Keep selected booking sticky across sale-date postbacks.
            if (!string.IsNullOrWhiteSpace(selectedBookingNo))
            {
                txtBookingNo.Text = selectedBookingNo;
                Session["SelectedBookingNo"] = selectedBookingNo;
                LoadBookingData(selectedBookingNo);
            }

            // Restore preserved values so user-entered payment/discount fields do not reset.
            txtDiscount.Text = keepDiscount;
            txtDiscount.Enabled = keepDiscountEnabled;

            if (ddlExecDiscountType != null)
            {
                ListItem execItem = ddlExecDiscountType.Items.FindByValue(keepExecDiscountType);
                if (execItem != null)
                    ddlExecDiscountType.SelectedValue = keepExecDiscountType;
            }

            if (ddlPaymentMethod != null)
            {
                ListItem payItem = ddlPaymentMethod.Items.FindByValue(keepPaymentMethod);
                if (payItem != null)
                    ddlPaymentMethod.SelectedValue = keepPaymentMethod;
                ddlPaymentMethod.Enabled = keepPaymentMethodEnabled;
            }

            txtRecAmount.Text = keepRecAmount;
            txtCash.Text = keepCash;
            txtBank.Text = keepBank;
            txtbankref.Text = keepBankRef;
            txttipamount.Text = keepTip;

            txtRecAmount.Enabled = keepRecAmountEnabled;
            txtCash.Enabled = keepCashEnabled;
            txtBank.Enabled = keepBankEnabled;
            txtbankref.Enabled = keepBankRefEnabled;
            txttipamount.Enabled = keepTipEnabled;

            // Recompute dependent totals once from preserved values.
            txtDiscount_TextChanged(txtDiscount, EventArgs.Empty);
        }

        protected void txtmid_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = servicesalebl.GetCustomermid(Convert.ToInt32(txtmid.Text));
            if (dt.Rows.Count > 0)
            {
                txtPhone.Text = dt.Rows[0]["mobile_no"].ToString();
                txtPhone_TextChanged(sender, e);
                GetPaymentMethod();
                DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                txtPoints.Text = Convert.ToString(servicesalebl.GetRemPoints(Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString())));

            }
        }

        protected void rbqr_CheckedChanged(object sender, EventArgs e)
        {
            if (rbqr.Checked)
            {
                txtmid.Enabled = false;
                txtqr.Enabled = true;
                txtqr.Text = "";
                txtBookingNo.Enabled = false;
                txtBookingNo.Text = "";
                Session.Remove("SelectedBookingNo");
                txtqr.Focus();
                lblqrmsg.Visible = false;
                lblqrmsg.Text = string.Empty;
                lblbookingNomsg.Visible = false;
                lblbookingNomsg.Text = string.Empty;
                btnBookingLookup.Disabled = true; // Disable booking lookup in QR mode
                btnAppointLookup.Disabled = true;
                
                // Customer fields disabled - customer will auto-fill from QR scan
                txtPhone.Enabled = false;
                txtRegCustomerName.Enabled = false;
                btnDefaultPhone.Enabled = false;
                btnLookup.Disabled = true;  // Customer lookup disabled
                
                Session["autoormanual"] = "1";
            }
        }

        protected void rbmanual_CheckedChanged(object sender, EventArgs e)
        {
            if (rbmanual.Checked)
            {
                txtmid.Enabled = true;
                txtqr.Enabled = false;
                txtBookingNo.Enabled = false;
                txtBookingNo.Text = "";
                Session.Remove("SelectedBookingNo");
                txtqr.Text = "";
                txtmid.Text = "";
                txtmid.Focus();
                lblqrmsg.Visible = false;
                lblqrmsg.Text = string.Empty;
                lblbookingNomsg.Visible = false;
                lblbookingNomsg.Text = string.Empty;

                Session["autoormanual"] = "0";
                btnBookingLookup.Disabled = true; // Disable booking lookup in manual mode
                btnAppointLookup.Disabled = true; // Appointment lookup disabled
                
                // Customer fields disabled - no manual customer registration allowed
                txtPhone.Enabled = false;
                txtRegCustomerName.Enabled = false;
                btnDefaultPhone.Enabled = false;
                btnLookup.Disabled = true;  // Customer lookup disabled
            }
        }

        protected void rbBookingNo_CheckedChanged(object sender, EventArgs e)
        {
            if (rbBookingNo.Checked)
            {
                txtmid.Enabled = false;       // Manual disable
                txtqr.Enabled = false;        // QR disable
                txtqr.Text = "";
                txtBookingNo.Enabled = false; // Booking No disabled (uses lookup)
                txtBookingNo.Text = "";
                Session.Remove("SelectedBookingNo");
                lblqrmsg.Visible = false;
                lblqrmsg.Text = string.Empty;
                lblbookingNomsg.Visible = false;
                lblbookingNomsg.Text = string.Empty;

                btnBookingLookup.Disabled = false; // Enable booking lookup button
                btnAppointLookup.Disabled = true;  // Appointment lookup disabled
                
                // Customer fields disabled - customer will auto-fill from Booking selection
                txtPhone.Enabled = false;
                txtRegCustomerName.Enabled = false;
                btnDefaultPhone.Enabled = false;
                btnLookup.Disabled = true;  // Customer lookup disabled

                Session["autoormanual"] = "2";
            }
        }

        protected void txtReferralCode_TextChanged(object sender, EventArgs e)
        {
            lblReferralCodemsg.Text = "";
            lblReferralCodemsg.Visible = false;

            try
            {
                if (string.IsNullOrWhiteSpace(txtReferralCode.Text))
                    return;

                string phone = txtPhone.Text.Trim();
                string code = txtReferralCode.Text.Trim();
                int companyId = 1; // or Session["CompanyId"]

                DataTable dt;
                string message = servicesalebl.ValidateReferral(phone, code, companyId, out dt);

                if (dt != null && dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    int isValid = Convert.ToInt32(row["IsValid"]);

                    if (isValid == 1)
                    {
                        DivDiscountedAmount.Visible = true;

                        // Get initial discount rate (CustomerDiscountRate)
                        decimal initialDiscountRate = 0m;
                        if (row.Table.Columns.Contains("CustomerDiscountRate") &&
                            decimal.TryParse(row["CustomerDiscountRate"].ToString(), out decimal rate))
                        {
                            initialDiscountRate = rate / 100m;
                        }

                        // ---------- TOTAL AMOUNT ----------
                        decimal totalAmount = 0m;
                        decimal.TryParse(txtTotalAmount.Text, out totalAmount);

                        // Calculate ONE TIME discount (based on CustomerDiscountRate)
                        decimal initialDiscountAmount = totalAmount * initialDiscountRate;

                        // 1. Discounted Amount (Value after initial discount)
                        decimal discountedAmount = totalAmount - initialDiscountAmount;
                        txtDiscountedAmount.Text = discountedAmount.ToString("0.00");

                        // -------------------------------------------------------------
                        // ---------- 2. Calculate txtAfterDiscount.Text (Secondary Discount) ----------
                        // -------------------------------------------------------------

                        // Determine the Base Amount for the secondary discount (txtDiscount.Text)
                        decimal baseAmountForSecondDiscount = 0m;

                        // Check if discountedAmount is greater than zero.
                        if (discountedAmount > 0m)
                        {
                            // If initial discount was applied, use the discounted amount (e.g., 3600)
                            baseAmountForSecondDiscount = discountedAmount;
                        }
                        else
                        {
                            // If no initial discount, use the total amount (e.g., 4000)
                            baseAmountForSecondDiscount = totalAmount;
                        }

                        // Get the value from txtDiscount.Text and determine if it's % or Amount
                        decimal secondDiscountInput = 0m;
                        decimal finalSecondaryDiscountAmount = 0m;

                        if (decimal.TryParse(txtDiscount.Text.Replace("%", "").Trim(), out secondDiscountInput) && secondDiscountInput > 0)
                        {
                            // Check if the input field ends with '%' to treat it as a percentage
                            if (txtDiscount.Text.Trim().EndsWith("%"))
                            {
                                // Calculate Percentage Discount
                                decimal percentage = secondDiscountInput / 100m;
                                finalSecondaryDiscountAmount = baseAmountForSecondDiscount * percentage;
                            }
                            else
                            {
                                // Treat as a Fixed Amount Discount
                                finalSecondaryDiscountAmount = secondDiscountInput;
                            }

                            // Ensure the discount amount does not exceed the base amount
                            if (finalSecondaryDiscountAmount > baseAmountForSecondDiscount)
                            {
                                finalSecondaryDiscountAmount = baseAmountForSecondDiscount;
                            }
                        }

                        // Final calculation for After Discount Amount
                        decimal afterDiscountFinal = baseAmountForSecondDiscount - finalSecondaryDiscountAmount;
                        txtAfterDiscount.Text = afterDiscountFinal.ToString("0.00");

                        // -------------------------------------------------------------
                        // ---------- 3. Remaining Amount (Applying the SAME finalSecondaryDiscountAmount) ----------
                        // -------------------------------------------------------------

                        // NOTE: Hum yahan 'txtRemaining' ki existing value (agar koi ho) mein se 
                        // finalSecondaryDiscountAmount ko minus kar rahe hain, jaisa aapne pehle code mein kiya tha.
                        // Agar aap 'txtRemaining' ko 'txtAfterDiscount' ke barabar karna chahte hain, 
                        // toh niche wala logic badalna parega.

                        decimal remainingAmount = 0m;
                        decimal.TryParse(txtRemaining.Text, out remainingAmount); // Getting current value of txtRemaining

                        decimal ReceviedAmount = 0m;
                        decimal.TryParse(txtAdvanceReceived.Text, out ReceviedAmount); // Getting current value of txtRemaining

                        // We subtract the secondary discount amount (finalSecondaryDiscountAmount)
                        // Assuming 'remainingAmount' initially holds the 'baseAmountForSecondDiscount' or 'totalAmount'
                        // For a cleaner approach, you might want to re-evaluate what 'remaining' means.
                        decimal remainingAfterDiscount = afterDiscountFinal - ReceviedAmount;
                        txtRemaining.Text = remainingAfterDiscount.ToString("0.00");
                        foreach (DataColumn col in dt.Columns)
                        {
                            Debug.WriteLine($"{col.ColumnName}: {row[col]}");
                        }

                        // ✅ Full SP data available here:
                        string referralId = row["ReferralId"].ToString();
                        string referralCode = row["ReferralCode"].ToString();
                        string maxUses = row["MaxUses"].ToString();
                        string uses = row["Uses"].ToString();
                        string expiresAt = row["ExpiresAt"].ToString();
                        string customerNumber = row["CustomerNumber"].ToString();
                        string agentId = row["AgentId"].ToString();
                        string agentName = row["AgentName"].ToString();
                        string agentPhone = row["AgentPhone"].ToString();
                        string agentEmail = row["AgentEmail"].ToString();
                        string companyName = row["CompanyName"].ToString();

                        // 👇 you can assign these to labels or variables as needed
                        lblReferralCodemsg.Text = $"✅ {message}<br/>Referral: {referralCode}<br/>Agent: {agentName} ({agentPhone})";
                        lblReferralCodemsg.ForeColor = System.Drawing.Color.Green;
                        lblReferralCodemsg.Visible = true;

                        // Example: Save to session or hidden fields if you want to reuse later
                        Session["ReferralId"] = referralId;
                        Session["referralCode"] = referralCode;
                        Session["AgentName"] = agentName;
                        Session["agentPhone"] = agentPhone;
                    }
                    else
                    {
                        lblReferralCodemsg.Text = message;
                        lblReferralCodemsg.ForeColor = System.Drawing.Color.Red;
                        lblReferralCodemsg.Visible = true;
                        DivDiscountedAmount.Visible = false;

                    }
                }
                else
                {
                    lblReferralCodemsg.Text = "Invalid referral code or company.";
                    lblReferralCodemsg.ForeColor = System.Drawing.Color.Red;
                    lblReferralCodemsg.Visible = true;

                }
            }
            catch (Exception ex)
            {
                lblReferralCodemsg.Text = "Unable to validate referral right now. Please try again.";
                lblReferralCodemsg.Visible = true;
                Debug.WriteLine("❌ Exception in txtReferralCode_TextChanged: " + ex);
            }
        }

        private void LoadProductsForBooking(DataTable dtBooking)
        {
            try
            {
                // 🟢 1. Get unique ServiceIds
                var allServices = dtBooking.AsEnumerable()
                                           .Select(r => r.Field<int>("ServiceId"))
                                           .Distinct()
                                           .Where(id => id > 0)
                                           .ToList();

                if (allServices.Count == 0)
                {
                    grdPro.DataSource = null;
                    grdPro.DataBind();
                    return;
                }

                int branchId = Convert.ToInt32(ddlbranch.SelectedValue);

                // 🟢 2. Final merged product table
                DataTable dtFinal = null;

                foreach (int serviceId in allServices)
                {
                    // EXACT SAME CALL as GetServiceDetail
                    DataTable dt1 = servicesalebl.GetServiceDetail(serviceId);

                    if (dt1 == null || dt1.Rows.Count == 0)
                        continue;

                    // 🟢 Clone schema only once
                    if (dtFinal == null)
                    {
                        dtFinal = dt1.Clone();
                    }

                    // 🟢 3. EXACT SAME PRODUCT COST LOGIC (very important)
                    for (int i = 0; i < dt1.Rows.Count; i++)
                    {
                        int productId = Convert.ToInt32(dt1.Rows[i]["Product_Id"]);
                        int noofuse = Convert.ToInt32(dt1.Rows[i]["No_Of_Use"]);

                        DataTable dt2 = servicesalebl.GetProductCost(productId, branchId);

                        if (dt2 != null && dt2.Rows.Count > 0)
                        {
                            decimal result = Convert.ToDecimal(dt2.Rows[0]["Result"]);
                            decimal usageCost = result * noofuse;

                            // EXACT SAME STRING FORMAT like GetServiceDetail
                            dt1.Rows[i]["Product_Usage_Cost"] = usageCost.ToString("F2");
                        }
                    }

                    // 🟢 4. EXACT SAME "deep row copy" like GetServiceDetail
                    foreach (DataRow sourceRow in dt1.Rows)
                    {
                        DataRow newRow = dtFinal.NewRow();
                        newRow.ItemArray = sourceRow.ItemArray;
                        dtFinal.Rows.Add(newRow);
                    }
                }

                // 🟢 5. Bind final merged table
                grdPro.DataSource = dtFinal;
                grdPro.DataBind();

                // 🟢 6. Session save (same style)
                Session["SeatP_" + seatid] = dtFinal;

                // Keep Total Cost in sync when booking auto-load populates products.
                decimal totalCost = 0m;
                if (dtFinal != null)
                {
                    foreach (DataRow r in dtFinal.Rows)
                    {
                        totalCost += ParseMoney(Convert.ToString(r["Product_Usage_Cost"], CultureInfo.InvariantCulture));
                    }
                }
                txtcostprod.Text = totalCost.ToString("F2", CultureInfo.InvariantCulture);

                // 🟢 7. Show product detail section (from GetServiceDetail)
                masterproductdetail.Visible = true;
                divTotalCost.Visible = totalCost > 0m;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("ERROR LoadProductsForBooking: " + ex.Message);
            }
        }

        private decimal ComputeBookingAfterDiscount(decimal computedTotal, string discountVal, decimal dbAfterDiscount)
        {
            if (computedTotal <= 0m)
                return 0m;

            string raw = (discountVal ?? string.Empty).Trim();
            if (!string.IsNullOrWhiteSpace(raw))
            {
                if (raw.Contains("%"))
                {
                    decimal pct = ParseMoney(raw.Replace("%", "").Trim());
                    if (pct > 0m)
                        return Math.Max(0m, Math.Min(computedTotal, computedTotal - (computedTotal * pct / 100m)));
                }
                else
                {
                    decimal flat = ParseMoney(raw);
                    if (flat > 0m)
                        return Math.Max(0m, Math.Min(computedTotal, computedTotal - flat));
                }
            }

            if (dbAfterDiscount > 0m)
                return Math.Max(0m, Math.Min(computedTotal, dbAfterDiscount));

            return computedTotal;
        }

        protected void txtBookingNo_TextChanged(object sender, EventArgs e)
        {
            string bookingNo = (txtBookingNo.Text ?? string.Empty).Trim();
            txtBookingNo.Text = bookingNo;
            if (!string.IsNullOrWhiteSpace(bookingNo))
                Session["SelectedBookingNo"] = bookingNo;

            lblbookingNomsg.Text = "";
            lblbookingNomsg.Visible = false;
            grdSale.DataSource = "";
            grdSale.DataBind();
            Session["dtinsertsale"] = null;

            try
            {
                string resultMessage;
                Debug.WriteLine("Parameters" + bookingNo + " | BookingDateIgnoredForLookup");
                DataTable dtBooking = servicesalebl.GetBookingByNo(bookingNo, null, true, out resultMessage);

                if (dtBooking != null && dtBooking.Rows.Count > 0)
                {
                    foreach (DataRow row in dtBooking.Rows)
                    {
                        foreach (DataColumn col in dtBooking.Columns)
                        {
                            Debug.WriteLine(col.ColumnName + " = " + row[col]);
                        }
                        Debug.WriteLine("--------------------");
                    }
                }
                else
                {
                    Debug.WriteLine("No data found in dtBooking");
                }

                if (!string.IsNullOrEmpty(resultMessage))
                {
                    lblbookingNomsg.Text = resultMessage;
                    lblbookingNomsg.Visible = true;
                    masteramountsdiv.Visible = false;
                    Session.Remove("SelectedBookingNo");
                    SetBookingFlatDiscountLock(false);
                    return;
                }
                if (dtBooking != null && dtBooking.Rows.Count > 0 && dtBooking.Rows[0]["CustomerName"].ToString() != "")
                {
                    // ✅ Customer Details - Set phone first before getting customer data
                    txtRegCustomerName.Text = dtBooking.Rows[0]["CustomerName"].ToString();
                    txtPhone.Text = dtBooking.Rows[0]["CustomerPhoneNo"].ToString();
                    ddlbranch.SelectedValue = dtBooking.Rows[0]["BranchId"].ToString();
                    ddlCustomer.SelectedValue = "2";

                    // ✅ Get Customer Points and Remaining Credit
                    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                    if (dt1 != null && dt1.Rows.Count > 0)
                    {
                        int customerId = Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString());
                        txtPoints.Text = Convert.ToString(servicesalebl.GetRemPoints(customerId));
                        decimal remCredit = servicesalebl.GetRemCredit(customerId, 0);
                        txtReminingCredit.Text = remCredit.ToString();
                    }
                    ddlCustomer.Enabled = false;
                    
                    // ✅ Reload all payment methods for Registered customer (Booking)
                    GetPaymentMethod();

                    // ✅ Service / Deal binding
                    DataTable unifiedTable = GetTable();

                    var dealPlans = dtBooking.AsEnumerable()
                        .Where(r => r.Field<int>("DealId") > 0)
                        .GroupBy(r => r.Field<int>("DealId"))
                        .ToDictionary(
                            g => g.Key,
                            g =>
                            {
                                int n = g.Count();
                                decimal dealPrice = g.First().Field<decimal>("DealPrice");
                                decimal unit = Math.Round(dealPrice / n, 2, MidpointRounding.AwayFromZero);
                                decimal totalFirst = unit * (n - 1);
                                decimal last = dealPrice - totalFirst;
                                return new { n, unit, last };
                            }
                        );

                    var dealIndex = new Dictionary<int, int>();

                    foreach (DataRow dr in dtBooking.Rows)
                    {
                        DataRow newRow = unifiedTable.NewRow();
                        newRow["Service_Id"] = dr["ServiceId"];
                        newRow["Service_Name"] = dr["ServiceName"];
                        newRow["Service_Person_Id"] = dr["ServiceProviderId"];
                        newRow["Employee_Name"] = dr["ServiceProviderName"];
                        
                        // ✅ FIX: Get actual Total_Points from database for each service
                        int serviceId = dr["ServiceId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["ServiceId"]);
                        int servicePoints = serviceId > 0 ? servicesalebl.GetServiceTotalPoints(serviceId.ToString()) : 0;
                        newRow["Total_Points"] = servicePoints;
                        newRow["IsNew"] = 0;

                        int dealId = dr["DealId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["DealId"]);
                        if (dealId == 0)
                        {
                            decimal sp = Convert.ToDecimal(dr["ServicePrice"]);
                            newRow["Price"] = sp;
                            newRow["Discounted_Price"] = sp;
                        }
                        else
                        {
                            var plan = dealPlans[dealId];
                            if (!dealIndex.ContainsKey(dealId)) dealIndex[dealId] = 0;
                            dealIndex[dealId]++;
                            bool isLast = dealIndex[dealId] == plan.n;
                            decimal piece = isLast ? plan.last : plan.unit;
                            newRow["Price"] = piece;
                            newRow["Discounted_Price"] = piece;
                        }

                        unifiedTable.Rows.Add(newRow);
                    }

                    // ✅ Bind grid
                    grdSale.DataSource = unifiedTable;
                    grdSale.DataBind();
                    Session["dtinsertsale"] = unifiedTable;
                    Session["SeatS_" + seatid] = unifiedTable;
                    
                    // ✅ FIX: Calculate and set validatecoins from Total_Points
                    int totalValidateCoins = unifiedTable.AsEnumerable()
                        .Sum(r => Convert.ToInt32(r["Total_Points"]));
                    Session["validatecoins"] = totalValidateCoins;
                    
                    // ✅ FIX: Set Redeem Points = MIN(Service Total Points, Customer Available Points)
                    int customerAvailablePoints = 0;
                    int.TryParse(txtPoints.Text, out customerAvailablePoints);
                    int maxRedeemablePoints = Math.Min(totalValidateCoins, customerAvailablePoints);
                    txtredeempoint.Text = maxRedeemablePoints.ToString();
                    
                    // ✅ FIX: Set ServiceDiscountAmount = Total Amount - Redeem Points (for Points payment methods)
                    decimal totalServiceAmount = unifiedTable.AsEnumerable()
                        .Sum(r => Convert.ToDecimal(r["Price"]));
                    decimal cashAmountAfterPoints = totalServiceAmount - maxRedeemablePoints;
                    Session["ServiceDiscountAmount"] = cashAmountAfterPoints.ToString();

                    LoadProductsForBooking(dtBooking);
                    // ✅ Compute Total (deals + services)
                    decimal standaloneTotal = dtBooking.AsEnumerable()
                                                      .Where(r => r.Field<int>("DealId") == 0)
                                                      .Sum(r => r.Field<decimal?>("ServicePrice") ?? 0m);

                    decimal dealsTotal = dtBooking.AsEnumerable()
                                                  .Where(r => r.Field<int>("DealId") > 0)
                                                  .GroupBy(r => r.Field<int>("DealId"))
                                                  .Sum(g => g.Select(r => r.Field<decimal?>("DealPrice") ?? 0m).FirstOrDefault());

                    decimal computedTotal = standaloneTotal + dealsTotal;
                    txtTotalAmount.Text = computedTotal.ToString("0.##");

                    masterdetail.Visible = true;
                    masterButtonsDiv.Visible = true;
                    masteramountsdiv.Visible = true;

                    // ------------------------------------------------------
                    // 🔹 Booking Financial Summary Integration (NEW)
                    // ------------------------------------------------------
                    var row = dtBooking.Rows[0];

                    decimal D(object o) => o == DBNull.Value ? 0 : Convert.ToDecimal(o);
                    string T(object o) => o == DBNull.Value ? "" : o.ToString();

                    decimal total = D(row["TotalAmount"]);
                    string discountVal = T(row["DiscountValue"]);
                    decimal afterDiscount = D(row["AfterDiscountAmount"]);
                    string paymentMethod = T(row["BookingPaymentMethodName"]);

                    decimal advanceReceived = D(row["AdvanceReceivedAmount"]);
                    decimal remaining = D(row["RemainingAmount"]);
                    decimal adjusted = D(row["AdvanceAdjusted"]);
                    decimal cashAdv = D(row["CashReceivedAmount"]);
                    decimal bankAdv = D(row["BankReceivedAmount"]);

                    // --- Discount field logic (fully fixed) ---
                    bool hasDiscount = false;
                    decimal discountNumeric = 0;

                    if (!string.IsNullOrWhiteSpace(discountVal))
                    {
                        string cleanVal = discountVal.Replace("%", "").Trim();

                        // Try parse discount as number (handle flat or %)
                        if (decimal.TryParse(cleanVal, out discountNumeric) && discountNumeric > 0)
                            hasDiscount = true;
                    }

                    // ✅ If discount exists, show and lock
                    if (hasDiscount)
                    {
                        txtDiscount.Text = discountVal;
                        txtDiscount.Enabled = false;
                    }
                    else
                    {
                        // Empty or 0 → make editable
                        txtDiscount.Text = "";
                        txtDiscount.Enabled = true;
                    }

                    bool bookingFlatDiscountLock = hasDiscount
                        && !string.IsNullOrWhiteSpace(discountVal)
                        && !discountVal.Trim().Contains("%")
                        && discountNumeric > 0;
                    SetBookingFlatDiscountLock(bookingFlatDiscountLock);

                    Debug.WriteLine($"🔹 Discount value: '{discountVal}' → numeric={discountNumeric}, hasDiscount={hasDiscount}, bookingFlatLock={bookingFlatDiscountLock}");
                    HydrateExecutiveContextFromBooking(ResolveBookingCustomerIdFromPhone(), discountVal, bookingFlatDiscountLock);



                    // --- After Discount ---
                    txtAfterDiscount.Enabled = false;
                    string effectiveDiscountVal = !string.IsNullOrWhiteSpace(txtDiscount.Text) ? txtDiscount.Text : discountVal;
                    decimal afterDiscountCapped = ComputeBookingAfterDiscount(computedTotal, effectiveDiscountVal, afterDiscount);
                    txtAfterDiscount.Text = afterDiscountCapped.ToString("N2");

                    // --- Payment Method ---
                    lblPaymentMethodName.Visible = !string.IsNullOrWhiteSpace(paymentMethod);
                    txtPaymentMethodName.Visible = !string.IsNullOrWhiteSpace(paymentMethod);
                    txtPaymentMethodName.Text = paymentMethod;

                    // --- Advance Received ---
                    lblAdvanceReceived.Visible = advanceReceived > 0;
                    txtAdvanceReceived.Visible = advanceReceived > 0;
                    txtAdvanceReceived.Text = advanceReceived > 0 ? advanceReceived.ToString("N2") : "";

                    // --- Remaining ---
                    decimal calculatedRemaining = afterDiscountCapped - advanceReceived;
                    if (calculatedRemaining < 0) calculatedRemaining = 0;
                    decimal displayRemaining = (remaining > 0 && MoneyMatchesRounded(calculatedRemaining, remaining))
                        ? remaining
                        : calculatedRemaining;
                    lblRemaining.Visible = displayRemaining > 0;
                    txtRemaining.Visible = displayRemaining > 0;
                    txtRemaining.Text = displayRemaining > 0 ? displayRemaining.ToString("N2") : "";

                    // --- Cash, Bank and Other Services (extra over remaining) ---
                    decimal receivedWithoutAdvance = cashAdv + bankAdv;
                    decimal extraReceived = receivedWithoutAdvance - displayRemaining;
                    if (extraReceived < 0) extraReceived = 0;
                    decimal netCashForRemaining = cashAdv - extraReceived;
                    if (netCashForRemaining < 0) netCashForRemaining = 0;

                    lblCashReceived.Visible = netCashForRemaining > 0;
                    txtCashReceived.Visible = netCashForRemaining > 0;
                    txtCashReceived.Text = netCashForRemaining > 0 ? netCashForRemaining.ToString("N2") : "";

                    lblBankReceived.Visible = bankAdv > 0;
                    txtBankReceived.Visible = bankAdv > 0;
                    txtBankReceived.Text = bankAdv > 0 ? bankAdv.ToString("N2") : "";

                    lblOtherServices.Visible = extraReceived > 0;
                    txtOtherServices.Visible = extraReceived > 0;
                    txtOtherServices.Text = extraReceived > 0 ? extraReceived.ToString("N2") : "";

                    // --- Hidden fields ---
                    hdnBookingPaymentMethodId.Value = T(row["BookingPaymentMethodId"]);
                    hdnAdvanceAdjusted.Value = adjusted.ToString("N2");

                    // -----------------------------------------------
                    // 🔹 Fully Paid Booking (Advance = Total) Handling
                    // -----------------------------------------------
                    // Use displayRemaining (line totals vs advance), not raw RemainingAmount — DB can be stale after new services.
                    bool isFullyPaid = (advanceReceived > 0 && IsNotOwingMoney(displayRemaining));

                    if (isFullyPaid)
                    {


                        ddlPaymentMethod.SelectedValue = "0";



                        txtBank.Text = "0.00";  // total advance as bank
                        txtbankref.Text = "0000000";
                        txtCash.Text = "0.00";



                        // 3️⃣ Total received = total advance
                        txtRecAmount.Text = "0.00";

                        // 4️⃣ Disable editing (read-only mode)
                        ddlPaymentMethod.Enabled = false;
                        txtCash.Enabled = false;
                        txtBank.Enabled = false;
                        txtRecAmount.Enabled = false;
                        txtbankref.Enabled = false;
                        txttipamount.Enabled = false;

                        // optional: lock discount and save
                        txtDiscount.Enabled = false;


                    }



                    // ✅ Handle 3 booking cases
                    if (advanceReceived == 0 && cashAdv == 0 && bankAdv == 0 && string.IsNullOrWhiteSpace(discountVal))
                    {
                        // Only booking
                        txtDiscount.Enabled = true;
                        lblPaymentMethodName.Visible = false;
                        txtPaymentMethodName.Visible = false;
                        lblAdvanceReceived.Visible = false;
                        txtAdvanceReceived.Visible = false;
                        lblRemaining.Visible = false;
                        txtRemaining.Visible = false;
                        lblCashReceived.Visible = false;
                        txtCashReceived.Visible = false;
                        lblBankReceived.Visible = false;
                        txtBankReceived.Visible = false;
                        lblOtherServices.Visible = false;
                        txtOtherServices.Visible = false;
                    }

                    if (adjusted > 0 && IsNotOwingMoney(displayRemaining))
                    {
                        // Fully paid / advance adjusted
                        txtDiscount.Enabled = false;
                        lblRemaining.Visible = false;
                        txtRemaining.Visible = false;
                        lblOtherServices.Visible = false;
                        txtOtherServices.Visible = false;
                    }

                    Debug.WriteLine("✅ Booking loaded successfully with financial fields.");
                }
                else
                {
                    lblbookingNomsg.Text = "No booking data returned.";
                    lblbookingNomsg.Visible = true;
                    Session.Remove("SelectedBookingNo");
                    SetBookingFlatDiscountLock(false);
                }
            }
            catch (Exception ex)
            {
                lblbookingNomsg.Text = "Unable to load booking details. Please try again.";
                lblbookingNomsg.Visible = true;
                Session.Remove("SelectedBookingNo");
                SetBookingFlatDiscountLock(false);
                Debug.WriteLine("❌ Exception in txtBookingNo_TextChanged: " + ex);
            }
            finally
            {
                ApplyPaymentSectionVisibility();
            }
        }


        protected void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            try
            {
                decimal total = 0;
                decimal.TryParse(txtTotalAmount.Text, out total);

                string val = txtDiscount.Text.Trim();
                decimal afterDisc = total;

                if (string.IsNullOrWhiteSpace(val))
                {
                    // If empty, reset to total
                    txtAfterDiscount.Text = total.ToString("N2");
                    RefreshRemainingFromDiscountAndAdvance();
                    return;
                }

                // ✅ Handle percentage or flat discount
                if (val.Contains("%"))
                {
                    val = val.Replace("%", "");
                    if (decimal.TryParse(val, out decimal perc))
                    {
                        afterDisc = total - (total * (perc / 100));
                    }
                }
                else if (decimal.TryParse(val, out decimal flat))
                {
                    afterDisc = total - flat;
                }

                // ✅ Prevent negative values
                if (afterDisc < 0)
                    afterDisc = 0;

                txtAfterDiscount.Text = afterDisc.ToString("N2");
                RefreshRemainingFromDiscountAndAdvance();
            }
            catch (Exception ex)
            {
                // Optional: display error for debugging
                Debug.WriteLine("❌ Error in txtDiscount_TextChanged: " + ex.Message);
                txtAfterDiscount.Text = txtTotalAmount.Text; // fallback
                RefreshRemainingFromDiscountAndAdvance();
            }
        }

        protected void txtqr_TextChanged(object sender, EventArgs e)
        {
            string rawInput = (txtqr.Text ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(rawInput))
            {
                return;
            }

            txtqr.Focus();
            lblqrmsg.Visible = false;
            lblqrmsg.Text = string.Empty;
            lblbookingNomsg.Visible = false;
            lblbookingNomsg.Text = string.Empty;

            try
            {
                string data = rawInput;

                // Future-safe booking QR support: BOOKING:260311020
                if (data.StartsWith("BOOKING:", StringComparison.OrdinalIgnoreCase))
                {
                    data = data.Substring("BOOKING:".Length).Trim();
                }

                // Legacy QR format: empid:yyyy-MM-dd HH:mm:ss
                if (data.Contains(":"))
                {
                    int separatorIndex = data.IndexOf(':');
                    if (separatorIndex <= 0 || separatorIndex >= data.Length - 1)
                    {
                        lblqrmsg.Visible = true;
                        lblqrmsg.Text = "Invalid QR format";
                        return;
                    }

                    string empid = data.Substring(0, separatorIndex).Trim();
                    string qrdatetimestring = data.Substring(separatorIndex + 1).Trim();

                    if (!int.TryParse(empid, out _))
                    {
                        lblqrmsg.Visible = true;
                        lblqrmsg.Text = "Invalid QR format";
                        return;
                    }

                    if (!DateTime.TryParseExact(qrdatetimestring, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime qrDateTime))
                    {
                        lblqrmsg.Visible = true;
                        lblqrmsg.Text = "Invalid QR format";
                        return;
                    }

                    DateTime serverTime = DateTime.Now;
                    DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);

                    if ((userTime - qrDateTime).TotalMinutes > 1)
                    {
                        lblqrmsg.Visible = true;
                        lblqrmsg.Text = "QR Code Expire";
                        return;
                    }

                    txtqr.Enabled = false;
                    txtmid.Text = empid;
                    txtmid_TextChanged(sender, e);
                    Session["autoormanual"] = "1";
                    Debug.WriteLine($"✅ Legacy QR processed. MemberId: {empid}");
                    return;
                }

                // Booking QR format: plain booking number
                if (long.TryParse(data, out _))
                {
                    // Guard against random numeric scans; current booking numbers are expected in this range.
                    if (data.Length < 6 || data.Length > 20)
                    {
                        lblqrmsg.Visible = true;
                        lblqrmsg.Text = "Invalid QR format";
                        txtqr.Enabled = true;
                        return;
                    }

                    txtBookingNo.Text = data;
                    Session["autoormanual"] = "1";

                    LoadBookingData(data);
                    if (lblbookingNomsg.Visible)
                    {
                        // Keep QR input active for quick retry when booking load fails.
                        txtqr.Enabled = true;
                        txtqr.Focus();
                        lblqrmsg.Visible = true;
                        lblqrmsg.Text = lblbookingNomsg.Text;
                        return;
                    }

                    // Lock field after successful scan to avoid accidental overwrite.
                    txtqr.Enabled = false;
                    Debug.WriteLine($"✅ Booking QR processed. BookingNo: {data}");
                    return;
                }

                lblqrmsg.Visible = true;
                lblqrmsg.Text = "Invalid QR format";
                txtqr.Enabled = true;
                return;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("❌ Error in txtqr_TextChanged: " + ex.Message);
                lblqrmsg.Visible = true;
                lblqrmsg.Text = "Invalid QR format";
                txtqr.Enabled = true;
            }
        }

        // =====================================================
        // 🔹 EXECUTIVE CUSTOMER (separate Executive Card QR field)
        // =====================================================

        protected void txtExecQr_TextChanged(object sender, EventArgs e)
        {
            string raw = (txtExecQr.Text ?? string.Empty).Trim();
            string qrPlain = raw.Contains("*") && !string.IsNullOrWhiteSpace(hdnExecQrPlain.Value)
                ? hdnExecQrPlain.Value.Trim()
                : raw;

            bool hadExecutiveContext = !string.IsNullOrWhiteSpace(hdnExecCustomerId.Value);
            ClearExecutiveSaleState();

            if (string.IsNullOrWhiteSpace(qrPlain))
            {
                if (hadExecutiveContext)
                    txtExecQr.Text = string.Empty;
                return;
            }

            LoadExecutiveFromQr(qrPlain);
        }

        private void ClearExecutiveSaleState()
        {
            hdnExecCustomerId.Value = string.Empty;
            hdnExecQrId.Value = string.Empty;
            hdnExecMonthlyPercent.Value = string.Empty;
            hdnExecRegularPercent.Value = string.Empty;
            hdnExecMonthlyEligible.Value = string.Empty;
            hdnExecQrPlain.Value = string.Empty;
            hdnExecDiscountActive.Value = string.Empty;

            pnlExecutiveSummary.Visible = false;
            pnlExecutiveDiscountPayment.Visible = false;

            if (lnkExecOpenHistory != null)
                lnkExecOpenHistory.Visible = false;

            if (lblExecHistoryEmpty != null)
            {
                lblExecHistoryEmpty.Visible = false;
                lblExecHistoryEmpty.Text = "No invoices in the last 12 months.";
            }

            if (grdExecHistory != null)
            {
                grdExecHistory.DataSource = null;
                grdExecHistory.DataBind();
            }

            if (lblExecInvDetailSummary != null)
                lblExecInvDetailSummary.Text = string.Empty;

            if (grdExecInvoiceDetail != null)
            {
                grdExecInvoiceDetail.DataSource = null;
                grdExecInvoiceDetail.DataBind();
            }

            if (lblExecDiscountMsg != null)
            {
                lblExecDiscountMsg.Visible = false;
                lblExecDiscountMsg.Text = string.Empty;
            }

            if (lblExecQrMsg != null)
            {
                lblExecQrMsg.Visible = false;
                lblExecQrMsg.Text = string.Empty;
            }

            if (ddlExecDiscountType != null)
                ddlExecDiscountType.SelectedValue = string.Empty;

            if (txtDiscount != null)
                txtDiscount.Enabled = true;
        }

        private bool IsMonthlyEligibleFromHidden()
        {
            string s = (hdnExecMonthlyEligible.Value ?? string.Empty).Trim();
            bool b;
            if (bool.TryParse(s, out b))
                return b;
            if (s == "1")
                return true;
            if (s == "0")
                return false;
            return false;
        }

        /// <summary>
        /// Re-validates executive discount eligibility from DB right before close/save.
        /// Prevents stale UI state from applying monthly discount more than once in a month.
        /// </summary>
        private bool ValidateExecutiveDiscountBeforeClose(DateTime selectedSaleDate)
        {
            if (string.IsNullOrWhiteSpace(hdnExecCustomerId.Value))
                return true;

            // Flat PKR discount was saved on the booking — Monthly/Regular selection does not apply.
            if (IsBookingFlatDiscountLockActive())
                return true;

            string selectedType = ddlExecDiscountType.SelectedValue ?? string.Empty;
            if (string.IsNullOrWhiteSpace(selectedType))
            {
                if (lblExecDiscountMsg != null)
                {
                    lblExecDiscountMsg.Visible = true;
                    lblExecDiscountMsg.Text = "Please select Monthly or Regular executive discount before closing the sale.";
                }
                return false;
            }

            if (!string.Equals(selectedType, "Monthly", StringComparison.OrdinalIgnoreCase))
                return true;

            string qrPlain = (hdnExecQrPlain.Value ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(qrPlain))
            {
                if (lblExecDiscountMsg != null)
                {
                    lblExecDiscountMsg.Visible = true;
                    lblExecDiscountMsg.Text = "Executive QR context is missing. Please scan executive card again.";
                }
                return false;
            }

            int branchId = 0;
            if (ddlbranch != null)
                int.TryParse(ddlbranch.SelectedValue, out branchId);

            DataTable dt = execbl.GetExecutiveByQr(qrPlain, branchId, selectedSaleDate);
            if (dt == null || dt.Rows.Count == 0)
            {
                if (lblExecDiscountMsg != null)
                {
                    lblExecDiscountMsg.Visible = true;
                    lblExecDiscountMsg.Text = "Executive card not found / not assigned. Please scan again.";
                }
                return false;
            }

            bool monthlyEligible = dt.Rows[0]["IsMonthlyEligible"] == DBNull.Value
                ? true
                : Convert.ToBoolean(dt.Rows[0]["IsMonthlyEligible"]);

            hdnExecMonthlyEligible.Value = monthlyEligible ? "1" : "0";
            if (!monthlyEligible)
            {
                if (ddlExecDiscountType != null && ddlExecDiscountType.Items.FindByValue("Regular") != null)
                {
                    ddlExecDiscountType.SelectedValue = "Regular";
                    ddlExecDiscountType_SelectedIndexChanged(ddlExecDiscountType, EventArgs.Empty);
                }

                if (lblExecDiscountMsg != null)
                {
                    lblExecDiscountMsg.Visible = true;
                    lblExecDiscountMsg.Text = "Monthly discount already used for this calendar month. Switched to Regular.";
                }
                return false;
            }

            return true;
        }

        private static decimal? ParsePercentFromDiscountValue(string discountValue)
        {
            string raw = (discountValue ?? string.Empty).Trim();
            if (!raw.Contains("%"))
                return null;

            raw = raw.Replace("%", "").Trim();
            if (decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal v))
                return v;

            return null;
        }

        private static bool NearlyEqualPercent(decimal a, decimal b)
        {
            return Math.Abs(a - b) < 0.01m;
        }

        /// <summary>
        /// True when booking saved a flat PKR discount (e.g. 500) — not an executive % line.
        /// Used to avoid overwriting that discount with Monthly/Regular % when hydrating executive context.
        /// </summary>
        private const string ViewStateBookingFlatDiscountLock = "VsBookingFlatDiscountLock";

        private void SetBookingFlatDiscountLock(bool locked)
        {
            ViewState[ViewStateBookingFlatDiscountLock] = locked;
        }

        private bool IsBookingFlatDiscountLockActive()
        {
            object o = ViewState[ViewStateBookingFlatDiscountLock];
            return o is bool b && b;
        }

        private int ResolveBookingCustomerIdFromPhone()
        {
            try
            {
                string phone = (txtPhone.Text ?? string.Empty).Trim();
                if (string.IsNullOrWhiteSpace(phone))
                    return 0;

                DataTable dt = servicesalebl.GetCustomer(phone);
                if (dt != null && dt.Rows.Count > 0 && dt.Rows[0]["Customer_Id"] != DBNull.Value)
                    return Convert.ToInt32(dt.Rows[0]["Customer_Id"], CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("ResolveBookingCustomerIdFromPhone failed: " + ex);
            }
            return 0;
        }

        private void HydrateExecutiveContextFromBooking(int customerId, string bookingDiscountValue, bool bookingFlatDiscountLock)
        {
            try
            {
                if (customerId <= 0)
                    return;

                int branchId = 0;
                if (ddlbranch != null)
                    int.TryParse(ddlbranch.SelectedValue, out branchId);

                DataTable profile = execbl.GetExecutiveProfileByCustomerId(customerId);
                if (profile == null || profile.Rows.Count == 0)
                    return;

                string qrPlain = Convert.ToString(profile.Rows[0]["QrCode"]);
                if (string.IsNullOrWhiteSpace(qrPlain))
                    return;

                // Reuse central executive loading flow (optionally without overwriting a flat booking discount with %).
                LoadExecutiveFromQr(qrPlain.Trim(), bookingFlatDiscountLock);
                if (string.IsNullOrWhiteSpace(hdnExecCustomerId.Value))
                    return;

                // Booking used a fixed rupee discount — keep txtDiscount as loaded; no Monthly/Regular inference.
                if (bookingFlatDiscountLock)
                    return;

                decimal? bookingPercent = ParsePercentFromDiscountValue(bookingDiscountValue);
                if (!bookingPercent.HasValue)
                    return;

                if (!decimal.TryParse(hdnExecMonthlyPercent.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal monthlyPercent))
                    monthlyPercent = 0m;
                if (!decimal.TryParse(hdnExecRegularPercent.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal regularPercent))
                    regularPercent = 0m;

                string chosen = string.Empty;
                if (NearlyEqualPercent(bookingPercent.Value, monthlyPercent))
                    chosen = "Monthly";
                else if (NearlyEqualPercent(bookingPercent.Value, regularPercent))
                    chosen = "Regular";

                if (string.IsNullOrWhiteSpace(chosen))
                    return;

                if (chosen == "Monthly" && !IsMonthlyEligibleFromHidden())
                    chosen = "Regular";

                if (ddlExecDiscountType != null && ddlExecDiscountType.Items.FindByValue(chosen) != null)
                {
                    ddlExecDiscountType.SelectedValue = chosen;
                    ddlExecDiscountType_SelectedIndexChanged(ddlExecDiscountType, EventArgs.Empty);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("HydrateExecutiveContextFromBooking failed: " + ex);
            }
        }

        private void LoadExecutiveFromQr(string qrPlain, bool skipAutoApplyExecutiveDiscount = false)
        {
            if (string.IsNullOrWhiteSpace(qrPlain))
                return;

            int branchId = 0;
            if (ddlbranch != null)
                int.TryParse(ddlbranch.SelectedValue, out branchId);

            DataTable dt = execbl.GetExecutiveByQr(qrPlain.Trim(), branchId, DateTime.UtcNow);
            if (dt == null || dt.Rows.Count == 0)
            {
                lblExecQrMsg.Visible = true;
                lblExecQrMsg.Text = "Executive card not found / not assigned.";
                return;
            }

            DataRow r = dt.Rows[0];
            int customerId = Convert.ToInt32(r["Customer_Id"]);
            long qrId = Convert.ToInt64(r["QrId"]);
            string customerName = Convert.ToString(r["Customer_Name"]);
            string mobile = Convert.ToString(r["Mobile_No"]);
            bool isMonthlyConfigured = r["MonthlyDiscountPercent"] != DBNull.Value;
            bool isRegularConfigured = r["RegularDiscountPercent"] != DBNull.Value;
            if (!isMonthlyConfigured && !isRegularConfigured)
            {
                lblExecQrMsg.Visible = true;
                lblExecQrMsg.Text = "Executive discount is not configured for this customer. Please configure discount policy first.";
                return;
            }
            decimal monthlyPercent = r["MonthlyDiscountPercent"] == DBNull.Value ? 0m : Convert.ToDecimal(r["MonthlyDiscountPercent"]);
            decimal regularPercent = r["RegularDiscountPercent"] == DBNull.Value ? 0m : Convert.ToDecimal(r["RegularDiscountPercent"]);
            bool monthlyEligible = r["IsMonthlyEligible"] == DBNull.Value ? true : Convert.ToBoolean(r["IsMonthlyEligible"]);

            hdnExecCustomerId.Value = customerId.ToString(CultureInfo.InvariantCulture);
            hdnExecQrId.Value = qrId.ToString(CultureInfo.InvariantCulture);
            hdnExecMonthlyPercent.Value = monthlyPercent.ToString(CultureInfo.InvariantCulture);
            hdnExecRegularPercent.Value = regularPercent.ToString(CultureInfo.InvariantCulture);
            hdnExecMonthlyEligible.Value = monthlyEligible ? "1" : "0";
            hdnExecQrPlain.Value = qrPlain.Trim();
            hdnExecDiscountActive.Value = "1";

            // Mask the executive QR textbox value (keep full value in hidden field).
            txtExecQr.Text = MaskExecutiveQrForDisplay(qrPlain.Trim());

            pnlExecutiveSummary.Visible = true;
            lblExecCustomerValue.Text = customerName + " (" + mobile + ")";
            lblExecQrValue.Text = MaskExecutiveQrForDisplay(qrPlain.Trim());
            lblExecPercentPreview.Text = $"Monthly {monthlyPercent:0.##}% | Regular {regularPercent:0.##}%";

            BindExecutiveHistory(customerId, branchId);

            if (lnkExecOpenHistory != null)
                lnkExecOpenHistory.Visible = true;

            pnlExecutiveDiscountPayment.Visible = true;
            txtDiscount.Enabled = false;

            // Booking already applied a flat PKR discount — do not replace it with Regular/Monthly %.
            if (skipAutoApplyExecutiveDiscount)
            {
                if (ddlExecDiscountType != null)
                    ddlExecDiscountType.SelectedValue = string.Empty;
                if (lblExecDiscountMsg != null)
                {
                    lblExecDiscountMsg.Visible = false;
                    lblExecDiscountMsg.Text = string.Empty;
                }
                return;
            }

            if (!monthlyEligible)
            {
                ddlExecDiscountType.SelectedValue = "Regular";
                lblExecDiscountMsg.Visible = true;
                lblExecDiscountMsg.Text = "Monthly already used for this calendar month. Regular is available.";
                ddlExecDiscountType_SelectedIndexChanged(ddlExecDiscountType, EventArgs.Empty);
            }
            else
            {
                ddlExecDiscountType.SelectedValue = string.Empty;
            }
        }

        private void BindExecutiveHistory(int customerId, int branchId)
        {
            try
            {
                DataTable dt = execbl.GetExecutiveHistory12Months(customerId, branchId, DateTime.UtcNow);
                bool hasRows = dt != null && dt.Rows.Count > 0;
                if (lblExecHistoryEmpty != null)
                {
                    lblExecHistoryEmpty.Visible = !hasRows;
                    lblExecHistoryEmpty.Text = "No invoices in the last 12 months.";
                }

                grdExecHistory.DataSource = dt ?? new DataTable();
                grdExecHistory.DataBind();
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Executive history bind failed: " + ex);
                if (lblExecHistoryEmpty != null)
                {
                    lblExecHistoryEmpty.Visible = true;
                    lblExecHistoryEmpty.Text = "Unable to load invoice history.";
                }
                grdExecHistory.DataSource = new DataTable();
                grdExecHistory.DataBind();
            }
        }

        protected void lnkExecOpenHistory_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(hdnExecCustomerId.Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int customerId) || customerId <= 0)
                return;

            int branchId = 0;
            if (ddlbranch != null)
                int.TryParse(ddlbranch.SelectedValue, out branchId);

            BindExecutiveHistory(customerId, branchId);

            string key = "execHistOffSale_" + Guid.NewGuid().ToString("N");
            const string script = @"(function(){var el=document.getElementById('offcanvasExecHistorySale');if(!el||typeof bootstrap==='undefined')return;var o=bootstrap.Offcanvas.getOrCreateInstance(el);o.show();})();";
            ScriptManager.RegisterStartupScript(this, GetType(), key, script, true);
        }

        protected void ddlExecDiscountType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(hdnExecCustomerId.Value))
                return;

            lblExecDiscountMsg.Visible = false;
            lblExecDiscountMsg.Text = string.Empty;

            string mode = ddlExecDiscountType.SelectedValue ?? string.Empty;
            if (string.IsNullOrWhiteSpace(mode))
            {
                txtDiscount.Text = string.Empty;
                txtAfterDiscount.Text = txtTotalAmount.Text;
                RefreshRemainingFromDiscountAndAdvance();
                return;
            }

            if (mode == "Monthly" && !IsMonthlyEligibleFromHidden())
            {
                ddlExecDiscountType.SelectedValue = "Regular";
                lblExecDiscountMsg.Visible = true;
                lblExecDiscountMsg.Text = "Monthly discount already used for this calendar month. Switched to Regular.";
                mode = "Regular";
            }

            string percStr = mode == "Monthly" ? hdnExecMonthlyPercent.Value : hdnExecRegularPercent.Value;
            if (!decimal.TryParse(percStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal perc))
                perc = 0m;

            txtDiscount.Text = $"{perc:0.##}%";
            txtDiscount_TextChanged(txtDiscount, EventArgs.Empty);
        }

        protected void grdExecHistory_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (!string.Equals(e.CommandName, "ViewInvoice", StringComparison.OrdinalIgnoreCase))
                return;

            if (!int.TryParse(Convert.ToString(e.CommandArgument, CultureInfo.InvariantCulture), NumberStyles.Integer, CultureInfo.InvariantCulture, out int serviceSaleId) || serviceSaleId <= 0)
                return;

            BindExecutiveInvoiceDetailModal(serviceSaleId);

            string key = "execInvModalSale_" + Guid.NewGuid().ToString("N");
            const string script = @"(function(){var el=document.getElementById('modalExecInvoiceDetailSale');if(!el||typeof bootstrap==='undefined')return;var m=bootstrap.Modal.getOrCreateInstance(el);m.show();})();";
            ScriptManager.RegisterStartupScript(this, GetType(), key, script, true);
        }

        private void BindExecutiveInvoiceDetailModal(int serviceSaleId)
        {
            if (lblExecInvDetailSummary != null)
                lblExecInvDetailSummary.Text = string.Empty;

            if (grdExecInvoiceDetail != null)
            {
                grdExecInvoiceDetail.DataSource = null;
                grdExecInvoiceDetail.DataBind();
            }

            try
            {
                DataTable head = execbl.GetInvoiceMasterSnapshot(serviceSaleId);
                if (head != null && head.Rows.Count > 0 && lblExecInvDetailSummary != null)
                {
                    DataRow hr = head.Rows[0];
                    string no = Convert.ToString(hr["Service_No"], CultureInfo.InvariantCulture);
                    DateTime saleDate = hr["Sale_Date"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(hr["Sale_Date"], CultureInfo.InvariantCulture);
                    string branchName = (Convert.ToString(hr["Branch_Name"], CultureInfo.InvariantCulture) ?? string.Empty).Trim();
                    decimal total = hr["Total_Amount"] == DBNull.Value ? 0m : Convert.ToDecimal(hr["Total_Amount"], CultureInfo.InvariantCulture);
                    decimal paid = hr["Receive_Amount"] == DBNull.Value ? 0m : Convert.ToDecimal(hr["Receive_Amount"], CultureInfo.InvariantCulture);
                    lblExecInvDetailSummary.Text = string.Format(CultureInfo.InvariantCulture,
                        "Invoice {0} · {1:yyyy-MM-dd} · {2} · Total Rs.{3:N0} · Received Rs.{4:N0}",
                        no,
                        saleDate,
                        string.IsNullOrEmpty(branchName) ? "—" : branchName,
                        total,
                        paid);
                }
                else if (lblExecInvDetailSummary != null)
                {
                    lblExecInvDetailSummary.Text = "Invoice header not found.";
                }

                DataTable lines = execbl.GetInvoiceDetail(serviceSaleId);
                if (grdExecInvoiceDetail != null)
                {
                    grdExecInvoiceDetail.DataSource = lines ?? new DataTable();
                    grdExecInvoiceDetail.DataBind();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Executive invoice detail (sale): " + ex);
                if (lblExecInvDetailSummary != null)
                    lblExecInvDetailSummary.Text = "Unable to load invoice lines.";
            }
        }

        private bool TryRecordExecutiveDiscountUsageAfterSave(int usedBy, DateTime selectedSaleDate, int serviceSaleId)
        {
            try
            {
                if (serviceSaleId <= 0)
                    return false;

                // Booking flat discount: no Monthly/Regular executive % usage to record; allow invoice flow.
                if (IsBookingFlatDiscountLockActive())
                {
                    Debug.WriteLine("[TryRecordExecutiveDiscountUsageAfterSave] skip: booking flat discount lock (no executive % usage).");
                    return true;
                }

                int customerId = 0;
                int.TryParse(hdnExecCustomerId.Value, out customerId);

                // Fallback: in booking->sale flows hidden executive context can be missing on some save branches.
                if (customerId <= 0)
                    customerId = ResolveBookingCustomerIdFromPhone();
                if (customerId <= 0)
                    return false;

                long qrId = 0;
                long.TryParse(hdnExecQrId.Value, out qrId);

                DataRow profileRow = null;
                DataTable profile = execbl.GetExecutiveProfileByCustomerId(customerId);
                if (profile != null && profile.Rows.Count > 0)
                {
                    profileRow = profile.Rows[0];
                    if (qrId <= 0 && profileRow.Table.Columns.Contains("QrId") && profileRow["QrId"] != DBNull.Value)
                        qrId = Convert.ToInt64(profileRow["QrId"], CultureInfo.InvariantCulture);
                }

                string discountType = ddlExecDiscountType.SelectedValue ?? string.Empty;
                decimal monthlyPercent = 0m;
                decimal regularPercent = 0m;

                if (!decimal.TryParse(hdnExecMonthlyPercent.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out monthlyPercent))
                {
                    if (profileRow != null && profileRow.Table.Columns.Contains("MonthlyDiscountPercent") && profileRow["MonthlyDiscountPercent"] != DBNull.Value)
                        monthlyPercent = Convert.ToDecimal(profileRow["MonthlyDiscountPercent"], CultureInfo.InvariantCulture);
                }

                if (!decimal.TryParse(hdnExecRegularPercent.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out regularPercent))
                {
                    if (profileRow != null && profileRow.Table.Columns.Contains("RegularDiscountPercent") && profileRow["RegularDiscountPercent"] != DBNull.Value)
                        regularPercent = Convert.ToDecimal(profileRow["RegularDiscountPercent"], CultureInfo.InvariantCulture);
                }

                // Fallback inference: if dropdown selection is empty, infer from discount textbox percent.
                if (string.IsNullOrWhiteSpace(discountType))
                {
                    decimal? typedPercent = ParsePercentFromDiscountValue(txtDiscount.Text);
                    if (typedPercent.HasValue)
                    {
                        if (NearlyEqualPercent(typedPercent.Value, monthlyPercent))
                            discountType = "Monthly";
                        else if (NearlyEqualPercent(typedPercent.Value, regularPercent))
                            discountType = "Regular";
                    }
                }

                if (string.IsNullOrWhiteSpace(discountType))
                    return false;

                decimal perc = discountType == "Monthly" ? monthlyPercent : regularPercent;
                if (perc < 0m)
                    perc = 0m;

                if (!decimal.TryParse(txtTotalAmount.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal totalAmount))
                    totalAmount = 0m;

                decimal discountAmount = totalAmount * (perc / 100m);

                int branchId = 0;
                if (ddlbranch != null)
                    int.TryParse(ddlbranch.SelectedValue, out branchId);

                Debug.WriteLine(
                    "[TryRecordExecutiveDiscountUsageAfterSave] resolved => "
                    + $"ServiceSaleId={serviceSaleId}, CustomerId={customerId}, BranchId={branchId}, "
                    + $"QrId={(qrId > 0 ? qrId.ToString(CultureInfo.InvariantCulture) : "NULL")}, "
                    + $"DiscountType='{discountType}', MonthlyPercent={monthlyPercent}, RegularPercent={regularPercent}, "
                    + $"ChosenPercent={perc}, TotalAmount={totalAmount}, DiscountAmount={discountAmount}, SaleDate={selectedSaleDate:yyyy-MM-dd HH:mm:ss}");

                execbl.ApplyDiscountUsage(serviceSaleId, customerId, branchId, qrId > 0 ? (long?)qrId : null,
                    discountType, perc, discountAmount, selectedSaleDate, usedBy);

                return true;
            }
            catch (Exception ex)
            {
                if (lblExecDiscountMsg != null)
                {
                    lblExecDiscountMsg.Visible = true;
                    lblExecDiscountMsg.Text = "Executive discount usage was not recorded: " + ex.Message;
                }
                Debug.WriteLine("Executive discount record failed: " + ex);
                return false;
            }
        }

        private void StageExecutiveUsageForPendingSave(DateTime selectedSaleDate)
        {
            try
            {
                // Clear previous staged payload first.
                Session.Remove("ExecUsagePending");
                Session.Remove("ExecUsageCustomerId");
                Session.Remove("ExecUsageQrId");
                Session.Remove("ExecUsageDiscountType");
                Session.Remove("ExecUsageDiscountPercent");
                Session.Remove("ExecUsageSaleDate");
                Session.Remove("ExecUsageUsedBy");
                Session.Remove("ExecUsageBranchId");

                bool hasExecutiveContext = !string.IsNullOrWhiteSpace(hdnExecCustomerId.Value)
                    || !string.IsNullOrWhiteSpace(hdnExecQrId.Value)
                    || !string.IsNullOrWhiteSpace(hdnExecQrPlain.Value);
                if (!hasExecutiveContext)
                    return;

                int customerId = 0;
                int.TryParse(hdnExecCustomerId.Value, out customerId);
                if (customerId <= 0)
                    customerId = ResolveBookingCustomerIdFromPhone();
                if (customerId <= 0)
                    return;

                long qrId = 0;
                long.TryParse(hdnExecQrId.Value, out qrId);

                decimal monthlyPercent = 0m;
                decimal regularPercent = 0m;
                decimal.TryParse(hdnExecMonthlyPercent.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out monthlyPercent);
                decimal.TryParse(hdnExecRegularPercent.Value, NumberStyles.Any, CultureInfo.InvariantCulture, out regularPercent);

                string discountType = ddlExecDiscountType.SelectedValue ?? string.Empty;
                if (string.IsNullOrWhiteSpace(discountType))
                {
                    decimal? typedPercent = ParsePercentFromDiscountValue(txtDiscount.Text);
                    if (typedPercent.HasValue)
                    {
                        if (NearlyEqualPercent(typedPercent.Value, monthlyPercent))
                            discountType = "Monthly";
                        else if (NearlyEqualPercent(typedPercent.Value, regularPercent))
                            discountType = "Regular";
                    }
                }

                if (string.IsNullOrWhiteSpace(discountType))
                    return;

                decimal chosenPercent = discountType == "Monthly" ? monthlyPercent : regularPercent;
                int branchId = 0;
                if (ddlbranch != null)
                    int.TryParse(ddlbranch.SelectedValue, out branchId);

                Session["ExecUsagePending"] = "1";
                Session["ExecUsageCustomerId"] = customerId.ToString(CultureInfo.InvariantCulture);
                Session["ExecUsageQrId"] = qrId > 0 ? qrId.ToString(CultureInfo.InvariantCulture) : string.Empty;
                Session["ExecUsageDiscountType"] = discountType;
                Session["ExecUsageDiscountPercent"] = chosenPercent.ToString(CultureInfo.InvariantCulture);
                Session["ExecUsageSaleDate"] = selectedSaleDate.ToString("o", CultureInfo.InvariantCulture);
                Session["ExecUsageUsedBy"] = userId.ToString(CultureInfo.InvariantCulture);
                Session["ExecUsageBranchId"] = branchId.ToString(CultureInfo.InvariantCulture);

                Debug.WriteLine("[StageExecutiveUsageForPendingSave] staged => "
                    + $"CustomerId={customerId}, QrId={(qrId > 0 ? qrId.ToString(CultureInfo.InvariantCulture) : "NULL")}, "
                    + $"DiscountType={discountType}, Percent={chosenPercent}, SaleDate={selectedSaleDate:yyyy-MM-dd HH:mm:ss}, BranchId={branchId}, UsedBy={userId}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine("StageExecutiveUsageForPendingSave failed: " + ex);
            }
        }

        private bool TryRecordExecutiveDiscountUsageFromSession(int usedBy, DateTime selectedSaleDate)
        {
            try
            {
                object serviceIdObj = Session["ServiceId"];
                Debug.WriteLine($"[TryRecordExecutiveDiscountUsageFromSession] Session[ServiceId] raw => {Convert.ToString(serviceIdObj, CultureInfo.InvariantCulture)}");
                if (serviceIdObj == null)
                    return false;

                if (!int.TryParse(Convert.ToString(serviceIdObj, CultureInfo.InvariantCulture), out int serviceSaleId) || serviceSaleId <= 0)
                {
                    Debug.WriteLine("[TryRecordExecutiveDiscountUsageFromSession] ServiceId parse failed");
                    return false;
                }

                Debug.WriteLine($"[TryRecordExecutiveDiscountUsageFromSession] invoking for ServiceSaleId={serviceSaleId}, SaleDate={selectedSaleDate:yyyy-MM-dd HH:mm:ss}");
                return TryRecordExecutiveDiscountUsageAfterSave(usedBy, selectedSaleDate, serviceSaleId);
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Executive discount record by session failed: " + ex);
                return false;
            }
        }

        private bool EnsureExecutiveUsageRecordedBeforeInvoiceRedirect(int usedBy, DateTime selectedSaleDate)
        {
            try
            {
                // No executive context => nothing to record.
                bool hasExecutiveContext = !string.IsNullOrWhiteSpace(hdnExecCustomerId.Value)
                    || !string.IsNullOrWhiteSpace(hdnExecQrId.Value)
                    || !string.IsNullOrWhiteSpace(hdnExecQrPlain.Value);

                Debug.WriteLine("[EnsureExecutiveUsageRecordedBeforeInvoiceRedirect] context => "
                    + $"HasExecutive={hasExecutiveContext}, ExecCustomerId='{hdnExecCustomerId.Value}', ExecQrId='{hdnExecQrId.Value}', "
                    + $"HasQrPlain={!string.IsNullOrWhiteSpace(hdnExecQrPlain.Value)}, SaleDate={selectedSaleDate:yyyy-MM-dd HH:mm:ss}");

                if (!hasExecutiveContext)
                    return true;

                bool recorded = TryRecordExecutiveDiscountUsageFromSession(usedBy, selectedSaleDate);
                Debug.WriteLine($"[EnsureExecutiveUsageRecordedBeforeInvoiceRedirect] usage recorded => {recorded}");
                if (recorded)
                    return true;

                // Fail-closed: prevent redirect so operator sees the issue instead of silently skipping usage.
                if (lblExecDiscountMsg != null)
                {
                    lblExecDiscountMsg.Visible = true;
                    lblExecDiscountMsg.Text = "Executive discount usage could not be recorded. Sale is saved but invoice redirect is blocked. Please contact support and share this time.";
                }

                lblmsg.Text = "Executive discount usage record failed. Invoice opening stopped to prevent monthly validation mismatch.";
                Debug.WriteLine("❌ Executive usage not recorded. Blocking invoice redirect.");
                return false;
            }
            catch (Exception ex)
            {
                if (lblExecDiscountMsg != null)
                {
                    lblExecDiscountMsg.Visible = true;
                    lblExecDiscountMsg.Text = "Executive usage validation error: " + ex.Message;
                }
                lblmsg.Text = "Executive usage validation error. Invoice opening stopped.";
                Debug.WriteLine("❌ EnsureExecutiveUsageRecordedBeforeInvoiceRedirect failed: " + ex);
                return false;
            }
        }

        // =====================================================
        // 🔹 BOOKING LOOKUP METHODS (NEW)
        // =====================================================

        public void GetBookingLookup()
        {
            try
            {
                DataTable dt = servicesalebl.GetBookingForLookup(Convert.ToInt32(ddlbranch.SelectedValue), dtSaleDate.Text);
                if (dt != null && dt.Rows.Count > 0)
                {
                    grdBooking.DataSource = dt;
                    grdBooking.DataBind();
                    lblNoRecBooking.Visible = false;
                }
                else
                {
                    grdBooking.DataSource = null;
                    grdBooking.DataBind();
                    lblNoRecBooking.Visible = true;
                    lblNoRecBooking.Text = "Sorry! No Records Found";
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("❌ Error in GetBookingLookup: " + ex.Message);
                lblNoRecBooking.Visible = true;
                lblNoRecBooking.Text = "Error loading bookings";
            }
        }

        protected void btnSearchBooking_Click(object sender, EventArgs e)
        {
            try
            {
                DataTable dt = new DataTable();
                string bookingNo = "";
                string customerName = "";
                string customerPhone = "";

                if (drpSearchByBooking.SelectedValue == "0")
                {
                    dt = servicesalebl.GetBookingForLookup(Convert.ToInt32(ddlbranch.SelectedValue), dtSaleDate.Text);
                }
                else if (drpSearchByBooking.SelectedValue == "1")
                {
                    bookingNo = txtSearchBooking.Text.Trim();
                    dt = servicesalebl.FilterBookingForLookup(bookingNo, "", "", Convert.ToInt32(ddlbranch.SelectedValue), dtSaleDate.Text);
                }
                else if (drpSearchByBooking.SelectedValue == "2")
                {
                    customerName = txtSearchBooking.Text.Trim();
                    dt = servicesalebl.FilterBookingForLookup("", customerName, "", Convert.ToInt32(ddlbranch.SelectedValue), dtSaleDate.Text);
                }
                else if (drpSearchByBooking.SelectedValue == "3")
                {
                    customerPhone = txtSearchBooking.Text.Trim();
                    dt = servicesalebl.FilterBookingForLookup("", "", customerPhone, Convert.ToInt32(ddlbranch.SelectedValue), dtSaleDate.Text);
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    grdBooking.DataSource = dt;
                    grdBooking.DataBind();
                    lblNoRecBooking.Visible = false;
                }
                else
                {
                    grdBooking.DataSource = null;
                    grdBooking.DataBind();
                    lblNoRecBooking.Visible = true;
                    lblNoRecBooking.Text = "No Record Found";
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("❌ Error in btnSearchBooking_Click: " + ex.Message);
                lblNoRecBooking.Visible = true;
                lblNoRecBooking.Text = "Error searching bookings";
            }
        }

        protected void btnResetBooking_Click(object sender, EventArgs e)
        {
            txtSearchBooking.Text = "";
            lblNoRecBooking.Visible = false;
            drpSearchByBooking.SelectedIndex = 0;
            GetBookingLookup();
        }

        protected void chkSelectBooking_CheckedChanged(object sender, EventArgs e)
        {
            try
            {
                RadioButton chkSelectBooking = (RadioButton)sender;
                GridViewRow row = (GridViewRow)chkSelectBooking.NamingContainer;

                // Uncheck all other radio buttons in GridView (only one selection allowed)
                foreach (GridViewRow gvRow in grdBooking.Rows)
                {
                    RadioButton rb = (RadioButton)gvRow.FindControl("chkSelectBooking");
                    if (rb != null && rb != chkSelectBooking)
                    {
                        rb.Checked = false;
                    }
                }

                // Get values from GridView row
                Label lblBookingNo = (Label)row.FindControl("lblBookingNo");
                Label lblBookingCustName = (Label)row.FindControl("lblBookingCustName");
                Label lblBookingCustPhoneNo = (Label)row.FindControl("lblBookingCustPhoneNo");
                Label lblBookingAdvanceAmount = (Label)row.FindControl("lblBookingAdvanceAmount");
                HiddenField hdnBookingId = (HiddenField)row.FindControl("hdnBookingId");
                HiddenField hdnBookingCustomerId = (HiddenField)row.FindControl("hdnBookingCustomerId");

                if (chkSelectBooking.Checked)
                {
                    // Disable lookup button after selection
                    string script1 = "<script>document.getElementById('" + btnBookingLookup.ClientID + "').disabled = true;</script>";
                    Page.ClientScript.RegisterStartupScript(this.GetType(), "DisableBookingButtonScript", script1);

                    // Set Booking No in TextBox
                    txtBookingNo.Text = lblBookingNo.Text;
                    Session["SelectedBookingNo"] = lblBookingNo.Text;

                    // Store in session
                    Session["hdnBookingId"] = Convert.ToInt32(hdnBookingId.Value);
                    Session["hdnBookingCustomerId"] = Convert.ToInt32(hdnBookingCustomerId.Value);

                    // Close modal via JavaScript (Bootstrap 5 API - no jQuery .modal)
                    ScriptManager.RegisterStartupScript(this, this.GetType(), "CloseBookingModal",
                        "var el = document.getElementById('staticBackdropBooking'); if (el && typeof bootstrap !== 'undefined') { var m = bootstrap.Modal.getInstance(el); if (m) m.hide(); } else if (typeof $ !== 'undefined') { try { $('#staticBackdropBooking').modal('hide'); } catch(e) {} }", true);

                    // Now load booking data using existing logic from txtBookingNo_TextChanged
                    LoadBookingData(lblBookingNo.Text);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("❌ Error in chkSelectBooking_CheckedChanged: " + ex.Message);
                lblbookingNomsg.Text = "Unable to select booking. Please try again.";
                lblbookingNomsg.Visible = true;
            }
        }

        private string ResolveBookingNoForSave()
        {
            string fromTextbox = (txtBookingNo.Text ?? string.Empty).Trim();
            if (!string.IsNullOrWhiteSpace(fromTextbox))
            {
                Session["SelectedBookingNo"] = fromTextbox;
                return fromTextbox;
            }

            string fromSession = Convert.ToString(Session["SelectedBookingNo"], CultureInfo.InvariantCulture);
            return string.IsNullOrWhiteSpace(fromSession) ? string.Empty : fromSession.Trim();
        }

        private void LoadBookingData(string bookingNo)
        {
            bookingNo = (bookingNo ?? string.Empty).Trim();
            if (!string.IsNullOrWhiteSpace(bookingNo))
            {
                txtBookingNo.Text = bookingNo;
                Session["SelectedBookingNo"] = bookingNo;
            }

            lblbookingNomsg.Text = "";
            lblbookingNomsg.Visible = false;
            grdSale.DataSource = "";
            grdSale.DataBind();
            Session["dtinsertsale"] = null;

            try
            {
                string resultMessage;
                Debug.WriteLine("Parameters" + bookingNo + " | BookingDateIgnoredForLookup");
                DataTable dtBooking = servicesalebl.GetBookingByNo(bookingNo, null, true, out resultMessage);

                if (dtBooking != null && dtBooking.Rows.Count > 0)
                {
                    foreach (DataRow row in dtBooking.Rows)
                    {
                        foreach (DataColumn col in dtBooking.Columns)
                        {
                            Debug.WriteLine(col.ColumnName + " = " + row[col]);
                        }
                        Debug.WriteLine("--------------------");
                    }
                }
                else
                {
                    Debug.WriteLine("No data found in dtBooking");
                }

                if (!string.IsNullOrEmpty(resultMessage))
                {
                    lblbookingNomsg.Text = resultMessage;
                    lblbookingNomsg.Visible = true;
                    masteramountsdiv.Visible = false;
                    SetBookingFlatDiscountLock(false);
                    return;
                }
                if (dtBooking != null && dtBooking.Rows.Count > 0 && dtBooking.Rows[0]["CustomerName"].ToString() != "")
                {
                    // ✅ Customer Details - Set phone first before getting customer data
                    txtRegCustomerName.Text = dtBooking.Rows[0]["CustomerName"].ToString();
                    txtPhone.Text = dtBooking.Rows[0]["CustomerPhoneNo"].ToString();
                    ddlbranch.SelectedValue = dtBooking.Rows[0]["BranchId"].ToString();
                    ddlCustomer.SelectedValue = "2";

                    // ✅ Get Customer Points and Remaining Credit
                    DataTable dt1 = servicesalebl.GetCustomer(txtPhone.Text);
                    if (dt1 != null && dt1.Rows.Count > 0)
                    {
                        int customerId = Convert.ToInt32(dt1.Rows[0]["Customer_Id"].ToString());
                        txtPoints.Text = Convert.ToString(servicesalebl.GetRemPoints(customerId));
                        decimal remCredit = servicesalebl.GetRemCredit(customerId, 0);
                        txtReminingCredit.Text = remCredit.ToString();
                    }
                    ddlCustomer.Enabled = false;

                    // ✅ Reload all payment methods for Registered customer (Booking)
                    GetPaymentMethod();

                    // ✅ Service / Deal binding
                    DataTable unifiedTable = GetTable();

                    var dealPlans = dtBooking.AsEnumerable()
                        .Where(r => r.Field<int>("DealId") > 0)
                        .GroupBy(r => r.Field<int>("DealId"))
                        .ToDictionary(
                            g => g.Key,
                            g =>
                            {
                                int n = g.Count();
                                decimal dealPrice = g.First().Field<decimal>("DealPrice");
                                decimal unit = Math.Round(dealPrice / n, 2, MidpointRounding.AwayFromZero);
                                decimal totalFirst = unit * (n - 1);
                                decimal last = dealPrice - totalFirst;
                                return new { n, unit, last };
                            }
                        );

                    var dealIndex = new Dictionary<int, int>();

                    foreach (DataRow dr in dtBooking.Rows)
                    {
                        DataRow newRow = unifiedTable.NewRow();
                        newRow["Service_Id"] = dr["ServiceId"];
                        newRow["Service_Name"] = dr["ServiceName"];
                        newRow["Service_Person_Id"] = dr["ServiceProviderId"];
                        newRow["Employee_Name"] = dr["ServiceProviderName"];

                        // ✅ FIX: Get actual Total_Points from database for each service
                        int serviceId = dr["ServiceId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["ServiceId"]);
                        int servicePoints = serviceId > 0 ? servicesalebl.GetServiceTotalPoints(serviceId.ToString()) : 0;
                        newRow["Total_Points"] = servicePoints;
                        newRow["IsNew"] = 0;

                        int dealId = dr["DealId"] == DBNull.Value ? 0 : Convert.ToInt32(dr["DealId"]);
                        if (dealId == 0)
                        {
                            decimal sp = Convert.ToDecimal(dr["ServicePrice"]);
                            newRow["Price"] = sp;
                            newRow["Discounted_Price"] = sp;
                        }
                        else
                        {
                            var plan = dealPlans[dealId];
                            if (!dealIndex.ContainsKey(dealId)) dealIndex[dealId] = 0;
                            dealIndex[dealId]++;
                            bool isLast = dealIndex[dealId] == plan.n;
                            decimal piece = isLast ? plan.last : plan.unit;
                            newRow["Price"] = piece;
                            newRow["Discounted_Price"] = piece;
                        }

                        unifiedTable.Rows.Add(newRow);
                    }

                    // ✅ Bind grid
                    grdSale.DataSource = unifiedTable;
                    grdSale.DataBind();
                    Session["dtinsertsale"] = unifiedTable;
                    Session["SeatS_" + seatid] = unifiedTable;

                    // ✅ FIX: Calculate and set validatecoins from Total_Points
                    int totalValidateCoins = unifiedTable.AsEnumerable()
                        .Sum(r => Convert.ToInt32(r["Total_Points"]));
                    Session["validatecoins"] = totalValidateCoins;

                    // ✅ FIX: Set Redeem Points = MIN(Service Total Points, Customer Available Points)
                    int customerAvailablePoints = 0;
                    int.TryParse(txtPoints.Text, out customerAvailablePoints);
                    int maxRedeemablePoints = Math.Min(totalValidateCoins, customerAvailablePoints);
                    txtredeempoint.Text = maxRedeemablePoints.ToString();

                    // ✅ FIX: Set ServiceDiscountAmount = Total Amount - Redeem Points (for Points payment methods)
                    decimal totalServiceAmount = unifiedTable.AsEnumerable()
                        .Sum(r => Convert.ToDecimal(r["Price"]));
                    decimal cashAmountAfterPoints = totalServiceAmount - maxRedeemablePoints;
                    Session["ServiceDiscountAmount"] = cashAmountAfterPoints.ToString();

                    LoadProductsForBooking(dtBooking);
                    // ✅ Compute Total (deals + services)
                    decimal standaloneTotal = dtBooking.AsEnumerable()
                                                      .Where(r => r.Field<int>("DealId") == 0)
                                                      .Sum(r => r.Field<decimal?>("ServicePrice") ?? 0m);

                    decimal dealsTotal = dtBooking.AsEnumerable()
                                                  .Where(r => r.Field<int>("DealId") > 0)
                                                  .GroupBy(r => r.Field<int>("DealId"))
                                                  .Sum(g => g.Select(r => r.Field<decimal?>("DealPrice") ?? 0m).FirstOrDefault());

                    decimal computedTotal = standaloneTotal + dealsTotal;
                    txtTotalAmount.Text = computedTotal.ToString("0.##");

                    masterdetail.Visible = true;
                    masterButtonsDiv.Visible = true;
                    masteramountsdiv.Visible = true;

                    // ------------------------------------------------------
                    // 🔹 Booking Financial Summary Integration (NEW)
                    // ------------------------------------------------------
                    var bookingRow = dtBooking.Rows[0];

                    decimal D(object o) => o == DBNull.Value ? 0 : Convert.ToDecimal(o);
                    string T(object o) => o == DBNull.Value ? "" : o.ToString();

                    decimal total = D(bookingRow["TotalAmount"]);
                    string discountVal = T(bookingRow["DiscountValue"]);
                    decimal afterDiscount = D(bookingRow["AfterDiscountAmount"]);
                    string paymentMethod = T(bookingRow["BookingPaymentMethodName"]);

                    decimal advanceReceived = D(bookingRow["AdvanceReceivedAmount"]);
                    decimal remaining = D(bookingRow["RemainingAmount"]);
                    decimal adjusted = D(bookingRow["AdvanceAdjusted"]);
                    decimal cashAdv = D(bookingRow["CashReceivedAmount"]);
                    decimal bankAdv = D(bookingRow["BankReceivedAmount"]);

                    // --- Discount field logic (fully fixed) ---
                    bool hasDiscount = false;
                    decimal discountNumeric = 0;

                    if (!string.IsNullOrWhiteSpace(discountVal))
                    {
                        string cleanVal = discountVal.Replace("%", "").Trim();

                        // Try parse discount as number (handle flat or %)
                        if (decimal.TryParse(cleanVal, out discountNumeric) && discountNumeric > 0)
                            hasDiscount = true;
                    }

                    // ✅ If discount exists, show and lock
                    if (hasDiscount)
                    {
                        txtDiscount.Text = discountVal;
                        txtDiscount.Enabled = false;
                    }
                    else
                    {
                        // Empty or 0 → make editable
                        txtDiscount.Text = "";
                        txtDiscount.Enabled = true;
                    }

                    bool bookingFlatDiscountLock = hasDiscount
                        && !string.IsNullOrWhiteSpace(discountVal)
                        && !discountVal.Trim().Contains("%")
                        && discountNumeric > 0;
                    SetBookingFlatDiscountLock(bookingFlatDiscountLock);

                    Debug.WriteLine($"🔹 Discount value: '{discountVal}' → numeric={discountNumeric}, hasDiscount={hasDiscount}, bookingFlatLock={bookingFlatDiscountLock}");
                    HydrateExecutiveContextFromBooking(ResolveBookingCustomerIdFromPhone(), discountVal, bookingFlatDiscountLock);



                    // --- After Discount ---
                    txtAfterDiscount.Enabled = false;
                    string effectiveDiscountVal = !string.IsNullOrWhiteSpace(txtDiscount.Text) ? txtDiscount.Text : discountVal;
                    decimal afterDiscountCapped = ComputeBookingAfterDiscount(computedTotal, effectiveDiscountVal, afterDiscount);
                    txtAfterDiscount.Text = afterDiscountCapped.ToString("N2");

                    // --- Payment Method ---
                    lblPaymentMethodName.Visible = !string.IsNullOrWhiteSpace(paymentMethod);
                    txtPaymentMethodName.Visible = !string.IsNullOrWhiteSpace(paymentMethod);
                    txtPaymentMethodName.Text = paymentMethod;

                    // --- Advance Received ---
                    lblAdvanceReceived.Visible = advanceReceived > 0;
                    txtAdvanceReceived.Visible = advanceReceived > 0;
                    txtAdvanceReceived.Text = advanceReceived > 0 ? advanceReceived.ToString("N2") : "";

                    // --- Remaining ---
                    decimal calculatedRemaining = afterDiscountCapped - advanceReceived;
                    if (calculatedRemaining < 0) calculatedRemaining = 0;
                    decimal displayRemaining = (remaining > 0 && MoneyMatchesRounded(calculatedRemaining, remaining))
                        ? remaining
                        : calculatedRemaining;
                    lblRemaining.Visible = displayRemaining > 0;
                    txtRemaining.Visible = displayRemaining > 0;
                    txtRemaining.Text = displayRemaining > 0 ? displayRemaining.ToString("N2") : "";

                    // --- Cash, Bank and Other Services (extra over remaining) ---
                    decimal receivedWithoutAdvance = cashAdv + bankAdv;
                    decimal extraReceived = receivedWithoutAdvance - displayRemaining;
                    if (extraReceived < 0) extraReceived = 0;
                    decimal netCashForRemaining = cashAdv - extraReceived;
                    if (netCashForRemaining < 0) netCashForRemaining = 0;

                    lblCashReceived.Visible = netCashForRemaining > 0;
                    txtCashReceived.Visible = netCashForRemaining > 0;
                    txtCashReceived.Text = netCashForRemaining > 0 ? netCashForRemaining.ToString("N2") : "";

                    lblBankReceived.Visible = bankAdv > 0;
                    txtBankReceived.Visible = bankAdv > 0;
                    txtBankReceived.Text = bankAdv > 0 ? bankAdv.ToString("N2") : "";

                    lblOtherServices.Visible = extraReceived > 0;
                    txtOtherServices.Visible = extraReceived > 0;
                    txtOtherServices.Text = extraReceived > 0 ? extraReceived.ToString("N2") : "";

                    // --- Hidden fields ---
                    hdnBookingPaymentMethodId.Value = T(bookingRow["BookingPaymentMethodId"]);
                    hdnAdvanceAdjusted.Value = adjusted.ToString("N2");

                    // -----------------------------------------------
                    // 🔹 Fully Paid Booking (Advance = Total) Handling
                    // -----------------------------------------------
                    // Use displayRemaining (line totals vs advance), not raw RemainingAmount — DB can be stale after new services.
                    bool isFullyPaid = (advanceReceived > 0 && IsNotOwingMoney(displayRemaining));

                    if (isFullyPaid)
                    {


                        ddlPaymentMethod.SelectedValue = "0";



                        txtBank.Text = "0.00";  // total advance as bank
                        txtbankref.Text = "0000000";
                        txtCash.Text = "0.00";



                        // 3️⃣ Total received = total advance
                        txtRecAmount.Text = "0.00";

                        // 4️⃣ Disable editing (read-only mode)
                        ddlPaymentMethod.Enabled = false;
                        txtCash.Enabled = false;
                        txtBank.Enabled = false;
                        txtRecAmount.Enabled = false;
                        txtbankref.Enabled = false;
                        txttipamount.Enabled = false;

                        // optional: lock discount and save
                        txtDiscount.Enabled = false;


                    }



                    // ✅ Handle 3 booking cases
                    if (advanceReceived == 0 && cashAdv == 0 && bankAdv == 0 && string.IsNullOrWhiteSpace(discountVal))
                    {
                        // Only booking
                        txtDiscount.Enabled = true;
                        lblPaymentMethodName.Visible = false;
                        txtPaymentMethodName.Visible = false;
                        lblAdvanceReceived.Visible = false;
                        txtAdvanceReceived.Visible = false;
                        lblRemaining.Visible = false;
                        txtRemaining.Visible = false;
                        lblCashReceived.Visible = false;
                        txtCashReceived.Visible = false;
                        lblBankReceived.Visible = false;
                        txtBankReceived.Visible = false;
                        lblOtherServices.Visible = false;
                        txtOtherServices.Visible = false;
                    }

                    if (adjusted > 0 && IsNotOwingMoney(displayRemaining))
                    {
                        // Fully paid / advance adjusted
                        txtDiscount.Enabled = false;
                        lblRemaining.Visible = false;
                        txtRemaining.Visible = false;
                        lblOtherServices.Visible = false;
                        txtOtherServices.Visible = false;
                    }

                    Debug.WriteLine("✅ Booking loaded successfully with financial fields.");
                }
                else
                {
                    lblbookingNomsg.Text = "No booking data returned.";
                    lblbookingNomsg.Visible = true;
                    Session.Remove("SelectedBookingNo");
                    SetBookingFlatDiscountLock(false);
                }
            }
            catch (Exception ex)
            {
                lblbookingNomsg.Text = "Unable to load booking details. Please try again.";
                lblbookingNomsg.Visible = true;
                Session.Remove("SelectedBookingNo");
                SetBookingFlatDiscountLock(false);
                Debug.WriteLine("❌ Exception in LoadBookingData: " + ex);
            }
            finally
            {
                ApplyPaymentSectionVisibility();
            }
        }
        private decimal GetDiscountAmount()
        {
            try
            {
                decimal total = 0;
                decimal.TryParse(txtTotalAmount.Text, out total);

                string val = txtDiscount.Text.Trim();
                if (string.IsNullOrWhiteSpace(val)) return 0;

                if (val.Contains("%"))
                {
                    val = val.Replace("%", "");
                    if (decimal.TryParse(val, out decimal perc))
                    {
                        return (total * (perc / 100));
                    }
                }
                else if (decimal.TryParse(val, out decimal flat))
                {
                    return flat;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Error in GetDiscountAmount: " + ex.Message);
            }
            return 0;
        }
    }
}

