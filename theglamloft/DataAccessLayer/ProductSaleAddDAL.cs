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
    public class ProductSaleAddDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();
        public DataTable AdminGetProductsLookup(int SaleMasterId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetProductsLookup", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@ProductCode", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@ProductName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@BrandName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@CategoryName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32(9999999));
                cmd.Parameters.AddWithValue("@SaleMasterId", SaleMasterId);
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
        public DataTable ProductLookupSearch(string ProductCode, string ProductName, string BrandName, string CategoryName,  int PageNo, int NoofRecord, int SaleMasterId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetProductsLookup", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ProductId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@ProductCode", ProductCode);
                cmd.Parameters.AddWithValue("@ProductName", ProductName);
                cmd.Parameters.AddWithValue("@BrandName", BrandName);
                cmd.Parameters.AddWithValue("@CategoryName", CategoryName);
                cmd.Parameters.AddWithValue("@Active", Convert.ToInt32(1));
                cmd.Parameters.AddWithValue("@Page_Number", PageNo);
                cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
                cmd.Parameters.AddWithValue("@SaleMasterId", SaleMasterId);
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
        public DataTable GetProductStock(int ProductId, int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminCheckstockonProdsaleform", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProductId", ProductId);
            cmd.Parameters.AddWithValue("@Branchid", BranchId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public void SaveSaleMaster(int CustomerId, string CustomerName, string CustomerCode, string CustPhoneNo, DateTime SaleDate, string AccountNo, int PaymentMethodId, string ReferenceNo, decimal CashAmount, decimal BankAmount, string AccountNoBank, decimal TotalAmount, decimal ReceiveAmount, int BranchId, int InsertUser, DataTable dtProducts, int CustomerSourceId)
        {
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("AdminInsertProductSaleMaster", objConn, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CustomerId", CustomerId);
                    cmd.Parameters.AddWithValue("@CustomerName", CustomerName);
                    cmd.Parameters.AddWithValue("@CustPhoneNo", CustPhoneNo);
                    cmd.Parameters.AddWithValue("@SaleDate", SaleDate);
                    cmd.Parameters.AddWithValue("@AccountNo", AccountNo);
                    cmd.Parameters.AddWithValue("@PaymentMethodId", PaymentMethodId);
                    cmd.Parameters.AddWithValue("@ReferenceNo", ReferenceNo);
                    cmd.Parameters.AddWithValue("@CashAmount", CashAmount);
                    cmd.Parameters.AddWithValue("@BankAmount", BankAmount);
                    cmd.Parameters.AddWithValue("@AccountNoBank", AccountNoBank);
                    cmd.Parameters.AddWithValue("@TotalAmount", TotalAmount);
                    cmd.Parameters.AddWithValue("@ReceiveAmount", ReceiveAmount);
                    cmd.Parameters.AddWithValue("@BranchId", BranchId);
                    cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                    cmd.ExecuteNonQuery();

                    int Count = 0;

                    if (dtProducts != null && dtProducts.Rows.Count > 0)
                        for (int i = 0; i <= dtProducts.Rows.Count - 1; i++)
                        {
                            SqlCommand cmdDetail = new SqlCommand("AdminInsertProductSaleDetail", objConn, objTrans);
                            cmdDetail.CommandType = System.Data.CommandType.StoredProcedure;
                            cmdDetail.Parameters.AddWithValue("@ProductId", Convert.ToInt32(dtProducts.Rows[i]["Product_Id"]));
                            cmdDetail.Parameters.AddWithValue("@Qty", Convert.ToDecimal(dtProducts.Rows[i]["Qty"]));
                            cmdDetail.Parameters.AddWithValue("@Price", Convert.ToDecimal(dtProducts.Rows[i]["Price"]));
                            cmdDetail.Parameters.AddWithValue("@TotalAmount", Convert.ToDecimal(dtProducts.Rows[i]["Total_Amount"]));
                            cmdDetail.Parameters.AddWithValue("@InsertUser", InsertUser);
                            cmdDetail.ExecuteNonQuery();
                            Count += 1;
                        }

                    if (CustPhoneNo != "" && CustomerCode != "")
                    {
                        SqlCommand cmdCustomer = new SqlCommand("AdminInsertCustomer", objConn, objTrans);
                        cmdCustomer.CommandType = System.Data.CommandType.StoredProcedure;
                        cmdCustomer.Parameters.AddWithValue("@CustomerCode", CustomerCode);
                        cmdCustomer.Parameters.AddWithValue("@CustomerName", CustomerName);
                        cmdCustomer.Parameters.AddWithValue("@CustomerSO_WO", "");
                        cmdCustomer.Parameters.AddWithValue("@MobileNo", CustPhoneNo);
                        cmdCustomer.Parameters.AddWithValue("@CNIC", "");
                        cmdCustomer.Parameters.AddWithValue("@RegistrationDate", SaleDate);
                        cmdCustomer.Parameters.AddWithValue("@BranchId", BranchId);
                        cmdCustomer.Parameters.AddWithValue("@InsertUser", InsertUser);
                        cmdCustomer.Parameters.AddWithValue("@Customer_Source_Id", CustomerSourceId);
                        cmdCustomer.ExecuteNonQuery();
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
        public DataTable GetMasterDataForEdit(int ProductSaleId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from ProductSale_Master where Sale_Id = @ProductSaleId", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@ProductSaleId", ProductSaleId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetDetailDataForEdit(int ProductSaleId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select psd.Product_Id,p.Product_Name, psd.Qty, psd.Price, psd.Total_Amount, 0 as 'IsNew' from ProductSale_Detail psd inner join Products p on p.Product_Id = psd.Product_Id where psd.Active = 1 and psd.SaleMaster_Id = @ProductSaleId", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@ProductSaleId", ProductSaleId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable CheckDataForUpdate(int id, int proid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from ProductSale_Detail where SaleMaster_Id = @id and Product_Id = @proid and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@proid", proid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public void UpdateSaleMaster(DateTime SaleDate, string AccountNo, int PaymentMethodId, string ReferenceNo, decimal CashAmount, decimal BankAmount, string AccountNoBank, decimal TotalAmount, decimal ReceiveAmount, int UpdateUser, int id, DataTable dtProducts, int proid)
        {
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("AdminUpdateProductSaleMaster", objConn, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SaleDate", SaleDate);
                    cmd.Parameters.AddWithValue("@AccountNo", AccountNo);
                    cmd.Parameters.AddWithValue("@PaymentMethodId", PaymentMethodId);
                    cmd.Parameters.AddWithValue("@ReferenceNo", ReferenceNo);
                    cmd.Parameters.AddWithValue("@CashAmount", CashAmount);
                    cmd.Parameters.AddWithValue("@BankAmount", BankAmount);
                    cmd.Parameters.AddWithValue("@AccountNoBank", AccountNoBank);
                    cmd.Parameters.AddWithValue("@TotalAmount", TotalAmount);
                    cmd.Parameters.AddWithValue("@ReceiveAmount", ReceiveAmount);
                    cmd.Parameters.AddWithValue("@UpdateUser", UpdateUser);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    int Count = 0;

                    if (dtProducts != null && dtProducts.Rows.Count > 0)
                        for (int i = 0; i <= dtProducts.Rows.Count - 1; i++)
                        {
                            SqlCommand cmdDetail = new SqlCommand("AdminUpdateProductSaleDetail", objConn, objTrans);
                            cmdDetail.CommandType = System.Data.CommandType.StoredProcedure;
                            cmdDetail.Parameters.AddWithValue("@Qty", Convert.ToInt32(dtProducts.Rows[i]["Qty"]));
                            cmdDetail.Parameters.AddWithValue("@Price", Convert.ToDecimal(dtProducts.Rows[i]["Price"]));
                            cmdDetail.Parameters.AddWithValue("@TotalAmount", Convert.ToDecimal(dtProducts.Rows[i]["Total_Amount"]));
                            cmdDetail.Parameters.AddWithValue("@UpdateUser", UpdateUser);
                            cmdDetail.Parameters.AddWithValue("@Proid", proid);
                            cmdDetail.Parameters.AddWithValue("@id", id);
                            cmdDetail.ExecuteNonQuery();
                            Count += 1;
                        }
                    objTrans.Commit();
                }
                catch (Exception)
                {

                    objTrans.Rollback();
                }
                finally
                {
                    objConn.Close();
                }
            }
        }

        public void UpdateMasterInsertDetail(DateTime SaleDate, string AccountNo, int PaymentMethodId, string ReferenceNo, decimal CashAmount, decimal BankAmount, string AccountNoBank, decimal TotalAmount, decimal ReceiveAmount, int UpdateUser, int id, DataTable dtProducts)
        {
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("AdminUpdateProductSaleMaster", objConn, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SaleDate", SaleDate);
                    cmd.Parameters.AddWithValue("@AccountNo", AccountNo);
                    cmd.Parameters.AddWithValue("@PaymentMethodId", PaymentMethodId);
                    cmd.Parameters.AddWithValue("@ReferenceNo", ReferenceNo);
                    cmd.Parameters.AddWithValue("@CashAmount", CashAmount);
                    cmd.Parameters.AddWithValue("@BankAmount", BankAmount);
                    cmd.Parameters.AddWithValue("@AccountNoBank", AccountNoBank);
                    cmd.Parameters.AddWithValue("@TotalAmount", TotalAmount);
                    cmd.Parameters.AddWithValue("@ReceiveAmount", ReceiveAmount);
                    cmd.Parameters.AddWithValue("@UpdateUser", UpdateUser);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();

                    int Count = 0;

                    if (dtProducts != null && dtProducts.Rows.Count > 0)
                        for (int i = 0; i <= dtProducts.Rows.Count - 1; i++)
                        {
                            SqlCommand cmdDetail = new SqlCommand("AdminInsertProductSaleDetailonEdit", objConn, objTrans);
                            cmdDetail.CommandType = System.Data.CommandType.StoredProcedure;
                            cmdDetail.Parameters.AddWithValue("@ProductId", Convert.ToInt32(dtProducts.Rows[i]["Product_Id"]));
                            cmdDetail.Parameters.AddWithValue("@Qty", Convert.ToInt32(dtProducts.Rows[i]["Qty"]));
                            cmdDetail.Parameters.AddWithValue("@Price", Convert.ToDecimal(dtProducts.Rows[i]["Price"]));
                            cmdDetail.Parameters.AddWithValue("@TotalAmount", Convert.ToDecimal(dtProducts.Rows[i]["Total_Amount"]));
                            cmdDetail.Parameters.AddWithValue("@InsertUser", UpdateUser);
                            cmdDetail.Parameters.AddWithValue("@ProductMasterId", id);
                            cmdDetail.ExecuteNonQuery();
                            Count += 1;
                        }
                    objTrans.Commit();
                }
                catch (Exception)
                {
                    objTrans.Rollback();
                }
                finally
                {
                    objConn.Close();
                }
            }
        }

        public void DeleteSaleProduct(DateTime SaleDate, string AccountNo, int PaymentMethodId, string ReferenceNo, decimal CashAmount, decimal BankAmount, string AccountNoBank, decimal TotalAmount, decimal ReceiveAmount, int UpdateUser, int id, DataTable dtProducts)
        {
            SqlTransaction objTrans = null;
            using (SqlConnection objConn = new SqlConnection(constr))
            {
                try
                {
                    objConn.Open();
                    objTrans = objConn.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("AdminUpdateProductSaleMaster", objConn, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@SaleDate", SaleDate);
                    cmd.Parameters.AddWithValue("@AccountNo", AccountNo);
                    cmd.Parameters.AddWithValue("@PaymentMethodId", PaymentMethodId);
                    cmd.Parameters.AddWithValue("@ReferenceNo", ReferenceNo);
                    cmd.Parameters.AddWithValue("@CashAmount", CashAmount);
                    cmd.Parameters.AddWithValue("@BankAmount", BankAmount);
                    cmd.Parameters.AddWithValue("@AccountNoBank", AccountNoBank);
                    cmd.Parameters.AddWithValue("@TotalAmount", TotalAmount);
                    cmd.Parameters.AddWithValue("@ReceiveAmount", ReceiveAmount);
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
                        SqlCommand cmddetail = new SqlCommand("Update ProductSale_Detail set Active = 0, Update_User = " + UpdateUser + " , Update_Date = GETDATE() where SaleMaster_Id = " + id + " and Product_Id not in (" + valuestring + ")", objConn, objTrans);

                        SqlCommand cmddetail1 = new SqlCommand("Update Stock set Active = 0 , Update_User = " + UpdateUser + " , Update_Date = GETDATE() where Product_Sale_id = " + id + " and Product_Id not in (" + valuestring + ")", objConn, objTrans);

                        SqlCommand cmddetail2 = new SqlCommand("UPDATE General_Ledger SET Active = 0, Update_User = '" + UpdateUser + "', Update_Date = GETDATE() WHERE ProductSale_Id = " + id + " AND Account_No NOT IN (SELECT Account_No FROM Products WHERE product_Id IN (" + valuestring + ")) and credit != 0", objConn, objTrans);
                        cmd.CommandType = System.Data.CommandType.Text;
                        cmddetail.ExecuteNonQuery();
                        cmddetail1.ExecuteNonQuery();
                        cmddetail2.ExecuteNonQuery();
                        count += 1;

                    }
                    objTrans.Commit();

                }
                catch (Exception)
                {

                    objTrans.Rollback();
                }
                finally
                {
                    objConn.Close();
                }

            }
        }

        public void DeleteSaleMaster(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("update ProductSale_Master set Active = 0 where Sale_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void DeleteSaleDetail(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("update ProductSale_Detail set Active = 0 where SaleMaster_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public DataTable GetProductCost(int ProductId, int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminCheckRecPriceonProdSale", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ProductId", ProductId);
            cmd.Parameters.AddWithValue("@BranchId", BranchId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
    }
}
