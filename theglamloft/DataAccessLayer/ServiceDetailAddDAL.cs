using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;

namespace DataAccessLayer
{
    public class ServiceDetailAddDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["Model"].ToString();
        public void InsertServiceRecipeMaster(int ServiceId, string RecipeName, int Duration, string ServiceImage, int Gender, int InsertUser, DataTable dtRecipeDetail)
        {
            SqlTransaction objTrans = null;
            using (SqlConnection con = new SqlConnection(constr))
            {
                try
                {
                    con.Open();
                    objTrans = con.BeginTransaction();
                    SqlCommand cmd = new SqlCommand("AdminInsertServiceRecipeMaster", con, objTrans);
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
                    cmd.Parameters.AddWithValue("@RecipeName", RecipeName);
                    cmd.Parameters.AddWithValue("@Duration", Duration);
                    cmd.Parameters.AddWithValue("@ServiceImage", ServiceImage);
                    cmd.Parameters.AddWithValue("@Gender", Gender);
                    cmd.Parameters.AddWithValue("@InsertUser", InsertUser);

                    cmd.ExecuteNonQuery();
                    int Count = 0;
                    if (dtRecipeDetail != null && dtRecipeDetail.Rows.Count > 0)
                    {
                        for (int i = 0; i <= dtRecipeDetail.Rows.Count - 1; i++)
                        {
                            SqlCommand cmdDetail = new SqlCommand("AdminInsertServiceRecipeDetail", con, objTrans);
                            cmdDetail.CommandType = System.Data.CommandType.StoredProcedure;
                            cmdDetail.Parameters.AddWithValue("@ServiceId", Convert.ToInt32(dtRecipeDetail.Rows[i]["Service_Id"]));
                            cmdDetail.Parameters.AddWithValue("@ProductId", Convert.ToInt32(dtRecipeDetail.Rows[i]["Product_Id"]));
                            cmdDetail.Parameters.AddWithValue("@NoofUsage", Convert.ToInt32(dtRecipeDetail.Rows[i]["No_of_Usage"]));
                            cmdDetail.Parameters.AddWithValue("@Steps", dtRecipeDetail.Rows[i]["Steps"].ToString());
                            cmdDetail.Parameters.AddWithValue("@InsertUser", InsertUser);

                            cmdDetail.ExecuteNonQuery();

                            Count += 1;
                        }
                    }
                    objTrans.Commit();
                }
                catch (Exception)
                {
                    objTrans.Rollback();
                }
                finally
                {
                    con.Close();
                }
            }
        }
        public void UpdateServiceRecipeMaster(
     int recipeMasterId,
     int serviceId,
     string recipeName,
     int duration,
     string serviceImage,
     int gender,
     int modifyUser,
     DateTime modifyDate,
     DataTable dtRecipeDetail,
     List<int> deletedDetailIds = null)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();

