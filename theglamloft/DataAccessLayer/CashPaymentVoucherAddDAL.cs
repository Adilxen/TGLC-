using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography.X509Certificates;

namespace DataAccessLayer
{
    public class CashPaymentVoucherAddDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public string GetCPVCode()
        {
            try
            {
                string CPV_Code;
                SqlConnection con = new SqlConnection(constr);
                con.Open();
                //SqlCommand cmd = new SqlCommand("SELECT MAX(CONVERT(int, CPV_Code)) FROM CashPayment_Voucher", con);
                SqlCommand cmd = new SqlCommand("SELECT RIGHT(MAX(CPV_Code), 5) AS CPV_Code FROM CashPayment_Voucher", con);
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    CPV_Code = result.ToString();
                    if (CPV_Code == "")
                    {
                        CPV_Code = "00000";
                    }
                    con.Close();
                    return CPV_Code;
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
            SqlCommand cmd = new SqlCommand("SELECT sa.Subsidiary_Account_Id, sa.Subsidiary_Account_Title FROM Subsidiary_Account sa JOIN Control_Account ca ON sa.Control_Account = ca.Control_Account_Id WHERE (sa.Account_No LIKE 'AL%' OR sa.Account_No LIKE 'AE%' OR sa.Account_No LIKE 'AC%') AND sa.Active = 1 AND ca.Control_Account_Title NOT IN ('Cash', 'Bank');", con); //it was operable til 19 / 09 / 2023 12:56PM changing due to showing A/ C receivable

            //SqlCommand cmd = new SqlCommand("SELECT sa.Subsidiary_Account_Id, sa.Subsidiary_Account_Title FROM Subsidiary_Account sa JOIN Control_Account ca ON sa.Control_Account = ca.Control_Account_Id WHERE(sa.Account_No LIKE 'AL%' OR sa.Account_No LIKE 'AE%' OR sa.Account_No LIKE 'AC%' OR (sa.Account_No LIKE 'AA%' AND sa.Control_Account = (Select Control_Account_Id from Control_Account where Control_Account_Title = 'Accounts Receivable'))) AND sa.Active = 1 AND ca.Control_Account_Title NOT IN('Cash', 'Bank'); ", con); //made this to show A/C receivable but not uncomminting it becasue if do so then user could select this account and create a cpv whose loan is not approved yet.
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetCreditAccount()
        {
            SqlConnection con = new SqlConnection(constr);
            //SqlCommand cmd = new SqlCommand("select * from Subsidiary_Account where Subsidiary_Account_Title = 'Cash' and Active = 1", con);
            SqlCommand cmd = new SqlCommand("select * from Subsidiary_Account where Control_Account = (SELECT Control_Account_ID FROM Control_Account WHERE Control_Account_Title = 'Cash') AND Active = 1;", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable CheckDataForUpdate(int DebitAcc, int CreditAcc)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from CashPayment_Voucher where DebitAccount_Id = @DebitAcc and CreditAccount_Id = @CreditAcc and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@DebitAcc", DebitAcc);
            cmd.Parameters.AddWithValue("@CreditAcc", CreditAcc);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public void InsertCashPaymentVoucher(DataTable dttable, int InsertUser)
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
                            SqlCommand cmd = new SqlCommand("AdminInsertCashPaymentVoucher", con);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@CPVCode", dttable.Rows[i]["CPV_Code"].ToString());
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
        public void InsertCashPaymentVoucher(string CPVCode, int DebitAccount_Id, int CreditAccount_Id, decimal Amount, string Description, DateTime VoucherDate, int InsertUser,int Employeeid, int BranchId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand("AdminInsertCashPaymentVoucher", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CPVCode", CPVCode);
                    cmd.Parameters.AddWithValue("@DebitAccountId", DebitAccount_Id);
                    cmd.Parameters.AddWithValue("@CreditAccountId", CreditAccount_Id);
                    cmd.Parameters.AddWithValue("@Amount", Amount);
                    cmd.Parameters.AddWithValue("@Description", Description);
                    cmd.Parameters.AddWithValue("@VoucherDate", VoucherDate);
                    cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                    cmd.Parameters.AddWithValue("@EmployeeId", Employeeid); 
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
        public void UpdateCashPaymentVoucher(DataTable dttable, int InsertUser)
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
                            SqlCommand cmd = new SqlCommand("AdminUpdateCashPaymentVoucher", con);
                            cmd.CommandType = CommandType.StoredProcedure;
                            //cmd.Parameters.AddWithValue("@CPVCode", CPVCode);
                            cmd.Parameters.AddWithValue("@CPVCode", dttable.Rows[i]["CPV_Code"].ToString());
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
        public void UpdateCashPaymentVoucher(string CPVCode, int DebitAccount_Id, int CreditAccount_Id, decimal Amount, string Description, DateTime VoucherDate, int InsertUser, int Employeeid, int BranchId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand("AdminUpdateCashPaymentVoucher", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CPVCode", CPVCode);
                    cmd.Parameters.AddWithValue("@DebitAccountId", DebitAccount_Id);
                    cmd.Parameters.AddWithValue("@CreditAccountId", CreditAccount_Id);
                    cmd.Parameters.AddWithValue("@Amount", Amount);
                    cmd.Parameters.AddWithValue("@Description", Description);
                    cmd.Parameters.AddWithValue("@VoucherDate", VoucherDate);
                    cmd.Parameters.AddWithValue("@ModifyUser", InsertUser);
                    cmd.Parameters.AddWithValue("@EmployeeId", Employeeid);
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

        public DataTable GetCashPaymentVoucherForEdit(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select CPV_Code, jv.DebitAccount_Id, subAD.Subsidiary_Account_Title AS DebitAccountName,  jv.CreditAccount_Id, subAC.Subsidiary_Account_Title AS CreditAccountName, jv.Amount, jv.Description, jv.VoucherDate, jv.Employee_Id, jv.Branch_Id ,0 as 'IsNew' from CashPayment_Voucher jv inner JOIN Subsidiary_Account subAD  ON subAD.Subsidiary_Account_Id = jv.DebitAccount_Id inner join Subsidiary_Account subAC  ON subAC.Subsidiary_Account_Id = jv.CreditAccount_Id where jv.CashPaymentVoucher_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetCPVCodeDateEdit(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select CPV_Code, VoucherDate from CashPayment_Voucher where CashPaymentVoucher_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public void DeleteCashPaymentVoucher(string CPVCode, DataTable dttable, int Userid)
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

                    SqlCommand cmd = new SqlCommand("Update CashPayment_Voucher set active = 0 , Modify_Date = Getdate() , Modify_User = " + Userid + " where DebitAccount_Id in (" + valueString + ") and CreditAccount_Id not in (" + value1String + ") and CPV_Code = @CPVCode", con);
                    cmd.CommandType = System.Data.CommandType.Text;
                    cmd.Parameters.AddWithValue("@CPVCode", CPVCode);
                    cmd.ExecuteNonQuery();
                    count += 1;
                }
                con.Close();

            }
        }

        public DataTable GetAccountType(int AccountId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select sa.Subsidiary_Account_Id from Subsidiary_Account sa inner join Control_Account ca on ca.Control_Account_Id = sa.Control_Account inner join Chart_of_Account coa on coa.COA_ID = ca.Master_Account where coa.COA_ID = 5 and sa.Subsidiary_Account_Id = @Accountid", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@Accountid", AccountId);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public DataTable GetEmployee(int Branchid)
        {
            SqlConnection con = new SqlConnection(constr);
            //SqlCommand cmd = new SqlCommand("AdminGetEmployees",con);
            SqlCommand cmd = new SqlCommand("GetEmployeesVoucher", con);
            cmd.CommandType = CommandType.StoredProcedure;
            //cmd.Parameters.AddWithValue("@EmployeeId", Convert.ToInt32(0));
            cmd.Parameters.AddWithValue("@BranchId", Branchid);
            //cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32(999999999));
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
    }
}
