using AjaxControlToolkit;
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
    public class ProductAddDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["Model"].ToString();
        public DataTable InsertProduct(/*string ProductCode,*/ string ProductName, string proname, string ProductDesc, int Brand, string Weight, int Unit, int Category, decimal UnitPrice, decimal CompanyPrice, decimal MinPrice, decimal MaxPrice, string ProductImage, int InsertUser, string AccountNo, int NoofTimes, string Barcode)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminInsertProduct", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                //cmd.Parameters.AddWithValue("@ProductCode", ProductCode);
                cmd.Parameters.AddWithValue("@ProductName", ProductName);
                cmd.Parameters.AddWithValue("@proname", proname);
                cmd.Parameters.AddWithValue("@ProductDesc", ProductDesc);
                cmd.Parameters.AddWithValue("@Brand", Brand);
                cmd.Parameters.AddWithValue("@Weight", Weight);
                cmd.Parameters.AddWithValue("@Unit", Unit);
                cmd.Parameters.AddWithValue("@Category", Category);
                cmd.Parameters.AddWithValue("@UnitPrice", UnitPrice);
                cmd.Parameters.AddWithValue("@CompanyPrice", CompanyPrice);
                cmd.Parameters.AddWithValue("@MinPrice", MinPrice);
                cmd.Parameters.AddWithValue("@MaxPrice", MaxPrice);
                cmd.Parameters.AddWithValue("@ProductImage", ProductImage);
                cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                cmd.Parameters.AddWithValue("@AccountNo", AccountNo);
                cmd.Parameters.AddWithValue("@NoofTimes", NoofTimes);
                cmd.Parameters.AddWithValue("@Barcode", Barcode);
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
        public DataTable FilterProduct(int ProductId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * From Products Where Product_Id = @ProductId", con);
                cmd.Parameters.AddWithValue("@ProductId", ProductId);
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
        public DataTable UpdateProduct(int ProductId, string ProductCode, string ProductName, string proname, string ProductDesc, int Brand, string Weight, int Unit, int Category, decimal UnitPrice, decimal CompanyPrice, decimal MinPrice, decimal MaxPrice, string ProductImage, int ModifyUser, DateTime ModifyDate, int NoofTimes, string Barcode)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminUpdateProduct", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductId", ProductId);
                cmd.Parameters.AddWithValue("@ProductCode", ProductCode);
                cmd.Parameters.AddWithValue("@ProductName", ProductName);
                cmd.Parameters.AddWithValue("@proname", proname);
                cmd.Parameters.AddWithValue("@ProductDesc", ProductDesc);
                cmd.Parameters.AddWithValue("@Brand", Brand);
                cmd.Parameters.AddWithValue("@Weight", Weight);
                cmd.Parameters.AddWithValue("@Unit", Unit);
                cmd.Parameters.AddWithValue("@Category", Category);
                cmd.Parameters.AddWithValue("@UnitPrice", UnitPrice);
                cmd.Parameters.AddWithValue("@CompanyPrice", CompanyPrice);
                cmd.Parameters.AddWithValue("@MinPrice", MinPrice);
                cmd.Parameters.AddWithValue("@MaxPrice", MaxPrice);
                cmd.Parameters.AddWithValue("@Productimage", ProductImage);
                cmd.Parameters.AddWithValue("@ModifyUser", ModifyUser);
                cmd.Parameters.AddWithValue("@ModifyDate", ModifyDate);
                cmd.Parameters.AddWithValue("@NoofTimes", NoofTimes);
                cmd.Parameters.AddWithValue("@Barcode", @Barcode);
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
        public string GetProductCode()
        {
            try
            {
                string Product_Code;
                SqlConnection con = new SqlConnection(constr);
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT MAX(CONVERT(int, Product_Code)) FROM Products", con);
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    Product_Code = result.ToString();
                    if (Product_Code == "")
                    {
                        Product_Code = "0000";
                    }
                    con.Close();
                    return Product_Code;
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
        public DataTable GetBrands()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * from Brands WHERE Active = 1", con);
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
        public DataTable GetCategories()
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
        public DataTable FilterProductName(int ProductId, string ProductCode, string ProductName)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * From Products Where Product_Id = @ProductId OR Product_Code = @ProductCode OR Product_Name = @ProductName", con);
                cmd.Parameters.AddWithValue("@ProductId", ProductId);
                cmd.Parameters.AddWithValue("@ProductCode", ProductCode);
                cmd.Parameters.AddWithValue("@ProductName", ProductName);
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
        public DataTable CheckControlAccount()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Control_Account where Control_Account_Title = 'Inventory' and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            return dt;
        }
        public string GetLastAccountNo()
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("Select Top 1 Right(Account_No,4) Account_No from Subsidiary_Account where Control_Account in (select Control_Account_Id from Control_Account where Control_Account_Title = 'Inventory' and active = 1) order by Account_No desc ", con))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != null & result != DBNull.Value)
                    {
                        return result.ToString();
                    }
                    else
                    {
                        return "0000";
                    }
                }
            }
        }

        public DataTable CheckBarcode(string Barcode)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from products where Barcode = @Barcode and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@Barcode", Barcode);
            DataTable dt = new DataTable();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            sda.Fill(dt);
            return dt;
        }


        public DataTable GetAllEmails()
        {
            DataTable dt = new DataTable();
            SqlConnection con = new SqlConnection(constr);
            using (SqlCommand cmd = new SqlCommand("EmailsForProductApproval", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }


        public DataTable GetUnit()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * from Unit WHERE Active = 1", con);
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

        public string Procode()
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("SELECT " +
                    "\r\n    RIGHT('0000' + CAST(ISNULL(MAX(CAST(Product_Code AS INT)), 0) + 1 AS VARCHAR(10)), 4) AS NextProductCode\r\nFROM Products; ", con))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != null & result != DBNull.Value)
                    {
                        return result.ToString();
                    }
                    else
                    {
                        return "0000";
                    }
                }
            }
        }

        public string genbarcode()
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                string sql = @"
            SELECT 
                CASE
                    WHEN MAX(Barcode) IS NOT NULL
                    THEN 'TGL' + RIGHT('000000' + CAST(CAST(RIGHT(MAX(Barcode), LEN(MAX(Barcode)) - 3) AS INT) + 1 AS VARCHAR), 6)
                    ELSE NULL
                END AS NextBarcode
            FROM Products
            WHERE Barcode LIKE 'TGL%';";

                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        return result.ToString().Trim();
                    }
                    else
                    {
                        // If no TGL barcode exists, start with TGL000001
                        return "TGL000001";
                    }
                }
            }
        }
    }
}