                using (SqlTransaction trans = con.BeginTransaction())
                {
                    try
                    {
                        // ===== MASTER UPDATE =====
                        using (SqlCommand cmd = new SqlCommand("AdminUpdateServiceRecipeMaster", con, trans))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;

                            cmd.Parameters.Add("@RecipeMasterId", SqlDbType.Int).Value = recipeMasterId;
                            cmd.Parameters.Add("@ServiceId", SqlDbType.Int).Value = serviceId;
                            cmd.Parameters.Add("@RecipeName", SqlDbType.NVarChar).Value = recipeName ?? string.Empty;
                            cmd.Parameters.Add("@Duration", SqlDbType.Int).Value = duration;
                            cmd.Parameters.Add("@ServiceImage", SqlDbType.NVarChar).Value = serviceImage ?? string.Empty;
                            cmd.Parameters.Add("@Gender", SqlDbType.Int).Value = gender;
                            cmd.Parameters.Add("@ModifyUser", SqlDbType.Int).Value = modifyUser;
                            cmd.Parameters.Add("@ModifyDate", SqlDbType.DateTime).Value = modifyDate;

                            cmd.ExecuteNonQuery();
                        }

                        // ===== DELETE REMOVED DETAILS =====
                        if (deletedDetailIds != null && deletedDetailIds.Count > 0)
                        {
                            foreach (int detailId in deletedDetailIds)
                            {
                                if (detailId > 0) // Only delete if it was saved in DB (has valid ID)
                                {
                                    using (SqlCommand cmdDelete = new SqlCommand(
                                        "UPDATE ServiceRecipeDetail SET Active = 0, Modify_User = @ModifyUser, Modify_Date = @ModifyDate WHERE RecipeDetail_Id = @RecipeDetailId", 
                                        con, trans))
                                    {
                                        cmdDelete.Parameters.Add("@RecipeDetailId", SqlDbType.Int).Value = detailId;
                                        cmdDelete.Parameters.Add("@ModifyUser", SqlDbType.Int).Value = modifyUser;
                                        cmdDelete.Parameters.Add("@ModifyDate", SqlDbType.DateTime).Value = modifyDate;
                                        cmdDelete.ExecuteNonQuery();
                                        
                                        Debug.WriteLine("Soft Deleted RecipeDetailId: " + detailId);
                                    }
                                }
                            }
                        }

                        // ===== INSERT NEW / UPDATE EXISTING DETAILS =====
                        if (dtRecipeDetail != null && dtRecipeDetail.Rows.Count > 0)
                        {
                            foreach (DataRow dr in dtRecipeDetail.Rows)
                            {
                                int isNew = dr["IsNew"] == DBNull.Value ? 0 : Convert.ToInt32(dr["IsNew"]);
                                int recipeDetailId = dr["RecipeDetail_Id"] == DBNull.Value ? 0 : Convert.ToInt32(dr["RecipeDetail_Id"]);

                                if (isNew == 1 || recipeDetailId == 0)
                                {
                                    // ===== INSERT NEW ROW =====
                                    Debug.WriteLine("Inserting New Detail - ServiceId: " + dr["Service_Id"].ToString());
                                    
                                    // ✅ Update mode mein AdminUpdateServiceRecipeDetail use karein (RecipeDetailId = 0) 
                                    // taake sahi RecipeMasterId use ho
                                    using (SqlCommand cmdInsert = new SqlCommand("AdminUpdateServiceRecipeDetail", con, trans))
                                    {
                                        cmdInsert.CommandType = CommandType.StoredProcedure;
                                        
                                        // RecipeDetailId = 0 for INSERT
                                        cmdInsert.Parameters.Add("@RecipeDetailId", SqlDbType.Int).Value = 0;
                                        
                                        // ✅ RecipeMasterId properly set karein
                                        int recipeMasterIdValue = 0;
                                        if (dr.Table.Columns.Contains("RecipeMaster_Id") && dr["RecipeMaster_Id"] != DBNull.Value)
                                        {
                                            recipeMasterIdValue = Convert.ToInt32(dr["RecipeMaster_Id"]);
                                        }
                                        else
                                        {
                                            recipeMasterIdValue = recipeMasterId; // Method parameter se use karein
                                        }
                                        
                                        // Agar valid ho to pass karein, warna NULL (SP apna default logic use karega)
                                        if (recipeMasterIdValue > 0)
                                        {
                                            cmdInsert.Parameters.Add("@RecipeMasterId", SqlDbType.Int).Value = recipeMasterIdValue;
                                        }
                                        else
                                        {
                                            cmdInsert.Parameters.Add("@RecipeMasterId", SqlDbType.Int).Value = DBNull.Value;
                                        }
                                        
                                        cmdInsert.Parameters.Add("@ServiceId", SqlDbType.Int).Value = dr["Service_Id"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Service_Id"]);
                                        cmdInsert.Parameters.Add("@ProductId", SqlDbType.Int).Value = dr["Product_Id"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Product_Id"]);
                                        cmdInsert.Parameters.Add("@NoofUsage", SqlDbType.Int).Value = dr["No_of_Usage"] == DBNull.Value ? 0 : Convert.ToInt32(dr["No_of_Usage"]);
                                        cmdInsert.Parameters.Add("@Steps", SqlDbType.NVarChar).Value = dr["Steps"] == DBNull.Value ? string.Empty : dr["Steps"].ToString();
                                        cmdInsert.Parameters.Add("@ModifyUser", SqlDbType.Int).Value = modifyUser;
                                        cmdInsert.Parameters.Add("@ModifyDate", SqlDbType.DateTime).Value = modifyDate;
                                        
                                        cmdInsert.ExecuteNonQuery();
                                    }
                                }
                                else
                                {
                                    // ===== UPDATE EXISTING ROW =====
                                    Debug.WriteLine("Updating RecipeDetailId: " + recipeDetailId);
                                    
                                    using (SqlCommand cmdUpdate = new SqlCommand("AdminUpdateServiceRecipeDetail", con, trans))
                                    {
                                        cmdUpdate.CommandType = CommandType.StoredProcedure;

                                        cmdUpdate.Parameters.Add("@RecipeDetailId", SqlDbType.Int).Value = recipeDetailId;
                                        
                                        // ✅ RecipeMasterId parameter add karein
                                        int recipeMasterIdValue = 0;
                                        if (dr.Table.Columns.Contains("RecipeMaster_Id") && dr["RecipeMaster_Id"] != DBNull.Value)
                                        {
                                            recipeMasterIdValue = Convert.ToInt32(dr["RecipeMaster_Id"]);
                                        }
                                        else
                                        {
                                            recipeMasterIdValue = recipeMasterId; // Method parameter se use karein
                                        }
                                        
                                        // Agar valid ho to pass karein, warna NULL (SP apna default logic use karega)
                                        if (recipeMasterIdValue > 0)
                                        {
                                            cmdUpdate.Parameters.Add("@RecipeMasterId", SqlDbType.Int).Value = recipeMasterIdValue;
                                        }
                                        else
                                        {
                                            cmdUpdate.Parameters.Add("@RecipeMasterId", SqlDbType.Int).Value = DBNull.Value;
                                        }
                                        
                                        cmdUpdate.Parameters.Add("@ServiceId", SqlDbType.Int).Value = dr["Service_Id"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Service_Id"]);
                                        cmdUpdate.Parameters.Add("@ProductId", SqlDbType.Int).Value = dr["Product_Id"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Product_Id"]);
                                        cmdUpdate.Parameters.Add("@NoofUsage", SqlDbType.Int).Value = dr["No_of_Usage"] == DBNull.Value ? 0 : Convert.ToInt32(dr["No_of_Usage"]);
                                        cmdUpdate.Parameters.Add("@Steps", SqlDbType.NVarChar).Value = dr["Steps"] == DBNull.Value ? string.Empty : dr["Steps"].ToString();
                                        cmdUpdate.Parameters.Add("@ModifyUser", SqlDbType.Int).Value = modifyUser;
                                        cmdUpdate.Parameters.Add("@ModifyDate", SqlDbType.DateTime).Value = modifyDate;

                                        cmdUpdate.ExecuteNonQuery();
                                    }
                                }
                            }
                        }

                        // ===== COMMIT =====
                        trans.Commit();
                    }
                    catch
                    {
                        // ===== ROLLBACK =====
                        trans.Rollback();
                        throw; // IMPORTANT: never swallow exception
                    }
                }
            }
        }


        public DataTable GetGender()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * from Gender", con);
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
        public DataTable GetServices()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * from Services WHERE Active = 1", con);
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
        public DataTable GetProducts()
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * from Products WHERE Active = 1", con);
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
        public DataTable AdminGetServiceProduct(int ServiceId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("AdminGetServiceRecipeDetails", con);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RecipeDetailId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@RecipeMasterId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
                cmd.Parameters.AddWithValue("@ServiceName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@ProductId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@ProductName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@NoofUsage", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@Steps", Convert.ToString(""));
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
        public DataTable AdminGetRecipeDetail(int RecipeMasterId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("SELECT icm.RecipeDetail_Id, icm.RecipeMaster_Id,icm.Service_Id, s.Service_Name, icm.Product_Id, p.Product_Name, icm.No_of_Usage, icm.Steps, 0 AS IsNew FROM ServiceRecipeDetail icm INNER JOIN ServiceRecipeMaster srm ON icm.RecipeMaster_Id = srm.RecipeMaster_Id INNER JOIN Services s ON srm.Service_Id = s.Service_Id LEFT JOIN Products p ON icm.Product_Id = p.Product_Id Where icm.RecipeMaster_Id = @RecipeMasterId AND icm.Active = 1", con);
                cmd.CommandType = System.Data.CommandType.Text;
                cmd.Parameters.AddWithValue("@RecipeDetailId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@RecipeMasterId", RecipeMasterId);
                cmd.Parameters.AddWithValue("@ServiceId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@ServiceName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@ProductId", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@ProductName", Convert.ToString(""));
                cmd.Parameters.AddWithValue("@NoofUsage", Convert.ToInt32(0));
                cmd.Parameters.AddWithValue("@Steps", Convert.ToString(""));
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
        public DataTable FilterServiceProduct(int SPMId, int ServiceId, int ProductId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * From ServiceRecipeDetail Where SPM_Id = @SPMId OR Service_Id = @ServiceId AND Product_Id = @ProductId", con);
                cmd.Parameters.AddWithValue("@SPMId", SPMId);
                cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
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
        public DataTable FilterRecipeName(int ServiceId, string RecipeName)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * From ServiceRecipeMaster Where Service_Id = @ServiceId AND Recipe_Name = @RecipeName", con);
                cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
                cmd.Parameters.AddWithValue("@RecipeName", RecipeName);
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
        public DataTable FilterServiceRecipeMaster(int RecipeMasterId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("Select * From ServiceRecipeMaster Where RecipeMaster_Id = @RecipeMasterId", con);
                cmd.Parameters.AddWithValue("@RecipeMasterId", RecipeMasterId);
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
        
        /// <summary>
        /// Get Recipe Master by Service Id - to check if recipe already exists for a service
        /// </summary>
        public DataTable GetRecipeMasterByServiceId(int ServiceId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand("SELECT * FROM ServiceRecipeMaster WHERE Service_Id = @ServiceId AND Active = 1", con);
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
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
        
        /// <summary>
        /// Get Recipe Details by Service Id - to load existing recipe details
        /// </summary>
        public DataTable GetRecipeDetailByServiceId(int ServiceId)
        {
            try
            {
                SqlConnection con = new SqlConnection(constr);
                SqlCommand cmd = new SqlCommand(@"SELECT icm.RecipeDetail_Id, icm.RecipeMaster_Id, icm.Service_Id, s.Service_Name, 
                    icm.Product_Id, p.Product_Name, icm.No_of_Usage, icm.Steps, 0 AS IsNew 
                    FROM ServiceRecipeDetail icm 
                    INNER JOIN ServiceRecipeMaster srm ON icm.RecipeMaster_Id = srm.RecipeMaster_Id 
                    INNER JOIN Services s ON srm.Service_Id = s.Service_Id 
                    LEFT JOIN Products p ON icm.Product_Id = p.Product_Id 
                    WHERE srm.Service_Id = @ServiceId AND icm.Active = 1 AND srm.Active = 1", con);
                cmd.CommandType = CommandType.Text;
                cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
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
