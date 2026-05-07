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
    public class BankPaymentVoucherAddDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public string GetBPVCode()
        {
            try
            {
                string BPV_Code;
                SqlConnection con = new SqlConnection(constr);
                con.Open();
                //SqlCommand cmd = new SqlCommand("SELECT MAX(CONVERT(int, BPV_Code)) FROM BankPayment_Voucher", con);
                SqlCommand cmd = new SqlCommand("SELECT RIGHT(MAX(BPV_Code), 5) AS BPV_Code FROM BankPayment_Voucher", con);
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    BPV_Code = result.ToString();
                    if (BPV_Code == "")
                    {
                        BPV_Code = "00000";
                    }
                    con.Close();
                    return BPV_Code;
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
        public DataTable GetDebitAccount()
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("SELECT sa.Subsidiary_Account_Id, sa.Subsidiary_Account_Title FROM Subsidiary_Account sa JOIN Control_Account ca ON sa.Control_Account = ca.Control_Account_Id WHERE (sa.Account_No LIKE 'AL%' OR sa.Account_No LIKE 'AE%' OR sa.Account_No LIKE 'AC%')   AND sa.Active = 1 AND ca.Control_Account_Title NOT IN ('Cash', 'Bank');", con);
            //SqlCommand cmd = new SqlCommand("SELECT sa.Subsidiary_Account_Id, sa.Subsidiary_Account_Title FROM Subsidiary_Account sa JOIN Control_Account ca ON sa.Control_Account = ca.Control_Account_Id WHERE (sa.Account_No LIKE 'AL%' OR sa.Account_No LIKE 'AE%' OR sa.Account_No LIKE 'AC%' OR (sa.Account_No LIKE 'AA%' AND sa.Control_Account = (Select Control_Account_Id from Control_Account where Control_Account_Title = 'Accounts Receivable'))) AND sa.Active = 1 AND ca.Control_Account_Title NOT IN ('Cash', 'Bank');", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetCreditAccount()
        {
            SqlConnection con = new SqlConnection(constr);
            //SqlCommand cmd = new SqlCommand("select * from Subsidiary_Account where Subsidiary_Account_Title = 'Bank' and Active = 1", con);
            SqlCommand cmd = new SqlCommand("select * from Subsidiary_Account where Control_Account = (SELECT Control_Account_ID FROM Control_Account WHERE Control_Account_Title = 'Bank') AND Active = 1;", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable CheckDataForUpdate(int DebitAcc, int CreditAcc)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from BankPayment_Voucher where DebitAccount_Id = @DebitAcc and CreditAccount_Id = @CreditAcc and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@DebitAcc", DebitAcc);
            cmd.Parameters.AddWithValue("@CreditAcc", CreditAcc);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public void InsertBankPaymentVoucher(DataTable dttable, int InsertUser)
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
                            SqlCommand cmd = new SqlCommand("AdminInsertBankPaymentVoucher", con);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@BPVCode", dttable.Rows[i]["BPV_Code"].ToString());
                            cmd.Parameters.AddWithValue("@DebitAccountId", Convert.ToInt32(dttable.Rows[i]["DebitAccount_Id"]));
                            cmd.Parameters.AddWithValue("@CreditAccountId", Convert.ToInt32(dttable.Rows[i]["CreditAccount_Id"]));
                            cmd.Parameters.AddWithValue("@Amount", Convert.ToInt32(dttable.Rows[i]["Amount"]));
                            cmd.Parameters.AddWithValue("@Description", dttable.Rows[i]["Description"].ToString());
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
        public void InsertBankPaymentVoucher(string BPVCode, int DebitAccount_Id, int CreditAccount_Id, decimal Amount, string Description, DateTime VoucherDate, int InsertUser, int Employeeid, int BranchId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand("AdminInsertBankPaymentVoucher", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@BPVCode", BPVCode);
                    cmd.Parameters.AddWithValue("@DebitAccountId", DebitAccount_Id);
                    cmd.Parameters.AddWithValue("@CreditAccountId", CreditAccount_Id);
                    cmd.Parameters.AddWithValue("@Amount", Amount);
                    cmd.Parameters.AddWithValue("@Description", Description);
                    cmd.Parameters.AddWithValue("@VoucherDate", VoucherDate);
                    cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                    cmd.Parameters.AddWithValue("@Employeeid", Employeeid);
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
        public void UpdateBankPaymentVoucher(DataTable dttable, int InsertUser)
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
                            SqlCommand cmd = new SqlCommand("AdminUpdateBankPaymentVoucher", con);
                            cmd.CommandType = CommandType.StoredProcedure;
                            //cmd.Parameters.AddWithValue("@BPVCode", BPVCode);
                            cmd.Parameters.AddWithValue("@BPVCode", dttable.Rows[i]["BPV_Code"].ToString());
                            cmd.Parameters.AddWithValue("@DebitAccountId", Convert.ToInt32(dttable.Rows[i]["DebitAccount_Id"]));
                            cmd.Parameters.AddWithValue("@CreditAccountId", Convert.ToInt32(dttable.Rows[i]["CreditAccount_Id"]));
                            cmd.Parameters.AddWithValue("@Amount", Convert.ToInt32(dttable.Rows[i]["Amount"]));
                            cmd.Parameters.AddWithValue("@Description", dttable.Rows[i]["Description"].ToString());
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
        public void UpdateBankPaymentVoucher(string BPVCode, int DebitAccount_Id, int CreditAccount_Id, decimal Amount, string Description, DateTime VoucherDate, int InsertUser, int Employeeid , int BranchId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand("AdminUpdateBankPaymentVoucher", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@BPVCode", BPVCode);
                    cmd.Parameters.AddWithValue("@DebitAccountId", DebitAccount_Id);
                    cmd.Parameters.AddWithValue("@CreditAccountId", CreditAccount_Id);
                    cmd.Parameters.AddWithValue("@Amount", Amount);
                    cmd.Parameters.AddWithValue("@Description", Description);
                    cmd.Parameters.AddWithValue("@VoucherDate", VoucherDate);
                    cmd.Parameters.AddWithValue("@ModifyUser", InsertUser);
                    cmd.Parameters.AddWithValue("@Employeeid", Employeeid);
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

        public DataTable GetBankPaymentVoucherForEdit(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select BPV_Code, jv.DebitAccount_Id, subAD.Subsidiary_Account_Title AS DebitAccountName,  jv.CreditAccount_Id, subAC.Subsidiary_Account_Title AS CreditAccountName, jv.Amount, jv.Description, jv.VoucherDate, jv.Employee_Id, jv.Branch_Id, 0 as 'IsNew' from BankPayment_Voucher jv inner JOIN Subsidiary_Account subAD  ON subAD.Subsidiary_Account_Id = jv.DebitAccount_Id inner join Subsidiary_Account subAC  ON subAC.Subsidiary_Account_Id = jv.CreditAccount_Id where jv.BankPaymentVoucher_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetBPVCodeDateEdit(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select BPV_Code, VoucherDate from BankPayment_Voucher where BankPaymentVoucher_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public void DeleteBankPaymentVoucher(string BPVCode, DataTable dttable, int Userid)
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

                    SqlCommand cmd = new SqlCommand("Update BankPayment_Voucher set active = 0 , Modify_Date = Getdate() , Modify_User = " + Userid + " where DebitAccount_Id in (" + valueString + ") and CreditAccount_Id not in (" + value1String + ") and BPV_Code = @BPVCode", con);
                    cmd.CommandType = System.Data.CommandType.Text;
                    cmd.Parameters.AddWithValue("@BPVCode", BPVCode);
                    cmd.ExecuteNonQuery();
                    count += 1;
                }
                con.Close();

            }
        }
    }
}
