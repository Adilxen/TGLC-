using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Permissions;

namespace DataAccessLayer
{
    public class QueDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetServicePerson(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Employees where emp_category = 4 and active = 1 and Branch_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetBranch(string id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Branch where Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetCustomer(int customerid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from customers where Customer_Id = @customerid and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@customerid", customerid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetCustomerbyphone(string mobileno)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Customers where Mobile_No = @mobileno and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@mobileno", mobileno);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public string SaveQue(string customerName, string phoneno, string date, int serviceperson, int branchid, int insertuser)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("Insert_QueNoAndRoundRobin", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Customer_Name", customerName);
                    cmd.Parameters.AddWithValue("@Customer_Phone", phoneno);
                    cmd.Parameters.AddWithValue("@Date", date);
                    cmd.Parameters.AddWithValue("@Branch_Id", branchid);
                    cmd.Parameters.AddWithValue("@Insert_User", insertuser);
                    cmd.Parameters.AddWithValue("@ServicePerson", serviceperson);

                    try
                    {
                        con.Open();
                        cmd.ExecuteNonQuery();
                        return "Success";
                    }
                    catch (SqlException ex)
                    {
                        // Return the SQL error message so UI can display it
                        return ex.Message;
                    }
                }
            }
        }

        public DataTable GetTodaysQueList(int branchId, DateTime date)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                string query = @"
            SELECT 
                q.Id, 
                q.Customer_Name, 
                q.Customer_Phone, 
                q.Que_No, 
                q.[System Serial] AS System_Serial,
                e.Employee_Name AS Service_Person_Name
            FROM quenoandroundrobin q
            LEFT JOIN employees e ON q.Service_Person = e.Employee_Id
            WHERE q.Branch_Id = @Branch_Id 
              AND CAST(q.[Date] AS DATE) = @Date
              AND q.Service_Start = 0";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Branch_Id", branchId);
                cmd.Parameters.AddWithValue("@Date", date.Date); // Ensure only date part is passed
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                return dt;
            }
        }

        public string UpdateSystemSerial(int id, int serial)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("UpdateSystemSerialAndReorder", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@NewSerial", serial);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    return "Success";
                }
            }
        }


        public string manualstartend(int id, int start, int end)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("UpdateServiceStatus", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@Id", id);
                    cmd.Parameters.AddWithValue("@Start_Service", start);
                    cmd.Parameters.AddWithValue("@End_Service", end);

                    con.Open();
                    cmd.ExecuteNonQuery();
                    return "Success";
                }
            }
        }

    }
}
