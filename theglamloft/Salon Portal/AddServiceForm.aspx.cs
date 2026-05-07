using MiddleLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class AddServiceForm : System.Web.UI.Page
    {
        ServiceCatViewBL ServiceCatBLobj = new ServiceCatViewBL();
        ServiceInsertBL insertService = new ServiceInsertBL();
        private int userId;
        private int ServId;
        private string key = "AI";
        private string MasterCode = "004";
        Stream globalStream = null;
        string globalFileName = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null)
            {
                userId = (int)Session["User_Id"];
            }
            if (!IsPostBack)
            {
                GetCategory();
                GetServiceCode();
                GetGender();

                if (Session["ServId"] != null && !string.IsNullOrEmpty(Session["ServId"].ToString()))
                {
                    lblheading.Text = "Edit Service";
                    ServId = Convert.ToInt32(Session["ServId"]);
                    ViewState["ServId"] = ServId;
                    FillServiceForm();
                }
            }
            else
            {
                ServId = Convert.ToInt32(ViewState["ServId"]);
            }
        }
        public void GetServiceCode()
        {
            string currentCode = insertService.GetServiceCode();
            int currentcodeno = int.Parse(currentCode) + 1;
            string newservicecode = currentcodeno.ToString("0000");
            txtServCode.Text = newservicecode;
        }
        public void GetCategory()
        {
            try
            {
                DataTable dt = insertService.GetServiceCat();
                DataRow dr = dt.NewRow();
                dr["Category_Name"] = "Please Select An Option";
                dr["Category_Id"] = 0;
                dt.Rows.InsertAt(dr, 0);
                ddlcategory.DataSource = dt;
                ddlcategory.DataTextField = "Category_Name";
                ddlcategory.DataValueField = "Category_Id";
                ddlcategory.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void GetGender()
        {
            try
            {
                DataTable dt = insertService.GetGender();
                // Create a new row for the "Please select" option
                DataRow dr = dt.NewRow();
                dr["Gender_Name"] = "Please Select An Option";
                dr["Gender_Id"] = 0;

                // Insert the new row at the top of the DataTable
                dt.Rows.InsertAt(dr, 0);

                ddlgender.DataSource = dt;
                ddlgender.DataTextField = "Gender_Name";
                ddlgender.DataValueField = "Gender_Id";
                ddlgender.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void FillServiceForm()
        {
            DataTable dt = new DataTable();
            dt = insertService.FilterService(ServId);
            int newservicecode;
            try
            {
                string servImdPath = "";
                foreach (DataRow row in dt.Rows)
                {
                    newservicecode = Convert.ToInt32(row["Service_Code"].ToString());
                    txtServCode.Text = newservicecode.ToString("0000");
                    txtServName.Text = row["Service_Name"].ToString();
                    txtServDesc.Text = row["Service_Description"].ToString();
                    txtPrice.Text = row["Service_Price"].ToString();
                    ddlcategory.SelectedValue = row["Service_Category"].ToString();
                    ddlgender.SelectedValue = row["Gender"].ToString();
                    servImdPath = row["Service_Image"].ToString();
                    txtPoint.Text = row["Points"].ToString();
                    txtServicePoints.Text = row["Total_Points"].ToString();
                    txtMinAmount.Text = row["Min_Amount"].ToString();
                    txtDisAmt.Text = row["Discounted_Price"].ToString();
                    txtappprice.Text = row["App_Price"].ToString();

                    Session["ImagePath"] = servImdPath;
                }
                if (!string.IsNullOrEmpty(servImdPath))
                {
                    return;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void ResetForm()
        {
            txtServCode.Text = "";
            txtServName.Text = "";
            txtServDesc.Text = "";
            txtPrice.Text = "";
            ddlcategory.SelectedValue = "0";
            ddlgender.SelectedValue = "0";
            Session["ServId"] = "";
            ViewState["CatId"] = 0;
            Session["PageMode"] = "A";
            imgImage.ImageUrl = "";
            ImageViewLink.Visible = false;
            txtPoint.Text = "";
            txtServicePoints.Text = "";
            txtMinAmount.Text = "";
            txtappprice.Text = "";
            GetServiceCode();
            if ((string)Session["PageMode"] != "U")
            {
                lblheading.Text = "Add Service";
            }
        }

        public void InsertService()
        {
            lblmsg.Text = string.Empty;
            uploadImg();
            string imagePath = Session["ImagePath"].ToString();
            DataTable dt = insertService.CheckControlAccount("Sales");
            if (dt.Rows.Count > 0)
            {
                int ServCode;
                int Gender;
                decimal ServicePrice;
                int ServiceCat;
                int points;
                int totalpoints;
                decimal minamt;
                decimal discountamount;
                decimal appamount;
                try
                {
                    Gender = Convert.ToInt32(ddlgender.SelectedValue);
                    ServCode = int.Parse(txtServCode.Text);
                    ServicePrice = decimal.Parse(txtPrice.Text);
                    ServiceCat = Convert.ToInt32(ddlcategory.SelectedValue);
                    points = Convert.ToInt32(txtPoint.Text);
                    totalpoints = Convert.ToInt32(txtServicePoints.Text);
                    minamt = decimal.Parse(txtMinAmount.Text);
                    discountamount = decimal.Parse(txtDisAmt.Text);
                    appamount = decimal.Parse(txtappprice.Text);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
                string ServiceName = txtServName.Text;
                string ServiceDesc = txtServDesc.Text;

                try
                {
                    string AccNo = insertService.GetLastAccountNo();
                    int AccountNo = int.Parse(AccNo) + 1;
                    string NewAccountNo = AccountNo.ToString("D4");
                    string NewServiceAccountNo = key + MasterCode + dt.Rows[0]["Control_Account_Code"].ToString() + NewAccountNo.ToString();


                    insertService.InsertService(ServCode, ServiceName, ServiceDesc, ServicePrice, ServiceCat, Gender, imagePath, points, totalpoints, minamt, discountamount, appamount, NewServiceAccountNo, userId);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            else
            {
                lblmsg.Text = "Control Account Sales Does Not Exsist";
                return;
            }
        }
        public void UpdateService()
        {
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            int ServCode;
            int Gender;
            DateTime ModifyDate;
            decimal ServicePrice;
            int ServiceCat;
            int point;
            int totalpoint;
            decimal minamt;
            decimal discountamt;
            decimal appamount;
            uploadImg();
            string imagePath = Session["ImagePath"].ToString();
            try
            {
                ServicePrice = decimal.Parse(txtPrice.Text);
                Gender = Convert.ToInt32(ddlgender.SelectedValue);
                ModifyDate = userTime.Date;
                ServCode = int.Parse(txtServCode.Text);
                ServiceCat = Convert.ToInt32(ddlcategory.SelectedValue);
                point = int.Parse(txtPoint.Text);
                totalpoint = int.Parse(txtServicePoints.Text);
                minamt = decimal.Parse(txtMinAmount.Text);
                discountamt = decimal.Parse(txtDisAmt.Text);
                appamount = decimal.Parse(txtappprice.Text);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            string ServiceName = txtServName.Text;
            string ServiceDesc = txtServDesc.Text;


            try
            {

                int Serv_Id = ServId;
                insertService.UpdateService(Serv_Id, ServCode, ServiceName, ServiceDesc, ServicePrice, ServiceCat, Gender, imagePath, point, totalpoint, minamt, discountamt, appamount, userId, ModifyDate);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void btnList_Click(object sender, EventArgs e)
        {
            Session["ServId"] = "";
            ViewState["ServId"] = "";
            Response.Redirect("ServicesViewForm.aspx");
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
                        InsertService();
                        lblmsg.Visible = true;
                        lblmsg.Text = "Service Register Successfully";
                        ResetForm();

                    }
                    else if (Session["PageMode"].ToString() == "U")
                    {
                        UpdateService();
                        lblmsg.Visible = true;
                        lblmsg.Text = "Service Updated Successfully";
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
                foreach (BaseValidator validator in Page.Validators)
                {
                    if (!validator.IsValid)
                    {
                        string failedControlId = validator.ControlToValidate;
                        string errorMessage = validator.ErrorMessage;

                        // Log or display the information
                        System.Diagnostics.Debug.WriteLine($"Validation failed for control: {failedControlId}. Error: {errorMessage}");
                    }
                }
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtServName.Text = "";
            txtServDesc.Text = "";
            txtPrice.Text = "";
            ddlcategory.SelectedValue = "0";
            ddlgender.SelectedValue = "0";
            lblmsg.Visible = false;
            imgImage.ImageUrl = "";
            ImageViewLink.Visible = false;
            txtPoint.Text = "";
            txtServicePoints.Text = "";
            txtMinAmount.Text = "";
            txtDisAmt.Text = "";
            txtappprice.Text = "";
            if ((string)Session["PageMode"] != "U")
            {
                lblheading.Text = "Add Service";
            }
        }

        protected void dtValidatorServName_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (Session["PageMode"].ToString() == "A")
            {
                string ServiceName = txtServName.Text.Trim();
                DataTable dt = insertService.FilterServiceName(0, ServiceName);
                if (dt.Rows.Count > 0)
                {
                    dtValidatorServName.IsValid = false;
                    dtValidatorServName.ErrorMessage = "Service Name Already Exist";
                    dtValidatorServName.Display = ValidatorDisplay.Dynamic;
                    args.IsValid = false;
                }
                else
                {
                    args.IsValid = true;
                }
            }
            else if (Session["PageMode"].ToString() == "U")
            {
                string ServiceName = txtServName.Text.Trim();
                int Service_Id = ServId;
                DataTable dt = insertService.FilterServiceName(Service_Id, "");
                if (dt.AsEnumerable().Any(row => row.Field<string>("Service_Name") == ServiceName))
                {
                    args.IsValid = true;
                }
                else
                {
                    DataTable dt1 = insertService.FilterServiceName(0, ServiceName);
                    if (dt1.Rows.Count > 0)
                    {
                        dtValidatorServName.IsValid = false;
                        dtValidatorServName.ErrorMessage = "Service Name Already Exist";
                        dtValidatorServName.Display = ValidatorDisplay.Dynamic;
                        args.IsValid = false;
                    }
                    else { args.IsValid = true; }
                }
            }
        }

        protected void btnImageUpload_Click(object sender, EventArgs e)
        {
            lblimageMessage.Text = string.Empty;
            if (!fupImage.HasFile)
            {
                lblimageMessage.Text = "Please Upload a File";
                return;
            }
            //if (Session["PageMode"].ToString() == "U" && !FUImgDoc.HasFile)
            //{
            //    return;
            //}
            else
            {
                if (fupImage.HasFile)
                {
                    string ext = System.IO.Path.GetExtension(fupImage.PostedFile.FileName);
                    if (ext.ToLower() == ".jpg" ||
                        ext.ToLower() == ".jpeg" ||
                        ext.ToLower() == ".png" ||
                        ext.ToLower() == ".img" ||
                        ext.ToLower() == ".doc" ||
                        ext.ToLower() == ".docx" ||
                        ext.ToLower() == ".pdf"
                        )
                    {
                        int fileSize = fupImage.PostedFile.ContentLength; // File size in bytes
                        int maxSize = 512 * 1024; // Maximum size in bytes (512 KB)
                        if (fileSize <= maxSize)
                        {
                            byte[] bArr = null;
                            Session["uploadedImageName1"] = globalFileName = fupImage.PostedFile.FileName;
                            globalStream = fupImage.PostedFile.InputStream;
                            Session["isImageUploaded1"] = true;
                            Session["uploadedImageEx1"] = System.IO.Path.GetExtension(fupImage.PostedFile.FileName);
                            BinaryReader br = new BinaryReader(globalStream);
                            bArr = br.ReadBytes((Int32)globalStream.Length);
                            string base64str = Convert.ToBase64String(bArr, 0, bArr.Length);
                            Session["Base64String1"] = base64str;
                            if (ext.ToLower() == ".jpg" || ext.ToLower() == ".jpeg" || ext.ToLower() == ".png" || ext.ToLower() == ".img")
                            {
                                imgImage.ImageUrl = "data:image/png;base64," + base64str;
                            }
                            else if (ext.ToLower() == ".doc" || ext.ToLower() == ".docx" || ext.ToLower() == ".pdf")
                            {
                                imgImage.ImageUrl = "/Images_Server/doc.png";
                            }
                            imgImage.Visible = true;
                            ImageViewLink.Visible = false;
                            lblimageMessage.Text = string.Empty;
                        }
                        else
                        {
                            imgImage.ImageUrl = "";
                            lblimageMessage.Text = "The selected file size exceeds the limit of 5 MB.";
                            ImageViewLink.Visible = false;
                        }
                    }
                    else
                    {
                        imgImage.ImageUrl = "";
                        lblimageMessage.Text = "Please Select a Valid File";
                        ImageViewLink.Visible = false;
                    }
                }
                else
                {
                    imgImage.ImageUrl = "";
                    lblimageMessage.Text = "Please Upload a File";
                    ImageViewLink.Visible = false;
                }
            }

        }

        public void uploadImg()
        {
            if (Session["uploadedImageName1"] != null && !string.IsNullOrEmpty(Session["uploadedImageName1"].ToString()))
            {
                if (HttpContext.Current.Session["uploadedImageName1"].ToString() != null)
                {
                    byte[] bytes = System.Convert.FromBase64String(Session["Base64String1"].ToString());
                    Session["ImagePath"] = Path.Combine("/Images_Server/", Session["uploadedImageName1"].ToString());
                    string savePath = Server.MapPath("/Images_Server/" + Session["uploadedImageName1"].ToString());
                    File.WriteAllBytes(savePath, bytes);
                }
            }
        }
    }
}