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
    public class TowelDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable InsertTowel(DateTime Date, int NewTowel, int WashedTowel, int InDeycleanTowel, int ForDryCleanTowel, int BranchId, int InsertUser)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("InsertTowel", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Date", Date);
            cmd.Parameters.AddWithValue("@NewTowel", NewTowel);
            cmd.Parameters.AddWithValue("@WashedTowel", WashedTowel);
            cmd.Parameters.AddWithValue("@InDryCleanTowel", InDeycleanTowel);
            cmd.Parameters.AddWithValue("@ForDryCleanTowel", ForDryCleanTowel);
            cmd.Parameters.AddWithValue("@BranchId", BranchId);
            cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }



        public DataTable GetTowel(DateTime Date, int branch)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Towels where Branch_Id = @Branchid and Date = @Date and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@Branchid", branch);
            cmd.Parameters.AddWithValue("@Date", Date);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
    }
}
