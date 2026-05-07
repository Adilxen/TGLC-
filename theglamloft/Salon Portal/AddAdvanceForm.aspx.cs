using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataAccessLayer;
using Microsoft.Ajax.Utilities;
using MiddleLayer;

namespace Salon_Portal
{
    public partial class AddAdvanceForm : System.Web.UI.Page
    {
        AddAdvanceFormBL aafbl = new AddAdvanceFormBL();
        private int userId;
        private string BranchId;
        Stream globalStream = null;
        string globalFileName = null;
        char PageMode;
        protected void Page_Load(object sender, EventArgs e)
        {
            PageMode = Convert.ToChar(Session["PageMode"]);
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];
                if (Session["UserBranch"].ToString() == "0")
                {
                    ddlbranch.Enabled = false;
                }
                else
                {
                    BranchId = (string)Session["UserBranch"];
                    ddlbranch.SelectedValue = Convert.ToString(BranchId);
                }
            }

            if (!Page.IsPostBack)
            {
                if (PageMode != 'U')
                {
                    GetEmployee();
                    GetBranch();
                    GetApprovalPersonName();
                }
                else
                {
                    lblheading.Text = "Advance";
                    GetBranch();
                    GetApprovalPersonName();
                    GetDataForView();
                    
                }

            }
        }

        public void GetEmployee()
        {
            grdEmp.DataSource = aafbl.GetEmployee("", "", Convert.ToInt32(BranchId));
            grdEmp.DataBind();
        }

        public void GetBranch()
        {
            try
            {
                DataTable dt = aafbl.GetBranch();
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

        public void GetApprovalPersonName()
        {
            if (BranchId != "0" && BranchId != null)
            {
                try
                {

                    DataTable dt = aafbl.GetApprovelperson(Convert.ToInt32(BranchId));
                    DataRow dr = dt.NewRow();
                    dr["Employee_Name"] = "Please Select An Option";
                    dr["Employee_Id"] = 0;
                    dt.Rows.InsertAt(dr, 0);
                    ddlApproval.DataSource = dt;
                    ddlApproval.DataTextField = "Employee_Name";
                    ddlApproval.DataValueField = "Employee_Id";
                    ddlApproval.DataBind();
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
            else
            {
                try
                {

                    DataTable dt = aafbl.GetApprovelperson(Convert.ToInt32(ddlbranch.SelectedValue));
                    DataRow dr = dt.NewRow();
                    dr["Employee_Name"] = "Please Select An Option";
                    dr["Employee_Id"] = 0;
                    dt.Rows.InsertAt(dr, 0);
                    ddlApproval.DataSource = dt;
                    ddlApproval.DataTextField = "Employee_Name";
                    ddlApproval.DataValueField = "Employee_Id";
                    ddlApproval.DataBind();
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }


        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (ddlsearchby.SelectedValue == "1")
            {
                grdEmp.DataSource = aafbl.GetEmployee(txtSearch.Text, "", Convert.ToInt32(BranchId));
                grdEmp.DataBind();
            }
            else if (ddlsearchby.SelectedValue == "2")
            {
                grdEmp.DataSource = aafbl.GetEmployee("", txtSearch.Text, Convert.ToInt32(BranchId));
                grdEmp.DataBind();
            }
            else
            {
                grdEmp.DataSource = aafbl.GetEmployee("", "", Convert.ToInt32(BranchId));
                grdEmp.DataBind();
            }
        }

        protected void btnreset1_Click(object sender, EventArgs e)
        {
            ddlsearchby.SelectedIndex = 0;
            txtSearch.Text = "";
            grdEmp.DataSource = aafbl.GetEmployee("", "", Convert.ToInt32(BranchId));
            grdEmp.DataBind();
        }



        protected void chkSelect_CheckedChanged(object sender, EventArgs e)
        {
            lblMsg.Text = string.Empty;
            lbladvamtMessage.Visible = false;
            lblerror.Text = string.Empty;
            lblBranchMessage.Visible = false;
            txtAdvanceamount.Text = string.Empty;
            CheckBox chkSelect = (CheckBox)sender;
            GridViewRow row = (GridViewRow)chkSelect.NamingContainer;
            Label lblEmployeeCode = (Label)row.FindControl("lblEmployeeCode");
            Label lblEmployeeName = (Label)row.FindControl("lblEmployeeName");

            if (chkSelect.Checked)
            {
                if (Session["UserBranch"].ToString() == "0")
                {
                    ddlbranch.SelectedValue = Convert.ToString(aafbl.Employeewisebrancid(lblEmployeeCode.Text));
                }

                if (ddlbranch.SelectedValue != "0")
                {
                    GetApprovalPersonName();
                    //DataTable dtcheck = aafbl.CheckEmployeeAdvance(lblEmployeeCode.Text, Convert.ToInt32(ddlbranch.SelectedValue));
                    //if (dtcheck != null && dtcheck.Rows.Count > 0)
                    //{
                    //    decimal availableAdvance = Convert.ToDecimal(dtcheck.Rows[0]["Available_AdvanceAmount"]);

                    //    if (availableAdvance > 0)
                    //    {
                    //        txtemployeecode.Text = lblEmployeeCode.Text;
                    //        txtEmployeeName.Text = lblEmployeeName.Text;
                    //    }
                    //    else
                    //    {
                    //        if (Convert.ToInt32(dtcheck.Rows[0]["Employee_Type"]) == 2)
                    //        {
                    //            if (availableAdvance == 0 && Convert.ToDecimal(dtcheck.Rows[0]["Commission"]) == 0 || Convert.ToInt32(dtcheck.Rows[0]["Present_Days"]) == 0)
                    //            {
                    //                lblerror.Text = "You cannot take Advance";
                    //            }
                    //            else
                    //            {
                    //                lblerror.Text = "Employee Advance limit Reached";
                    //            }
                    //        }
                    //        if (Convert.ToInt32(dtcheck.Rows[0]["Employee_Type"]) == 1)
                    //        {
                    //            if (availableAdvance <= 0 && Convert.ToInt32(dtcheck.Rows[0]["Present_Days"]) == 0)
                    //            {
                    //                lblerror.Text = "You cannot take Advance";
                    //            }
                    //            else
                    //            {
                    //                lblerror.Text = "Employee Advance limit Reached";
                    //            }
                    //        }

                    //        txtemployeecode.Text = string.Empty;
                    //        txtEmployeeName.Text = string.Empty;

                    //        foreach (GridViewRow gridViewRow in grdEmp.Rows)
                    //        {
                    //            if (gridViewRow != row)
                    //            {
                    //                CheckBox otherCheckbox = (CheckBox)gridViewRow.FindControl("chkSelect");
                    //                otherCheckbox.Checked = false;
                    //            }
                    //        }

                    //        return;
                    //    }
                    //}
                    //else
                    //{
                    //    txtemployeecode.Text = lblEmployeeCode.Text;
                    //    txtEmployeeName.Text = lblEmployeeName.Text;
                    //}

                    txtemployeecode.Text = lblEmployeeCode.Text;
                    txtEmployeeName.Text = lblEmployeeName.Text;

                }
                else
                {
                    if (ddlbranch.SelectedValue == "0")
                    {
                        lblBranchMessage.Visible = true;
                     }
                    return;
                }


                //txtemployeecode.Text = lblEmployeeCode.Text;
                //txtEmployeeName.Text = lblEmployeeName.Text;

                foreach (GridViewRow gridViewRow in grdEmp.Rows)
                {
                    if (gridViewRow != row)
                    {
                        CheckBox otherCheckbox = (CheckBox)gridViewRow.FindControl("chkSelect");
                        otherCheckbox.Checked = false;
                    }
                }
            }
            else
            {
                txtemployeecode.Text = "";
                txtEmployeeName.Text = "";
            }

            
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblerror.Text = string.Empty;
            lblemployeecodeMessage.Visible = false;
            lblEmployeeNameMessage.Visible = false;
            lblBranchMessage.Visible = false;
            lbladvamtMessage.Visible = false;
            lblapprovalMessage.Visible = false;
            lblmodeMessage.Visible = false;
            lblimageMessage.Visible = false;
            if (txtemployeecode.Text != "" && txtEmployeeName.Text != "" && txtAdvanceamount.Text != "" && txtAdvanceamount.Text != "0" && ddlApproval.SelectedValue != "0" && ddlpaymentmode.SelectedValue != "0" && imgImage != null && imgImage.ImageUrl != "")
            {

                //DataTable dt = aafbl.CheckEmployeeAdvance(txtemployeecode.Text, Convert.ToInt32(ddlbranch.SelectedValue));
                //if (dt != null && dt.Rows.Count > 0)
                //{
                //    decimal AvailableAdvance = Convert.ToDecimal(dt.Rows[0]["Available_AdvanceAmount"]);

                //    if (AvailableAdvance > 0)
                //    {
                //        if (Convert.ToDecimal(txtAdvanceamount.Text) <= AvailableAdvance)
                //        {
                //            uploadImg();
                //            string imagePath = Session["ImagePath"].ToString();
                //            int Employeeid = aafbl.GetEmployeeid(txtemployeecode.Text);
                //            aafbl.SaveAdvance(Employeeid, Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtAdvanceamount.Text), imagePath, Convert.ToInt32(ddlApproval.SelectedValue), Convert.ToInt32(ddlpaymentmode.SelectedValue), Convert.ToInt32(BranchId));
                //            Reset();
                //            lblMsg.Text = "Record Save Successfully";
                //        }
                //        else
                //        {
                //            if (AvailableAdvance == 0)
                //            {
                //                lbladvamtMessage.Visible = true;
                //                lbladvamtMessage.Text = "Advance Limit Reached";
                //            }
                //            else
                //            {
                //                lbladvamtMessage.Visible = true;
                //                lbladvamtMessage.Text = "You have Entered more Amount than Allowed";
                //            }
                //            return;
                //        }
                //    }
                //}


                uploadImg();
                string imagePath = Session["ImagePath"].ToString();
                int Employeeid = aafbl.GetEmployeeid(txtemployeecode.Text);
                aafbl.SaveAdvance(Employeeid, Convert.ToInt32(ddlbranch.SelectedValue), Convert.ToDecimal(txtAdvanceamount.Text), imagePath, Convert.ToInt32(ddlApproval.SelectedValue), Convert.ToInt32(ddlpaymentmode.SelectedValue), Convert.ToInt32(BranchId));
                Reset();
                lblMsg.Text = "Record Save Successfully";

            }
            else
            {
                if (txtemployeecode.Text == "")
                {
                    lblemployeecodeMessage.Visible = true;
                }
                if (txtEmployeeName.Text == "")
                {
                    lblEmployeeNameMessage.Visible = true;
                }
                if (ddlbranch.SelectedIndex == 0)
                {
                    lblBranchMessage.Visible = true;
                }
                if (txtAdvanceamount.Text == "")
                {
                    lbladvamtMessage.Visible = true;
                    lbladvamtMessage.Text = "Please Insert Amount"; //added due to FS - 594
                }
                if (txtAdvanceamount.Text == "0")//added due to FS - 594
                {
                    lbladvamtMessage.Visible = true;
                    lbladvamtMessage.Text = "Please Insert Valid Amount";

                }
                if (ddlApproval.SelectedValue == "0")
                {
                    lblapprovalMessage.Visible = true;
                }
                if (ddlpaymentmode.SelectedValue == "0")
                {
                    lblmodeMessage.Visible = true;
                }
                if (imgImage.ImageUrl == "")
                {
                    lblimageMessage.Visible = true;
                    lblimageMessage.Text = "Please Upload Image";
                }
                return;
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

        public void Reset()
        {
            lblemployeecodeMessage.Visible = false;
            lblEmployeeNameMessage.Visible = false;
            lblBranchMessage.Visible = false;
            lbladvamtMessage.Visible = false;
            lblapprovalMessage.Visible = false;
            lblmodeMessage.Visible = false;
            lblimageMessage.Visible = false;
            txtemployeecode.Text = "";
            txtEmployeeName.Text = "";
            txtAdvanceamount.Text = "";
            ddlApproval.SelectedIndex = 0;
            ddlpaymentmode.SelectedIndex = 0;
            lblMsg.Text = "";
            lblerror.Text = string.Empty;
            //added due to FS-595
            imgImage.ImageUrl = "";
            ImageViewLink.Visible = false;
            Session.Remove("ImagePath");
            Session.Remove("uploadedImageName1");
            Session.Remove("isImageUploaded1");
            Session.Remove("uploadedImageEx1");
            Session.Remove("Base64String1");
            Session.Remove("Advanceid");
            Session.Remove("PageMode");
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            Reset();
        }


        public void GetDataForView ()
        {
            DataTable dt = aafbl.GetDataForView(Convert.ToInt32(Session["Advanceid"].ToString()));
            txtemployeecode.Text = dt.Rows[0]["Employee_Code"].ToString();
            txtEmployeeName.Text = dt.Rows[0]["Employee_Name"].ToString();
            ddlbranch.SelectedValue = dt.Rows[0]["Branch_Id"].ToString();
            ddlApproval.SelectedValue = dt.Rows[0]["Approval_Person_Id"].ToString();
            txtAdvanceamount.Text = dt.Rows[0]["Advance_Amount"].ToString();
            ddlpaymentmode.SelectedValue = dt.Rows[0]["paymentmode"].ToString();
            txtAdvanceamount.Enabled = false;
            ddlApproval.Enabled = false;
            ddlpaymentmode.Enabled = false;
            btnSave.Enabled = false;
            btnReset.Enabled = false;
            string ImagePath = dt.Rows[0]["Approval_Image"].ToString();
            if (!string.IsNullOrEmpty(ImagePath))
            {
                if (ImagePath.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase) ||
                    ImagePath.EndsWith(".doc", StringComparison.OrdinalIgnoreCase) ||
                    ImagePath.EndsWith(".docx", StringComparison.OrdinalIgnoreCase))
                {
                    imgImage.ImageUrl = "/Documents_Server/doc.png"; // Replace with the actual path to your PDF icon image
                    ImageViewLink.Visible = true;
                    ImageViewLink.NavigateUrl = ImagePath;
                }
                else
                {
                    Session["ImagePath"] = ImagePath;
                    imgImage.ImageUrl = ImagePath;
                    ImageViewLink.Visible = true;
                    ImageViewLink.NavigateUrl = ImagePath;
                }
            }
        }

        protected void btnList_Click(object sender, EventArgs e)
        {
            Session.Remove("Advanceid"); //added due to FS-595
            Session.Remove("PageMode");
            Session.Remove("ImagePath");
            Response.Redirect("AdvanceViewForm.aspx");
        }

        protected void txtAdvanceamount_TextChanged(object sender, EventArgs e)
        {
            lbladvamtMessage.Visible = false;
            
            if (txtemployeecode.Text != "" && txtEmployeeName.Text != "" && txtAdvanceamount.Text != "" && decimal.TryParse(txtAdvanceamount.Text, out decimal num) && num >= 1 && ddlbranch.SelectedValue != "0")
            {
                //DataTable dt = aafbl.CheckEmployeeAdvance(txtemployeecode.Text, Convert.ToInt32(ddlbranch.SelectedValue));
                //if (dt != null && dt.Rows.Count > 0)
                //{
                //    decimal AvailableAdvance = Convert.ToDecimal(dt.Rows[0]["Available_AdvanceAmount"]);
                  
                //    if (AvailableAdvance >  0)
                //    {   
                //        if (Convert.ToDecimal(txtAdvanceamount.Text) <= AvailableAdvance)
                //        {
                            
                //        }
                //        else
                //        {
                //            if (AvailableAdvance == 0)
                //            {
                //                lbladvamtMessage.Visible = true;
                //                lbladvamtMessage.Text = "Advance Limit Reached";
                //            }
                //            else
                //            {
                //                lbladvamtMessage.Visible = true;
                //                lbladvamtMessage.Text = "You have Entered more Amount than Allowed";
                //            }
                //            return;
                //        }
                //    }
                //}
            }
            else
            {
                if (txtemployeecode.Text == "")
                {
                    lblemployeecodeMessage.Visible = true;
                }
                if (txtEmployeeName.Text == "")
                {
                    lblEmployeeNameMessage.Visible = true;
                }
                if (ddlbranch.SelectedIndex == 0)
                {
                    lblBranchMessage.Visible = true;
                }
                if (txtAdvanceamount.Text == "")
                {
                    lbladvamtMessage.Visible = true;
                    lbladvamtMessage.Text = "Please Insert Amount"; //added due to FS - 594
                }
                if (txtAdvanceamount.Text == "0")//added due to FS - 594
                {
                    lbladvamtMessage.Visible = true;
                    lbladvamtMessage.Text = "Please Insert Valid Amount";
                }
                return;
            }
        }
    }
}