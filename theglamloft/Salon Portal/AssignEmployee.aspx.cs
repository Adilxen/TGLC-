using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MiddleLayer;
using static Salon_Portal.Common.Cls_Common;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Salon_Portal
{
    public partial class AssignEmployee : System.Web.UI.Page
    {
        EmployeeAssignBL eabl = new EmployeeAssignBL();
        private int userId;
        private string BranchId;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];

                if (Session["UserBranch"].ToString() == "0")
                {
                    ddlBranch.Enabled = true;
                }
                else
                {
                    BranchId = (string)Session["UserBranch"];
                    ddlBranch.SelectedValue = Convert.ToString(BranchId);
                }
            }

            if (Session["Msg"] != null)
            {
                lblError.Text = Session["Msg"].ToString();
                lblError.ForeColor = System.Drawing.Color.FromName(Session["MsgColor"].ToString());

                Session.Remove("Msg");
                Session.Remove("MsgColor");
            }

            if (!IsPostBack)
            {
                TimeZoneInfo pkTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time");
                DateTime pkTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, pkTimeZone);
                txtDate.Attributes["min"] = pkTime.ToString("yyyy-MM-dd");
                SetBarcodeFieldState();
                GetBranch();
                GetServicePerson();
                LoadQueList();
            }
        }


        protected void ddlMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetBarcodeFieldState();
        }

        private void SetBarcodeFieldState()
        {
            bool isManual = ddlMode.SelectedValue == "2";

            txtBarcode.Enabled = !isManual;
            txtCustomerPhone.Enabled = isManual;
            txtCustomerName.Enabled = isManual;

            // Manage barcode validator
            rfvBarcode.Enabled = !isManual;

            if (isManual)
            {
                txtCustomerPhone.Text = "+92";
                txtBarcode.Text = string.Empty;
            }
            else
            {
                txtCustomerPhone.Text = string.Empty;
            }

            ScriptManager.RegisterStartupScript(this, this.GetType(), "initPlus92Script",
                "initPlus92(document.getElementById('" + txtCustomerPhone.ClientID + "'));", true);
        }

        public void GetBranch()
        {
            try
            {
                DataTable dt = eabl.GetBranch(Convert.ToInt32(BranchId).ToString());
                // Create a new row for the "Please select" option
                DataRow dr = dt.NewRow();
                // Insert the new row at the top of the DataTable
                dt.Rows.InsertAt(dr, 0);
                ddlBranch.DataSource = dt;
                ddlBranch.DataTextField = "Branch_Name";
                ddlBranch.DataValueField = "Id";
                ddlBranch.DataBind();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void GetServicePerson()
        {
            DataTable dt = eabl.GetServicePerson(Convert.ToInt32(BranchId));
            DataRow dr = dt.NewRow();
            dr["Employee_Name"] = "Please Select";
            dr["Employee_id"] = "0";
            dt.Rows.InsertAt(dr, 0);
            ddlServicePerson.DataSource = dt;
            ddlServicePerson.DataTextField = "Employee_Name";
            ddlServicePerson.DataValueField = "Employee_id";
            ddlServicePerson.DataBind();
        }


        protected void txtBarcode_TextChanged(object sender, EventArgs e)
        {
            if (txtBarcode.Text != "")
            {
                txtBarcode.Focus();
                string data = txtBarcode.Text;
                string[] splitData = data.Split(':');
                string empid = splitData[0];
                string qrdatetimestring = string.Join(":", splitData.Skip(1));

                DateTime qrDateTime = DateTime.ParseExact(qrdatetimestring, "yyyy-MM-dd HH:mm:ss", null);

                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);

                //User Server Time In Local Env
                //Use UserTime in Dep Env

                string customerid = txtBarcode.Text;
                if (!string.IsNullOrEmpty(customerid))
                {
                    DataTable dt = eabl.GetCustomer(Convert.ToInt32(empid));
                    if (dt.Rows.Count > 0)
                    {
                        DataRow row = dt.Rows[0];
                        txtCustomerPhone.Text = row["Mobile_No"].ToString();
                        txtCustomerName.Text = row["Customer_Name"].ToString();
                    }
                }
            }

        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            Reset();
        }

        public void Reset()
        {
            txtBarcode.Text = string.Empty;
            txtCustomerName.Text = string.Empty;
            if (ddlMode.SelectedValue == "1")
            {
                txtCustomerPhone.Text = string.Empty;
            }
            if (ddlMode.SelectedValue == "2")
            {
                txtCustomerPhone.Text = "+92";
            }
            txtDate.Text = string.Empty;
            ddlServicePerson.SelectedIndex = 0;

        }

        protected void txtCustomerPhone_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = eabl.GetCustomerbyphone(txtCustomerPhone.Text);
            if (dt.Rows.Count > 0)
            {
                txtCustomerName.Text = dt.Rows[0]["Customer_Name"].ToString();
            }
        }

        protected async void btnSave_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                if (Page.IsValid)
                {
                    string result = eabl.Savedata(
                        txtCustomerName.Text,
                        txtCustomerPhone.Text,
                        txtDate.Text,
                        Convert.ToInt32(ddlServicePerson.SelectedValue),
                        Convert.ToInt32(ddlBranch.SelectedValue),
                        Convert.ToInt32(userId)
                    );

                    if (result == "Success")
                    {
                        lblError.Text = "Saved successfully!";
                        lblError.ForeColor = System.Drawing.Color.Green;
                        
                        LoadQueList();

                        int selectedEmpId = Convert.ToInt32(ddlServicePerson.SelectedValue);
                        DataTable dt = eabl.GetServicePersonCode(selectedEmpId);
                        if (dt.Rows.Count > 0)
                        {
                            string empCode = dt.Rows[0]["db_EmployeeCode"].ToString();
                            await CallForcedTurnApiAsync(empCode);
                        }

                        Response.Redirect(Request.RawUrl, false);
                        Context.ApplicationInstance.CompleteRequest();
                        Reset();
                        return;
                    }
                    else
                    {
                        lblError.Text = result;
                        lblError.ForeColor = System.Drawing.Color.Red;
                    }

                }
            }
        }

        private void LoadQueList()
        {
            DataTable dt = eabl.GetTodaysQueList(Convert.ToInt32(BranchId), DateTime.Today); // Create this method in your BL
            gvQueList.DataSource = dt;
            gvQueList.DataBind();
        }

        public async Task CallForcedTurnApiAsync(string employeeCode)
        {
            using (HttpClient client = new HttpClient())
            {
                var apiUrl = "https://attendance-system-mauve.vercel.app/api/RoundRobin/Barber/ForcedTurn";

                // Construct JSON body
                var jsonBody = $"{{\"EmployeeCode\":\"{employeeCode}\"}}";
                var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                // Send POST request
                HttpResponseMessage response = await client.PostAsync(apiUrl, content);

                if (response.IsSuccessStatusCode)
                {
                    string result = await response.Content.ReadAsStringAsync();
                    // Handle success
                    // e.g. show message or log result
                }
                else
                {
                    string error = await response.Content.ReadAsStringAsync();
                    // Handle failure
                }
            }
        }



    }
}