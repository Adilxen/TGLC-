using MiddleLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ClosedXML.Excel;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class AddProductForm : System.Web.UI.Page
    {
        ProductInsertBL insertproduct = new ProductInsertBL();
        ProductApprovalBAL proapprovebl = new ProductApprovalBAL();
        private int userId;
        private int ProdId;
        private string key = "AA";
        private string MasterCode = "001";
        //private string PageMode = "A";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                //GetProductCode();
                GetBrands();
                GetCategories();
                GetUnit();
                GetProCode();


            }
            if (Session["User_Id"] != null)
            {
                userId = (int)Session["User_Id"];
            }
            if (!IsPostBack)
            {
                if (Session["ProdId"] != null && !string.IsNullOrEmpty(Session["ProdId"].ToString()))
                {
                    lblheading.Text = "Edit Product";
                    ProdId = Convert.ToInt32(Session["ProdId"]);
                    ViewState["ProdId"] = ProdId;
                    FillProductForm();
                    //PageMode = "U";
                }
            }
            else
            {
                // If this is a postback, get the Prodloyee ID from ViewState
                ProdId = Convert.ToInt32(ViewState["ProdId"]);
            }
        }
        //public void GetProductCode()
        //{
        //    string currentCode = insertproduct.GetProductCode();
        //    int currentcodeno = int.Parse(currentCode) + 1;
        //    string newproductcode = currentcodeno.ToString("0000");
        //    txtPrdCode.Text = newproductcode;
        //}
        public void GetBrands()
        {
            try
            {
                DataTable dt = insertproduct.GetBrands();
                // Create a new row for the "Please select" option
                DataRow dr = dt.NewRow();
                dr["Brand_Name"] = "Please Select An Option";
                dr["Brand_Id"] = 0;
                // Insert the new row at the top of the DataTable
                dt.Rows.InsertAt(dr, 0);
                ddlbrand.DataSource = dt;
                ddlbrand.DataTextField = "Brand_Name";
                ddlbrand.DataValueField = "Brand_Id";
                ddlbrand.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void GetCategories()
        {
            try
            {
                DataTable dt = insertproduct.GetCategories();
                // Create a new row for the "Please select" option
                DataRow dr = dt.NewRow();
                dr["Category_Name"] = "Please Select An Option";
                dr["Category_Id"] = 0;
                // Insert the new row at the top of the DataTable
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
        public void FillProductForm()
        {
            DataTable dt = new DataTable();
            dt = insertproduct.FilterProduct(ProdId);
            string newproductcode;
            try
            {
                string prodImdPath = "";
                // Loop through the rows of the DataTable
                foreach (DataRow row in dt.Rows)
                {
                    newproductcode = row["Product_Code"].ToString();
                    txtPrdCode.Text = newproductcode;
                    txtautoname.Text = row["Product_Name"].ToString();
                    txtProdName.Text = row["Prod_Name"].ToString();
                    txtProdDesc.Text = row["Product_Description"].ToString();
                    ddlbrand.SelectedValue = row["Brand"].ToString();
                    txtweight.Text = row["Weight"].ToString();
                    ddlUnit.SelectedValue = row["Unit"].ToString();
                    ddlcategory.SelectedValue = row["Category"].ToString();
                    txtUPrice.Text = row["Unit_Price"].ToString();
                    txtCompanyPrice.Text = row["Company_Price"].ToString();
                    txtMinPrice.Text = row["Min_Price"].ToString();
                    txtMaxPrice.Text = row["Max_Price"].ToString();
                    txtNoofTimes.Text = row["No_of_Times"].ToString();
                    txtbarcode.Text = row["Barcode"].ToString();
                    // Set the value of the FileUpload control with the Product_Image value
                    prodImdPath = row["Product_Image"].ToString();
                }
                if (!string.IsNullOrEmpty(prodImdPath))
                {
                    FUImage.Attributes["value"] = prodImdPath;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void btnList_Click(object sender, EventArgs e)
        {
            Session["ProdId"] = "";
            ViewState["ProdId"] = "";
            Response.Redirect("ProductViewForm.aspx");
        }


        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblBrandErr.Text = string.Empty;
            lblCatErr.Text = string.Empty;
            lbltimeserr.Text = string.Empty;
            lbl1.Text = string.Empty;
            lblprodnameerr.Text = string.Empty;
            lblproddescerr.Text = string.Empty;
            lbltimeserr.Text = string.Empty;
            lblupriceerr.Text = string.Empty;
            lblcpriceerr.Text = string.Empty;
            lblminpriceerr.Text = string.Empty;
            lblmaxpriceerr.Text = string.Empty;
            lblimageerr.Text = string.Empty;
            lblmsg.Visible = false;
            lblwerighterror.Text = string.Empty;
            lbluniterror.Text = string.Empty;
            if (Page.IsValid)
            {
                if (txtPrdCode.Text != "" && txtProdName.Text != "" && txtProdDesc.Text != "" && txtNoofTimes.Text != "" && txtUPrice.Text != "" && txtCompanyPrice.Text != "" && txtMinPrice.Text != "" && txtMaxPrice.Text != "" && ddlbrand.SelectedValue != "0" && ddlcategory.SelectedValue != "0" && txtNoofTimes.Text != "0" && txtweight.Text != "" && ddlUnit.SelectedValue != "0")
                {
                    if (Session["PageMode"].ToString() == "A")
                    {
                        string productName = txtProdName.Text.Trim();
                        DataTable dt = insertproduct.FilterProductName(0, "", productName);
                        string productCode = txtPrdCode.Text.Trim();
                        //DataTable dt1 = insertproduct.FilterProductName(0, productCode, "");
                        decimal unitPrice = decimal.Parse(txtUPrice.Text);
                        decimal minPrice = decimal.Parse(txtMinPrice.Text);
                        decimal maxPrice = decimal.Parse(txtMaxPrice.Text);
                        decimal companyPrice = decimal.Parse(txtCompanyPrice.Text);
                        if (dt.Rows.Count > 0 /*|| dt1.Rows.Count > 0 */|| unitPrice <= minPrice || unitPrice >= maxPrice || companyPrice < unitPrice || minPrice >= maxPrice)
                        {
                            if (dt.Rows.Count > 0)
                            {
                                lblprodnameerr.Text = "Product Name Already Exist";
                            }

                            //if (dt1.Rows.Count > 0)
                            //{
                            //    lbl1.Text = "Product Code Already Exist";
                            //}

                            if (unitPrice <= minPrice)
                            {
                                lblupriceerr.Text = "Actual Price must be greater than Min Price and less than Max Price";
                            }

                            if (unitPrice >= maxPrice)
                            {
                                lblupriceerr.Text = "Actual Price must be greater than Min Price and less than Max Price";
                            }
                            if (companyPrice < unitPrice)
                            {
                                lblcpriceerr.Text = "Company Price should be greater than Actual Price";
                            }
                            if (minPrice >= maxPrice)
                            {
                                lblmaxpriceerr.Text = "Max Price should be greater than Min Price";
                            }
                            return;
                        }

                        DataTable dtcheckbarcode = insertproduct.CheckBarcode(txtbarcode.Text);
                        if (dtcheckbarcode.Rows.Count > 0)
                        {
                            lblbarcodeerr.Text = "Barcode Already Exist";
                            return;
                        }

                        if (FUImage.HasFile)
                        {
                            string fileExtension = Path.GetExtension(FUImage.FileName).ToLower();
                            string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".img" };

                            if (!allowedExtensions.Contains(fileExtension))
                            {
                                lblimageerr.Text = "Please Select a Valid Image File";
                                return;

                            }
                            else if (FUImage.PostedFile.ContentLength > 5 * 1024 * 1024) // Check file size in bytes (5 MB)
                            {
                                lblimageerr.Text = "The selected image file size exceeds the limit of 5 MB.";
                                return;

                            }

                        }
                    }
                    else if (Session["PageMode"].ToString() == "U")
                    {

                        decimal companyPrice = decimal.Parse(txtCompanyPrice.Text);
                        decimal unitPrice = decimal.Parse(txtUPrice.Text);

                        decimal minPrice = decimal.Parse(txtMinPrice.Text);
                        decimal maxPrice = decimal.Parse(txtMaxPrice.Text);

                        string productCode = txtPrdCode.Text.Trim();
                        int Product_Id = ProdId;
                        DataTable dt = insertproduct.FilterProductName(Product_Id, "", "");
                        if (dt.AsEnumerable().Any(row => row.Field<string>("Product_Code") == productCode))
                        {
                            if (companyPrice < unitPrice || minPrice >= maxPrice || maxPrice <= minPrice)
                            {
                                if (companyPrice < unitPrice)
                                {
                                    lblcpriceerr.Text = "Company Price should be greater than Actual Price";
                                }
                                if (minPrice >= maxPrice)
                                {
                                    lblminpriceerr.Text = "Min Price should be less than Max Price";
                                }
                                if (maxPrice <= minPrice)
                                {
                                    lblmaxpriceerr.Text = "Max Price should be greater than Min Price";
                                }
                                return;
                            }
                        }
                        else
                        {
                            DataTable dt1 = insertproduct.FilterProductName(0, productCode, "");
                            if (dt1.Rows.Count > 0)
                            {
                                lbl1.Text = "Product Code Already Exist";
                                return;

                            }
                        }


                        string productName = txtProdName.Text.Trim();
                        int Product_Id1 = ProdId;
                        DataTable dt2 = insertproduct.FilterProductName(Product_Id1, "", "");
                        if (dt.AsEnumerable().Any(row => row.Field<string>("Product_Name") == productName))
                        {
                            if (companyPrice < unitPrice || minPrice >= maxPrice || maxPrice <= minPrice)
                            {
                                if (companyPrice < unitPrice)
                                {
                                    lblcpriceerr.Text = "Company Price should be greater than Actual Price";
                                }
                                if (minPrice >= maxPrice)
                                {
                                    lblminpriceerr.Text = "Min Price should be less than Max Price";
                                }
                                if (maxPrice <= minPrice)
                                {
                                    lblmaxpriceerr.Text = "Max Price should be greater than Min Price";
                                }
                                return;
                            }
                        }
                        else
                        {
                            DataTable dt1 = insertproduct.FilterProductName(0, "", productName);
                            if (dt1.Rows.Count > 0)
                            {
                                lblprodnameerr.Text = "Product Name Already Exist";
                                return;
                            }
                        }

                        if (FUImage.HasFile)
                        {
                            string fileExtension = Path.GetExtension(FUImage.FileName).ToLower();
                            string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".img" };

                            if (!allowedExtensions.Contains(fileExtension))
                            {
                                lblimageerr.Text = "Please Select a Valid Image File";
                                return;

                            }
                            else if (FUImage.PostedFile.ContentLength > 5 * 1024 * 1024) // Check file size in bytes (5 MB)
                            {
                                lblimageerr.Text = "The selected image file size exceeds the limit of 5 MB.";
                                return;

                            }

                        }
                    }
                    try
                    {
                        if (Session["PageMode"].ToString() == "A")
                        {
                            if (ddlbrand.SelectedValue != "0" && ddlcategory.SelectedValue != "0")
                            {
                                InsertProduct();
                                lblmsg.Visible = true;
                                lblmsg.Text = "Product Register Successfully";
                                ResetForm();


                                DataTable emailTable = insertproduct.GetAllEmails();

                                List<string> emailList = new List<string>();

                                foreach (DataRow row in emailTable.Rows)
                                {
                                    emailList.Add(row["Email"].ToString());
                                }

                                DataTable dt = proapprovebl.AdminGetProductsForApproval();
                                DataTable firstSixCols = dt.DefaultView.ToTable(false, dt.Columns.Cast<DataColumn>().Take(6).Select(c => c.ColumnName).ToArray());
                                try
                                {
                                    using (var client = new SmtpClient("smtp.gmail.com", 587))
                                    {
                                        client.Credentials = new NetworkCredential("noreply@50shadesforu.com", "jumz zzow fdqh eibz");
                                        client.EnableSsl = true;

                                        var mail = new MailMessage
                                        {
                                            From = new MailAddress("noreply@50shadesforu.com"),
                                            Subject = "Products For Approval",
                                            Body = "Kindly Find Attached File For Products Approval"
                                        };

                                        foreach (var email in emailList)
                                        {
                                            mail.To.Add(email); // You can use Bcc if you want to hide
                                        }

                                        using (var workbook = new XLWorkbook())
                                        {
                                            workbook.Worksheets.Add(firstSixCols, "Products");
                                            using (var ms = new MemoryStream())
                                            {
                                                workbook.SaveAs(ms);
                                                ms.Seek(0, SeekOrigin.Begin);

                                                Attachment attachment = new Attachment(ms, "ProductApproval.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                                                mail.Attachments.Add(attachment);

                                                client.Send(mail);
                                            }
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
                                lblmsg.Text = "Please Fill All Fields";
                            }

                            GetProCode();
                        }
                        else if (Session["PageMode"].ToString() == "U")
                        {
                            if (ddlbrand.SelectedValue != "0" && ddlcategory.SelectedValue != "0")
                            {
                                UpdateProduct();
                                lblmsg.Visible = true;
                                lblmsg.Text = "Product Updated Successfully";
                                ResetForm();

                                DataTable emailTable = insertproduct.GetAllEmails();

                                List<string> emailList = new List<string>();

                                foreach (DataRow row in emailTable.Rows)
                                {
                                    emailList.Add(row["Email"].ToString());
                                }

                                DataTable dt = proapprovebl.AdminGetProductsForApproval();
                                DataTable firstSixCols = dt.DefaultView.ToTable(false, dt.Columns.Cast<DataColumn>().Take(6).Select(c => c.ColumnName).ToArray());
                                try
                                {
                                    using (var client = new SmtpClient("smtp.gmail.com", 587))
                                    {
                                        client.Credentials = new NetworkCredential("noreply@50shadesforu.com", "jumz zzow fdqh eibz");
                                        client.EnableSsl = true;

                                        var mail = new MailMessage
                                        {
                                            From = new MailAddress("noreply@50shadesforu.com"),
                                            Subject = "Products For Approval",
                                            Body = "Kindly Find Attached File For Products Approval"
                                        };

                                        foreach (var email in emailList)
                                        {
                                            mail.To.Add(email); // You can use Bcc if you want to hide
                                        }

                                        using (var workbook = new XLWorkbook())
                                        {
                                            workbook.Worksheets.Add(firstSixCols, "Products");
                                            using (var ms = new MemoryStream())
                                            {
                                                workbook.SaveAs(ms);
                                                ms.Seek(0, SeekOrigin.Begin);

                                                Attachment attachment = new Attachment(ms, "ProductApproval.xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                                                mail.Attachments.Add(attachment);

                                                client.Send(mail);
                                            }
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
                                if (!ddlbrand.SelectedValue.Equals("0") || !ddlcategory.SelectedValue.Equals("0"))
                                {
                                    lblBrandErr.Text = "Please Select Brand";
                                    lblCatErr.Text = "Please Select Category";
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

                else
                {
                    if (txtPrdCode.Text == "")
                    {
                        lbl1.Text = "Please Enter Code";
                    }
                    if (txtProdName.Text == "")
                    {
                        lblprodnameerr.Text = "Please Enter Name";
                    }
                    if (txtProdDesc.Text == "")
                    {
                        lblproddescerr.Text = "Please Enter Description";
                    }
                    if (txtNoofTimes.Text == "")
                    {
                        lbltimeserr.Text = "Please Enter Valid No of Times";
                    }
                    if (txtUPrice.Text == "")
                    {
                        lblupriceerr.Text = "Please Enter Actual Price";
                    }
                    if (txtCompanyPrice.Text == "")
                    {
                        lblcpriceerr.Text = "Please Enter Company Price";
                    }
                    if (txtMinPrice.Text == "")
                    {
                        lblminpriceerr.Text = "Please Enter Product Minimum Price";
                    }
                    if (txtMaxPrice.Text == "")
                    {
                        lblmaxpriceerr.Text = "Please Enter Product Maximum Price";
                    }
                    if (ddlbrand.SelectedValue == "0")
                    {
                        lblBrandErr.Text = "Please Select a Brand";
                    }
                    if (ddlcategory.SelectedValue == "0")
                    {
                        lblCatErr.Text = "Please Select a Category";
                    }
                    if (txtNoofTimes.Text == "0")
                    {
                        lbltimeserr.Text = "Please Enter Valid No of Times";
                    }
                    if (txtweight.Text == "")
                    {
                        lblwerighterror.Text = "Please Enter Product Weight";
                    }
                    if (ddlUnit.SelectedValue == "0")
                    {
                        lbluniterror.Text = "Please Select Product Unit";
                    }
                    return;
                }
            }
        }
        public void InsertProduct()
        {
            DataTable dt = insertproduct.CheckControlAccount();
            if (dt.Rows.Count > 0)
            {


                decimal UnitPrice, CompanyPrice, MinPrice, MaxPrice;

                //string ProdCode = txtPrdCode.Text.Trim();
                int ProdBrand = Convert.ToInt32(ddlbrand.SelectedValue);
                string Weight = txtweight.Text;
                int Unit = Convert.ToInt32(ddlUnit.SelectedValue);
                int ProdCat = Convert.ToInt32(ddlcategory.SelectedValue);
                UnitPrice = decimal.Parse(txtUPrice.Text);
                CompanyPrice = decimal.Parse(txtCompanyPrice.Text);
                MinPrice = decimal.Parse(txtMinPrice.Text);
                MaxPrice = decimal.Parse(txtMaxPrice.Text);
                int NoofTimes = Convert.ToInt32(txtNoofTimes.Text);
                string Barcode = txtbarcode.Text;

                string ProdName = txtautoname.Text.Trim();
                string proname = txtProdName.Text.Trim();
                string ProdDesc = txtProdDesc.Text.Trim();
                // Get the filename and extension of the uploaded image
                string fileName = Path.GetFileName(FUImage.FileName);
                string extension = Path.GetExtension(fileName);
                // Generate a unique filename for the image using a combination of GUID and extension
                string uniqueFileName = Guid.NewGuid().ToString() + extension;
                // Determine the root path of the application

                // Specify the folder name based on the environment
                string folderName = "/Images_Server/";
                // Set the path where you want to save the image on the server
                string imagePath = Path.Combine(folderName, uniqueFileName);
                string rootPath = Server.MapPath(folderName + uniqueFileName);
                try
                {
                    string AccNo = insertproduct.GetLastAccountNo();
                    int AccountNo = int.Parse(AccNo) + 1;
                    string NewAccountNo = AccountNo.ToString("D4");
                    if (FUImage.HasFile)
                    {
                        FUImage.SaveAs(rootPath);
                    }
                    if (!FUImage.HasFile)
                    {
                        imagePath = "";
                    }
                    string NewProductAccountNo = key + MasterCode + dt.Rows[0]["Control_Account_Code"].ToString() + NewAccountNo.ToString();
                    insertproduct.InsertProduct(/*ProdCode,*/ ProdName, proname, ProdDesc, ProdBrand, Weight, Unit, ProdCat, UnitPrice, CompanyPrice, MinPrice, MaxPrice, imagePath, userId, NewProductAccountNo.ToString(), NoofTimes, Barcode);
                    lblmsg.Text = "Product Register Successfully";
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
            else
            {
                lblmsg.Text = "Control Account Inventory Does not Exist";
                return;
            }
        }
        public void UpdateProduct()
        {
            DateTime serverTime = DateTime.Now;
            DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
            decimal UnitPrice, CompanyPrice, MinPrice, MaxPrice;
            string ProdCode = txtPrdCode.Text.Trim();
            int ProdBrand = Convert.ToInt32(ddlbrand.SelectedValue);
            string weight = txtweight.Text;
            int unit = Convert.ToInt32(ddlUnit.SelectedIndex);
            int ProdCat = Convert.ToInt32(ddlcategory.SelectedValue);
            UnitPrice = decimal.Parse(txtUPrice.Text);
            CompanyPrice = decimal.Parse(txtCompanyPrice.Text);
            MinPrice = decimal.Parse(txtMinPrice.Text);
            MaxPrice = decimal.Parse(txtMaxPrice.Text);
            DateTime ModifyTime = userTime.Date;
            int NoofTimes = Convert.ToInt32(txtNoofTimes.Text);
            string Barcode = txtbarcode.Text.Trim();

            string ProdName = txtautoname.Text.Trim();
            string proname = txtProdName.Text.Trim();
            string ProdDesc = txtProdDesc.Text.Trim();
            string fileName = Path.GetFileName(FUImage.FileName);
            string extension = Path.GetExtension(fileName);
            string uniqueFileName = Guid.NewGuid().ToString() + extension;
            string folderName = "/Images_Server/";
            string imagePath = Path.Combine(folderName, uniqueFileName);
            string rootPath = Server.MapPath(folderName + uniqueFileName);
            try
            {
                if (FUImage.HasFile)
                {
                    FUImage.SaveAs(rootPath);
                }
                if (!FUImage.HasFile)
                {
                    imagePath = "";
                }
                int Prod_Id = ProdId;
                insertproduct.UpdateProduct(Prod_Id, ProdCode, ProdName, proname, ProdDesc, ProdBrand, weight, unit, ProdCat, UnitPrice, CompanyPrice, MinPrice, MaxPrice, imagePath, userId, ModifyTime, NoofTimes, Barcode);
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtProdName.Text = "";
            txtProdDesc.Text = "";
            ddlbrand.SelectedValue = "0";
            ddlcategory.SelectedValue = "0";
            txtUPrice.Text = "";
            txtCompanyPrice.Text = "";
            txtMinPrice.Text = "";
            txtMaxPrice.Text = "";
            txtNoofTimes.Text = string.Empty;
            txtbarcode.Text = string.Empty;
            lblmsg.Visible = false;
            if ((string)Session["PageMode"] != "U")
            {
                lblheading.Text = "Add Product";
            }
            lblBrandErr.Text = string.Empty;
            lblCatErr.Text = string.Empty;
            lbltimeserr.Text = string.Empty;
            lbl1.Text = string.Empty;
            lblprodnameerr.Text = string.Empty;
            lblproddescerr.Text = string.Empty;
            lbltimeserr.Text = string.Empty;
            lblupriceerr.Text = string.Empty;
            lblcpriceerr.Text = string.Empty;
            lblminpriceerr.Text = string.Empty;
            lblmaxpriceerr.Text = string.Empty;
            lblimageerr.Text = string.Empty;

        }
        public void ResetForm()
        {
            txtPrdCode.Text = "";
            txtProdName.Text = "";
            txtProdDesc.Text = "";
            txtUPrice.Text = "";
            txtCompanyPrice.Text = "";
            txtMinPrice.Text = "";
            txtMaxPrice.Text = "";
            txtNoofTimes.Text = string.Empty;
            txtbarcode.Text = string.Empty;
            ddlbrand.SelectedValue = "0";
            ddlcategory.SelectedValue = "0";
            txtweight.Text = "";
            ddlUnit.SelectedValue = "0";
            txtautoname.Text = string.Empty;
            Session["ProdId"] = "";
            Session["PageMode"] = "A";
            //GetProductCode();
            if ((string)Session["PageMode"] != "U")
            {
                lblheading.Text = "Add Product";
            }
            lblBrandErr.Text = string.Empty;
            lblCatErr.Text = string.Empty;
            lbltimeserr.Text = string.Empty;
            lbl1.Text = string.Empty;
            lblprodnameerr.Text = string.Empty;
            lblproddescerr.Text = string.Empty;
            lbltimeserr.Text = string.Empty;
            lblupriceerr.Text = string.Empty;
            lblcpriceerr.Text = string.Empty;
            lblminpriceerr.Text = string.Empty;
            lblmaxpriceerr.Text = string.Empty;
            lblimageerr.Text = string.Empty;
            lblbarcodeerr.Text = string.Empty;

        }
        protected void cvUnitPrice_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (txtUPrice.Text != "" && txtMinPrice.Text != "" && txtMaxPrice.Text != "")
            {
                decimal unitPrice = decimal.Parse(txtUPrice.Text);
                decimal minPrice = decimal.Parse(txtMinPrice.Text);
                decimal maxPrice = decimal.Parse(txtMaxPrice.Text);
                if ((unitPrice >= minPrice) && (unitPrice <= maxPrice))
                {
                    args.IsValid = true;
                }
                else
                {
                    args.IsValid = false;
                }
            }
        }
        protected void cvCompanyPrice_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (txtCompanyPrice.Text != "" && txtUPrice.Text != "")
            {
                decimal companyPrice = decimal.Parse(txtCompanyPrice.Text);
                decimal unitPrice = decimal.Parse(txtUPrice.Text);
                if ((companyPrice > unitPrice))
                {
                    args.IsValid = true;
                }
                else
                {
                    args.IsValid = false;
                }
            }
        }
        protected void cvMinPrice_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (txtMinPrice.Text != "" && txtMaxPrice.Text != "")
            {
                decimal minPrice = decimal.Parse(txtMinPrice.Text);
                decimal maxPrice = decimal.Parse(txtMaxPrice.Text);
                if (minPrice <= maxPrice)
                {
                    args.IsValid = true;
                }
                else
                {
                    args.IsValid = false;
                }
            }
        }
        protected void cvMaxPrice_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (txtMinPrice.Text != "" && txtMaxPrice.Text != "")
            {
                decimal minPrice = decimal.Parse(txtMinPrice.Text);
                decimal maxPrice = decimal.Parse(txtMaxPrice.Text);

                if (maxPrice >= minPrice)
                {
                    args.IsValid = true;
                }
                else
                {
                    args.IsValid = false;
                }
            }
        }
        protected void cvImageValidator_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (FUImage.HasFile)
            {
                string fileExtension = Path.GetExtension(FUImage.FileName).ToLower();
                string[] allowedExtensions = { ".jpg", ".jpeg", ".png", ".img" };

                if (!allowedExtensions.Contains(fileExtension))
                {
                    //cvImageValidator.IsValid = false;
                    //cvImageValidator.ErrorMessage = "Please Select a Valid Image File";
                    //cvImageValidator.Display = ValidatorDisplay.Dynamic;
                    //args.IsValid = false;
                }
                else if (FUImage.PostedFile.ContentLength > 5 * 1024 * 1024) // Check file size in bytes (5 MB)
                {
                    //cvImageValidator.IsValid = false;
                    //cvImageValidator.ErrorMessage = "The selected image file size exceeds the limit of 5 MB.";
                    //cvImageValidator.Display = ValidatorDisplay.Dynamic;
                    //args.IsValid = false;
                }
                else
                {
                    args.IsValid = true;
                }
            }
            else
            {
                args.IsValid = true;
            }
        }
        protected void dtValidatorPName_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (Session["PageMode"].ToString() == "A")
            {
                string productName = txtProdName.Text.Trim();
                DataTable dt = insertproduct.FilterProductName(0, "", productName);
                if (dt.Rows.Count > 0)
                {
                    //dtValidatorPName.IsValid = false;
                    //dtValidatorPName.ErrorMessage = "Product Name Already Exist";
                    //dtValidatorPName.Display = ValidatorDisplay.Dynamic;
                    //args.IsValid = false;
                }
                else
                {
                    args.IsValid = true;
                }
            }
            else if (Session["PageMode"].ToString() == "U")
            {
                string productName = txtProdName.Text.Trim();
                int Product_Id = ProdId;
                DataTable dt = insertproduct.FilterProductName(Product_Id, "", "");
                if (dt.AsEnumerable().Any(row => row.Field<string>("Product_Name") == productName))
                {
                    args.IsValid = true;
                }
                else
                {
                    DataTable dt1 = insertproduct.FilterProductName(0, "", productName);
                    if (dt1.Rows.Count > 0)
                    {
                        //dtValidatorPName.IsValid = false;
                        //dtValidatorPName.ErrorMessage = "Product Name Already Exist";
                        //dtValidatorPName.Display = ValidatorDisplay.Dynamic;
                        //args.IsValid = false;
                    }
                    else { args.IsValid = true; }
                }
            }
        }

        protected void cvProductCode_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (Session["PageMode"].ToString() == "A")
            {
                string productCode = txtPrdCode.Text.Trim();
                DataTable dt = insertproduct.FilterProductName(0, productCode, "");
                if (dt.Rows.Count > 0)
                {
                    //cvProductCode.IsValid = false;
                    //cvProductCode.ErrorMessage = "Product Code Already Exist";
                    //cvProductCode.Display = ValidatorDisplay.Dynamic;
                    //args.IsValid = false;
                }
                else
                {
                    args.IsValid = true;
                }
            }
            else if (Session["PageMode"].ToString() == "U")
            {
                string productCode = txtPrdCode.Text.Trim();
                int Product_Id = ProdId;
                DataTable dt = insertproduct.FilterProductName(Product_Id, "", "");
                if (dt.AsEnumerable().Any(row => row.Field<string>("Product_Code") == productCode))
                {
                    args.IsValid = true;
                }
                else
                {
                    DataTable dt1 = insertproduct.FilterProductName(0, productCode, "");
                    if (dt1.Rows.Count > 0)
                    {
                        //cvProductCode.IsValid = false;
                        //cvProductCode.ErrorMessage = "Product Code Already Exist";
                        //cvProductCode.Display = ValidatorDisplay.Dynamic;
                        //args.IsValid = false;
                    }
                    else { args.IsValid = true; }
                }
            }
        }

        public void GetUnit()
        {
            try
            {
                DataTable dt = insertproduct.GetUnit();
                // Create a new row for the "Please select" option
                DataRow dr = dt.NewRow();
                dr["Unit"] = "Please Select An Option";
                dr["Id"] = 0;
                // Insert the new row at the top of the DataTable
                dt.Rows.InsertAt(dr, 0);
                ddlUnit.DataSource = dt;
                ddlUnit.DataTextField = "Unit";
                ddlUnit.DataValueField = "Id";
                ddlUnit.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void txtProdName_TextChanged(object sender, EventArgs e)
        {
            UpdateSystemGeneratedName();
        }

        protected void txtProdDesc_TextChanged(object sender, EventArgs e)
        {
            UpdateSystemGeneratedName();
        }

        protected void ddlbrand_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSystemGeneratedName();
        }

        protected void txtweight_TextChanged(object sender, EventArgs e)
        {
            UpdateSystemGeneratedName();
        }

        protected void ddlUnit_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateSystemGeneratedName();
        }


        private void UpdateSystemGeneratedName()
        {
            List<string> parts = new List<string>();

            // Brand (if selected)
            if (ddlbrand.SelectedValue != "0")
                parts.Add(ddlbrand.SelectedItem.Text);

            // Product Name
            if (!string.IsNullOrEmpty(txtProdName.Text.Trim()))
                parts.Add(txtProdName.Text.Trim());

            // Product Description
            if (!string.IsNullOrEmpty(txtProdDesc.Text.Trim()))
                parts.Add(txtProdDesc.Text.Trim());

            // Product Weight (assuming you have a txtWeight TextBox)
            if (!string.IsNullOrEmpty(txtweight.Text.Trim()))
            {
                parts.Add(txtweight.Text.Trim());
                // Unit (if selected)
                if (ddlUnit.SelectedValue != "0")
                    parts.Add(ddlUnit.SelectedItem.Text);
            }

            // Join all non-empty parts with " - "
            txtautoname.Text = string.Join(" ", parts);
        }


        private void GetProCode()
        {
           txtPrdCode.Text =  insertproduct.Procode();
        }

        protected void txtUPrice_TextChanged(object sender, EventArgs e)
        {
            int uprice;
            int compprice;
            int minprice;
            int maxprice;

            uprice = Convert.ToInt32(txtUPrice.Text);
            compprice = uprice + (uprice * 5 / 100);
            minprice = uprice - (uprice * 10 / 100);
            maxprice = uprice + (uprice * 10 / 100);
            txtCompanyPrice.Text = compprice.ToString();
            txtMinPrice.Text = minprice.ToString();
            txtMaxPrice.Text = maxprice.ToString();

        }

        protected void btnbrcode_Click(object sender, EventArgs e)
        {
            txtbarcode.Text = insertproduct.genbarcode();
        }
    }
}