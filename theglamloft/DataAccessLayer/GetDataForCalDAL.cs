using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class GetDataForCalDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public List<Event> GetEventsFromDatabase(int branchid)
        {
            List<Event> events = new List<Event>();

            using (SqlConnection connection = new SqlConnection(constr))
            using (SqlCommand command = new SqlCommand("DataForCalander", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Branchid", branchid);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Event ev = new Event
                        {
                            title = reader["Customer_Name"].ToString(),
                            start = Convert.ToDateTime(reader["Combined_Start_DateTime"]),
                            end = Convert.ToDateTime(reader["Combined_End_DateTime"]),
                            appointmentid = Convert.ToInt32(reader["Appointment_Id"]),
                        };

                        events.Add(ev);
                    }
                }
            }

            return events;
        }
    }
}
