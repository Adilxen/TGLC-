using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Security;
using System.Web.UI.WebControls;

namespace DataAccessLayer
{
    public class DealInsertDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetDeal()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select Deal_Id, Deal_Name from Deal where Active = 1", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetService()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select Service_Id, Service_Name from Services where Active = 1", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public DataTable CheckDeplicateonAdd(string DealName)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Deal where Deal_name = @DealName and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@DealName", DealName);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable SaveDeal(string DealName, decimal DealPrice, int DealType, int CatId, int UserId, string image)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminInsertDeal", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DealName", DealName);
            cmd.Parameters.AddWithValue("@DealPrice", DealPrice);
            cmd.Parameters.AddWithValue("@DealType", DealType);
            cmd.Parameters.AddWithValue("@DealCat", CatId);
            cmd.Parameters.AddWithValue("@InsertUser", UserId);
            cmd.Parameters.AddWithValue("@Image", image);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public void SaveDealService(DataTable dttable, int InsertUser)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                try
                {
                    int count = 0;
                    if (dttable != null && dttable.Rows.Count > 0)
                    {
                        for (int i = 0; i < dttable.Rows.Count; i++)
                        {
                            SqlCommand cmd = new SqlCommand("AdminInsertDealService", con);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@DealId", Convert.ToInt32(dttable.Rows[i]["Deal_Id"]));
                            cmd.Parameters.AddWithValue("@ServiceId", Convert.ToInt32(dttable.Rows[i]["Service_id"]));
                            cmd.Parameters.AddWithValue("@NoofTime", Convert.ToInt32(dttable.Rows[i]["No_of_Times"]));
                            cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                            cmd.ExecuteNonQuery();
                            count += 1;

                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }

        public void UpdateDealService(DataTable dttable, int InsertUser)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                try
                {
                    int count = 0;
                    if (dttable != null && dttable.Rows.Count > 0)
                    {
                        for (int i = 0; i < dttable.Rows.Count; i++)
                        {
                            SqlCommand cmd = new SqlCommand("[AdminUpdateInsertDealService]", con);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@DealId", Convert.ToInt32(dttable.Rows[i]["Deal_Id"]));
                            cmd.Parameters.AddWithValue("@ServiceId", Convert.ToInt32(dttable.Rows[i]["Service_id"]));
                            cmd.Parameters.AddWithValue("@NoofTime", Convert.ToInt32(dttable.Rows[i]["No_of_Times"]));
                            cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                            
                            cmd.ExecuteNonQuery();
                            count += 1;

                        }
                    }
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }
        public DataTable CheckDataForUpdate(int id, int ServiceId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Deal_Services where Deal_Id = @id and Service_Id = @ServiceId and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@ServiceId", ServiceId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetDealEdit(int Dealid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Deal where deal_id = @dealid and active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@dealid", Dealid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public DataTable GetDealServiceEdit(int Dealid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select ds.Deal_id, ds.service_id, d.deal_name, s.Service_Name, ds.No_of_Times, 0 as 'IsNew' from Deal_Services ds inner join deal d on d.deal_id = ds.deal_id inner join Services s on s.Service_Id = ds.service_id where ds.active = 1 and ds.deal_id = @dealid", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@dealid", Dealid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable CheckDuplicateonedit(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select * from Deal where Deal_Id = @DealId and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@DealId", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable UpdateDeal(string DealName, decimal DealPrice, int Userid, int Dealid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminUpdateDeal", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@DealName", DealName);
            cmd.Parameters.AddWithValue("@DealPrice", DealPrice);
            cmd.Parameters.AddWithValue("@UpdateUser", Userid);
            cmd.Parameters.AddWithValue("@Dealid", Dealid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public void DeleteDealService(DataTable dttable, int Userid)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                int count = 0;
                int Dealid;
                int serviceid;
                List<int> values = new List<int>();
                List<int> values1 = new List<int>();
                if (dttable != null && dttable.Rows.Count > 0)
                {
                    for (int i = 0; i < dttable.Rows.Count; i++)
                    {
                        Dealid = Convert.ToInt32(dttable.Rows[i]["Deal_Id"]);
                        serviceid = Convert.ToInt32(dttable.Rows[i]["Service_Id"]);
                        values.Add(Dealid);
                        values1.Add(serviceid);
                    }
                    string valueString = string.Join(",", values);
                    string value1String = string.Join(",", values1);

                    SqlCommand cmd = new SqlCommand("Update Deal_services set active = 0 , Update_Date = Getdate() , Update_User = " + Userid + " where Deal_id in (" + valueString + ") and service_id not in (" + value1String + ")", con);
                    cmd.CommandType = System.Data.CommandType.Text;
                    cmd.ExecuteNonQuery();
                    count += 1;
                }
                con.Close();

            }
        }

        public DataTable DeleteDeal(int id, int userid)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminDeleteDeal", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Dealid", id);
            cmd.Parameters.AddWithValue("@Userid", userid);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;

        }


        public DataTable GetDealCategory()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from deal_category where active = 1", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
    }
}