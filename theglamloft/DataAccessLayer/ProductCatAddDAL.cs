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
    public class ProductCatAddDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["Model"].ToString();
        public DataTable InsertProductCat(int CategoryCode, string CategoryName, string CategoryDesc, int InsertUser)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminInsertProductCat", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CategoryCode", CategoryCode);
                cmd.Parameters.AddWithValue("@CategoryName", CategoryName);
                cmd.Parameters.AddWithValue("@CategoryDesc", CategoryDesc);
                cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                con.Open();
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                con.Close();
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable FilterProductCat(int CategoryId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * From ProductCat Where Category_Id = @CategoryId", con);
                cmd.Parameters.AddWithValue("@CategoryId", CategoryId);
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
        public DataTable UpdateProductCat(int CategoryId, int CategoryCode, string CategoryName, string CategoryDesc, int ModifyUser, DateTime ModifyDate)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminUpdateProductCat", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@CategoryId", CategoryId);
                cmd.Parameters.AddWithValue("@CategoryCode", CategoryCode);
                cmd.Parameters.AddWithValue("@CategoryName", CategoryName);
                cmd.Parameters.AddWithValue("@CategoryDesc", CategoryDesc);
                cmd.Parameters.AddWithValue("@ModifyUser", ModifyUser);
                cmd.Parameters.AddWithValue("@ModifyDate", ModifyDate);
                con.Open();
                DataTable dt = new DataTable();
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(dt);
                con.Close();
                return dt;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public string GetProdCategoryCode()
        {
            try
            {
                string ProdCat_Code;
                SqlConnection con = new SqlConnection(constr);
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT MAX(CONVERT(int, Category_Code)) FROM ProductCat", con);
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    ProdCat_Code = result.ToString();
                    if (ProdCat_Code == "")
                    {
                        ProdCat_Code = "0000";
                    }
                    con.Close();
                    return ProdCat_Code;
                }
                else
                {
                    con.Close();
                    return "0000";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetProductCat()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * from ProductCat WHERE Active = 1", con);
                cmd.CommandType = CommandType.Text;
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
        public DataTable FilterCategoryName(int CategoryId, string CategoryName)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * From ProductCat Where Category_Id = @CategoryId OR Category_Name = @CategoryName", con);
                cmd.Parameters.AddWithValue("@CategoryId", CategoryId);
                cmd.Parameters.AddWithValue("@CategoryName", CategoryName);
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
