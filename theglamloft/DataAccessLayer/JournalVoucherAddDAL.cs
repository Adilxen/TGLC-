using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class JournalVoucherAddDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();
        
        public string GetJVCode()
        {
            try
            {
                string JV_Code;
                SqlConnection con = new SqlConnection(constr);
                con.Open();
                //SqlCommand cmd = new SqlCommand("SELECT MAX(CONVERT(int, JV_Code)) FROM Journal_Voucher", con);
                SqlCommand cmd = new SqlCommand("SELECT RIGHT(MAX(JV_Code), 5) AS JV_Code FROM Journal_Voucher", con);
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    JV_Code = result.ToString();
                    if (JV_Code == "")
                    {
                        JV_Code = "00000";
                    }
                    con.Close();
                    return JV_Code;
                }
                else
                {
                    con.Close();
                    return "00000";
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DataTable GetSubsidiaryAccount()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select Subsidiary_Account_Id, Subsidiary_Account_Title from Subsidiary_Account where Active = 1", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable CheckDataForUpdate(int DebitAcc, int CreditAcc)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from Journal_Voucher where DebitAccount_Id = @DebitAcc and CreditAccount_Id = @CreditAcc and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@DebitAcc", DebitAcc);
            cmd.Parameters.AddWithValue("@CreditAcc", CreditAcc);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public void InsertJournalVoucher(string JVCode, DataTable dttable, DateTime VoucherDate, int InsertUser)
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
                            SqlCommand cmd = new SqlCommand("AdminInsertJournalVoucher", con);
                            cmd.CommandType = CommandType.StoredProcedure;
                            //cmd.Parameters.AddWithValue("@JVCode", JVCode);
                            cmd.Parameters.AddWithValue("@JVCode", dttable.Rows[i]["JV_Code"].ToString());
                            cmd.Parameters.AddWithValue("@DebitAccountId", Convert.ToInt32(dttable.Rows[i]["DebitAccount_Id"]));
                            cmd.Parameters.AddWithValue("@CreditAccountId", Convert.ToInt32(dttable.Rows[i]["CreditAccount_Id"]));
                            cmd.Parameters.AddWithValue("@Amount", Convert.ToInt32(dttable.Rows[i]["Amount"]));
                            cmd.Parameters.AddWithValue("@Description", dttable.Rows[i]["Description"].ToString());
                            //cmd.Parameters.AddWithValue("@VoucherDate", VoucherDate);
                            cmd.Parameters.AddWithValue("@VoucherDate", dttable.Rows[i]["VoucherDate"]);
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
        public void InsertJournalVoucher(string JVCode, int DebitAccount_Id, int CreditAccount_Id, decimal Amount, string Description,  DateTime VoucherDate, int InsertUser, int BranchId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand("AdminInsertJournalVoucher", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@JVCode", JVCode);
                    cmd.Parameters.AddWithValue("@DebitAccountId", DebitAccount_Id);
                    cmd.Parameters.AddWithValue("@CreditAccountId", CreditAccount_Id);
                    cmd.Parameters.AddWithValue("@Amount", Amount);
                    cmd.Parameters.AddWithValue("@Description", Description);
                    cmd.Parameters.AddWithValue("@VoucherDate", VoucherDate);
                    cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                    cmd.Parameters.AddWithValue("@BranchId", BranchId);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }
        public void UpdateJournalVoucher(string JVCode, DataTable dttable, DateTime VoucherDate, int InsertUser)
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
                            SqlCommand cmd = new SqlCommand("AdminUpdateJournalVoucher", con);
                            cmd.CommandType = CommandType.StoredProcedure;
                            //cmd.Parameters.AddWithValue("@JVCode", JVCode);
                            cmd.Parameters.AddWithValue("@JVCode", dttable.Rows[i]["JV_Code"].ToString());
                            cmd.Parameters.AddWithValue("@DebitAccountId", Convert.ToInt32(dttable.Rows[i]["DebitAccount_Id"]));
                            cmd.Parameters.AddWithValue("@CreditAccountId", Convert.ToInt32(dttable.Rows[i]["CreditAccount_Id"]));
                            cmd.Parameters.AddWithValue("@Amount", Convert.ToInt32(dttable.Rows[i]["Amount"]));
                            cmd.Parameters.AddWithValue("@Description", dttable.Rows[i]["Description"].ToString());                
                            //cmd.Parameters.AddWithValue("@VoucherDate", VoucherDate);
                            cmd.Parameters.AddWithValue("@VoucherDate", dttable.Rows[i]["VoucherDate"]);
                            cmd.Parameters.AddWithValue("@ModifyUser", InsertUser);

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
        public void UpdateJournalVoucher(string JVCode, int DebitAccount_Id, int CreditAccount_Id, decimal Amount, string Description, DateTime VoucherDate, int InsertUser, int BranchId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand("AdminUpdateJournalVoucher", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@JVCode", JVCode);
                    cmd.Parameters.AddWithValue("@DebitAccountId", DebitAccount_Id);
                    cmd.Parameters.AddWithValue("@CreditAccountId", CreditAccount_Id);
                    cmd.Parameters.AddWithValue("@Amount", Amount);
                    cmd.Parameters.AddWithValue("@Description", Description);
                    cmd.Parameters.AddWithValue("@VoucherDate", VoucherDate);
                    cmd.Parameters.AddWithValue("@ModifyUser", InsertUser);
                    cmd.Parameters.AddWithValue("@BranchId", BranchId);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }

        public DataTable GetJournalVoucherForEdit(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select JV_Code, jv.DebitAccount_Id, subAD.Subsidiary_Account_Title AS DebitAccountName,  jv.CreditAccount_Id, subAC.Subsidiary_Account_Title AS CreditAccountName, jv.Amount, jv.Description, jv.VoucherDate, jv.Branch_Id, 0 as 'IsNew' from Journal_Voucher jv inner JOIN Subsidiary_Account subAD  ON subAD.Subsidiary_Account_Id = jv.DebitAccount_Id inner join Subsidiary_Account subAC  ON subAC.Subsidiary_Account_Id = jv.CreditAccount_Id where jv.JournalVoucher_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetJVCodeDateEdit(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select JV_Code, VoucherDate from Journal_Voucher where JournalVoucher_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public void DeleteJournalVoucher(string JVCode,DataTable dttable, int Userid)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                int count = 0;
                int DebitAcc;
                int CreditAcc;
                List<int> values = new List<int>();
                List<int> values1 = new List<int>();
                if (dttable != null && dttable.Rows.Count > 0)
                {
                    for (int i = 0; i < dttable.Rows.Count; i++)
                    {
                        DebitAcc = Convert.ToInt32(dttable.Rows[i]["DebitAccount_Id"]);
                        CreditAcc = Convert.ToInt32(dttable.Rows[i]["CreditAccount_Id"]);
                        values.Add(DebitAcc);
                        values1.Add(CreditAcc);
                    }
                    string valueString = string.Join(",", values);
                    string value1String = string.Join(",", values1);

                    SqlCommand cmd = new SqlCommand("Update Journal_Voucher set active = 0 , Modify_Date = Getdate() , Modify_User = " + Userid + " where DebitAccount_Id in (" + valueString + ") and CreditAccount_Id not in (" + value1String + ") and JV_Code = @JVCode", con);
                    cmd.CommandType = System.Data.CommandType.Text;
                    cmd.Parameters.AddWithValue("@JVCode", JVCode);
                    cmd.ExecuteNonQuery();
                    count += 1;
                }
                con.Close();

            }
        }
    }
}
