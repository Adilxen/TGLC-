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
    public class ServiceDeleteDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["Model"].ToString();
        public DataTable DeleteService(int ServiceId, int UserId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("UPDATE Services SET Active = 0, Modify_Date = GETDATE(), Modify_User = @UserId WHERE Service_Id = @ServiceId", con);
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
                cmd.Parameters.AddWithValue("@UserId", UserId);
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
    }
}
