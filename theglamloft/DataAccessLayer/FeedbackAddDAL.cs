using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography.X509Certificates;

namespace DataAccessLayer
{
    public class FeedbackAddDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetBranch()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("select * from Branch", con);
                cmd.CommandType = System.Data.CommandType.Text;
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

        public DataTable AdminGetCustomers(int BranchId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetCustomersLookup", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@CustomerCode", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@CustomerName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@MobileNo", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@CNIC", Convert.ToString(""));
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

        public DataTable FilterCustomer(string CustomerCode, string CustomerName, string MobileNo, string CNIC, int BranchId, int PageNo, int NoofRecord)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetCustomersLookup", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CustomerId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@CustomerCode", CustomerCode);
                cmd.Parameters.AddWithValue("@CustomerName", CustomerName);
                cmd.Parameters.AddWithValue("@MobileNo", MobileNo);
                cmd.Parameters.AddWithValue("@CNIC", CNIC);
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

        public DataTable InsertFeedback(int Customerid, string customerphone, string customername, string q1, int a1, string q2, int a2, string q3, string a3, string q4, int a4, string des, int branchid, int userid)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Insert_Feedback", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@customer_id", Customerid);
                cmd.Parameters.AddWithValue("@customer_phone", customerphone);
                cmd.Parameters.AddWithValue("@Customer_Name", customername);
                cmd.Parameters.AddWithValue("@q1", q1);
                cmd.Parameters.AddWithValue("@a1", a1);
                cmd.Parameters.AddWithValue("@q2", q2);
                cmd.Parameters.AddWithValue("@a2", a2);
                cmd.Parameters.AddWithValue("@q3", q3);
                cmd.Parameters.AddWithValue("@a3", a3);
                cmd.Parameters.AddWithValue("@q4", q4);
                cmd.Parameters.AddWithValue("@a4", a4);
                cmd.Parameters.AddWithValue("@feedback_des", des);
                cmd.Parameters.AddWithValue("@branchid", branchid);
                cmd.Parameters.AddWithValue("@insertuser", userid);
                con.Open();
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                con.Close();
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public DataTable GetCustomer(string mobileno)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Customers where Mobile_No = @mobileno and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@mobileno", mobileno);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


    }
}

