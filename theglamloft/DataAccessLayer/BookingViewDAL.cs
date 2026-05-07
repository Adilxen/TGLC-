using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;

namespace DataAccessLayer
{
    public class BookingViewDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        // 🔹 1. Basic Get Method (Default Pagination)
        public DataTable GetBookingSummary(int BranchId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                SqlCommand cmd = new SqlCommand("AdminGetBookingSummary", con);
                cmd.CommandType = CommandType.StoredProcedure;

                // --- Fix: Use local Pakistan time instead of UTC ---
                TimeZoneInfo pkZone = TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time");
                DateTime pkTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, pkZone);
                DateTime bookingDate = pkTime.Date;

                cmd.Parameters.AddWithValue("@BookingId", 0);
                cmd.Parameters.AddWithValue("@BookingNo", "");
                cmd.Parameters.AddWithValue("@CustomerName", "");
                cmd.Parameters.AddWithValue("@BookingDate", bookingDate);
                cmd.Parameters.AddWithValue("@SaleDate", DBNull.Value);
                cmd.Parameters.AddWithValue("@InsertDate", DBNull.Value);
                cmd.Parameters.AddWithValue("@BranchId", BranchId);
                cmd.Parameters.AddWithValue("@Active", 1);
                cmd.Parameters.AddWithValue("@BookingStatusId", 0);
                cmd.Parameters.AddWithValue("@Page_Number", 1);
                cmd.Parameters.AddWithValue("@Page_Size", 10);
                cmd.Parameters.AddWithValue("@Order_By", "BookingId DESC");

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
        }


        // 🔹 2. Filter + Pagination Method
        public DataTable GetBookingSummarySearchFilter(
            string BookingNo,
            string CustomerName,
            string BookingDate,
            string SaleDate,
            string InsertDate,
            int BranchId,
            int BookingStatusId,
            int PageNo,
            int NoOfRecord,
            string OrderBy = "BookingId DESC")
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                SqlCommand cmd = new SqlCommand("AdminGetBookingSummary", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@BookingId", 0);
                cmd.Parameters.AddWithValue("@BookingNo", BookingNo ?? "");
                cmd.Parameters.AddWithValue("@CustomerName", CustomerName ?? "");
                if (string.IsNullOrEmpty(BookingDate))
                    cmd.Parameters.AddWithValue("@BookingDate", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@BookingDate", BookingDate);

                if (string.IsNullOrEmpty(SaleDate))
                    cmd.Parameters.AddWithValue("@SaleDate", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@SaleDate", SaleDate);

                if (string.IsNullOrEmpty(InsertDate))
                    cmd.Parameters.AddWithValue("@InsertDate", DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@InsertDate", InsertDate);

                cmd.Parameters.AddWithValue("@BranchId", BranchId);
                cmd.Parameters.AddWithValue("@Active", 1);
                cmd.Parameters.AddWithValue("@BookingStatusId", BookingStatusId);
                cmd.Parameters.AddWithValue("@Page_Number", PageNo);
                cmd.Parameters.AddWithValue("@Page_Size", NoOfRecord);
                cmd.Parameters.AddWithValue("@Order_By", OrderBy);

                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
        }
    }
}
