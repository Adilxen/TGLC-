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
    public class ProductSaleViewDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetProductSale(int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetProductSale", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SaleId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@SaleNo", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@CustomerName", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@CustomerPhoneNo", Convert.ToString(""));
            //cmd.Parameters.AddWithValue("@ProductName", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@SaleDate", "");
            cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32("10"));
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable ProductSaleSearchFilter(string SaleNo, string CustomerName, string CustomerPhoneNo, string ProductName, string SaleDate, int BranchId, int PageNo, int NoofRecord)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetProductSale", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@SaleId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@SaleNo", SaleNo);
            cmd.Parameters.AddWithValue("@CustomerName", CustomerName);
            cmd.Parameters.AddWithValue("@CustomerPhoneNo", CustomerPhoneNo);
            //cmd.Parameters.AddWithValue("@ProductName", ProductName);
            cmd.Parameters.AddWithValue("@SaleDate", SaleDate);
            cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Number", PageNo);
            cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public void DeleteProductSaleMaster(int id, int UserId)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd1 = new SqlCommand("Update ProductSale_Master set Active = 0, Update_Date = GETDATE(), Update_User = @UserId where Sale_Id = @id", con);
            cmd1.CommandType = CommandType.Text;
            cmd1.Parameters.AddWithValue("@id", id);
            cmd1.Parameters.AddWithValue("@UserId", UserId);
            cmd1.ExecuteNonQuery();
            SqlCommand cmd = new SqlCommand("Update ProductSale_Detail set Active = 0, Update_Date = GETDATE(), Update_User = @UserId where SaleMaster_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@UserId", UserId);
            cmd.ExecuteNonQuery();
            SqlCommand cmd2 = new SqlCommand("Update Stock set Active = 0 , Update_User = @UserId , Update_Date = GETDATE() where Product_Sale_id = @id", con);
            cmd2.CommandType = CommandType.Text;
            cmd2.Parameters.AddWithValue("@id", id);
            cmd2.Parameters.AddWithValue("@UserId", UserId);
            cmd2.ExecuteNonQuery();
            SqlCommand cmd3= new SqlCommand("UPDATE General_Ledger SET Active = 0, Update_User = @UserId, Update_Date = GETDATE() WHERE ProductSale_Id = @id ", con);
            cmd3.CommandType = CommandType.Text;
            cmd3.Parameters.AddWithValue("@id", id);
            cmd3.Parameters.AddWithValue("@UserId", UserId);
            cmd3.ExecuteNonQuery();
            //need to delete from General Ledger and Stock also after Add/Edit ProductSale form complete

            con.Close();


            //SqlConnection con = new SqlConnection(constr);
            //con.Open();
            //SqlCommand cmd = new SqlCommand("Select Count(*) from ProductSale_Detail where SaleMaster_Id = @id and active = 1", con);
            //cmd.CommandType = CommandType.Text;
            //cmd.Parameters.AddWithValue("@id", id);
            //int count = (int)cmd.ExecuteScalar();
            //con.Close();

            //if (count == 0)
            //{
            //    con.Open();
            //    SqlCommand cmd1 = new SqlCommand("Update ProductSale_Master set Active = 0, Update_Date = GETDATE(), Update_User = @UserId where Sale_Id = @id", con);
            //    cmd1.CommandType = CommandType.Text;
            //    cmd1.Parameters.AddWithValue("@id", id);
            //    cmd1.Parameters.AddWithValue("@UserId", UserId);
            //    cmd1.ExecuteNonQuery();
            //    con.Close();

            //}
        }
        //public void DeleteProductSaleDetail(int id, int UserId, string ProductId)
        //{
        //    SqlConnection con = new SqlConnection(constr);
        //    con.Open();
        //    SqlCommand cmd = new SqlCommand("Update ProductSale_Detail set Active = 0, Update_Date = GETDATE(), Update_User = @UserId where SaleMaster_Id = @id and Product_Id = @ProductId", con);
        //    cmd.CommandType = CommandType.Text;
        //    cmd.Parameters.AddWithValue("@id", id);
        //    cmd.Parameters.AddWithValue("@UserId", UserId);
        //    cmd.Parameters.AddWithValue("@ProductId", ProductId);
        //    cmd.ExecuteNonQuery();
        //    con.Close();
        //}
    }
}
