using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class MedicalDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();


        public DataTable GetBranch()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Branch where Active = 1", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public DataTable GetEmployee(int Branchid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select es.Employee_Id, es.Employee_Name from employees es where active = 1 and Branch_Id = @branch", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@branch", Branchid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public void SaveRecord(int Employeeid, int Branchid, string Path, DateTime ExpieryDate, int InsertUser)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("InsertMedicalRecord", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeId", Employeeid);
            cmd.Parameters.AddWithValue("@BranchId", Branchid);
            cmd.Parameters.AddWithValue("@Image", Path);
            //cmd.Parameters.AddWithValue("@Date", ReportDate);
            cmd.Parameters.AddWithValue("@ExpDate", ExpieryDate);
            cmd.Parameters.AddWithValue("@User", InsertUser);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public DataTable CheckExpiery(int employeeid)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("select Top 1 expiery_date from medical_record where employee_id = @employeeid and active = 1 order by id desc", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@employeeid", employeeid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;

        }
    }
}
