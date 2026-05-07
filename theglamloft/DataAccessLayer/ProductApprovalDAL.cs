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
    public class ProductApprovalDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["Model"].ToString();

        public DataTable AdminGetProductsForApproval()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetProductsForApproval", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@ProductName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@ProductDesc", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@BrandName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@CategoryName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@ProductCode", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32(10));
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


        public DataTable ProductApprove(int Productid)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Update Products set approved = 1 where product_id = @productid", con);
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@productid", Productid);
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
