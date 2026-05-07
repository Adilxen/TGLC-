using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;

namespace DataAccessLayer
{
    public class AddReceivingFormDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetVendor()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Vendors where Active = 1", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetProductDetail(string ProductCode)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Products where Product_Code = @Code and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@Code", ProductCode);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetProductPrice (string ProductCode)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select Unit_Price,Min_Price,Max_Price from Products where Product_Code = @Code and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@code", ProductCode);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public void SaveRecMaster(int VendorId, decimal TotalAmount, string DiscountValue, decimal PaidAmount, string BillNo, int BranchId, int InsertUser, DataTable dtProducts)
        {
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("AdminInsertReceivingMaster", objConn, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@VendorId", VendorId);
                    cmd.Parameters.AddWithValue("@TotalAmount", TotalAmount);
                    cmd.Parameters.AddWithValue("@DiscountValue", string.IsNullOrEmpty(DiscountValue) ? "0" : DiscountValue.Trim());
                    cmd.Parameters.AddWithValue("@PaidAmount", PaidAmount);
                    cmd.Parameters.AddWithValue("@BillNo", BillNo);
                    cmd.Parameters.AddWithValue("@BranchId", BranchId);
                    cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                    cmd.ExecuteNonQuery();

                    int Count = 0;

                    if (dtProducts != null && dtProducts.Rows.Count > 0)
                        for (int i = 0; i <= dtProducts.Rows.Count - 1; i++)
                        {
                            SqlCommand cmdDetail = new SqlCommand("AdminInsertReceivingDetail", objConn, objTrans);
                            cmdDetail.CommandType = System.Data.CommandType.StoredProcedure;
                            cmdDetail.Parameters.AddWithValue("@ProductId", Convert.ToInt32(dtProducts.Rows[i]["Product_Id"]));
                            cmdDetail.Parameters.AddWithValue("@Qty", Convert.ToInt32(dtProducts.Rows[i]["Qty"]));
                            cmdDetail.Parameters.AddWithValue("@Price", Convert.ToDecimal(dtProducts.Rows[i]["Price"]));
                            cmdDetail.Parameters.AddWithValue("@TotalAmount", Convert.ToDecimal(dtProducts.Rows[i]["Amount"]));
                            // Safely handle optional ExpDate (nullable)
                            var expObj = dtProducts.Rows[i]["ExpDate"];
                            if (expObj == null || expObj == DBNull.Value || string.IsNullOrWhiteSpace(expObj.ToString()))
                            {
                                cmdDetail.Parameters.AddWithValue("@Expdate", DBNull.Value);
                            }
                            else
                            {
                                DateTime expDate;
                                if (DateTime.TryParse(expObj.ToString(), out expDate))
                                    cmdDetail.Parameters.AddWithValue("@Expdate", expDate);
                                else
                                    cmdDetail.Parameters.AddWithValue("@Expdate", DBNull.Value);
                            }
                            cmdDetail.Parameters.AddWithValue("@InsertUser",InsertUser);
                            cmdDetail.ExecuteNonQuery();
                            Count += 1;
                        }
                    objTrans.Commit();
                }
                catch (Exception ex)
                {
                    if (objTrans != null)
                        objTrans.Rollback();
                    
                    // Pass the original error message from SP to user
                    if (ex.InnerException != null)
                        throw new Exception(ex.InnerException.Message, ex);
                    else
                        throw new Exception(ex.Message, ex);
                }
                finally
                {
                    objConn.Close();
                }
            }
        }

        public DataTable GetMasterDataForEdit(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Receiving_Master where Receiving_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetReceivingProducts(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select p.Product_Id,p.Product_Code,p.Product_Name, rd.Qty,rd.Price,rd.TotalAmount as Amount, rd.Exp_Date as ExpDate, 0 as 'IsNew' from Receiving_Detail rd inner join Products p on p.Product_Id = rd.Product_Id inner join Receiving_Master rm on rm.Receiving_Id = rd.Receiving_Master_Id where rm.Receiving_Id = @id and rd.Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable CheckDataForUpdate(int id, int proid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Receiving_Detail where Receiving_Master_Id = @id and Product_Id = @proid and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@proid", proid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        //ye function jb run hota hy jb user porani receiving delete krky uski qty change krta hy
        public void UpdateReciving(decimal TotalAmount, string DiscountValue, decimal PaidAmount, int UpdateUser, int id, DataTable dtProducts, int proid)
        {
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("AdminUpdateReceivingMaster", objConn, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TotalAmount", TotalAmount);
                    cmd.Parameters.AddWithValue("@DiscountValue", string.IsNullOrEmpty(DiscountValue) ? "0" : DiscountValue.Trim());
                    cmd.Parameters.AddWithValue("@PaidAmount", PaidAmount);
                    cmd.Parameters.AddWithValue("@UpdateUser", UpdateUser);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    int Count = 0;

                    if (dtProducts != null && dtProducts.Rows.Count > 0)
                        for (int i = 0; i <= dtProducts.Rows.Count - 1; i++)
                        {
                            SqlCommand cmdDetail = new SqlCommand("AdminUpdateReceivingDetail", objConn, objTrans);
                            cmdDetail.CommandType = System.Data.CommandType.StoredProcedure;
                            cmdDetail.Parameters.AddWithValue("@Qty", Convert.ToInt32(dtProducts.Rows[i]["Qty"]));
                            cmdDetail.Parameters.AddWithValue("@Price", Convert.ToDecimal(dtProducts.Rows[i]["Price"]));
                            cmdDetail.Parameters.AddWithValue("@TotalAmount", Convert.ToDecimal(dtProducts.Rows[i]["Amount"]));
                            cmdDetail.Parameters.AddWithValue("@UpdateUser", UpdateUser);
                            cmdDetail.Parameters.AddWithValue("@Proid", proid);
                            cmdDetail.Parameters.AddWithValue("@id", id);
                            cmdDetail.ExecuteNonQuery();
                            Count += 1;
                        }
                    objTrans.Commit();
                }
                catch (Exception ex)
                {
                    if (objTrans != null)
                        objTrans.Rollback();
                    
                    // Pass the original error message from SP to user
                    if (ex.InnerException != null)
                        throw new Exception(ex.InnerException.Message, ex);
                    else
                        throw new Exception(ex.Message, ex);
                }
                finally
                {
                    objConn.Close();
                }
            }

        }
        public void UpdateInsertReciving(decimal TotalAmount, string DiscountValue, decimal PaidAmount, int UpdateUser, int id, DataTable dtProducts)
        {
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("AdminUpdateReceivingMaster", objConn, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TotalAmount", TotalAmount);
                    cmd.Parameters.AddWithValue("@DiscountValue", string.IsNullOrEmpty(DiscountValue) ? "0" : DiscountValue.Trim());
                    cmd.Parameters.AddWithValue("@PaidAmount", PaidAmount);
                    cmd.Parameters.AddWithValue("@UpdateUser", UpdateUser);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    int Count = 0;

                    if (dtProducts != null && dtProducts.Rows.Count > 0)
                        for (int i = 0; i <= dtProducts.Rows.Count - 1; i++)
                        {
                            SqlCommand cmdDetail = new SqlCommand("AdminInsertReceivingDetailEdit", objConn, objTrans);
                            cmdDetail.CommandType = System.Data.CommandType.StoredProcedure;
                            cmdDetail.Parameters.AddWithValue("@ProductId", Convert.ToInt32(dtProducts.Rows[i]["Product_Id"]));
                            cmdDetail.Parameters.AddWithValue("@Qty", Convert.ToInt32(dtProducts.Rows[i]["Qty"]));
                            cmdDetail.Parameters.AddWithValue("@Price", Convert.ToDecimal(dtProducts.Rows[i]["Price"]));
                            cmdDetail.Parameters.AddWithValue("@TotalAmount", Convert.ToDecimal(dtProducts.Rows[i]["Amount"]));
                            // Safely handle optional ExpDate (nullable) for edit/insert
                            var expObj2 = dtProducts.Rows[i]["ExpDate"];
                            if (expObj2 == null || expObj2 == DBNull.Value || string.IsNullOrWhiteSpace(expObj2.ToString()))
                            {
                                cmdDetail.Parameters.AddWithValue("@Expdate", DBNull.Value);
                            }
                            else
                            {
                                DateTime expDate2;
                                if (DateTime.TryParse(expObj2.ToString(), out expDate2))
                                    cmdDetail.Parameters.AddWithValue("@Expdate", expDate2);
                                else
                                    cmdDetail.Parameters.AddWithValue("@Expdate", DBNull.Value);
                            }
                            cmdDetail.Parameters.AddWithValue("@InsertUser", UpdateUser);
                            cmdDetail.Parameters.AddWithValue("@ReceivingMasterId", id);
                            cmdDetail.ExecuteNonQuery();
                            Count += 1;
                        }
                    objTrans.Commit();
                }
                catch (Exception ex)
                {
                    if (objTrans != null)
                        objTrans.Rollback();
                    
                    // Pass the original error message from SP to user
                    if (ex.InnerException != null)
                        throw new Exception(ex.InnerException.Message, ex);
                    else
                        throw new Exception(ex.Message, ex);
                }
                finally
                {
                    objConn.Close();
                }
            }
        }



        public void DeleteRecProduct(decimal TotalAmount, string DiscountValue, decimal PaidAmount, int UpdateUser, int id, DataTable dtProducts)
        {
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("AdminUpdateReceivingMaster", objConn, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@TotalAmount", TotalAmount);
                    cmd.Parameters.AddWithValue("@DiscountValue", string.IsNullOrEmpty(DiscountValue) ? "0" : DiscountValue.Trim());
                    cmd.Parameters.AddWithValue("@PaidAmount", PaidAmount);
                    cmd.Parameters.AddWithValue("@UpdateUser", UpdateUser);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    int count = 0;
                    int recid = 0;
                    int prodid = 0;
                    List<int> values = new List<int>();
                    if (dtProducts != null && dtProducts.Rows.Count > 0)
                    {
                        for (int i = 0; i < dtProducts.Rows.Count; i++)
                        {
                            recid = id;
                            prodid = Convert.ToInt32(dtProducts.Rows[i]["Product_Id"]);
                            values.Add(prodid);
                        }
                            string valuestring = string.Join(",", values);
                            SqlCommand cmddetail = new SqlCommand("Update Receiving_Detail set Active = 0, Update_User = " + UpdateUser + " , Update_Date = GETDATE() where Receiving_Master_Id = " + id + " and Product_Id not in (" + valuestring + ")", objConn, objTrans);

                        SqlCommand cmddetail1 = new SqlCommand("Update Stock set Active = 0 , Update_User = " + UpdateUser + " , Update_Date = GETDATE() where Receiving_id = " + id + " and Product_Id not in (" + valuestring + ")", objConn, objTrans);

                        SqlCommand cmddetail2 = new SqlCommand("UPDATE General_Ledger SET Active = 0, Update_User = '" + UpdateUser + "', Update_Date = GETDATE() WHERE Receiving_id = " + id + " AND Account_No NOT IN (SELECT Account_No FROM Products WHERE product_id IN (" + valuestring + ")) and debit != 0", objConn, objTrans);
                        cmd.CommandType = System.Data.CommandType.Text;
                        cmddetail.ExecuteNonQuery();
                        cmddetail1.ExecuteNonQuery();
                        cmddetail2.ExecuteNonQuery();
                        count += 1;
                      
                    }
                    objTrans.Commit();

                }
                catch (Exception ex)
                {
                    if (objTrans != null)
                        objTrans.Rollback();
                    
                    // Pass the original error message from SP to user
                    if (ex.InnerException != null)
                        throw new Exception(ex.InnerException.Message, ex);
                    else
                        throw new Exception(ex.Message, ex);
                }
                finally
                {
                    objConn.Close();
                }

            }
        }

        public void DeleteRecMaster(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("update Receiving_Master set Active = 0 where Receiving_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void DeleteRecDetail(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("update Receiving_Detail set Active = 0 where Receiving_Master_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public DataTable GetProducts()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Products where Active = 1 and approved = 1", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetProductCode(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Products where Active = 1 and Product_Id = @id", con);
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

        public DataTable GetProductbyBarcode(string Barcode)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Products where barcode = @Barcode and active = 1 and approved = 1", con);
            cmd.CommandType = CommandType.Text;
            //cmd.Parameters.AddWithValue("@Barcode", Barcode);
            cmd.Parameters.Add("@Barcode", SqlDbType.NVarChar).Value = Barcode.ToString();
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

    }
}
