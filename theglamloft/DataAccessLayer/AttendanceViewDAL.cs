using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class AttendanceViewDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();
        string AttendanceDB = ConfigurationManager.ConnectionStrings["AttendancDB"].ToString();

        public DataTable GetAttendance(int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetAttendance", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AttendanceId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@EmployeeCode", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@EmployeeName", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@InDate", "");
            cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32("10"));
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable AttendanceSearchFilter(string EmployeeCode, string EmployeeName, string AttendanceDate, int BranchId, int PageNo, int NoofRecord)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetAttendance", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@AttendanceId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@EmployeeCode", EmployeeCode);
            cmd.Parameters.AddWithValue("@EmployeeName", EmployeeName);
            cmd.Parameters.AddWithValue("@InDate", AttendanceDate);
            cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Number", PageNo);
            cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public string TransferAttendanceData()
        {
            try
            {
                Debug.WriteLine("=== TransferAttendanceData() called ===");
                Debug.WriteLine($"Connecting to source DB: {AttendanceDB}");
                Debug.WriteLine($"Connecting to destination DB: {constr}");

                using (SqlConnection firstDb = new SqlConnection(AttendanceDB))
                using (SqlConnection secondDb = new SqlConnection(constr))
                {
                    firstDb.Open();
                    Debug.WriteLine("✅ First DB connection opened successfully.");

                    secondDb.Open();
                    Debug.WriteLine("✅ Second DB connection opened successfully.");

                    // Step 1: Get data from first database
                    Debug.WriteLine("Fetching data from GetAttendanceTGL_Api...");
                    DataTable dtAttendance = new DataTable();
                    using (SqlCommand cmd = new SqlCommand("GetAttendanceTGL_Api", firstDb))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        da.Fill(dtAttendance);
                    }
                    Debug.WriteLine($"✅ Data fetched successfully. Total rows: {dtAttendance.Rows.Count}");

                    if (dtAttendance.Rows.Count == 0)
                    {
                        Debug.WriteLine("⚠ No records found in source database.");
                        return "No attendance records found for transfer.";
                    }

                    // Step 2: Prepare Table-Valued Parameter (TVP)
                    Debug.WriteLine("Preparing TVP DataTable...");
                    DataTable tvp = new DataTable();
                    tvp.Columns.Add("dbAttendanceId", typeof(int));
                    tvp.Columns.Add("EmployeeCode", typeof(string));
                    tvp.Columns.Add("EmployeeId", typeof(int));
                    tvp.Columns.Add("InDate", typeof(DateTime));
                    tvp.Columns.Add("OutDate", typeof(DateTime));
                    tvp.Columns.Add("InTime", typeof(TimeSpan));
                    tvp.Columns.Add("OutTime", typeof(TimeSpan));
                    tvp.Columns.Add("BranchId", typeof(int));
                    tvp.Columns.Add("IsOff", typeof(bool));
                    tvp.Columns.Add("IsLeave", typeof(bool));
                    tvp.Columns.Add("IsRecoverable", typeof(bool));
                    tvp.Columns.Add("Active", typeof(bool));
                    tvp.Columns.Add("InsertUser", typeof(int));
                    tvp.Columns.Add("InsertDate", typeof(DateTime));
                    tvp.Columns.Add("ModifyUser", typeof(int));
                    tvp.Columns.Add("ModifyDate", typeof(DateTime));

                    int counter = 0;
                    foreach (DataRow row in dtAttendance.Rows)
                    {
                        tvp.Rows.Add(
                            row["Attendance_Id"],
                            row["Employee_Code"],
                            row["Employee_Id"],
                            row["In_Date"],
                            row["Out_Date"] == DBNull.Value ? (object)DBNull.Value : row["Out_Date"],
                            row["In_Time"] == DBNull.Value ? (object)DBNull.Value : row["In_Time"],
                            row["Out_Time"] == DBNull.Value ? (object)DBNull.Value : row["Out_Time"],
                            row["Branch_Id"],
                            row["IsOff"] == DBNull.Value ? (object)DBNull.Value : row["IsOff"],
                            row["IsLeave"] == DBNull.Value ? (object)DBNull.Value : row["IsLeave"],
                            row["IsRecoverable"] == DBNull.Value ? (object)DBNull.Value : row["IsRecoverable"],
                            row["Active"],
                            row["Insert_User"],
                            row["Insert_Date"],
                            row["Modify_User"] == DBNull.Value ? (object)DBNull.Value : row["Modify_User"],
                            row["Modify_Date"] == DBNull.Value ? (object)DBNull.Value : row["Modify_Date"]
                        );

                        counter++;
                        if (counter % 100 == 0)
                            Debug.WriteLine($"Inserted {counter} records into TVP so far...");
                    }

                    Debug.WriteLine($"✅ TVP prepared successfully. Total rows added: {tvp.Rows.Count}");

                    // Step 3: Call SP with TVP
                    Debug.WriteLine("Executing AdminInsertAttendanceAPI_TVP stored procedure...");
                    using (SqlCommand cmdInsert = new SqlCommand("AdminInsertAttendanceAPI_TVP", secondDb))
                    {
                        cmdInsert.CommandType = CommandType.StoredProcedure;
                        SqlParameter param = cmdInsert.Parameters.AddWithValue("@AttendanceData", tvp);
                        param.SqlDbType = SqlDbType.Structured;
                        param.TypeName = "dbo.AttendanceTableType";
                        cmdInsert.CommandTimeout = 600;

                        int affected = cmdInsert.ExecuteNonQuery();
                        Debug.WriteLine($"✅ Stored procedure executed successfully. Rows affected: {affected}");
                    }

                    Debug.WriteLine("=== Transfer complete ===");
                    return $"Attendance Successfully Migrated.";
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("❌ Exception occurred in DAL:");
                Debug.WriteLine(ex.ToString());
                return $"Error while transferring data: {ex.Message}";
            }
        }

    }
}
