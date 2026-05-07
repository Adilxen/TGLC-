using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using MiddleLayer;
using WebGrease.Css.Ast;
using static Salon_Portal.Common.Cls_Common;

namespace Salon_Portal
{
    public partial class DailyClosing : System.Web.UI.Page
    {
        ClosingBAL closebal = new ClosingBAL();
        private int userId;
        private string BranchId;
        protected void Page_Load(object sender, EventArgs e)
        {
            
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];    
            }

            if (!IsPostBack)
            {
                DateTime serverTime = DateTime.Now;
                DateTime userTime = TimeZoneHelper.ConvertToUserTimeZone(serverTime);
                // Set the minimum and maximum date values
                dtVoucherDate.Attributes["min"] = userTime.AddDays(-1).ToString("yyyy-MM-dd");
                dtVoucherDate.Attributes["max"] = userTime.ToString("yyyy-MM-dd");
                dtVoucherDate.Text = userTime.Date.ToString("yyyy-MM-dd");
            }
        }

        protected void txtc1_TextChanged(object sender, EventArgs e)
        {
            if (txtc1.Text != "")
            {
                int c1;
                int d1;
                int t1;
                c1 = Convert.ToInt32(txtc1.Text);
                d1 = Convert.ToInt32(txtd1.Text);
                t1 = c1 * d1;
                txtt1.Text = Convert.ToString(t1);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "focusTxtC2", "document.getElementById('" + txtc2.ClientID + "').focus();", true);
        }

        protected void txtc2_TextChanged(object sender, EventArgs e)
        {
            if (txtc2.Text != "")
            {
                int c2;
                int d2;
                int t2;
                c2 = Convert.ToInt32(txtc2.Text);
                d2 = Convert.ToInt32(txtd2.Text);
                t2 = c2 * d2;
                txtt2.Text = Convert.ToString(t2);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "focusTxtC3", "document.getElementById('" + txtc3.ClientID + "').focus();", true);
        }

        protected void txtc3_TextChanged(object sender, EventArgs e)
        {
            if (txtc3.Text != "")
            {
                int c3;
                int d3;
                int t3;
                c3 = Convert.ToInt32(txtc3.Text);
                d3 = Convert.ToInt32(txtd3.Text);
                t3 = c3 * d3;
                txtt3.Text = Convert.ToString(t3);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "focusTxtC4", "document.getElementById('" + txtc4.ClientID + "').focus();", true);
        }

        protected void txtc4_TextChanged(object sender, EventArgs e)
        {
            if (txtc4.Text != "")
            {
                int c4;
                int d4;
                int t4;
                c4 = Convert.ToInt32(txtc4.Text);
                d4 = Convert.ToInt32(txtd4.Text);
                t4 = c4 * d4;
                txtt4.Text = Convert.ToString(t4);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "focusTxtC5", "document.getElementById('" + txtc5.ClientID + "').focus();", true);
        }

        protected void txtc5_TextChanged(object sender, EventArgs e)
        {
            if (txtc5.Text != "")
            {
                int c5;
                int d5;
                int t5;
                c5 = Convert.ToInt32(txtc5.Text);
                d5 = Convert.ToInt32(txtd5.Text);
                t5 = c5 * d5;
                txtt5.Text = Convert.ToString(t5);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "focusTxtC6", "document.getElementById('" + txtc6.ClientID + "').focus();", true);
        }

        protected void txtc6_TextChanged(object sender, EventArgs e)
        {
            if (txtc6.Text != "")
            {
                int c6;
                int d6;
                int t6;
                c6 = Convert.ToInt32(txtc6.Text);
                d6 = Convert.ToInt32(txtd6.Text);
                t6 = c6 * d6;
                txtt6.Text = Convert.ToString(t6);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "focusTxtC7", "document.getElementById('" + txtc7.ClientID + "').focus();", true);
        }

        protected void txtc7_TextChanged(object sender, EventArgs e)
        {
            if (txtc7.Text != "")
            {
                int c7;
                int d7;
                int t7;
                c7 = Convert.ToInt32(txtc7.Text);
                d7 = Convert.ToInt32(txtd7.Text);
                t7 = c7 * d7;
                txtt7.Text = Convert.ToString(t7);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "focusTxtC8", "document.getElementById('" + txtc8.ClientID + "').focus();", true);
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtc1.Text = string.Empty;
            txtc2.Text = string.Empty; 
            txtc3.Text = string.Empty;
            txtc4.Text = string.Empty;
            txtc5.Text = string.Empty;
            txtc6.Text = string.Empty;
            txtc7.Text = string.Empty;
            txtc8.Text = string.Empty;
            txtc9.Text = string.Empty;
            txtc10.Text = string.Empty;

            txtt1.Text = "0";
            txtt2.Text = "0";
            txtt3.Text = "0";
            txtt4.Text = "0";
            txtt5.Text = "0";
            txtt6.Text = "0";
            txtt7.Text = "0";
            txtt8.Text = "0";
            txtt9.Text = "0";
            txtt10.Text = "0";

            lblerrMessage.Text = string.Empty;
            lblerrMessage.Visible = false;

            lblMsg.Text = string.Empty;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            lblMsg.Text = string.Empty;
            DateTime closingDate;
            if (!DateTime.TryParse(dtVoucherDate.Text, out closingDate))
            {
                // Handle invalid date, e.g., show error message or set a default value
                closingDate = DateTime.Now;  // Default to current date if invalid
            }

            DataTable dtclosing = closebal.Getcashclosing(Convert.ToInt32(Session["UserBranch"]), closingDate.Date, closingDate.Date);

            if (dtclosing.Rows.Count == 0)
            {
                lblMsg.Text = "No cash closing record found for the selected date.";
                return;
            }

            // Prefer column name access to avoid brittle index usage
            object rawValue = dtclosing.Rows[0]["Cash_Closing"];
            if (rawValue == null || rawValue == DBNull.Value)
            {
                lblMsg.Text = "Cash closing value is missing.";
                return;
            }

            decimal cashClosingDecimal;
            try
            {
                cashClosingDecimal = Convert.ToDecimal(rawValue);
            }
            catch (Exception)
            {
                lblMsg.Text = "Unable to read cash closing value.";
                return;
            }

            if (txtc1.Text != "" && txtc2.Text != "" && txtc3.Text != "" && txtc4.Text != "" && txtc5.Text != "" && txtc6.Text != "" && txtc7.Text != "" && txtc8.Text != ""
                && txtc9.Text != "" && txtc10.Text != "")
            {
                lblerrMessage.Text = string.Empty;
                lblerrMessage.Visible = false;

                DataTable dt = closebal.GetClosing(closingDate, Convert.ToInt32(Session["UserBranch"]));

                if (dt.Rows.Count > 0)
                {
                    lblMsg.Text = string.Empty;
                    lblerrMessage.Text = "Closing Details Already Exist";
                    lblerrMessage.Visible = true;
                    return;
                }

                int value5000 = Convert.ToInt32(txtc1.Text) * 5000;
                int value1000 = Convert.ToInt32(txtc2.Text) * 1000;
                int value500 = Convert.ToInt32(txtc3.Text) * 500;
                int value100 = Convert.ToInt32(txtc4.Text) * 100;
                int value50 = Convert.ToInt32(txtc5.Text) * 50;
                int value20 = Convert.ToInt32(txtc6.Text) * 20;
                int value10 = Convert.ToInt32(txtc7.Text) * 10;
                int value5 = Convert.ToInt32(txtc8.Text) * 5;
                int value2 = Convert.ToInt32(txtc9.Text) * 2;
                int value1 = Convert.ToInt32(txtc10.Text) * 1;

                int totalcashclosing = (value5000 + value1000 + value500 + value100 + value50 + value20 + value10 + value5 + value2 + value1);

                decimal totalCashClosingDecimal = Convert.ToDecimal(totalcashclosing);
                if (totalCashClosingDecimal != cashClosingDecimal)
                {
                    lblMsg.Text = $"Cash closing and denomination do not match. Cash Closing: {cashClosingDecimal}";
                    return;
                }


                closebal.InsertClosing(closingDate, Convert.ToInt32(txtc1.Text), Convert.ToInt32(txtc2.Text), Convert.ToInt32(txtc3.Text), Convert.ToInt32(txtc4.Text), Convert.ToInt32(txtc5.Text), Convert.ToInt32(txtc6.Text), Convert.ToInt32(txtc7.Text), Convert.ToInt32(txtc8.Text), Convert.ToInt32(txtc9.Text), Convert.ToInt32(txtc10.Text), 0, Convert.ToInt32(Session["UserBranch"]), Convert.ToInt32(Session["User_Id"]));


                txtc1.Text = string.Empty;
                txtc2.Text = string.Empty;
                txtc3.Text = string.Empty;
                txtc4.Text = string.Empty;
                txtc5.Text = string.Empty;
                txtc6.Text = string.Empty;
                txtc7.Text = string.Empty;
                txtc8.Text = string.Empty;
                txtc9.Text = string.Empty;
                txtc10.Text = string.Empty;

                txtt1.Text = "0";
                txtt2.Text = "0";
                txtt3.Text = "0";
                txtt4.Text = "0";
                txtt5.Text = "0";
                txtt6.Text = "0";
                txtt7.Text = "0";
                txtt8.Text = "0";
                txtt9.Text = "0";
                txtt10.Text = "0";

                lblerrMessage.Text = string.Empty;
                lblerrMessage.Visible = false;

                lblMsg.Text = $"Closing Save Successfully";
            }
            else
            {
                lblerrMessage.Text = "Insert All Denomination Counts";
                lblerrMessage.Visible = true;
            }
        }


        protected void txtc8_TextChanged(object sender, EventArgs e)
        {
            if (txtc8.Text != "")
            {
                int c8;
                int d8;
                int t8;
                c8 = Convert.ToInt32(txtc8.Text);
                d8 = Convert.ToInt32(txtd8.Text);
                t8 = c8 * d8;
                txtt8.Text = Convert.ToString(t8);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "focusTxtC9", "document.getElementById('" + txtc9.ClientID + "').focus();", true);
        }

        protected void txtc9_TextChanged(object sender, EventArgs e)
        {
            if (txtc9.Text != "")
            {
                int c9;
                int d9;
                int t9;
                c9 = Convert.ToInt32(txtc9.Text);
                d9 = Convert.ToInt32(txtd9.Text);
                t9 = c9 * d9;
                txtt9.Text = Convert.ToString(t9);
            }
            ScriptManager.RegisterStartupScript(this, this.GetType(), "focusTxtC10", "document.getElementById('" + txtc10.ClientID + "').focus();", true);
        }

        protected void txtc10_TextChanged(object sender, EventArgs e)
        {
            if (txtc10.Text != "")
            {
                int c10;
                int d10;
                int t10;
                c10 = Convert.ToInt32(txtc10.Text);
                d10 = Convert.ToInt32(txtd10.Text);
                t10 = c10 * d10;
                txtt10.Text = Convert.ToString(t10);
            }
        }
    }
}
