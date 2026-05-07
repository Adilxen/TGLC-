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
    public class BrandAddDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["Model"].ToString();
        public DataTable InsertBrand(string BrandName, int InsertUser)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminInsertBrand", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BrandName", BrandName);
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
        public DataTable FilterBrand(int BrandId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * From Brands Where Brand_Id = @BrandId", con);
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
        public DataTable UpdateBrand(int BrandId, string BrandName, int ModifyUser, DateTime ModifyDate)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminUpdateBrand", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@BrandId", BrandId);
                cmd.Parameters.AddWithValue("@BrandName", BrandName);
                cmd.Parameters.AddWithValue("@Modify_User", ModifyUser);
                cmd.Parameters.AddWithValue("@Modify_Date", ModifyDate);
                con.Open();
                int result = cmd.ExecuteNonQuery();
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
        public DataTable FilterBrandName(int BrandId, string BrandName)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * From Brands Where Brand_Id = @BrandId OR Brand_Name = @BrandName" , con);
                cmd.Parameters.AddWithValue("@BrandId", BrandId);
                cmd.Parameters.AddWithValue("@BrandName", BrandName);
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
