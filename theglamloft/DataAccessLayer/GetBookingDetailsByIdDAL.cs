using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class GetBookingDetailsByIdDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetBookingDetailsById(int bookingId)
        {
            DataTable dt = new DataTable();

            using (SqlConnection connection = new SqlConnection(constr))
            using (SqlCommand command = new SqlCommand("GetBookingDetailsById", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@BookingId", bookingId);
                connection.Open();

                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }
    }
}
