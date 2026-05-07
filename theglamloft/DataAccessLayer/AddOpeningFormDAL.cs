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
    public class AddOpeningFormDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetProducts()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetProducts", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProductId", 0);
            cmd.Parameters.AddWithValue("@ProductCode", "");
            cmd.Parameters.AddWithValue("@ProductName", "");
            cmd.Parameters.AddWithValue("@ProductDesc", "");
            cmd.Parameters.AddWithValue("@BrandName", "");
            cmd.Parameters.AddWithValue("@CategoryName", "");
            cmd.Parameters.AddWithValue("@Active", 1);
            cmd.Parameters.AddWithValue("@Page_Number", 1);
            cmd.Parameters.AddWithValue("@Page_Size", 10);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public string GetOpeningCode()
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("select Max(Opening_No) from Opening", con))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                    {
                        return (int.Parse(result.ToString()) + 1).ToString("00000");
                    }
                    else
                    {
                        return "00001";
                    }
                }
            }
        }


        public DataTable GetProductFilter (string ProCode, string ProName)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetProducts", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProductId", 0);
            cmd.Parameters.AddWithValue("@ProductCode", ProCode);
            cmd.Parameters.AddWithValue("@ProductName", ProName);
            cmd.Parameters.AddWithValue("@ProductDesc", "");
            cmd.Parameters.AddWithValue("@BrandName", "");
            cmd.Parameters.AddWithValue("@CategoryName", "");
            cmd.Parameters.AddWithValue("@Active", 1);
            cmd.Parameters.AddWithValue("@Page_Number", 1);
            cmd.Parameters.AddWithValue("@Page_Size", 10);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }



        public int GetProductid(string procode)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("select Product_Id from Products where Product_Code = @code", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@code", procode);
            object result = cmd.ExecuteScalar();
            if (result != null)
            {
                return (int.Parse(result.ToString()));
                
            }
            else
            {
                return 0;
            }

        }


        public void SaveOpening(string OpenNo, int productid, decimal qty, int openin, int branch, int user, decimal QtyOut)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("InsertOpening", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@openingno", OpenNo);
            cmd.Parameters.AddWithValue("@productid", productid);
            cmd.Parameters.AddWithValue("@qty", qty);
            cmd.Parameters.AddWithValue("@opningin", openin);
            cmd.Parameters.AddWithValue("@branch", branch);
            cmd.Parameters.AddWithValue("@insertUser", user);
            cmd.Parameters.AddWithValue("@qtyout", QtyOut);
            cmd.ExecuteNonQuery();
            con.Close();
        }


        public DataTable GetDataForEdit(int openid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select\r\n\top.Opening_Id,\r\n\top.Opening_No,\r\n\tp.Product_Code,\r\n\top.Product_Id,\r\n\tp.Product_Name,\r\n\top.Qty,\r\n\top.Qty_Out,\r\n\top.Opening_In,\r\n op.Branch from Opening op\r\ninner join Products p on p.Product_Id = op.Product_Id\r\nwhere op.Opening_Id = @openid", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@openid", openid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable(); 
            sda.Fill(dt);
            return dt;
        }

        public void UpdateData(decimal qty, int user, int openid, decimal qtyout)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("UpdateOpening", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Qty", qty);
            cmd.Parameters.AddWithValue("@user", user);
            cmd.Parameters.AddWithValue("@Openid", openid);
            cmd.Parameters.AddWithValue("@qtyout", qtyout);
            cmd.ExecuteNonQuery();
            con.Close();
        }


        public DataTable GetStockFromInUse(int Productid, int noofuse, int branch)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Checkstockonsaleform", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@productid", Productid);
            cmd.Parameters.AddWithValue("@noofuse", noofuse);
            cmd.Parameters.AddWithValue("@Branch", branch);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetStockFromMasterStock(int Productid, int branchid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetStockForIssuance", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProductId", Productid);
            cmd.Parameters.AddWithValue("@Branchid", branchid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetBranch()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("select * from Branch", con);
                cmd.CommandType = System.Data.CommandType.Text;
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
