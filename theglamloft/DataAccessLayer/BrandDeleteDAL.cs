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
    public class BrandDeleteDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["Model"].ToString();
        public DataTable DeleteBrand(int BrandId, int UserId)
        {
            DataTable dt1 = RDependancy(BrandId);
            if (dt1.Rows.Count > 0)
            {
                return dt1;
            }
            else
            {
                try
                {
                    SqlConnection con = new SqlConnection(constr);
                    SqlCommand cmd = new SqlCommand("UPDATE Brands SET Active = 0, Modify_Date = GETDATE(), Modify_User = @UserId WHERE Brand_Id = @BrandId", con);
                    cmd.Parameters.AddWithValue("@BrandId", BrandId);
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

        public DataTable RDependancy(int BrandId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * from Products WHERE Active = 1 AND Brand = @BrandId", con);
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@BrandId", BrandId);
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
