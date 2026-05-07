using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DataAccessLayer
{
    public class ClosingDal
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable InsertClosing(DateTime closingdate,int Note5k, int Note1k, int Note500, int Note100, int Note50, int Note20, int Note10, int Note5, int Note2, int Note1, 
            decimal BankAmount, int Branchid, int InsertUser)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("InsertClosingSP", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ClosingDate", closingdate);
            cmd.Parameters.AddWithValue("@5kNote", Note5k);
            cmd.Parameters.AddWithValue("@1kNote", Note1k);
            cmd.Parameters.AddWithValue("@500Note", Note500);
            cmd.Parameters.AddWithValue("@100Note", Note100);
            cmd.Parameters.AddWithValue("@50Note", Note50);
            cmd.Parameters.AddWithValue("@20Note", Note20);
            cmd.Parameters.AddWithValue("@10Note", Note10);
            cmd.Parameters.AddWithValue("@5Note", Note5);
            cmd.Parameters.AddWithValue("@2Note", Note2);
            cmd.Parameters.AddWithValue("@1Note", Note1);
            cmd.Parameters.AddWithValue("@BankAmount", BankAmount);
            cmd.Parameters.AddWithValue("@Branch_Id", Branchid);
            cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public DataTable GetClosing(DateTime closingdate, int branch)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Closing_Table where closing_date = @closingdate and Branch_Id = @branch and active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@closingdate", closingdate);
            cmd.Parameters.AddWithValue("@branch", branch);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable Getcashclosing(int branch, DateTime startdate, DateTime enddate)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetDailyClosing", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Branchid", branch);
            cmd.Parameters.AddWithValue("@StartDate", startdate.Date);
            cmd.Parameters.AddWithValue("@EndDate", enddate.Date);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
    }
}
