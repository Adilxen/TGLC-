using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class GetBookingDataForCalDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public List<BookingEvent> GetBookingEventsFromDatabase(int branchid, DateTime? startDate = null, DateTime? endDate = null, bool includePastBookings = false, bool includeClosedBookings = false)
        {
            List<BookingEvent> events = new List<BookingEvent>();

            try
            {
                // Validate branch ID
                if (branchid <= 0)
                {
                    System.Diagnostics.Debug.WriteLine("GetBookingEventsFromDatabase: Invalid branch ID: " + branchid);
                    return events; // Return empty list
                }

                using (SqlConnection connection = new SqlConnection(constr))
                using (SqlCommand command = new SqlCommand("GetBookingDataForCalendar", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@BranchId", branchid);
                    
                    // Add optional date range parameters
                    if (startDate.HasValue)
                    {
                        command.Parameters.AddWithValue("@StartDate", startDate.Value);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@StartDate", DBNull.Value);
                    }
                    
                    if (endDate.HasValue)
                    {
                        command.Parameters.AddWithValue("@EndDate", endDate.Value);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@EndDate", DBNull.Value);
                    }
                    
                    command.Parameters.AddWithValue("@IncludePastBookings", includePastBookings ? 1 : 0);
                    command.Parameters.AddWithValue("@IncludeClosedBookings", includeClosedBookings ? 1 : 0);
                    
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            try
                            {
                                // Validate required fields
                                if (reader["BookingId"] == DBNull.Value || reader["Combined_Start_DateTime"] == DBNull.Value)
                                {
                                    System.Diagnostics.Debug.WriteLine("GetBookingEventsFromDatabase: Skipping event with missing required fields");
                                    continue;
                                }

                                string status = reader["BookingStatus"]?.ToString() ?? "Pending";
                                
                                // Validate and parse dates
                                // Use different variable names to avoid conflict with method parameters
                                DateTime eventStartDate;
                                DateTime eventEndDate;
                                
                                // Parse date and ensure it's treated as local time (Pakistan time)
                                // SQL returns datetime without timezone, so we treat it as local
                                if (!DateTime.TryParse(reader["Combined_Start_DateTime"]?.ToString(), out eventStartDate))
                                {
                                    System.Diagnostics.Debug.WriteLine("GetBookingEventsFromDatabase: Invalid start date, skipping event");
                                    continue;
                                }
                                
                                // Ensure date is treated as Unspecified (not UTC) to preserve date part
                                // This prevents date shifting when serialized to JSON
                                if (eventStartDate.Kind == DateTimeKind.Unspecified)
                                {
                                    // Keep as Unspecified - will be treated as local time
                                    // This preserves the exact date/time from database
                                }
                                
                                if (reader["Combined_End_DateTime"] != DBNull.Value)
                                {
                                    if (!DateTime.TryParse(reader["Combined_End_DateTime"]?.ToString(), out eventEndDate))
                                    {
                                        // If end date is invalid, default to 1 hour after start
                                        eventEndDate = eventStartDate.AddHours(1);
                                    }
                                }
                                else
                                {
                                    // Default to 1 hour duration if end date is null
                                    eventEndDate = eventStartDate.AddHours(1);
                                }
                                
                                // Ensure end is after start
                                if (eventEndDate <= eventStartDate)
                                {
                                    eventEndDate = eventStartDate.AddHours(1);
                                }
                                
                                // Ensure both dates have same Kind to prevent issues
                                if (eventStartDate.Kind != eventEndDate.Kind)
                                {
                                    eventEndDate = DateTime.SpecifyKind(eventEndDate, eventStartDate.Kind);
                                }
                                
                                // Format DateTime as ISO 8601 string with explicit Pakistan timezone offset (+05:00)
                                // This ensures consistent timezone interpretation across all browsers
                                // Format: "yyyy-MM-ddTHH:mm:ss+05:00"
                                string startIsoString = eventStartDate.ToString("yyyy-MM-ddTHH:mm:ss") + "+05:00";
                                string endIsoString = eventEndDate.ToString("yyyy-MM-ddTHH:mm:ss") + "+05:00";
                                
                                BookingEvent ev = new BookingEvent
                                {
                                    bookingid = Convert.ToInt32(reader["BookingId"]),
                                    bookingno = reader["BookingNo"]?.ToString() ?? "",
                                    title = reader["CustomerName"]?.ToString() ?? "No Name",
                                    start = startIsoString,  // ISO string with explicit +05:00 timezone
                                    end = endIsoString,      // ISO string with explicit +05:00 timezone
                                    phone = reader["Phone"]?.ToString() ?? "",
                                    totalamount = reader["TotalAmount"] != DBNull.Value ? Convert.ToDecimal(reader["TotalAmount"]) : 0,
                                    bookingstatus = status,
                                    color = GetStatusColor(status),
                                    servicenames = reader["ServiceNames"]?.ToString() ?? ""
                                };

                                events.Add(ev);
                            }
                            catch (Exception ex)
                            {
                                // Log error but continue processing other events
                                System.Diagnostics.Debug.WriteLine("GetBookingEventsFromDatabase: Error processing event row: " + ex.Message);
                                continue;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error and return empty list
                System.Diagnostics.Debug.WriteLine("GetBookingEventsFromDatabase Error: " + ex.ToString());
                // Return empty list instead of throwing to prevent breaking the calendar
            }

            return events;
        }

        private string GetStatusColor(string status)
        {
            switch (status.ToLower())
            {
                case "pending":
                    return "#ffc107";      // Yellow
                case "complete":
                    return "#28a745";     // Green
                case "cancel":
                    return "#dc3545";     // Red
                case "closed":
                    return "#6c757d";     // Gray
                default:
                    return "#007bff";     // Blue (default)
            }
        }
    }
}
