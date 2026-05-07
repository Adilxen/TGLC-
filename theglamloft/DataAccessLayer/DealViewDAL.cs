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
    public class DealViewDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetDeals()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetDeals", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DealId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@DealName", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@DealType", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
            cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32(1));
            cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32(10));
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable SearchFilterDeal(string DealName, int DealType, int PageNo, int NoofRecord)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetDeals", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DealId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@DealName", DealName);
            cmd.Parameters.AddWithValue("@DealType", DealType);
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
            cmd.Parameters.AddWithValue("@Page_Number", PageNo);
            cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
    }
}