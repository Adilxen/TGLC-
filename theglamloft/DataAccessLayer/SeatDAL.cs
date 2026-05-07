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
    public class SeatDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetSeats(int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            // SP call stopped - GetSeatBranch
            SqlCommand cmd = new SqlCommand("Select * from Seat where Active = 1 AND Branch_Id = @BranchId", con);
            // SqlCommand cmd = new SqlCommand("GetSeatBranch", con);
            // cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@BranchId", BranchId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataSet GetCurrentAndUpcomingQue(DateTime date)
        {
            // SP call stopped - GetCurrentAndUpcomingQue
            SqlConnection con = new SqlConnection(constr);
            // SqlCommand cmd = new SqlCommand("GetCurrentAndUpcomingQue", con);
            // cmd.CommandType = CommandType.StoredProcedure;
            // cmd.Parameters.Add("@Date", SqlDbType.Date).Value = date.Date;
            // SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            // da.Fill(ds);

            return ds; // Return empty dataset
        }
    }
}



