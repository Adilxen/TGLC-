using DataAccessLayer;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using MiddleLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Web;
using System.Web.Services;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.HtmlControls;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TreeView;

namespace Salon_Portal
{
    public partial class Home : System.Web.UI.Page
    {
        SeatBL seatbl = new SeatBL();
        UserInsertBL userbranchget = new UserInsertBL();
        private string BranchId;
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!Page.IsPostBack)
            {
                bool deleteAllowed = Session["DeleteForm_Permissions"] as bool? ?? false;


                Debug.WriteLine("===========DeleteForm_Permissions========" + deleteAllowed);
                GetBranch();
                // LoadCurrentAndUpcomingQue(); // SP call stopped
            }

            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                hiddenField.Value = Session["UserBranch"]?.ToString();
                // Set hidden branch ID for JavaScript access
                if (ddlbranch.SelectedValue != null && ddlbranch.SelectedValue != "0" && ddlbranch.SelectedValue != "")
                {
                    hiddenBranchId.Value = ddlbranch.SelectedValue;
                }
                else
                {
                    hiddenBranchId.Value = Session["UserBranch"]?.ToString() ?? "1";
                }
                
                if (Session["UserBranch"].ToString() == "0")
                {
                    divddlbranch.Visible = true;
                    divbtnReports.Visible = true;
                    ddlbranch.Enabled = true;
                }
                else
                {
                    BranchId = (string)Session["UserBranch"];
                    ddlbranch.SelectedValue = Convert.ToString(BranchId);
                }
            }
            else
            {
                hiddenBranchId.Value = "1"; // Default branch
            }
            lblBranchErr.Visible = false;
            if (ddlbranch.SelectedValue != "0")
            {

                DataTable dtseat = seatbl.GetSeats(Convert.ToInt32(ddlbranch.SelectedValue));
                foreach (DataRow row in dtseat.Rows)
                {
                    int SeatId = Convert.ToInt32(row["Seat_Id"]);
                    //int SeatId = Convert.ToInt32(row["Seat_Number"]);
                    //string SeatNo = row["Seat_Number"].ToString();
                    string SeatNo = row["Seat_Number"].ToString();
                    int branch = Convert.ToInt32(ddlbranch.SelectedValue);
                    Button btnseat = new Button();
                    btnseat.ID = "btnseat_" + branch + SeatId;
                    btnseat.Text = "Seat No " + SeatNo;
                    btnseat.Click += new EventHandler(btnseat_Click);
                    btnseat.CssClass = "btn btn-primary";
                    btnseat.Style["width"] = "140px";
                    btnseat.BackColor = System.Drawing.Color.Black;
                    int cardSeatId = Convert.ToInt32(row["Seat_Id"]);
                    //int cardSeatId = Convert.ToInt32(row["Seat_Number"]);
                    Panel card = new Panel();
                    card.ID = "cardSeat_" + branch + cardSeatId;
                    card.CssClass = string.Empty;
                    card.CssClass = "card custom-card-width mr-2 vacant-card";
                    

                    Panel cardBody = new Panel();
                    cardBody.ID = "cardBody_" + branch + cardSeatId;
                    cardBody.CssClass = string.Empty;
                    cardBody.CssClass = "card-body";
                    cardBody.CssClass = "card-body d-flex flex-column justify-content-center align-items-center";

                    cardBody.Controls.Add(btnseat);

                    //Literal titleLiteral = new Literal();
                    //titleLiteral.Text = $"<h5 class=\"card-title\">{"Seat" + cardSeatId}</h5>";

                    Literal textLiteral = new Literal();
                    textLiteral.ID = "textLiteral_" + branch + cardSeatId;
                    textLiteral.Text = $"<p class=\"card-text\">{"Vacant"}</p>";
                    //cardBody.Controls.Add(titleLiteral);
                    cardBody.Controls.Add(textLiteral);
                    card.Controls.Add(cardBody);
                    cardContainer.Controls.Add(card);

                }                
                checkStatusChange();
            }
            else
            {
                //if (ddlbranch.SelectedValue == "0")
                //{
                //    lblBranchErr.Visible = true;
                //    lblBranchErr.Text = "Please Select Branch";
                //}
                return;
            }

        }

        protected void btnseat_Click(object sender, EventArgs e)
        {
            Button clickedbutton = (Button)sender;
            int branch = Convert.ToInt32(ddlbranch.SelectedValue);
            int seatid = Convert.ToInt32(clickedbutton.ID.Replace("btnseat_" + branch, ""));
            if (ddlbranch.SelectedValue == "1")
            {
                List<string> selectedSeatsBranch1 = (List<string>)Session["SelectedSeats" + 1];
                if (selectedSeatsBranch1 == null)
                {
                    selectedSeatsBranch1 = new List<string>();
                }

                if (!selectedSeatsBranch1.Contains("SessionSeat_" + seatid))
                {
                    // Add the seat ID to the session variable
                    selectedSeatsBranch1.Add("SessionSeat_" + seatid);
                }
                else
                {
                    selectedSeatsBranch1.Remove("SessionSeat_" + seatid);
                    selectedSeatsBranch1.Add("SessionSeat_" + seatid);
                }

                // Save the updated list back to the session
                Session["SelectedSeats" + 1] = selectedSeatsBranch1;
            }
            else if (ddlbranch.SelectedValue == "2")
            {
                List<string> selectedSeatsBranch2 = (List<string>)Session["SelectedSeats" + 2];
                if (selectedSeatsBranch2 == null)
                {
                    selectedSeatsBranch2 = new List<string>();
                }

                if (!selectedSeatsBranch2.Contains("SessionSeat_" + seatid))
                {
                    // Add the seat ID to the session variable
                    selectedSeatsBranch2.Add("SessionSeat_" + seatid);
                }
                else
                {
                    selectedSeatsBranch2.Remove("SessionSeat_" + seatid);
                    selectedSeatsBranch2.Add("SessionSeat_" + seatid);
                }

                // Save the updated list back to the session
                Session["SelectedSeats" + 2] = selectedSeatsBranch2;
            }

            if (Session["SeatM_" + seatid + branch] != null)
            {
                Session.Remove("PageMode");
                Session["PageMode" + seatid + branch] = Convert.ToChar("E");
                // Find the corresponding card based on the seatId
                Panel card = cardContainer.FindControl("cardSeat_" + branch + seatid) as Panel;

                if (card != null)
                {
                    // Update the card status to "Busy"
                    Panel cardBody = card.FindControl("cardBody_" + branch + seatid) as Panel;
                    if (cardBody != null)
                    {
                        Literal textLiteral = cardBody.FindControl("textLiteral_" + branch + seatid) as Literal;
                        if (textLiteral != null)
                        {
                            textLiteral.Text = "Busy";
                        }
                    }
                }
            }
            Session["seatbranch"] = branch;
            Session["seatid"] = seatid;
            Session.Remove("PageMode");
            Session.Remove("dtinsertsale");
            Session.Remove("dtinsertproducts");
            Response.Redirect("AddServiceSale.aspx?ditaes=" + seatid + branch);
        }

        protected void btnAddServiceSale_Click(object sender, EventArgs e)
        {
            int branch = 0;
            if (ddlbranch.SelectedValue != null && ddlbranch.SelectedValue != "0" && ddlbranch.SelectedValue != "")
            {
                branch = Convert.ToInt32(ddlbranch.SelectedValue);
            }
            else if (Session["UserBranch"] != null && Session["UserBranch"].ToString() != "0")
            {
                branch = Convert.ToInt32(Session["UserBranch"]);
            }
            else
            {
                // Default to branch 1 if no branch is selected
                branch = 1;
            }

            // Use default seatid = 0 when no seat is selected (same as btnseat_Click logic)
            int seatid = 0;

            // Set session variables exactly like btnseat_Click
            Session["seatbranch"] = branch;
            Session["seatid"] = seatid;
            Session.Remove("PageMode");
            Session.Remove("dtinsertsale");
            Session.Remove("dtinsertproducts");
            
            // Redirect with same format as btnseat_Click
            Response.Redirect("AddServiceSale.aspx?ditaes=" + seatid + branch);
        }
       
        public void checkStatusChange()
        {

            int branch = Convert.ToInt32(ddlbranch.SelectedValue);
            
                if (ddlbranch.SelectedValue == "1")
                {
                DataTable dt = seatbl.GetSeats(Convert.ToInt32(ddlbranch.SelectedValue));

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    int seatIdd = Convert.ToInt32(dt.Rows[i]["Seat_Id"]);

                    Panel card = cardContainer.FindControl("cardSeat_" + branch + seatIdd) as Panel;
                    if (card != null)
                    {
                        // Find the card body and textLiteral and update their content as needed
                        Panel cardBody = card.FindControl("cardBody_" + branch + seatIdd) as Panel;
                        Literal textLiteral = cardBody.FindControl("textLiteral_" + branch + seatIdd) as Literal;
                        if (textLiteral != null)
                        {
                            textLiteral.Text = "Vacant";
                            card.CssClass = "card custom-card-width mr-2 vacant-card";
                        }
                    }
                }

                List<string> selectedSeatsBranch1 = (List<string>)Session["SelectedSeats" + 1];
                if (selectedSeatsBranch1 != null)
                {
                    foreach (string seatIdWithPrefix in selectedSeatsBranch1)
                    {
                        int seatId = Convert.ToInt32(seatIdWithPrefix.Replace("SessionSeat_", ""));
                        //string postfix = (string)(seatIdWithPrefix.Replace("SessionSeat_", ""));
                        //int seatId = int.Parse(postfix[0].ToString());

                        if (Session["SeatM_" + seatId + branch] != null)
                        {
                            Panel card = cardContainer.FindControl("cardSeat_" + branch + seatId) as Panel;
                            if (card != null)
                            {
                                // Find the card body and textLiteral and update their content as needed
                                Panel cardBody = card.FindControl("cardBody_" + branch + seatId) as Panel;
                                Literal textLiteral = cardBody.FindControl("textLiteral_" + branch + seatId) as Literal;
                                if (textLiteral != null)
                                {
                                    textLiteral.Text = "Busy";
                                    card.CssClass = "card custom-card-width mr-2 busy-card";
                                }
                            }
                        }
                        else
                        {
                            DataTable dt1 = seatbl.GetSeats(Convert.ToInt32(ddlbranch.SelectedValue));

                            for (int i = 0; i < dt1.Rows.Count; i++)
                            {
                                int seatIdd = Convert.ToInt32(dt1.Rows[i]["Seat_Id"]);

                                Panel card = cardContainer.FindControl("cardSeat_" + branch + seatIdd) as Panel;
                                if (card != null)
                                {
                                    // Find the card body and textLiteral and update their content as needed
                                    Panel cardBody = card.FindControl("cardBody_" + branch + seatIdd) as Panel;
                                    Literal textLiteral = cardBody.FindControl("textLiteral_" + branch + seatIdd) as Literal;
                                    if (textLiteral != null)
                                    {
                                        textLiteral.Text = "Vacant";
                                        card.CssClass = "card custom-card-width mr-2 vacant-card";
                                    }
                                }
                            }
                            //int branchid = Convert.ToInt32(ddlbranch.SelectedValue);
                            List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                            if (selectedSeats != null)
                            {
                                foreach (string seatIdPrefix in selectedSeats)
                                {
                                    int seatIdmaster = Convert.ToInt32(seatIdPrefix.Replace("SessionSeat_", ""));
                                    
                                    if (Session["SeatM_" + seatIdmaster + branch] != null)
                                    {
                                        Panel card = cardContainer.FindControl("cardSeat_" + branch + seatIdmaster) as Panel;
                                        if (card != null)
                                        {
                                            // Find the card body and textLiteral and update their content as needed
                                            Panel cardBody = card.FindControl("cardBody_" + branch + seatIdmaster) as Panel;
                                            Literal textLiteral = cardBody.FindControl("textLiteral_" + branch + seatIdmaster) as Literal;
                                            if (textLiteral != null)
                                            {
                                                textLiteral.Text = "Busy";
                                                card.CssClass = "card custom-card-width mr-2 busy-card";
                                            }
                                        }
                                    }
                                }
                            }

                        }
                    }
                }
                else
                {
                    List<string> selectedSeatsBranch2 = (List<string>)Session["SelectedSeats" + 1];
                    if (selectedSeatsBranch2 == null)
                    {
                        DataTable dt1 = seatbl.GetSeats(Convert.ToInt32(ddlbranch.SelectedValue));

                        for (int i = 0; i < dt1.Rows.Count; i++)
                        {
                            int seatId = Convert.ToInt32(dt1.Rows[i]["Seat_Id"]);

                            Panel card = cardContainer.FindControl("cardSeat_" + 2 + seatId) as Panel;
                            if (card != null)
                            {
                                // Find the card body and textLiteral and update their content as needed
                                Panel cardBody = card.FindControl("cardBody_" + 2 + seatId) as Panel;
                                Literal textLiteral = cardBody.FindControl("textLiteral_" + 2 + seatId) as Literal;
                                if (textLiteral != null)
                                {
                                    textLiteral.Text = "Vacant";
                                    card.CssClass = "card custom-card-width mr-2 vacant-card";
                                }
                            }
                        }
                    }
                }
            }
            else if (ddlbranch.SelectedValue == "2")
            {
                DataTable dt = seatbl.GetSeats(Convert.ToInt32(ddlbranch.SelectedValue));

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    int seatIdd = Convert.ToInt32(dt.Rows[i]["Seat_Id"]);

                    Panel card = cardContainer.FindControl("cardSeat_" + branch + seatIdd) as Panel;
                    if (card != null)
                    {
                        // Find the card body and textLiteral and update their content as needed
                        Panel cardBody = card.FindControl("cardBody_" + branch + seatIdd) as Panel;
                        Literal textLiteral = cardBody.FindControl("textLiteral_" + branch + seatIdd) as Literal;
                        if (textLiteral != null)
                        {
                            textLiteral.Text = "Vacant";
                            card.CssClass = "card custom-card-width mr-2 vacant-card";
                        }
                    }
                }
                List<string> selectedSeatsBranch2 = (List<string>)Session["SelectedSeats" + 2];
                if (selectedSeatsBranch2 != null)
                {
                    foreach (string seatIdWithPrefix in selectedSeatsBranch2)
                    {
                        int seatId = Convert.ToInt32(seatIdWithPrefix.Replace("SessionSeat_", ""));
                        if (Session["SeatM_" + seatId + branch] != null)
                        {
                            Panel card = cardContainer.FindControl("cardSeat_" + branch + seatId) as Panel;
                            if (card != null)
                            {
                                // Find the card body and textLiteral and update their content as needed
                                Panel cardBody = card.FindControl("cardBody_" + branch + seatId) as Panel;
                                Literal textLiteral = cardBody.FindControl("textLiteral_" + branch + seatId) as Literal;
                                if (textLiteral != null)
                                {
                                    textLiteral.Text = "Busy";
                                    card.CssClass = "card custom-card-width mr-2 busy-card";
                                }
                            }
                        }
                        else
                        {
                            DataTable dt1 = seatbl.GetSeats(Convert.ToInt32(ddlbranch.SelectedValue));

                            for (int i = 0; i < dt1.Rows.Count; i++)
                            {
                                int seatIdd = Convert.ToInt32(dt1.Rows[i]["Seat_Id"]);

                                Panel card = cardContainer.FindControl("cardSeat_" + branch + seatIdd) as Panel;
                                if (card != null)
                                {
                                    // Find the card body and textLiteral and update their content as needed
                                    Panel cardBody = card.FindControl("cardBody_" + branch + seatIdd) as Panel;
                                    Literal textLiteral = cardBody.FindControl("textLiteral_" + branch + seatIdd) as Literal;
                                    if (textLiteral != null)
                                    {
                                        textLiteral.Text = "Vacant";
                                        card.CssClass = "card custom-card-width mr-2 vacant-card";
                                    }
                                }
                            }
                            //int branchid = Convert.ToInt32(ddlbranch.SelectedValue);
                            List<string> selectedSeats = (List<string>)Session["SelectedSeats" + branch];
                            if (selectedSeats != null)
                            {
                                foreach (string seatIdPrefix in selectedSeats)
                                {
                                    int seatIdmaster = Convert.ToInt32(seatIdPrefix.Replace("SessionSeat_", ""));

                                    if (Session["SeatM_" + seatIdmaster + branch] != null)
                                    {
                                        Panel card = cardContainer.FindControl("cardSeat_" + branch + seatIdmaster) as Panel;
                                        if (card != null)
                                        {
                                            // Find the card body and textLiteral and update their content as needed
                                            Panel cardBody = card.FindControl("cardBody_" + branch + seatIdmaster) as Panel;
                                            Literal textLiteral = cardBody.FindControl("textLiteral_" + branch + seatIdmaster) as Literal;
                                            if (textLiteral != null)
                                            {
                                                textLiteral.Text = "Busy";
                                                card.CssClass = "card custom-card-width mr-2 busy-card";
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                }
                else
                {
                    List<string> selectedSeatsBranch1 = (List<string>)Session["SelectedSeats" + 2];
                    if (selectedSeatsBranch1 == null)
                    {
                        DataTable dt1 = seatbl.GetSeats(Convert.ToInt32(ddlbranch.SelectedValue));
                        
                        for(int i = 0 ; i < dt1.Rows.Count; i++)
                        {
                            int seatId = Convert.ToInt32(dt1.Rows[i]["Seat_Id"]);

                            Panel card = cardContainer.FindControl("cardSeat_" + 2 + seatId) as Panel;
                            if (card != null)
                            {
                                // Find the card body and textLiteral and update their content as needed
                                Panel cardBody = card.FindControl("cardBody_" + 2 + seatId) as Panel;
                                Literal textLiteral = cardBody.FindControl("textLiteral_" + 2 + seatId) as Literal;
                                if (textLiteral != null)
                                {
                                    textLiteral.Text = "Vacant";
                                    card.CssClass = "card custom-card-width mr-2 vacant-card";
                                }
                            }
                        }
                    }
                }
            }
        }
        public void GetBranch()
        {
            DataTable dt = userbranchget.GetBranch();
            DataRow dr = dt.NewRow();
            dr["Branch_Name"] = "Please Select An Option";
            dr["Id"] = 0;
            dt.Rows.InsertAt(dr, 0);
            ddlbranch.DataSource = dt;
            ddlbranch.DataTextField = "Branch_Name";
            ddlbranch.DataValueField = "Id";
            ddlbranch.DataBind();
        }

        protected void btnAddBooking_Click(object sender, EventArgs e)
        {
            Response.Redirect("BookingForm.aspx");
        }

        protected void ddlbranch_SelectedIndexChanged(object sender, EventArgs e)//added this due to 558
        {
            if(ddlbranch.SelectedValue != "0")
            {
                Session["SuperAdminBranch"] = ddlbranch.SelectedValue;
                hiddenBranchId.Value = ddlbranch.SelectedValue; // Update hidden field for JavaScript
            }            
        }

        protected void btnReports_Click(object sender, EventArgs e)
        {
            Response.Redirect("ReportingDashBoard.aspx");
        }

        private void LoadCurrentAndUpcomingQue()
        {
            // SP call stopped - GetCurrentAndUpcomingQue
            // TimeZoneInfo pkTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time");
            // DateTime pkTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, pkTimeZone);
            // SeatBL bll = new SeatBL();
            // System.Data.DataSet ds = bll.GetCurrentAndUpcomingQue(pkTime.Date);

            if (lblCurrentQue != null && lblUpcomingQue != null)
            {
                // if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                // {
                //     string current = ds.Tables[0].Rows[0]["Current No in Progress"].ToString();
                //     string upcoming = ds.Tables[0].Rows[0]["Upcoming Que No"].ToString();

                //     lblCurrentQue.Text = "Current No In Progress: " + current;
                //     lblUpcomingQue.Text = "Upcoming Que No: " + upcoming;
                // }
                // else
                // {
                    lblCurrentQue.Text = "Current No In Progress: N/A";
                    lblUpcomingQue.Text = "Upcoming Que No: N/A";
                // }
            }
        }

        [WebMethod(EnableSession = true)]
        public static object SetAddServiceSaleSession(string branchStr, string seatidStr)
        {
            try
            {
                int branch = 0;
                int seatid = 0;

                // Parse branch
                if (!string.IsNullOrEmpty(branchStr) && branchStr != "0")
                {
                    int.TryParse(branchStr, out branch);
                }

                // If branch is still 0, try to get from session
                if (branch == 0)
                {
                    HttpContext context = HttpContext.Current;
                    if (context != null && context.Session != null && context.Session["UserBranch"] != null)
                    {
                        string userBranch = context.Session["UserBranch"].ToString();
                        if (userBranch != "0")
                        {
                            int.TryParse(userBranch, out branch);
                        }
                    }
                }

                // Default to branch 1 if still 0
                if (branch == 0)
                {
                    branch = 1;
                }

                // Parse seatid
                int.TryParse(seatidStr, out seatid);

                // Set session variables
                HttpContext context2 = HttpContext.Current;
                if (context2 != null && context2.Session != null)
                {
                    context2.Session["seatbranch"] = branch;
                    context2.Session["seatid"] = seatid;
                    context2.Session.Remove("PageMode");
                    context2.Session.Remove("dtinsertsale");
                    context2.Session.Remove("dtinsertproducts");
                }

                // Return redirect URL
                return new { success = true, redirectUrl = "AddServiceSale.aspx?ditaes=" + seatid + branch };
            }
            catch (Exception ex)
            {
                return new { success = false, error = ex.Message };
            }
        }
    }
}