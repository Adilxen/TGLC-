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
    public class IssuanceAddDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetUsers() //for Issued By Dropdown
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select User_Id, User_Name, Branch_Id, Active from Users where Active = 1", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetProductDetail(string ProductCode)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand(@"SELECT 
                                                    p.Product_Id,
                                                    p.Product_Code,
                                                    p.Product_Name,
                                                    p.Brand,
                                                    p.Category,
                                                    p.Barcode,
                                                    p.Active,
                                                    p.Approved,
                                                    ISNULL(pc.Category_Name, '') AS Category_Name,
                                                    ISNULL(b.Brand_Name, '') AS BrandName
                                              FROM Products p
                                              LEFT JOIN ProductCat pc ON pc.Category_Id = p.Category
                                              LEFT JOIN Brands b ON b.Brand_Id = p.Brand
                                              WHERE p.Product_Code = @Code AND p.Active = 1 AND p.Approved = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@Code", ProductCode);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetProductStock(int ProductId, int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("GetStockForIssuance",con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProductId", ProductId);
            cmd.Parameters.AddWithValue("@Branchid", BranchId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetProducts()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Products where Active = 1 and Approved = 1", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetProductCode(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand(@"SELECT 
                                                    p.Product_Id,
                                                    p.Product_Code,
                                                    p.Product_Name,
                                                    p.Brand,
                                                    p.Category,
                                                    p.Barcode,
                                                    p.Active,
                                                    p.Approved,
                                                    ISNULL(pc.Category_Name, '') AS Category_Name,
                                                    ISNULL(b.Brand_Name, '') AS BrandName
                                              FROM Products p
                                              LEFT JOIN ProductCat pc ON pc.Category_Id = p.Category
                                              LEFT JOIN Brands b ON b.Brand_Id = p.Brand
                                              WHERE p.Active = 1 AND p.Approved = 1 AND p.Product_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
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

        public DataTable GetProductbyBarcode(string barcode)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand(@"SELECT 
                                                    p.Product_Id,
                                                    p.Product_Code,
                                                    p.Product_Name,
                                                    p.Brand,
                                                    p.Category,
                                                    p.Barcode,
                                                    p.Active,
                                                    p.Approved,
                                                    ISNULL(pc.Category_Name, '') AS Category_Name,
                                                    ISNULL(b.Brand_Name, '') AS BrandName
                                              FROM Products p
                                              LEFT JOIN ProductCat pc ON pc.Category_Id = p.Category
                                              LEFT JOIN Brands b ON b.Brand_Id = p.Brand
                                              WHERE p.Barcode = @Barcode AND p.Active = 1 AND p.Approved = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Add("@Barcode", SqlDbType.NVarChar).Value = string.IsNullOrWhiteSpace(barcode) ? string.Empty : barcode.Trim();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public void SaveIssuanceMsater(int issueby, int issueto, int branch, DataTable dtProducts)
        {
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("InsertIssuanceMaster", objConn, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@issuedby", issueby);
                    cmd.Parameters.AddWithValue("@issuedto", issueto);
                    cmd.Parameters.AddWithValue("@branch", branch);
                    cmd.ExecuteNonQuery();

                    int Count = 0;

                    if (dtProducts != null && dtProducts.Rows.Count > 0)
                        for (int i = 0; i <= dtProducts.Rows.Count - 1; i++)
                        {
                            SqlCommand cmdDetail = new SqlCommand("InsertIssuanceDetails", objConn, objTrans);
                            cmdDetail.CommandType = System.Data.CommandType.StoredProcedure;
                            cmdDetail.Parameters.AddWithValue("@Productid", Convert.ToInt32(dtProducts.Rows[i]["Product_Id"]));
                            cmdDetail.Parameters.AddWithValue("@Qty", Convert.ToInt32(dtProducts.Rows[i]["Qty"]));
                            cmdDetail.Parameters.AddWithValue("@InsertUser", issueby);
                            cmdDetail.ExecuteNonQuery();
                            Count += 1;
                        }
                    objTrans.Commit();
                }
                catch (Exception ex)
                {

                    objTrans.Rollback();
                }
                finally
                {
                    objConn.Close();
                }
            }
        }
    }
}
