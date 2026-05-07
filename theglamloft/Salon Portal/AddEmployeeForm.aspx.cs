using MiddleLayer;
using System;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI;
using System.Web.UI.WebControls;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class AddEmployeeForm : System.Web.UI.Page
    {
        InsertEmploeeBL insertemployee = new InsertEmploeeBL();
        private int userId;
        private int EmpId;
        private string BranchId;
        Stream globalStream = null;
        string globalFileName = null;
        string HostingStorageName = ConfigurationManager.AppSettings["ImageServerPath"];
        DataTable dtBenefit;
        //private string PageMode = "A";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {                
                GetEmployeeCode();
                GetEmp_Category();
                GetBenefits();
                GetDate();
                GetBranch();
                GetAvailability();
                GetVaccination();
                GetEmployeeType();
            }
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];

                if(Session["UserBranch"].ToString() == "0")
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
                if (Request.QueryString["EmpId"] != null && !string.IsNullOrEmpty(Request.QueryString["EmpId"]))
                {
                    lblheading.Text = "Edit Employee";
                    // Get the employee ID from the query string parameter
                    EmpId = Convert.ToInt32(Request.QueryString["EmpId"]);
                    ViewState["EmpId"] = EmpId;
                    // Use the employee ID to retrieve the employee record from the database and populate the form fields
                    FillEmployeeForm();
                    GetEmployeeBenefitonEdit(EmpId);
                    //PageMode = "U";
                }
            }
            else
            {
                // If this is a postback, get the employee ID from ViewState
                EmpId = Convert.ToInt32(ViewState["EmpId"]);
            }

        }

        public void GetEmployeeCode()
        {
            string currentCode = insertemployee.GetEmployeecode();
            int currentcodeno = int.Parse(currentCode) + 1;
            string newemployeecode = currentcodeno.ToString("0000");
            txtEmpCode.Text = newemployeecode;
        }

        public void GetEmp_Category()
        {
            try
            {
                DataTable dt = insertemployee.GetEmp_Category();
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

        public void GetBenefits()
        {
            ddlBen.Items.Clear();
            DataTable dt = insertemployee.GetBenefits();
            DataRow dr = dt.NewRow();
            dr["Benefit_Name"] = "Please Select An Option";
            dr["Benefit_Id"] = 0;
            dt.Rows.InsertAt(dr, 0);
            ddlBen.DataSource = dt;
            ddlBen.DataTextField = "Benefit_Name";
            ddlBen.DataValueField = "Benefit_Id";
            ddlBen.DataBind();
        }
        public void GetBranch()
        {
            try
            {
                DataTable dt = insertemployee.GetBranch();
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
        public void GetAvailability()
        {
            try
            {
                DataTable dt = insertemployee.GetAvailability();
                DataRow dr = dt.NewRow();
                dr["Availability_Name"] = "Please Select An Option";
                dr["Availability_Id"] = 0;
                dt.Rows.InsertAt(dr, 0);
                ddlAvail.DataSource = dt;
                ddlAvail.DataTextField = "Availability_Name";
                ddlAvail.DataValueField = "Availability_Id";
                ddlAvail.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void GetVaccination()
        {
            try
            {
                DataTable dt = insertemployee.GetVaccination();
                DataRow dr = dt.NewRow();
                dr["Vaccination_Name"] = "Please Select An Option";
                dr["Vaccination_Id"] = 0;
                dt.Rows.InsertAt(dr, 0);
                ddlvaccination.DataSource = dt;
                ddlvaccination.DataTextField = "Vaccination_Name";
                ddlvaccination.DataValueField = "Vaccination_Id";
                ddlvaccination.DataBind();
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
            this.dtJoinDate.Text = userTime.Date.ToString("yyyy-MM-dd");
        }

        public void GetBenefitsType()
        {
            DataTable dt = insertemployee.GetBenefitType();
            DataRow dr = dt.NewRow();
            dr["BenefitType_Desc"] = "";
            dr["BenefitType_Id"] = 0;
            dt.Rows.InsertAt(dr, 0);
            ddlBenefitType.DataSource = dt;
            ddlBenefitType.DataTextField = "BenefitType_Desc";
            ddlBenefitType.DataValueField = "BenefitType_Id";
            ddlBenefitType.DataBind();
        }
        public void GetEmployeeType()
        {
            try
            {
                DataTable dt = insertemployee.GetEmployeeType();
                DataRow dr = dt.NewRow();
                dr["EmployeeType_Name"] = "Please Select An Option";
                dr["EmployeeType_Id"] = 0;
                dt.Rows.InsertAt(dr, 0);
                ddlEmployeeType.DataSource = dt;
                ddlEmployeeType.DataTextField = "EmployeeType_Name";
                ddlEmployeeType.DataValueField = "EmployeeType_Id";
                ddlEmployeeType.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        protected void ddlBen_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblBenErr.Text = string.Empty;
            if (ddlBen.SelectedValue != "0")
            {
                DataTable dt = insertemployee.GetBenefitType(Convert.ToInt32(ddlBen.SelectedValue));
                if (dt != null && dt.Rows.Count > 0)
                {
                    GetBenefitsType();
                    int BenefitType = Convert.ToInt32(dt.Rows[0]["BenefitType"].ToString());
                    ddlBenefitType.SelectedValue = BenefitType.ToString();
                    if (BenefitType == 1)
                    {
                        txtBenAmount.Enabled = true;
                        txtBenPer.Enabled = false;
                        txtBenPer.Text = string.Empty;
                    }
                    else if (BenefitType == 2)
                    {
                        txtBenPer.Enabled = true;
                        txtBenAmount.Enabled = false;
                        txtBenAmount.Text = string.Empty;
                    }
                }
                divAddbtn.Visible = true;
                divgrdBen.Visible = true;
            }
            else
            {
                if (ddlBen.SelectedValue == "0")
                {
                    txtBenPer.Enabled = false;
                    txtBenPer.Text = string.Empty;
                    txtBenAmount.Enabled = false;
                    txtBenAmount.Text = string.Empty;
                    if(grdEmpBenefit.Rows.Count > 0)
                    {
                        divAddbtn.Visible = true;
                        divgrdBen.Visible = true;
                    }
                    else
                    {
                        divAddbtn.Visible = false;
                        divgrdBen.Visible = false;
                    }
                }
            }
        }
        DataTable GetTable()
        {
            DataTable table = new DataTable();
            table.Columns.Add("BenefitId");
            table.Columns.Add("Benefit_Name");
            table.Columns.Add("Benefit_Amount");
            table.Columns.Add("Benefit_Percent");
            table.Columns.Add("IsNew");
            return table;
        }
        protected void btnAdd_Click(object sender, EventArgs e)
        {
            lblmsg.Text = string.Empty;
            lblBenErr.Text = string.Empty;
            lblBenTypeErr.Text = string.Empty;
            lblBenAmountErr.Text = string.Empty;
            lblBenPercentErr.Text = string.Empty;
            lblerror.Text = string.Empty;

            if (ddlBen.SelectedValue != "0")
            {
                if (Session["dtinsertBenefit"] == null)
                {
                    dtBenefit = GetTable();
                }
                else
                {
                    dtBenefit = (DataTable)Session["dtinsertBenefit"];
                    if (dtBenefit.Rows.Count > 0)
                    {
                        for (int i = 0; i < dtBenefit.Rows.Count; i++)
                        {
                            string benefitid = dtBenefit.Rows[i]["BenefitId"].ToString();
                            if (benefitid == ddlBen.SelectedValue)
                            {
                                lblerror.Text = "Duplicate Data Cannot be Added";
                                return;
                            }
                        }
                    }
                }
                decimal benefitamount, benefitpercent;
                if (ddlBenefitType.SelectedValue == "1" && txtBenAmount.Text != "" && decimal.TryParse(txtBenAmount.Text, out decimal num) && num >= 1)
                {
                    benefitamount = Convert.ToDecimal(txtBenAmount.Text);
                    benefitpercent = 0;
                }
                else if (ddlBenefitType.SelectedValue == "2" && txtBenPer.Text != "" && txtBenPer.Text != "0")
                {
                    benefitpercent = Convert.ToDecimal(txtBenPer.Text);
                    benefitamount = 0;
                }
                else
                {
                    if (ddlBenefitType.SelectedValue == "1" && txtBenAmount.Text == "")
                    {
                        lblBenAmountErr.Text = "Please Enter Benefit Amount";
                    }
                    if (ddlBenefitType.SelectedValue == "1" && decimal.TryParse(txtBenAmount.Text, out decimal num1) && num1 < 1)
                    {
                        lblBenAmountErr.Text = "Please Enter Valid Benefit Amount";
                    }
                    if (ddlBenefitType.SelectedValue == "2" && txtBenPer.Text == "")
                    {
                        lblBenPercentErr.Text = "Please Enter Benefit Percent";
                    }
                    if (ddlBenefitType.SelectedValue == "2" && txtBenPer.Text == "0")
                    {
                        lblBenPercentErr.Text = "Please Enter Valid Benefit Percent";
                    }
                    return;
                }

                //divgrdAppoint.Visible = true;
                dtBenefit.Rows.Add(ddlBen.SelectedValue, ddlBen.SelectedItem, benefitamount, benefitpercent, 1);
                grdEmpBenefit.DataSource = dtBenefit;
                grdEmpBenefit.DataBind();


                Session["dtinsertBenefit"] = dtBenefit;

                ddlBenefitType.SelectedValue = "0";
                ddlBen.SelectedValue = "0";
                txtBenPer.Text = string.Empty;
                txtBenAmount.Text = string.Empty;
                txtBenAmount.Enabled = false;
                txtBenPer.Enabled = false;
                lblerror.Text = string.Empty;
            }
            else
            {
                if (ddlBen.SelectedValue == "0")
                {
                    lblBenErr.Text = "Please Select Benefit";
                }
                return;
            }

        }

        protected void grdEmpBenefit_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int rowindex = e.RowIndex;
            DataTable dt = (DataTable)Session["dtinsertBenefit"];
            dt.Rows[rowindex].Delete();
            dt.AcceptChanges();
            grdEmpBenefit.DataSource = dt;
            Session["dtinsertBenefit"] = dt;
            if(dt.Rows.Count == 0)
            {
                divAddbtn.Visible = false;
                divgrdBen.Visible = false;
            }
            grdEmpBenefit.DataBind();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblsalaryMsg.Text = string.Empty;
            lblBenAmountErr.Text = string.Empty;
            lblBenErr.Text = string.Empty;
            lblerror.Text = string.Empty;
            lblmsg.Visible = false;
            if (Page.IsValid)
            {
                try
                {
                    if (Session["PageMode"].ToString() == "A")
                    {
                        if (ddlcategory.SelectedValue != "0" && ddlbranch.SelectedValue != "0" && ddlAvail.SelectedValue != "0")
                        {
                            if(ddlEmployeeType.SelectedValue == "2")
                            {
                                divAddbtn.Visible = true;
                                if(grdEmpBenefit.Rows.Count > 0)
                                {
                                    if(Session["dtinsertBenefit"] != null)
                                    {
                                        int flag = 0;
                                        DataTable dt = (DataTable)Session["dtinsertBenefit"];
                                        foreach (DataRow dtrow in dt.Rows)
                                        {
                                            string benefitid = dtrow["BenefitId"].ToString();
                                            if (benefitid == "3")
                                            {
                                                flag = 1;
                                            }
                                        }
                                        if (flag == 0)
                                        {
                                            lblerror.Text = "Please Add Commission Benefit";
                                            return;
                                        }
                                    }                                    
                                }
                                else
                                {
                                    lblerror.Text = "Please Add Commission Benefit";
                                    return;
                                }
                            }
                            if (ddlEmployeeType.SelectedValue == "1")
                            {
                                if(decimal.TryParse(txtSal.Text, out decimal num) && num >= 1)
                                {

                                }
                                else
                                {
                                    lblsalaryMsg.Text = "Please Enter Valid Salary";
                                    return;
                                }
                            }
                                string fileName1 = "";
                            string fileType1 = "";
                            string rootPath = Server.MapPath("~");
                            string folderName = (rootPath.Contains("localhost")) ? "Documents_Local" : "Documents_Server";
                            //string rootPath = "~\\Documents_Server\\";
                            string filePath1 = Path.Combine(rootPath, folderName, fileName1);
                            //string absolutePath1 = Server.MapPath(filePath1);

                            string fileName2 = "";
                            string fileType2 = "";

                            //string rootPathb = "~\\Documents_Server\\";
                            string filePath2 = Path.Combine(rootPath, folderName, fileName2);
                            //string absolutePath2 = Server.MapPath(filePath2);

                            string fileName3 = "";
                            string fileType3 = "";
                            string rootPathc = "~\\Documents_Server\\";
                            string filePath3 = Path.Combine(rootPath, folderName, fileName3);
                            //string absolutePath3 = Server.MapPath(filePath3);
                            string fileName4;
                            if (Session["uploadedImageName4"] == null) { fileName4 = ""; }
                            else { fileName4 = Session["uploadedImageName4"].ToString(); }
                            string fileType4;
                            if (Session["uploadedImageEx4"] == null)
                            {
                                fileType4 = "";
                            }
                            else
                            {
                                fileType4 = Session["uploadedImageEx4"].ToString();

                            }
                            string rootPathd = "~\\Documents_Server\\";
                            string filePath4 = Path.Combine(rootPath, folderName, fileName4);
                            //string absolutePath4 = Server.MapPath(filePath4);

                            string fileName5;
                            if (Session["uploadedImageName5"] == null)
                            {
                                fileName5 = "";
                            }
                            else
                            {
                                fileName5 = Session["uploadedImageName5"].ToString();
                            }
                            string fileType5;
                            if (Session["uploadedImageEx5"] == null)
                            {
                                fileType5 = "";
                            }
                            else
                            {
                                fileType5 = Session["uploadedImageEx5"].ToString();
                            }
                            string rootPathe = "~\\Documents_Server\\";
                            string filePath5 = Path.Combine(rootPath, folderName, fileName5);
                            //string absolutePath5 = Server.MapPath(filePath5);

                            string fileName6;
                            if (Session["uploadedImageName6"] == null)
                            {
                                fileName6 = "";
                            }
                            else
                            {
                                fileName6 = Session["uploadedImageName6"].ToString();
                            }
                            string fileType6;
                            if (Session["uploadedImageEx6"] == null)
                            {
                                fileType6 = "";
                            }
                            else
                            {
                                fileType6 = Session["uploadedImageEx6"].ToString();
                            }
                            string rootPathf = "~\\Documents_Server\\";
                            string filePath6 = Path.Combine(rootPath, folderName, fileName6);
                            //string absolutePath6 = Server.MapPath(filePath6);
                            try
                            {
                                DataTable dtinsertBenefit;
                                if(Session["dtinsertBenefit"] != null)
                                {
                                    dtinsertBenefit = (DataTable)Session["dtinsertBenefit"];
                                }
                                else
                                {
                                    dtinsertBenefit = null;
                                }
                                

                                insertemployee.InsertEmployee(txtEmpCode.Text, txtEmpName.Text, txtEmpLaName.Text, txtEmpFName.Text, txtEmpEmail.Text, txtEmpAddress.Text, txtEmpZipCode.Text, txtMobNo.Text, txtCNICNo.Text, DateTime.Parse(dtCNICexpiry.Text), Convert.ToInt32(ddlcategory.SelectedValue), int.Parse(txtYOE.Text), Convert.ToInt32(ddlAvail.SelectedValue), Convert.ToInt32(ddlvaccination.SelectedValue), txtCertification.Text, txtSkills.Text, DateTime.Parse(dtJoinDate.Text), decimal.Parse(txtSal.Text), Convert.ToInt32(ddlBen.SelectedValue), 0, Convert.ToInt32(ddlEmployeeType.SelectedValue), userId, Convert.ToInt32(ddlbranch.SelectedValue), fileName1, fileType1, filePath1, fileName2, fileType2, filePath2, fileName3, fileType3, filePath3, fileName4, fileType4, filePath4, fileName5, fileType5, filePath5, fileName6, fileType6, filePath6, dtinsertBenefit);
                            }
                            catch (Exception ex)
                            {
                                throw ex;
                            }
                            lblmsg.Visible = true;
                            lblmsg.Text = "Employee Register Successfully";
                            ResetForm();
                        }
                        else
                        {
                            lblmsg.Text = "Please Fill All Fields";
                        }
                    }
                    else if (Session["PageMode"].ToString() == "U")
                    {
                        if (ddlcategory.SelectedValue != "0" && ddlbranch.SelectedValue != "0" && ddlAvail.SelectedValue != "0")
                        {
                            if (ddlEmployeeType.SelectedValue == "2")
                            {
                                divAddbtn.Visible = true;
                                if (grdEmpBenefit.Rows.Count > 0)
                                {
                                    if (Session["dtinsertBenefit"] != null)
                                    {
                                        int flag = 0;
                                        DataTable dt = (DataTable)Session["dtinsertBenefit"];
                                        foreach (DataRow dtrow in dt.Rows)
                                        {
                                            string benefitid = dtrow["BenefitId"].ToString();
                                            if (benefitid == "3")
                                            {
                                                flag = 1;
                                            }
                                        }
                                        if (flag == 0)
                                        {
                                            lblerror.Text = "Please Add Commission Benefit";
                                            return;
                                        }
                                    }
                                }
                                else
                                {
                                    lblerror.Text = "Please Add Commission Benefit";
                                    return;
                                }
                            }
                            if (ddlEmployeeType.SelectedValue == "1")
                            {
                                if (decimal.TryParse(txtSal.Text, out decimal num) && num >= 1)
                                {

                                }
                                else
                                {
                                    lblsalaryMsg.Text = "Please Enter Valid Salary";
                                    return;
                                }
                            }
                            string fileName1 = "";
                            string fileType1 = "";
                            string rootPath = "~\\Documents_Server\\";
                            string filePath1 = Path.Combine(rootPath, fileName1);

                            string fileName2 = "";
                            string fileType2 = "";
                            string rootPathb = "~\\Documents_Server\\";
                            string filePath2 = Path.Combine(rootPathb, fileName2);

                            string fileName3 = "";
                            string fileType3 = "";
                            string rootPathc = "~\\Documents_Server\\";
                            string filePath3 = Path.Combine(rootPathc, fileName3);
                            string fileName4;
                            if (Session["uploadedImageName4"] == null) { fileName4 = ""; }
                            else { fileName4 = Session["uploadedImageName4"].ToString(); }
                            string fileType4;
                            if (Session["uploadedImageEx4"] == null)
                            {
                                fileType4 = "";
                            }
                            else
                            {
                                fileType4 = Session["uploadedImageEx4"].ToString();

                            }
                            string rootPathd = "~\\Documents_Server\\";
                            string filePath4 = Path.Combine(rootPathd, fileName4);
                            string absolutePath4 = Server.MapPath(filePath4);

                            string fileName5;
                            if (Session["uploadedImageName5"] == null)
                            {
                                fileName5 = "";
                            }
                            else
                            {
                                fileName5 = Session["uploadedImageName5"].ToString();
                            }
                            string fileType5;
                            if (Session["uploadedImageEx5"] == null)
                            {
                                fileType5 = "";
                            }
                            else
                            {
                                fileType5 = Session["uploadedImageEx5"].ToString();
                            }
                            string rootPathe = "~\\Documents_Server\\";
                            string filePath5 = Path.Combine(rootPathe, fileName5);
                            string absolutePath5 = Server.MapPath(filePath5);

                            string fileName6;
                            if (Session["uploadedImageName6"] == null)
                            {
                                fileName6 = "";
                            }
                            else
                            {
                                fileName6 = Session["uploadedImageName6"].ToString();
                            }
                            string fileType6;
                            if (Session["uploadedImageEx6"] == null)
                            {
                                fileType6 = "";
                            }
                            else
                            {
                                fileType6 = Session["uploadedImageEx6"].ToString();
                            }
                            string rootPathf = "~\\Documents_Server\\";
                            string filePath6 = Path.Combine(rootPathf, fileName6);

                            try
                            {
                                DataTable dtinsertBenefit = new DataTable();
                                if (Session["dtinsertBenefit"] != null)
                                {
                                    dtinsertBenefit = (DataTable)Session["dtinsertBenefit"];
                                    DataView dvInsertBenefit = new DataView(dtinsertBenefit);
                                    dvInsertBenefit.RowFilter = "IsNew = 1";
                                    dtinsertBenefit = dvInsertBenefit.ToTable();

                                    if (dtinsertBenefit.Rows.Count > 0)
                                    {
                                        for (int i = 0; i < dtinsertBenefit.Rows.Count; i++)
                                        {
                                            DataTable dt = insertemployee.CheckDataForUpdate(EmpId, Convert.ToInt32(dtinsertBenefit.Rows[i]["BenefitId"].ToString()));
                                            if (dt.Rows.Count > 0)
                                            {
                                                insertemployee.UpdateEmployeeandBenefit(EmpId, txtEmpCode.Text, txtEmpName.Text, txtEmpLaName.Text, txtEmpFName.Text, txtEmpEmail.Text, txtEmpAddress.Text, txtEmpZipCode.Text, txtMobNo.Text, txtCNICNo.Text, DateTime.Parse(dtCNICexpiry.Text), Convert.ToInt32(ddlcategory.SelectedValue), int.Parse(txtYOE.Text), Convert.ToInt32(ddlAvail.SelectedValue), Convert.ToInt32(ddlvaccination.SelectedValue), txtCertification.Text, txtSkills.Text, DateTime.Parse(dtJoinDate.Text), decimal.Parse(txtSal.Text), Convert.ToInt32(ddlBen.SelectedValue), 0, Convert.ToInt32(ddlEmployeeType.SelectedValue), Convert.ToInt32(ddlbranch.SelectedValue), fileName1, fileType1, filePath1, fileName2, fileType2, filePath2, fileName3, fileType3, filePath3, fileName4, fileType4, filePath4, fileName5, fileType5, filePath5, fileName6, fileType6, filePath6, userId, dtinsertBenefit, Convert.ToInt32(dtinsertBenefit.Rows[i]["BenefitId"].ToString()));

                                                //ResetForm();
                                                //lblmsg.Text = "Record Updated Successfully";
                                            }
                                            else
                                            {
                                                insertemployee.UpdateEmployeeInsertBenefit(EmpId, txtEmpCode.Text, txtEmpName.Text, txtEmpLaName.Text, txtEmpFName.Text, txtEmpEmail.Text, txtEmpAddress.Text, txtEmpZipCode.Text, txtMobNo.Text, txtCNICNo.Text, DateTime.Parse(dtCNICexpiry.Text), Convert.ToInt32(ddlcategory.SelectedValue), int.Parse(txtYOE.Text), Convert.ToInt32(ddlAvail.SelectedValue), Convert.ToInt32(ddlvaccination.SelectedValue), txtCertification.Text, txtSkills.Text, DateTime.Parse(dtJoinDate.Text), decimal.Parse(txtSal.Text), Convert.ToInt32(ddlBen.SelectedValue), 0, Convert.ToInt32(ddlEmployeeType.SelectedValue), Convert.ToInt32(ddlbranch.SelectedValue), fileName1, fileType1, filePath1, fileName2, fileType2, filePath2, fileName3, fileType3, filePath3, fileName4, fileType4, filePath4, fileName5, fileType5, filePath5, fileName6, fileType6, filePath6, userId, dtinsertBenefit);
                                                //ResetForm();
                                                //lblmsg.Text = "Record Updated Successfully";
                                            }

                                        }

                                        //lblmsg.Text = "Record Updated Successfully";
                                        //reset();
                                    }
                                    else
                                    {

                                        insertemployee.DeleteEmployeeBenefit(EmpId, txtEmpCode.Text, txtEmpName.Text, txtEmpLaName.Text, txtEmpFName.Text, txtEmpEmail.Text, txtEmpAddress.Text, txtEmpZipCode.Text, txtMobNo.Text, txtCNICNo.Text, DateTime.Parse(dtCNICexpiry.Text), Convert.ToInt32(ddlcategory.SelectedValue), int.Parse(txtYOE.Text), Convert.ToInt32(ddlAvail.SelectedValue), Convert.ToInt32(ddlvaccination.SelectedValue), txtCertification.Text, txtSkills.Text, DateTime.Parse(dtJoinDate.Text), decimal.Parse(txtSal.Text), Convert.ToInt32(ddlBen.SelectedValue), 0, Convert.ToInt32(ddlEmployeeType.SelectedValue), Convert.ToInt32(ddlbranch.SelectedValue), fileName1, fileType1, filePath1, fileName2, fileType2, filePath2, fileName3, fileType3, filePath3, fileName4, fileType4, filePath4, fileName5, fileType5, filePath5, fileName6, fileType6, filePath6, userId, (DataTable)Session["dtinsertBenefit"]);
                                        //ResetForm();
                                        //lblmsg.Text = "Record Updated Successfully";
                                    }


                                }
                                else
                                {
                                    //Simple Update if no benefits
                                    dtinsertBenefit = null;
                                    insertemployee.UpdateEmployee(EmpId, txtEmpCode.Text, txtEmpName.Text, txtEmpLaName.Text, txtEmpFName.Text, txtEmpEmail.Text, txtEmpAddress.Text, txtEmpZipCode.Text, txtMobNo.Text, txtCNICNo.Text, DateTime.Parse(dtCNICexpiry.Text), Convert.ToInt32(ddlcategory.SelectedValue), int.Parse(txtYOE.Text), Convert.ToInt32(ddlAvail.SelectedValue), Convert.ToInt32(ddlvaccination.SelectedValue), txtCertification.Text, txtSkills.Text, DateTime.Parse(dtJoinDate.Text), decimal.Parse(txtSal.Text), Convert.ToInt32(ddlBen.SelectedValue), 0, Convert.ToInt32(ddlEmployeeType.SelectedValue), userId, Convert.ToInt32(ddlbranch.SelectedValue), fileName1, fileType1, filePath1, fileName2, fileType2, filePath2, fileName3, fileType3, filePath3, fileName4, fileType4, filePath4, fileName5, fileType5, filePath5, fileName6, fileType6, filePath6);
                                }
                                
                            }
                            catch (Exception ex)
                            {
                                throw ex;
                            }


                            lblmsg.Visible = true;
                            lblmsg.Text = "Employee Updated Successfully";
                            ResetForm();
                        }
                        else
                        {
                            if (!ddlcategory.SelectedValue.Equals("0") || ddlbranch.SelectedValue.Equals("0") || ddlAvail.SelectedValue.Equals("0"))
                            {
                                lblRoleErr.Text = "Please Select Role";
                                lblBranchErr.Text = "Please Select Branch";
                                lblAvailErr.Text = "Please Select Availability";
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

        
  
        public void FillEmployeeForm()
        {
            DataTable dt = new DataTable();
            dt = insertemployee.FilterEmployee(EmpId);
            int newemployeecode;

            try
            {
                foreach (DataRow row in dt.Rows)
                {
                    newemployeecode = Convert.ToInt32(row["Employee_Code"].ToString());
                    txtEmpCode.Text = newemployeecode.ToString("0000");
                    txtEmpName.Text = row["Employee_Name"].ToString();
                    txtEmpLaName.Text = row["Employee_LastName"].ToString();
                    txtEmpFName.Text = row["Employee_FatherName"].ToString();
                    txtEmpEmail.Text = row["Employee_Email"].ToString();
                    txtEmpAddress.Text = row["Employee_Address"].ToString();
                    txtEmpZipCode.Text = row["Employee_ZipCode"].ToString();
                    txtCNICNo.Text = row["Employee_CNIC"].ToString();
                    dtCNICexpiry.Text = Convert.ToDateTime(row["CNIC_Exp_Date"]).ToString("yyyy-MM-dd");
                    txtMobNo.Text = row["Phone_No"].ToString();
                    txtYOE.Text = row["YearsOfExperience"].ToString();
                    ddlvaccination.SelectedValue = row["Vaccination_Id"].ToString();
                    txtCertification.Text = row["Certification"].ToString();
                    txtSkills.Text = row["Skills"].ToString();
                    ddlcategory.SelectedValue = row["Emp_Category"].ToString();
                    ddlAvail.SelectedValue = row["Availability"].ToString();
                    ddlbranch.SelectedValue = row["Branch_Id"].ToString();
                    ddlBen.SelectedValue = "0"; //row["Benefits"].ToString();
                    dtJoinDate.Text = Convert.ToDateTime(row["Joining_Date"]).ToString("yyyy-MM-dd");
                    txtSal.Text = row["Employee_Salary"].ToString();
                    //txtBenPer.Text = row["Benefit_Percent"].ToString();
                    ddlEmployeeType.SelectedValue = row["Employee_Type"].ToString();
                    if(ddlEmployeeType.SelectedValue == "1")
                    {
                        txtSal.Enabled = true;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        

        public void ResetForm()
        {
            txtEmpCode.Text = "";
            txtEmpName.Text = "";
            txtEmpLaName.Text = "";
            txtEmpFName.Text = "";
            txtEmpEmail.Text = "";
            txtEmpAddress.Text = "";
            txtEmpZipCode.Text = "";
            ddlvaccination.SelectedValue = "0";
            txtCertification.Text = "";
            txtSkills.Text = "";
            txtYOE.Text = "";
            txtMobNo.Text = "";
            txtCNICNo.Text = "";
            dtCNICexpiry.Text = "";
            txtSal.Text = "0";
            txtSal.Enabled = false;
            txtBenPer.Text = "";
            ddlcategory.SelectedValue = "0";
            ddlBen.SelectedValue = "0";
            ddlAvail.SelectedValue = "0";
            if(ddlBenefitType != null) {
                ddlBenefitType.SelectedValue = "0";
            }
            if(ddlEmployeeType != null) { 
                ddlEmployeeType.SelectedValue = "0"; 
            }
            txtBenAmount.Text = string.Empty;
            txtBenPer.Text = string.Empty;
            grdEmpBenefit.DataSource = null;
            grdEmpBenefit.DataBind();
            lblerror.Text = string.Empty;
            lblBenErr.Text = string.Empty;
            lblBenTypeErr.Text = string.Empty;
            lblBenPercentErr.Text = string.Empty;
            lblBenAmountErr.Text = string.Empty;
            txtBenAmount.Enabled = false;
            txtBenPer.Enabled = false;
            divAddbtn.Visible = false;
            divgrdBen.Visible = false;
            lblsalaryMsg.Text = string.Empty;

            Session["EmpId"] = "";
            Session["PageMode"] = "A";
            Session.Remove("dtinsertBenefit");
            GetEmployeeCode();
            if ((string)Session["PageMode"] != "U")
            {
                lblheading.Text = "Add Employee";
            }
        }
        protected void btnClear_Click(object sender, EventArgs e)
        {
            txtEmpName.Text = "";
            txtEmpLaName.Text = "";
            txtEmpFName.Text = "";
            txtEmpEmail.Text = "";
            txtEmpAddress.Text = "";
            txtEmpZipCode.Text = "";
            ddlvaccination.SelectedValue = "0";
            txtCertification.Text = "";
            txtSkills.Text = "";
            txtYOE.Text = "";
            txtMobNo.Text = "";
            txtCNICNo.Text = "";
            dtCNICexpiry.Text = "";
            txtSal.Text = "0";
            txtSal.Enabled = false;
            txtBenPer.Text = "";
            ddlcategory.SelectedValue = "0";
            ddlBen.SelectedValue = "0";
            ddlAvail.SelectedValue = "0";
            lblmsg.Text = "";
            lblerror.Text = string.Empty;

            lblBenErr.Text = string.Empty;
            lblBenTypeErr.Text = string.Empty; 
            lblBenPercentErr.Text = string.Empty;
            lblBenAmountErr.Text = string.Empty;
            if (ddlBenefitType != null)
            {
                ddlBenefitType.SelectedValue = "0";
            }
            if (ddlEmployeeType != null)
            {
                ddlEmployeeType.SelectedValue = "0";
            }
            txtBenAmount.Text = string.Empty;
            txtBenPer.Text = string.Empty;
            grdEmpBenefit.DataSource = null;
            grdEmpBenefit.DataBind();
            Session.Remove("dtinsertBenefit");
            divAddbtn.Visible = false;
            divgrdBen.Visible = false;
            lblsalaryMsg.Text = string.Empty;
            if ((string)Session["PageMode"] != "U")
            {
                lblheading.Text = "Add Employee";
            }
        }
        

        protected void btnList_Click(object sender, EventArgs e)
        {
            ViewState["EmpId"] = "";
            Session["EmpId"] = "";
            Session.Remove("dtinsertBenefit");
            Response.Redirect("EmployeeViewForm.aspx");
        }
        protected void dtValidatorMob_ServerValidate(object source, ServerValidateEventArgs args)
        {
            if (Session["PageMode"].ToString() == "A")
            {
                string empMob = txtMobNo.Text.Trim();
                DataTable dt = insertemployee.FilterEmpCNIC_Mob("", "", empMob);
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
                string empMob = txtMobNo.Text.Trim();
                string EmpCode = txtEmpCode.Text;
                DataTable dt = insertemployee.FilterEmpCNIC_Mob(EmpCode, "", "");
                if (dt.AsEnumerable().Any(row => row.Field<string>("Phone_No") == empMob))
                {
                    args.IsValid = true;
                }
                else
                {
                    DataTable dt1 = insertemployee.FilterEmpCNIC_Mob("", "", empMob);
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
                string empCnic = txtCNICNo.Text.Trim();
                DataTable dt = insertemployee.FilterEmpCNIC_Mob("", empCnic, "");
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
                string empCnic = txtCNICNo.Text.Trim();
                string EmpCode = txtEmpCode.Text;
                DataTable dt = insertemployee.FilterEmpCNIC_Mob(EmpCode, "", "");
                if (dt.AsEnumerable().Any(row => row.Field<string>("Employee_CNIC") == empCnic))
                {
                    args.IsValid = true;
                }
                else
                {
                    DataTable dt1 = insertemployee.FilterEmpCNIC_Mob("", empCnic, "");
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

        public void GetEmployeeBenefitonEdit(int EmployeeId)
        {
            DataTable dt = insertemployee.GetEmployeeBenefitonEdit(EmployeeId);
            if (dt.Rows.Count > 0)
            {
                grdEmpBenefit.DataSource = Session["fromdb"] = dt;
                grdEmpBenefit.DataBind();
                Session["dtinsertBenefit"] = Session["fromdb"];
                divAddbtn.Visible = true;
                divgrdBen.Visible = true;
            }
            else
            {
                divAddbtn.Visible = false;
                divgrdBen.Visible = false;
            }
        }

        protected void ddlEmployeeType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlEmployeeType.SelectedValue == "1")
            {
                txtSal.Text = string.Empty;
                txtSal.Enabled = true;
                divAddbtn.Visible = false;                
            }
            if(ddlEmployeeType.SelectedValue == "2")
            {
                txtSal.Text = "0";
                txtSal.Enabled = false;
                divAddbtn.Visible=true;
            }
            if(ddlEmployeeType.SelectedValue == "0")
            {
                txtSal.Enabled = false;
                txtSal.Text = "0";
                divAddbtn.Visible = false;
            }
        }

        protected void dtValidatorEmpType_ServerValidate(object source, ServerValidateEventArgs args)
        {
            //if (Session["PageMode"].ToString() == "A")
            //{
                string empType = ddlEmployeeType.SelectedValue;

                if (empType == "2")
                {
                    if (grdEmpBenefit.Rows.Count > 0)
                    {
                        if (Session["dtinsertBenefit"] != null)
                        {
                            int flag = 0;
                            DataTable dt = (DataTable)Session["dtinsertBenefit"];
                            foreach (DataRow dtrow in dt.Rows)
                            {
                                string benefitid = dtrow["BenefitId"].ToString();
                                if (benefitid == "3")
                                {
                                    flag = 1;
                                }
                            }
                            if (flag == 0)
                            {
                                dtValidatorEmpType.IsValid = false;
                                dtValidatorEmpType.ErrorMessage = "Please Add Commission Benefit";
                                dtValidatorEmpType.Display = ValidatorDisplay.Dynamic;
                                args.IsValid = false;
                            }
                        }
                    }
                    else
                    {
                        dtValidatorEmpType.IsValid = false;
                        dtValidatorEmpType.ErrorMessage = "Please Add Commission Benefit";
                        dtValidatorEmpType.Display = ValidatorDisplay.Dynamic;
                        args.IsValid = false;
                    }
                    
                }
                else
                {
                    args.IsValid = true;
                }
            //}
            //else if (Session["PageMode"].ToString() == "U")
            //{
            //    string empCnic = txtCNICNo.Text.Trim();
            //    string EmpCode = txtEmpCode.Text;
            //    DataTable dt = insertemployee.FilterEmpCNIC_Mob(EmpCode, "", "");
            //    if (dt.AsEnumerable().Any(row => row.Field<string>("Employee_CNIC") == empCnic))
            //    {
            //        args.IsValid = true;
            //    }
            //    else
            //    {
            //        DataTable dt1 = insertemployee.FilterEmpCNIC_Mob("", empCnic, "");
            //        if (dt1.Rows.Count > 0)
            //        {
            //            dtValidatorCNIC.IsValid = false;
            //            dtValidatorCNIC.ErrorMessage = "CNIC Already Exist";
            //            dtValidatorCNIC.Display = ValidatorDisplay.Dynamic;
            //            args.IsValid = false;
            //        }
            //        else { args.IsValid = true; }
            //    }
            //}
        }
    }
}