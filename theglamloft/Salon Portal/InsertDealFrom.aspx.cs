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
    public partial class InserDealFrom : System.Web.UI.Page
    {
        DealInsertBL dealinsertbl = new DealInsertBL();
        int typeid;
        private int userId;
        char PageMode;
        DataTable service;
        Stream globalStream = null;
        string globalFileName = null;
        protected void Page_Load(object sender, EventArgs e)
        {
            PageMode = Convert.ToChar(Session["PageMode"]);
            if (Session["User_Id"] != null)
            {
                userId = (int)Session["User_Id"];
            }

            if (!IsPostBack)
            {
                if (PageMode != 'U')
                {
                    GetDeal();
                    GetService();
                    Session.Remove("Service");
                    GetDealCat();
                }
                else
                {
                    lblheading.Text = "Edit Deal";
                    GetDealEdit();
                    GetDealServiceEdit();
                    GetService();
                    GetDealCat();
                }
;
            }

        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblDealMessage.Visible = false;
            lblDealPriceMessage.Visible = false;
            lblcatMessage.Visible = false;
            if (PageMode != 'U')
            {
                if (txtDeal.Text != "" && txtDealPrice.Text != "")
                {
                    DataTable dt = dealinsertbl.CheckDuplicateonAdd(txtDeal.Text);
                    if (dt.Rows.Count > 0)
                    {
                        lblDealMessage.Visible = true;
                        lblDealMessage.Text = "Deal Name Already Exist";
                        return;
                    }
                    else
                    {

                        if (chktype.Checked)
                        {
                            typeid = 1;
                        }
                        else
                        {
                            typeid = 2;
                        }
                        uploadImg();
                        string imagePath = Session["ImagePath"].ToString();
                        dealinsertbl.SaveDeal(txtDeal.Text, decimal.Parse(txtDealPrice.Text), typeid, Convert.ToInt32(drpCat.SelectedValue), userId,imagePath);
                        Reset();
                        lblmsg.Text = "Deal Register Successfully";
                        GetDeal();
                        GetService();
                    }
                }
                else
                {
                    if (txtDeal.Text == "")
                    {
                        lblDealMessage.Visible = true;
                        lblDealMessage.Text = "Please Insert Deal Name";
                    }
                    if (txtDealPrice.Text == "")
                    {
                        lblDealPriceMessage.Visible = true;
                        lblDealPriceMessage.Text = "Please Insert Deal Price";
                    }
                    if (drpCat.SelectedValue == "0")
                    {
                        lblcatMessage.Visible = true;
                        lblcatMessage.Text = "Please Select Deal Category";
                    }
                    return;
                }
            }
            else
            {
                DataTable dt = dealinsertbl.CheckDuplicateonAdd(txtDeal.Text);
                if (dt.Rows.Count > 0)
                {
                    DataTable dt1 = dealinsertbl.CheckDuplicateonedit(Convert.ToInt32(Session["serviceid"]));
                    if (txtDeal.Text == dt1.Rows[0]["Deal_Name"].ToString())
                    {
                        dealinsertbl.UpdateDeal(txtDeal.Text, decimal.Parse(txtDealPrice.Text), userId, Convert.ToInt32(Session["serviceid"]));
                        Reset();
                        lblmsg.Text = "Deal Updated Successfully";
                        GetDeal();
                        GetService();
                        Session.Remove("PageMode");
                        Session.Remove("service");
                    }
                    else
                    {
                        lblDealMessage.Visible = true;
                        lblDealMessage.Text = "Deal Name Already Exist";
                        return;
                    }
                }
                else
                {
                    dealinsertbl.UpdateDeal(txtDeal.Text, decimal.Parse(txtDealPrice.Text), userId, Convert.ToInt32(Session["serviceid"]));
                    Reset();
                    lblmsg.Text = "Deal Updated Successfully";
                    GetDeal();
                    GetService();
                    Session.Remove("PageMode");
                    Session.Remove("service");
                }
            }
        }

        public void Reset()
        {
            txtDeal.Text = string.Empty;
            txtDealPrice.Text = string.Empty;
            drpCat.SelectedValue = "0";
            lblDealMessage.Visible = false;
            lblDealPriceMessage.Visible = false;
            chktype.Checked = false;
            lblmsg.Text = string.Empty;
            Session.Remove("servicefromdb");
            imgImage.ImageUrl = "";
            ImageViewLink.Visible = false;
            PageMode = ' ';
            if (PageMode != 'U')
            {
                lblheading.Text = "Add Deal";
            }
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Reset();
        }

        protected void btnList_Click(object sender, EventArgs e)
        {
            Response.Redirect("DealsViewForm.aspx");
            Session.Remove("Service");
            Session.Remove("PageMode");
            Session.Remove("servicefromdb");
        }

        public void GetDeal()
        {
            DataTable dt = dealinsertbl.GetDeal();
            DataRow dr = dt.NewRow();
            dr["Deal_Name"] = "Please Select Deal";
            dr["Deal_Id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            drpDeal.DataSource = dt;
            drpDeal.DataTextField = "Deal_Name";
            drpDeal.DataValueField = "Deal_Id";
            drpDeal.DataBind();
        }

        public void GetService()
        {
            DataTable dt = dealinsertbl.GetService();
            DataRow dr = dt.NewRow();
            dr["Service_Name"] = "Please Select Service";
            dr["Service_Id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            drpService.DataSource = dt;
            drpService.DataTextField = "Service_Name";
            drpService.DataValueField = "Service_Id";
            drpService.DataBind();
        }

        DataTable GetTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("Deal_Id");
            table.Columns.Add("Service_Id");
            table.Columns.Add("Deal_Name");
            table.Columns.Add("Service_Name");
            table.Columns.Add("No_of_Times");
            table.Columns.Add("IsNew");
            return table;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            lblDealDropMessage.Text = string.Empty;
            lblServiceMessage.Text = string.Empty;
            lblNumMessage.Text = string.Empty;
            if (drpDeal.SelectedValue == "0" || drpService.SelectedValue == "0" || txtNum.Text == "" || int.TryParse(txtNum.Text, out int num) && num < 1)
            {
                if (drpDeal.SelectedValue == "0")
                {
                    lblDealDropMessage.Visible = true;
                    lblDealDropMessage.Text = "Please Select Deal";
                }
                if (drpService.SelectedValue == "0")
                {
                    lblServiceMessage.Visible = true;
                    lblServiceMessage.Text = "Please Select Service";
                }
                if (txtNum.Text == "")
                {
                    lblNumMessage.Visible = true;
                    lblNumMessage.Text = "Please Insert Service No of Times";
                }
                if (int.TryParse(txtNum.Text, out int num1) && num1 < 1)
                {
                    lblNumMessage.Visible = true;
                    lblNumMessage.Text = "Please Insert Valid No of Times";
                }
                return;
            }
            else
            {
                if (Session["service"] == null)
                {
                    service = GetTable();
                }
                else
                {
                    lblAddMessage.Visible = false;
                    service = (DataTable)Session["service"];
                    if (service.Rows.Count > 0)
                    {
                        for (int i = 0; i < service.Rows.Count; i++)
                        {
                            int serviceid = Convert.ToInt32(service.Rows[i]["Service_id"].ToString());
                            if (serviceid == Convert.ToInt32(drpService.SelectedValue))
                            {
                                lblAddMessage.Visible = true;
                                lblAddMessage.Text = "Service Already Exist";
                                return;
                            }
                        }
                    }
                }
                service.Rows.Add(drpDeal.SelectedValue, drpService.SelectedValue, drpDeal.SelectedItem, drpService.SelectedItem, txtNum.Text, 1);
                grdService.DataSource = service;
                grdService.DataBind();
                Session["service"] = service;
                drpService.SelectedIndex = 0;
                if (Session["DealType"] != null)
                {
                    if (Session["DealType"].ToString() != "1")
                    {
                        txtNum.Text = string.Empty;
                    }
                }
                else
                {
                    txtNum.Text = string.Empty;
                }
            }
        }

        protected void btnSaveSer_Click(object sender, EventArgs e)
        {
            if (PageMode != 'U')
            {
                if (grdService.Rows.Count > 0)
                {
                    DataTable finaltable = new DataTable();
                    finaltable = (DataTable)Session["service"];
                    DataView dvfinaltable = new DataView(finaltable);
                    dvfinaltable.RowFilter = "IsNew = 1";
                    finaltable = dvfinaltable.ToTable();
                    if (finaltable.Rows.Count > 0)
                    {
                        for (int i = 0; i < finaltable.Rows.Count; i++)
                        {
                            DataTable dt = dealinsertbl.CheckDataForUpdate(Convert.ToInt32(drpDeal.SelectedValue), Convert.ToInt32(finaltable.Rows[i]["service_id"].ToString()));
                            if (dt.Rows.Count > 0)
                            {
                                dealinsertbl.UpdateDealService(finaltable, userId);
                            }
                            else
                            {
                                dealinsertbl.SaveDealService(finaltable, userId);
                            }
                        }
                    }
                    //dealinsertbl.SaveDealService(finaltable, userId);
                    lblSaveSerMessage.Visible = true; 
                    lblSaveSerMessage.Text = "Record Save Successfully";
                    Reset();
                    dealinsertbl.DeleteDealService((DataTable)Session["service"], userId);
                    Session.Remove("service");
                    Session.Remove("DealType");
                }
            }
            else
            {
                DataTable finaltable1 = new DataTable();
                finaltable1 = (DataTable)Session["service"];
                DataView dvfinaltable1 = new DataView(finaltable1);
                dvfinaltable1.RowFilter = "IsNew = 1";
                finaltable1 = dvfinaltable1.ToTable();
                if (finaltable1.Rows.Count > 0)
                {
                    for (int i = 0; i < finaltable1.Rows.Count; i++)
                    {
                        DataTable dt = dealinsertbl.CheckDataForUpdate(Convert.ToInt32(Session["serviceid"].ToString()), Convert.ToInt32(finaltable1.Rows[i]["Service_Id"].ToString()));
                        if (dt.Rows.Count > 0)
                        {
                            dealinsertbl.UpdateDealService(finaltable1, userId);
                        }
                        else
                        {
                            dealinsertbl.SaveDealService(finaltable1, userId);
                        }
                    }
                } 
                lblSaveSerMessage.Visible = true;
                lblSaveSerMessage.Text = "Record Save Successfully";
                Reset();
                dealinsertbl.DeleteDealService((DataTable)Session["service"], userId);
                Session.Remove("service");
                Session.Remove("DealType");
            }

        }

        public void GetDealEdit()
        {
            DataTable dt = dealinsertbl.GetDealEdit(Convert.ToInt32(Session["serviceid"]));
            int typeid = Convert.ToInt32(dt.Rows[0]["Deal_Type"].ToString());
            txtDeal.Text = dt.Rows[0]["Deal_Name"].ToString();
            txtDealPrice.Text = dt.Rows[0]["Deal_Price"].ToString();
            drpCat.SelectedValue = dt.Rows[0]["Deal_Cat_Id"].ToString();
            if (typeid == 1)
            {
                chktype.Checked = true;
            }
            else
            {
                chktype.Checked = false;
                txtNum.ReadOnly = true;
                txtNum.Text = "1";
                Session["DealType"] = "1";
            }
        }

        public void GetDealServiceEdit()
        {
            GetDeal();
            drpDeal.Enabled = false;
            DataTable dt = dealinsertbl.GetDealServiceEdit(Convert.ToInt32(Session["serviceid"]));
            if (dt.Rows.Count > 0)
            {
                drpDeal.SelectedValue = dt.Rows[0]["Deal_Id"].ToString();
                grdService.DataSource = Session["servicefromdb"] = dt;
                grdService.DataBind();
                Session["service"] = Session["servicefromdb"];
            }
            else
            {
                drpDeal.SelectedValue = Session["serviceid"].ToString();
            }
        }

        protected void grdService_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int index = Convert.ToInt32(e.RowIndex);
            DataTable dt = (DataTable)Session["service"];
            dt.Rows[index].Delete();
            dt.AcceptChanges(); // commit the deletion to the DataTable
            grdService.DataSource = dt;
            Session["service"] = dt;
            grdService.DataBind();
        }

        protected void btnAddmaster_Click(object sender, EventArgs e)
        {
            masterpage.Visible = true;

            //added this line to hide Add Button after click on Add button.
            btnAddmaster.Visible = false;
        }

        protected void btnClear2_Click(object sender, EventArgs e)
        {
            drpDeal.Enabled = true;
            drpDeal.SelectedIndex = 0;
            drpService.SelectedIndex = 0;
            txtNum.Text = string.Empty;
            lblDealDropMessage.Visible = false;
            lblServiceMessage.Visible = false;
            lblNumMessage.Visible = false;
            lblAddMessage.Text = string.Empty;
            grdService.DataSource = null;
            grdService.DataBind();
            lblSaveSerMessage.Text = string.Empty;
            Session.Remove("service");
            Session.Remove("PageMode");
            Session.Remove("DealType");
            Response.Redirect("~/InsertDealFrom.aspx");
            PageMode = ' ';
            if (PageMode != 'U')
            {
                lblheading.Text = "Add Deal";
            }
        }

        protected void drpDeal_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session.Remove("DealType");
            grdService.DataSource = null;
            grdService.DataBind();
            int DealId = Convert.ToInt32(drpDeal.SelectedValue);
            DataTable dt = dealinsertbl.GetDealEdit(DealId);
            if (dt.Rows.Count > 0)
            {
                DataTable dt1 = dealinsertbl.GetDealServiceEdit(DealId);
                grdService.DataSource = Session["service"] = dt1;
                grdService.DataBind();
                int typeid = Convert.ToInt32(dt.Rows[0]["Deal_Type"].ToString());
                if (typeid == 1)
                {
                    txtNum.ReadOnly = false;
                    txtNum.Text = string.Empty;
                }
                else
                {
                    Session["DealType"] = "1";
                    txtNum.ReadOnly = true;
                    txtNum.Text = "1";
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
        public void GetDealCat()
        {
            DataTable dt = dealinsertbl.GetDealCategory();
            DataRow dr = dt.NewRow();
            dr["Deal_Category_Name"] = "Please Select";
            dr["Id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            drpCat.DataSource = dt;
            drpCat.DataTextField = "Deal_Category_Name";
            drpCat.DataValueField = "Id";
            drpCat.DataBind();
        }

    }
}