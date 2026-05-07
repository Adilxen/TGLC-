using MiddleLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using WebGrease.Css.Ast;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class AddVendorForm : System.Web.UI.Page
    {
        VendorInsertBL insertVendor = new VendorInsertBL();
        private int userId;
        private int VenId;
        private string key = "AL";
        private string MasterCode = "003";
        private string ControlCode;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                GetVendorCode();
            }
            if (Session["User_Id"] != null)
            {
                userId = (int)Session["User_Id"];
            }
            if (!IsPostBack)
            {
                if (Session["VenId"] != null && !string.IsNullOrEmpty(Session["VenId"].ToString()))
                {
                    lblheading.Text = "Edit Vendor";
                    VenId = Convert.ToInt32(Session["VenId"]);
                    ViewState["VenId"] = VenId;
                    FillVendorForm();
                    //PageMode = "U";
                }
            }
            else
            {
                // If this is a postback, get the Vendor ID from ViewState
                VenId = Convert.ToInt32(ViewState["VenId"]);
            }
        }
        public void GetVendorCode()
        {
            string currentCode = insertVendor.GetVendorCode();
            int currentcodeno = int.Parse(currentCode) + 1;
            string newVendorcode = currentcodeno.ToString("0000");
            txtVenCode.Text = newVendorcode;
        }

        public void InsertVendor()
        {
            DataTable dt = insertVendor.CheckControlAccount();
            if (dt.Rows.Count > 0)
            {

                string VenCode = txtVenCode.Text;
                string VenName = txtVenName.Text;
                string VenNTN = txtVenNTN.Text;
                string VenPhoneNo = txtVenMobNo.Text;
                string VenRepName = txtVenRepName.Text;
                string VenRepPhoneNo = txtVenRepMobNo.Text;
                string VenAddress = txtVenAddress.Text;
                string AccNo = insertVendor.GetLastAccountNo();
                int AccountNo = int.Parse(AccNo) + 1;
                string NewAccountNo = AccountNo.ToString("D4");
                try
                {
                    string NewVendorAccountNo = key + MasterCode + dt.Rows[0]["Control_Account_Code"].ToString() + NewAccountNo.ToString();
                    insertVendor.InsertVendor(VenCode, VenNTN, VenName, VenPhoneNo, VenAddress, VenRepName, VenRepPhoneNo, NewVendorAccountNo, userId);
                    lblmsg.Text = "Vendor Regitser Successfully";
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            else
            {
                lblmsg.Text = "Control Account (Account Payable) Does not Exist";
                return;
            }
        }
        //Amjad Working End
        public void FillVendorForm()
        {
            DataTable dt = new DataTable();
            dt = insertVendor.FilterVendor(VenId);
            int newVendorcode;
            try
            {
                // Loop through the rows of the DataTable
                foreach (DataRow row in dt.Rows)
                {
                    newVendorcode = Convert.ToInt32(row["Vendor_Code"].ToString());
                    txtVenCode.Text = newVendorcode.ToString("0000");
                    txtVenName.Text = row["Vendor_Name"].ToString();
                    txtVenNTN.Text = row["Vendor_NTN"].ToString();
                    txtVenMobNo.Text = row["Vendor_PhoneNo"].ToString();
                    txtVenRepName.Text = row["Vendor_Rep_Name"].ToString();
                    txtVenRepMobNo.Text = row["Vendor_Rep_PhoneNo"].ToString();
                    txtVenAddress.Text = row["Vendor_Address"].ToString();
                    txtAccountNo.Text = row["Account_No"].ToString();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void UpdateVendor()
        {
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            string VenCode = txtVenCode.Text;
            DateTime ModifyTime = userTime.Date;
            string VenName = txtVenName.Text;
            string VenNTN = txtVenNTN.Text;
            string VenPhoneNo = txtVenMobNo.Text;
            string VenRepName = txtVenRepName.Text;
            string VenRepPhoneNo = txtVenRepMobNo.Text;
            string VenAddress = txtVenAddress.Text;
            try
            {
                int Ven_Id = VenId;
                insertVendor.UpdateVendor(Ven_Id, VenCode, VenNTN, VenName, VenPhoneNo, VenAddress, VenRepName, VenRepPhoneNo, userId, ModifyTime);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void ResetForm()
        {
            txtVenCode.Text = "";
            txtVenName.Text = "";
            txtVenNTN.Text = "";
            txtVenMobNo.Text = "";
            txtVenRepName.Text = "";
            txtVenRepMobNo.Text = "";
            txtVenAddress.Text = "";
            txtAccountNo.Text = string.Empty;
            Session["VenId"] = "";
            Session["PageMode"] = "A";
            GetVendorCode();
            if ((string)Session["PageMode"] != "U")
            {
                lblheading.Text = "Add Vendor";
            }
        }
        protected void dtValidatorVName_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (Session["PageMode"].ToString() == "A")
            {
                string VendorName = txtVenName.Text.Trim();
                DataTable dt = insertVendor.FilterVendorNTN_Mob("", VendorName, "", "");
                if (dt.Rows.Count > 0)
                {
                    dtValidatorVName.IsValid = false;
                    dtValidatorVName.ErrorMessage = "Vendor Name Already Exist";
                    dtValidatorVName.Display = ValidatorDisplay.Dynamic;
                    args.IsValid = false;
                }
                else
                {
                    args.IsValid = true;
                }
            }
            else if (Session["PageMode"].ToString() == "U")
            {
                string VendorName = txtVenName.Text.Trim();
                string VenCode = txtVenCode.Text;
                DataTable dt = insertVendor.FilterVendorNTN_Mob(VenCode, "", "", "");
                if (dt.AsEnumerable().Any(row => row.Field<string>("Vendor_Name") == VendorName))
                {
                    args.IsValid = true;
                }
                else
                {
                    DataTable dt1 = insertVendor.FilterVendorNTN_Mob("", VendorName, "", "");
                    if (dt1.Rows.Count > 0)
                    {
                        dtValidatorVName.IsValid = false;
                        dtValidatorVName.ErrorMessage = "Vendor Name Already Exist";
                        dtValidatorVName.Display = ValidatorDisplay.Dynamic;
                        args.IsValid = false;
                    }
                    else { args.IsValid = true; }
                }
            }
        }
        protected void dtValidatorVNTN_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (Session["PageMode"].ToString() == "A")
            {
                string VenNTN = txtVenNTN.Text.Trim();
                if (VenNTN == "") { args.IsValid = true; }
                else
                {
                    DataTable dt = insertVendor.FilterVendorNTN("", VenNTN);
                    if (dt.Rows.Count > 0)
                    {
                        dtValidatorVNTN.IsValid = false;
                        dtValidatorVNTN.ErrorMessage = "NTN Already Exist";
                        dtValidatorVNTN.Display = ValidatorDisplay.Dynamic;
                        args.IsValid = false;
                    }
                    else
                    {
                        args.IsValid = true;
                    }
                }

            }
            else if (Session["PageMode"].ToString() == "U")
            {
                string VenNTN = txtVenNTN.Text.Trim();
                string VenCode = txtVenCode.Text;
                if (VenNTN == "") { args.IsValid = true; }
                else
                {
                    DataTable dt = insertVendor.FilterVendorNTN(VenCode, "");
                    if (dt.AsEnumerable().Any(row => row.Field<string>("Vendor_NTN") == VenNTN))
                    {
                        args.IsValid = true;
                    }
                    else
                    {
                        DataTable dt1 = insertVendor.FilterVendorNTN("", VenNTN);
                        if (dt1.Rows.Count > 0)
                        {
                            dtValidatorVNTN.IsValid = false;
                            dtValidatorVNTN.ErrorMessage = "NTN Already Exist";
                            dtValidatorVNTN.Display = ValidatorDisplay.Dynamic;
                            args.IsValid = false;
                        }
                        else { args.IsValid = true; }
                    }
                }
            }
        }
        protected void dtValidatorMob_ServerValidate(object source, ServerValidateEventArgs args)
        {


            if (Session["PageMode"].ToString() == "A")
            {
                string VenMob = txtVenMobNo.Text.Trim();

                if (string.IsNullOrEmpty(VenMob))
                {
                    args.IsValid = true;
                    return;
                }
                DataTable dt = insertVendor.FilterVendorNTN_Mob("", "", VenMob, "");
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
                string VenMob = txtVenMobNo.Text.Trim();
                if (string.IsNullOrEmpty(VenMob))
                {
                    args.IsValid = true;
                    return;
                }
                string VenCode = txtVenCode.Text;
                DataTable dt = insertVendor.FilterVendorNTN_Mob(VenCode, "", "", "");
                if (dt.AsEnumerable().Any(row => row.Field<string>("Vendor_PhoneNo") == VenMob))
                {
                    args.IsValid = true;
                }
                else
                {
                    DataTable dt1 = insertVendor.FilterVendorNTN_Mob("", "", VenMob, "");
                    if (dt1.AsEnumerable().Any(r => r.Field<int>("Vendor_Id") != VenId))/*(dt1.Rows.Count > 0)*/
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

        protected void dtValidatorRepMob_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (Session["PageMode"].ToString() == "A")
            {
                string VenRepMob = txtVenRepMobNo.Text.Trim();
                if (string.IsNullOrEmpty(VenRepMob))
                {
                    args.IsValid = true;
                    return;
                }
                DataTable dt = insertVendor.FilterVendorNTN_Mob("", "", "", VenRepMob);
                if (dt.Rows.Count > 0)
                {
                    dtValidatorRepMob.IsValid = false;
                    dtValidatorRepMob.ErrorMessage = "Mobile No Already Exist";
                    dtValidatorRepMob.Display = ValidatorDisplay.Dynamic;
                    args.IsValid = false;
                }
                else
                {
                    args.IsValid = true;
                }
            }
            else if (Session["PageMode"].ToString() == "U")
            {
                string VenRepMob = txtVenRepMobNo.Text.Trim();
                if (string.IsNullOrEmpty(VenRepMob))
                {
                    args.IsValid = true;
                    return;
                }
                string VenCode = txtVenCode.Text;
                DataTable dt = insertVendor.FilterVendorNTN_Mob(VenCode, "", "", "");
                if (dt.AsEnumerable().Any(row => row.Field<string>("Vendor_Rep_PhoneNo") == VenRepMob))
                {
                    args.IsValid = true;
                }
                else
                {
                    DataTable dt1 = insertVendor.FilterVendorNTN_Mob("", "", "", VenRepMob);
                    if (dt.AsEnumerable().Any(r => r.Field<int>("Vendor_Id") != VenId)) /*(dt1.Rows.Count > 0)*/
                    {
                        dtValidatorRepMob.IsValid = false;
                        dtValidatorRepMob.ErrorMessage = "Mobile No Already Exist";
                        dtValidatorRepMob.Display = ValidatorDisplay.Dynamic;
                        args.IsValid = false;
                    }
                    else { args.IsValid = true; }
                }
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtVenName.Text = "";
            txtVenNTN.Text = "";
            txtVenMobNo.Text = "";
            txtVenRepName.Text = "";
            txtVenRepMobNo.Text = "";
            txtVenAddress.Text = "";
            lblmsg.Text = "";
            if ((string)Session["PageMode"] != "U")
            {
                lblheading.Text = "Add Vendor";
            }
        }
        protected void btnList_Click(object sender, EventArgs e)
        {
            ViewState["VenId"] = "";
            Session["VenId"] = "";
            Response.Redirect("VendorViewForm.aspx");
        }
        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblmsg.Visible = false;
            if (Page.IsValid)
            {
                try
                {
                    if (Session["PageMode"].ToString() == "A")
                    {
                        InsertVendor();
                        lblmsg.Visible = true;
                        lblmsg.Text = "Vendor Register Successfully";
                        ResetForm();
                    }
                    else if (Session["PageMode"].ToString() == "U")
                    {
                        UpdateVendor();
                        lblmsg.Visible = true;
                        lblmsg.Text = "Vendor Updated Successfully";
                        ResetForm();
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            else
            {
                //DataTableValidator.ErrorMessage = "Record Already Exist";
                //return;
            }
        }

    }
}