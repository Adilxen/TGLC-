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
    public class CustomerDeleteDAL
    {
        string constring = ConfigurationManager.ConnectionStrings["Model"].ToString();

        public DataTable DeleteCustomer(int CustomerId, int UserId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constring);
                SqlCommand cmd = new SqlCommand("UPDATE Customers SET Active = 0, Modify_Date = GETDATE(), Modify_User = @UserId WHERE Customer_Id = @CustomerId", con);
                cmd.Parameters.AddWithValue("@CustomerId", CustomerId);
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
