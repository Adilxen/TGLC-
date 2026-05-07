using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class OpeningViewFormDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetOpening(int Branchid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetOpening", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OpeningId", 0);
            cmd.Parameters.AddWithValue("@OpeningNo", "");
            cmd.Parameters.AddWithValue("@ProductCode", "");
            cmd.Parameters.AddWithValue("@ProductName", "");
            cmd.Parameters.AddWithValue("@Openingin", "");
            cmd.Parameters.AddWithValue("@Branch", Branchid);
            cmd.Parameters.AddWithValue("@Active", 1);
            cmd.Parameters.AddWithValue("@Page_Number", 1);
            cmd.Parameters.AddWithValue("@Page_Size", 10);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetOpeningsearch(string OpeningNo, string ProductCode, string ProductName, string Openingin, int Branchid, int pageNo, int NoofRecord)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetOpening", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@OpeningId", 0);
            cmd.Parameters.AddWithValue("@OpeningNo", OpeningNo);
            cmd.Parameters.AddWithValue("@ProductCode", ProductCode);
            cmd.Parameters.AddWithValue("@ProductName", ProductName);
            cmd.Parameters.AddWithValue("@Openingin", Openingin);
            cmd.Parameters.AddWithValue("@Branch", Branchid);
            cmd.Parameters.AddWithValue("@Active", 1);
            cmd.Parameters.AddWithValue("@Page_Number", pageNo);
            cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public void DeleteOpening (int Openingid)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("Update opening set active = 0 where opening_id = @openingid", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@openingid", Openingid);
            cmd.ExecuteNonQuery();
            con.Close();
        }


        public void DeleteFromStock(int Openingid)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("Update Stock set active = 0 Where Opening_id = @Openingid", con);
            SqlCommand cmd1 = new SqlCommand("Update StockInUse set active = 0 Where Opening_id = @Openingid", con);
            cmd.CommandType = CommandType.Text;
            cmd1.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@Openingid", Openingid);
            cmd1.Parameters.AddWithValue("@Openingid", Openingid);
            cmd.ExecuteNonQuery();
            cmd1.ExecuteNonQuery();
            con.Close();
        }
    }
}
