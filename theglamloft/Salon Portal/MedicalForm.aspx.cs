using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MiddleLayer;

namespace Salon_Portal
{
    public partial class MedicalForm : System.Web.UI.Page
    {
        MedicalBAL mbal = new MedicalBAL();
        private int userId;
        private string BranchId;
        Stream globalStream = null;
        string globalFileName = null;
        protected void Page_Load(object sender, EventArgs e)
        {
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

            if (!Page.IsPostBack)
            {
                GetBranch();
                GetEmployee();
                txtDate.Attributes["min"] = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
            }
        }

        public void GetBranch()
        {
            try
            {
                DataTable dt = mbal.GetBranch();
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


        public void GetEmployee()
        {
            try
            {
                DataTable dt = mbal.GetEmployee(Convert.ToInt32(BranchId));
                DataRow dr = dt.NewRow();
                dr["Employee_Name"] = "Please Select An Option";
                dr["Employee_Id"] = 0;
                dt.Rows.InsertAt(dr, 0);
                ddlemployee.DataSource = dt;
                ddlemployee.DataTextField = "Employee_Name";
                ddlemployee.DataValueField = "Employee_Id";
                ddlemployee.DataBind();
            }
            catch (Exception ex)
            {

                throw ex;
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
                                imgImage.ImageUrl = "/Documents_Server/doc.png";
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
                    Session["ImagePath"] = Path.Combine("/Documents_Server/", Session["uploadedImageName1"].ToString());
                    string savePath = Server.MapPath("/Documents_Server/" + Session["uploadedImageName1"].ToString());
                    File.WriteAllBytes(savePath, bytes);
                }
            }
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            ddlemployee.SelectedIndex = 0;
            // ✅ Reset image display
            imgImage.ImageUrl = "";
            imgImage.Visible = false;
            lblimageMessage.Text = "";
            ImageViewLink.Visible = false;

            // ✅ Reset file upload session values
            Session["uploadedImageName1"] = null;
            Session["Base64String1"] = null;
            Session["uploadedImageEx1"] = null;
            Session["isImageUploaded1"] = null;

            // ✅ Reset expiry date (txtDate)
            txtDate.Text = "";

            // If you want to keep today's min date
            txtDate.Attributes["min"] = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");

            lblerror.Text = "";
            lblerror.Visible = false;

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblerror.Visible = false;
            DateTime selectedDate = DateTime.Parse(txtDate.Text);

            if (ddlemployee.SelectedIndex != 0 && ddlbranch.SelectedIndex != 0 && imgImage.ImageUrl != "" && txtDate.Text != "")
            {

                DataTable dtcheck = mbal.CheckExpiery(Convert.ToInt32(ddlemployee.SelectedValue));
                if (dtcheck.Rows.Count > 0)
                {
                    DataRow row = dtcheck.Rows[0];
                    string expiryString = row["expiery_date"].ToString();

                    DateTime expiryDateFromDB;
                    if (DateTime.TryParse(expiryString, out expiryDateFromDB))
                    {
                        if (expiryDateFromDB > selectedDate)
                        {
                            lblerror.Text = "Selected expiry date must be greater than the last expiry date: " + expiryDateFromDB.ToString("yyyy-MM-dd");
                            lblerror.Visible = true;
                            return; // ⛔ Exit without saving
                        }
                    }
                }



                uploadImg();
                string imagePath = Session["ImagePath"].ToString();

                mbal.SaveRecord(Convert.ToInt32(ddlemployee.SelectedValue), Convert.ToInt32(BranchId), imagePath, selectedDate, userId);

                lblMsg.Text = "Record Successfully Save";
                lblMsg.Visible = true;

                ddlemployee.SelectedIndex = 0;
                // ✅ Reset image display
                imgImage.ImageUrl = "";
                imgImage.Visible = false;
                lblimageMessage.Text = "";
                ImageViewLink.Visible = false;

                // ✅ Reset file upload session values
                Session["uploadedImageName1"] = null;
                Session["Base64String1"] = null;
                Session["uploadedImageEx1"] = null;
                Session["isImageUploaded1"] = null;

                // ✅ Reset expiry date (txtDate)
                txtDate.Text = "";

                // If you want to keep today's min date
                txtDate.Attributes["min"] = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");

                lblerror.Text = "";
                lblerror.Visible = false;
            }
            else
            {
                if (ddlemployee.SelectedIndex == 0)
                {
                    lblerror.Text = "Please Select Employee";
                    lblerror.Visible = true;
                }
                if (ddlbranch.SelectedIndex == 0)
                {
                    lblerror.Text = "Please Select Branch";
                    lblerror.Visible = true;
                }
                if (imgImage.ImageUrl == "")
                {
                    lblerror.Text = "Please Select Image or Doc";
                    lblerror.Visible = true;
                }
                if (txtDate.Text == "")
                {
                    lblerror.Text = "Please Select Expiery Date";
                    lblerror.Visible = true;
                }
            }
        }
    }
}