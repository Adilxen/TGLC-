using MiddleLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class AddServiceCatForm : System.Web.UI.Page
    {
        ServiceCatInsertBL insertServiceCat = new ServiceCatInsertBL();
        private int userId;
        private int ServCatId;
        Stream globalStream = null;
        string globalFileName = null;
        //private string PageMode = "A";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null)
            {
                userId = (int)Session["User_Id"];
            }
            if (!IsPostBack)
            {
                if (Session["ServCatId"] != null && !string.IsNullOrEmpty(Session["ServCatId"].ToString()))
                {
                    lblheading.Text = "Edit Service Category";
                    ServCatId = Convert.ToInt32(Session["ServCatId"]);
                    ViewState["ServCatId"] = ServCatId;
                    FillServiceForm();
                    //PageMode = "U";
                }
            }
            else
            {
                ServCatId = Convert.ToInt32(ViewState["ServCatId"]);
            }
        }
        public void FillServiceForm()
        {
            DataTable dt = new DataTable();
            dt = insertServiceCat.FilterServiceCat(ServCatId);

            try
            {
                // Loop through the rows of the DataTable
                foreach (DataRow row in dt.Rows)
                {
                    txtSCatName.Text = row["Category_Name"].ToString();
                    txtSCatDesc.Text = row["Category_Description"].ToString();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void ResetForm()
        {
            txtSCatName.Text = "";
            txtSCatDesc.Text = "";
            Session["ServCatId"] = "";
            Session["PageMode"] = "A";
            Session["ImagePath"] = "";
            imgImage.ImageUrl = "";
            ImageViewLink.Visible = false;
            if ((string)Session["PageMode"] != "U")
            {
                lblheading.Text = "Add Service Category";
            }
        }

        public void InsertServiceCat()
        {
            String CategoryName = txtSCatName.Text;
            String CategoryDesc = txtSCatDesc.Text;
            String Image = Session["ImagePath"].ToString();
            try
            {
                insertServiceCat.InsertServiceCat(CategoryName, CategoryDesc, Image, userId);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void UpdateServiceCat()
        {
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            DateTime ModifyDate;
            try
            {
                ModifyDate = userTime.Date;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            String CategoryName = txtSCatName.Text;
            String CategoryDesc = txtSCatDesc.Text;
            String Image = Session["ImagePath"].ToString();
            try
            {
                int SCat_Id = ServCatId;
                insertServiceCat.UpdateServiceCat(SCat_Id, CategoryName, CategoryDesc, Image, userId, ModifyDate);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void btnList_Click(object sender, EventArgs e)
        {
            ViewState["ServCatId"] = "";
            Session["ServCatId"] = "";
            Response.Redirect("ServiceCatViewForm.aspx");
        }



        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblmsg.Visible = false;
            uploadImg();
            if (Page.IsValid)
            {
                try
                {
                    if (Session["PageMode"].ToString() == "A")
                    {
                        if (Session["ImagePath"] != null && Session["ImagePath"].ToString() != "")
                        {
                            InsertServiceCat();
                            lblmsg.Visible = true;
                            lblmsg.Text = "Service Category Register Successfully";
                            ResetForm();
                        }
                        else
                        {
                            imgImage.ImageUrl = "";
                            lblimageMessage.Text = "Please Upload a File";
                            ImageViewLink.Visible = false;
                        }

                    }
                    else if (Session["PageMode"].ToString() == "U")
                    {
                        if (Session["ImagePath"] != null && Session["ImagePath"].ToString() != "")
                        {
                            UpdateServiceCat();
                            lblmsg.Visible = true;
                            lblmsg.Text = "Service Category Updated Successfully";
                            ResetForm();

                        }
                        else
                        {
                            UpdateServiceCatWithoutImage();
                            lblmsg.Visible = true;
                            lblmsg.Text = "Service Category Updated Successfully";
                            ResetForm();
                        }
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

        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtSCatName.Text = "";
            txtSCatDesc.Text = "";
            lblmsg.Visible = false;
            if ((string)Session["PageMode"] != "U")
            {
                lblheading.Text = "Add Service Category";
            }
        }

        protected void dtValidatorSCatName_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (Session["PageMode"].ToString() == "A")
            {
                string CategoryName = txtSCatName.Text.Trim();
                DataTable dt = insertServiceCat.FilterCategoryName(0, CategoryName);
                if (dt.Rows.Count > 0)
                {
                    dtValidatorSCatName.IsValid = false;
                    dtValidatorSCatName.ErrorMessage = "Service Name Already Exist";
                    dtValidatorSCatName.Display = ValidatorDisplay.Dynamic;
                    args.IsValid = false;
                }
                else
                {
                    args.IsValid = true;
                }
            }
            else if (Session["PageMode"].ToString() == "U")
            {
                string CategoryName = txtSCatName.Text.Trim();
                int Category_Id = ServCatId;
                DataTable dt = insertServiceCat.FilterCategoryName(Category_Id, "");
                if (dt.AsEnumerable().Any(row => row.Field<string>("Category_Name") == CategoryName))
                {
                    args.IsValid = true;
                }
                else
                {
                    DataTable dt1 = insertServiceCat.FilterCategoryName(0, CategoryName);
                    if (dt1.Rows.Count > 0)
                    {
                        dtValidatorSCatName.IsValid = false;
                        dtValidatorSCatName.ErrorMessage = "Service Name Already Exist";
                        dtValidatorSCatName.Display = ValidatorDisplay.Dynamic;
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


        public void UpdateServiceCatWithoutImage()
        {
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            DateTime ModifyDate;
            try
            {
                ModifyDate = userTime.Date;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            String CategoryName = txtSCatName.Text;
            String CategoryDesc = txtSCatDesc.Text;
            try
            {
                int SCat_Id = ServCatId;
                insertServiceCat.UpdateServiceCatWithoutImage(SCat_Id, CategoryName, CategoryDesc, "", userId, ModifyDate);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}