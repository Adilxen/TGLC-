using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace DataAccessLayer
{
    public class AttendanceAddDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable AdminGetEmployees(int BranchId)
        {
            try
            {
                //string dateString = "05/05/2023"; // replace with your string representation of date
                //DateTime joinDate = DateTime.ParseExact(dateString, "dd/MM/yyyy", CultureInfo.InvariantCulture); // convert to DateTime
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetEmpforAttendance", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@EmployeeCode", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@EmployeeName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@PhoneNo", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@JoiningDate", null);
                cmd.Parameters.AddWithValue("@EmpCategory", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
                cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32(99999999));
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable FilterEmployee(string EmployeeCode, string EmployeeName, string PhoneNo, string JoiningDate, string EmpCategory, int BranchId, int PageNo, int NoofRecord)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetEmpforAttendance", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@EmployeeCode", EmployeeCode);
                cmd.Parameters.AddWithValue("@EmployeeName", EmployeeName);
                cmd.Parameters.AddWithValue("@PhoneNo", PhoneNo);
                if (JoiningDate == "")
                {
                    cmd.Parameters.AddWithValue("@JoiningDate", null);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@JoiningDate", DateTime.ParseExact(JoiningDate, "dd/MM/yyyy", CultureInfo.InvariantCulture));
                }
                cmd.Parameters.AddWithValue("@EmpCategory", @EmpCategory);
                cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
                cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Number", PageNo);
                cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DataTable CheckEmpAttendance(int EmployeeId, string InDate)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("select e.Employee_Code, e.Employee_Name, a.* from Attendance a inner join Employees e on e.Employee_Id = a.Employee_Id where a.Employee_Id = @EmployeeId and cast(In_Date as date) = @InDate and a.Active = 1", con);
                //SqlCommand cmd = new SqlCommand("select top(1) e.Employee_Code, e.Employee_Name, a.* from Attendance a inner join Employees e on e.Employee_Id = a.Employee_Id where a.Employee_Id = @EmployeeId order by Attendance_Id desc", con);
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                cmd.Parameters.AddWithValue("@InDate", InDate);
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void SaveAttendance(int EmployeeId, DateTime InDate, DateTime? OutDate, TimeSpan? InTime, TimeSpan? OutTime, int BranchId, int IsOff, int InsertUser)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("AdminInsertAttendance", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                cmd.Parameters.AddWithValue("@InDate", InDate);
                cmd.Parameters.AddWithValue("@OutDate", OutDate);
                cmd.Parameters.AddWithValue("@InTime", InTime);
                cmd.Parameters.AddWithValue("@OutTime", OutTime);
                cmd.Parameters.AddWithValue("@BranchId", BranchId);
                cmd.Parameters.AddWithValue("@IsOff", IsOff);
                cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }
        public DataTable GetAttendanceDataForEdit(int AttendanceId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select e.Employee_Code, e.Employee_Name, a.* from Attendance a inner join Employees e on e.Employee_Id = a.Employee_Id where a.Attendance_Id = @AttendanceId", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@AttendanceId", AttendanceId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public void UpdateAttendance(int AttendanceId, int EmployeeId, DateTime InDate, DateTime? OutDate, TimeSpan? InTime, TimeSpan? OutTime, int BranchId, int IsOff, int InsertUser)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("AdminUpdateAttendance", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@AttendanceId", AttendanceId);
                cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                cmd.Parameters.AddWithValue("@InDate", InDate);
                cmd.Parameters.AddWithValue("@OutDate", OutDate);
                cmd.Parameters.AddWithValue("@InTime", InTime);
                cmd.Parameters.AddWithValue("@OutTime", OutTime);
                //cmd.Parameters.AddWithValue("@BranchId", BranchId);
                cmd.Parameters.AddWithValue("@IsOff", IsOff);
                cmd.Parameters.AddWithValue("@ModifyUser", InsertUser);
                cmd.ExecuteNonQuery();
                con.Close();
            }
        }
        public DataTable GetEmpBranch(int EmployeeId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * from Employees where Employee_Id = @EmployeeId", con);
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable CheckEmployeeIsOff(int EmployeeId, DateTime Date)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("CheckEmployeeIsOff", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
            cmd.Parameters.AddWithValue("@Date", Date);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable CheckEmployeeIsRecoverable(int EmployeeId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("CheckEmployeeIsRecoverable", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
            cmd.Parameters.AddWithValue("@Date", DateTime.Now.AddMonths(-1).ToString("yyyy-MM-dd"));
            cmd.Parameters.AddWithValue("@CurrDate", DateTime.Now.ToString("yyyy-MM-dd"));
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public DataTable CheckEmployeeJoining (string EmployeeCode)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * From Employees Where Employee_Code = @empcode", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@empcode", EmployeeCode);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;

        }
    }
}
