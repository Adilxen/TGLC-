using MiddleLayer;
using Salon_Portal.Common;
using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Salon_Portal
{
    public partial class BookingviewForm : System.Web.UI.Page
    {
        BookingViewBL bookingBL = new BookingViewBL();
        private int userId;
        private string BranchId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User_Id"] != null && Session["UserBranch"] != null)
            {
                userId = (int)Session["User_Id"];
                BranchId = (string)Session["UserBranch"];
            }

            if (!Page.IsPostBack)
            {
                GetBookings(Convert.ToInt32(BranchId));
                GetPageNo();
                GetTotalRecords();
            }
        }

        public void GetBookings(int BranchId)
        {
            DataTable dt = bookingBL.GetBookingSummary(BranchId);

            // ✅ Prevent NullReferenceException
            if (dt == null)
            {
                grdBooking.DataSource = null;
                grdBooking.DataBind();
                lblNoRecordsFound.Visible = true;
                return;
            }

            grdBooking.DataSource = dt;
            grdBooking.DataBind();

            lblNoRecordsFound.Visible = (dt.Rows.Count == 0);
        }


        public void GetPageNo()
        {
            ddlPageNo.Items.Clear();
            DataTable dt = bookingBL.GetBookingSummary(Convert.ToInt32(BranchId));
            if (dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0]["Page_Count"]);
                for (int i = 1; i <= Page; i++)
                {
                    ddlPageNo.Items.Add(new ListItem(i.ToString(), i.ToString()));
                }
            }
            else
            {
                lblNoRecordsFound.Visible = true;
                grdBooking.DataSource = null;
                grdBooking.DataBind();
            }
        }

        public void GetTotalRecords()
        {
            DataTable dt = bookingBL.GetBookingSummary(Convert.ToInt32(BranchId));
            if (dt.Rows.Count > 0)
            {
                lblRecordCount.Text = "Total Records: " + dt.Rows[0]["Record_Count"].ToString();
            }
        }

        protected void drpSearchby_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (drpSearchby.SelectedValue == "4" || drpSearchby.SelectedValue == "5" || drpSearchby.SelectedValue == "6") // Date based filters
            {
                txtDatePicker.Visible = true;
                txtSearch.Visible = false;
                drpBookingStatus.Visible = false;
                lblBookingStatus.Visible = false;
            }
            else if (drpSearchby.SelectedValue == "3") // Booking Status
            {
                txtDatePicker.Visible = false;
                txtSearch.Visible = false;
                drpBookingStatus.Visible = true;
                lblBookingStatus.Visible = true;
            }
            else
            {
                txtDatePicker.Visible = false;
                drpBookingStatus.Visible = false;
                lblBookingStatus.Visible = false;
                txtSearch.Visible = true;
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            BindSearchResults(1);
            GetPageNoFilter();
            GetTotalRecords();
        }

        private void BindSearchResults(int pageNo)
        {
            string bookingNo = "";
            string customerName = "";
            string bookingDate = "";
            string saleDate = "";
            string insertDate = "";
            int bookingStatusId = 0;

            switch (drpSearchby.SelectedValue)
            {
                case "1": bookingNo = txtSearch.Text; break;
                case "2": customerName = txtSearch.Text; break;
                case "3": bookingStatusId = Convert.ToInt32(drpBookingStatus.SelectedValue); break;
                case "4": bookingDate = txtDatePicker.Text; break;
                case "5": saleDate = txtDatePicker.Text; break;
                case "6": insertDate = txtDatePicker.Text; break;
            }

            DataTable dt = bookingBL.GetBookingSummarySearchFilter(
                bookingNo,
                customerName,
                bookingDate,
                saleDate,
                insertDate,
                Convert.ToInt32(BranchId),
                bookingStatusId,
                pageNo,
                Convert.ToInt32(drpNoofRecord.Text),
                "BookingId DESC"
            );

            grdBooking.DataSource = dt;
            grdBooking.DataBind();
            lblNoRecordsFound.Visible = (dt.Rows.Count == 0);
        }

        public void GetPageNoFilter()
        {
            ddlPageNo.Items.Clear();
            string bookingNo = "";
            string customerName = "";
            string bookingDate = "";
            string saleDate = "";
            string insertDate = "";
            int bookingStatusId = 0;

            switch (drpSearchby.SelectedValue)
            {
                case "1": bookingNo = txtSearch.Text; break;
                case "2": customerName = txtSearch.Text; break;
                case "3": bookingStatusId = Convert.ToInt32(drpBookingStatus.SelectedValue); break;
                case "4": bookingDate = txtDatePicker.Text; break;
                case "5": saleDate = txtDatePicker.Text; break;
                case "6": insertDate = txtDatePicker.Text; break;
            }

            DataTable dt = bookingBL.GetBookingSummarySearchFilter(
                bookingNo,
                customerName,
                bookingDate,
                saleDate,
                insertDate,
                Convert.ToInt32(BranchId),
                bookingStatusId,
                1,
                Convert.ToInt32(drpNoofRecord.Text),
                "BookingId DESC"
            );

            if (dt.Rows.Count > 0)
            {
                int Page = Convert.ToInt32(dt.Rows[0]["Page_Count"]);
                for (int i = 1; i <= Page; i++)
                {
                    ddlPageNo.Items.Add(new ListItem(i.ToString(), i.ToString()));
                }
            }
        }

        protected void drpNoofRecord_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindSearchResults(1);
            GetPageNoFilter();
        }

        protected void ddlPageNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            BindSearchResults(Convert.ToInt32(ddlPageNo.SelectedValue));
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            // Reset all filter controls to default state.
            drpSearchby.SelectedIndex = 0;
            txtSearch.Text = "";
            txtDatePicker.Text = "";
            drpBookingStatus.SelectedIndex = 0;
            txtSearch.Visible = true;
            txtDatePicker.Visible = false;
            drpBookingStatus.Visible = false;
            lblBookingStatus.Visible = false;

            // Keep reset deterministic: first set page-size dropdown to default.
            if (drpNoofRecord.Items.Count > 0)
            {
                drpNoofRecord.SelectedIndex = 0;
            }

            GetBookings(Convert.ToInt32(BranchId));
            GetPageNo();
            GetTotalRecords();

            if (ddlPageNo.Items.Count > 0)
            {
                ddlPageNo.SelectedIndex = 0;
            }
            lblNoRecordsFound.Visible = false;
        }

        protected void btnAdd_Click(object sender, EventArgs e)
        {
            Session.Remove("PageMode");
            Session.Remove("BookingId");
            Response.Redirect("BookingForm.aspx");
        }

        protected void grdBooking_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                var item = e.Row.DataItem;
                DataRowView rowView = item as DataRowView;
                object val = rowView != null && rowView.Row.Table.Columns.Contains("BookingTime")
                    ? rowView["BookingTime"]
                    : DBNull.Value;
                var lbl = (Label)e.Row.FindControl("lblBookingTime");
                var lblSaleDate = (Label)e.Row.FindControl("lblSaleDate");
                var lblInsertDate = (Label)e.Row.FindControl("lblInsertDate");

                object saleDateVal = rowView != null && rowView.Row.Table.Columns.Contains("Sale_Date")
                    ? rowView["Sale_Date"]
                    : DBNull.Value;
                if (lblSaleDate != null && saleDateVal != null && saleDateVal != DBNull.Value)
                {
                    if (DateTime.TryParse(saleDateVal.ToString(), out DateTime saleDate))
                    {
                        lblSaleDate.Text = saleDate.ToString("dd-MMM-yyyy");
                    }
                }
                else if (lblSaleDate != null)
                {
                    lblSaleDate.Text = "";
                }

                object insertDateVal = rowView != null && rowView.Row.Table.Columns.Contains("Insert_Date")
                    ? rowView["Insert_Date"]
                    : DBNull.Value;
                if (lblInsertDate != null && insertDateVal != null && insertDateVal != DBNull.Value)
                {
                    if (DateTime.TryParse(insertDateVal.ToString(), out DateTime insertDate))
                    {
                        lblInsertDate.Text = insertDate.ToString("dd-MMM-yyyy");
                    }
                }
                else if (lblInsertDate != null)
                {
                    lblInsertDate.Text = "";
                }

                if (lbl != null && val != DBNull.Value && val is TimeSpan ts)
                {
                    DateTime time = DateTime.Today.Add(ts);
                    lbl.Text = time.ToString("h:mm tt").ToLower();
                }
                else if (lbl != null)
                    lbl.Text = "";
            }
        }
    }
}
