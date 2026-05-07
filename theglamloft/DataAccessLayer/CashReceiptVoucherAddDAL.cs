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
    public class CashReceiptVoucherAddDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public string GetCRVCode()
        {
            try
            {
                string CRV_Code;
                SqlConnection con = new SqlConnection(constr);
                con.Open();
                //SqlCommand cmd = new SqlCommand("SELECT MAX(CONVERT(int, CRV_Code)) FROM CashReceipt_Voucher", con);
                SqlCommand cmd = new SqlCommand("SELECT RIGHT(MAX(CRV_Code), 5) AS CRV_Code FROM CashReceipt_Voucher", con);
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    CRV_Code = result.ToString();
                    if (CRV_Code == "")
                    {
                        CRV_Code = "00000";
                    }
                    con.Close();
                    return CRV_Code;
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
            //SqlCommand cmd = new SqlCommand("select * from Subsidiary_Account where Subsidiary_Account_Title = 'Cash' and Active = 1", con);
            SqlCommand cmd = new SqlCommand("select * from Subsidiary_Account where Control_Account = (SELECT Control_Account_ID FROM Control_Account WHERE Control_Account_Title = 'Cash') AND Active = 1;", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetCreditAccount()
        {
            SqlConnection con = new SqlConnection(constr);
            //SqlCommand cmd = new SqlCommand("SELECT Subsidiary_Account_Id, Subsidiary_Account_Title FROM Subsidiary_Account WHERE (Account_No LIKE 'AA%' OR Account_No LIKE 'AL%' OR Account_No LIKE 'AE%' OR Account_No LIKE 'AI%') AND Subsidiary_Account_Title NOT IN ('Cash', 'Bank') AND Active = 1", con);
            SqlCommand cmd = new SqlCommand("SELECT sa.Subsidiary_Account_Id, sa.Subsidiary_Account_Title FROM Subsidiary_Account sa JOIN Control_Account ca ON sa.Control_Account = ca.Control_Account_Id WHERE (sa.Account_No LIKE 'AA%' OR sa.Account_No LIKE 'AL%' OR sa.Account_No LIKE 'AE%') AND sa.Active = 1 AND ca.Control_Account_Title NOT IN ('Cash', 'Bank');", con);
            cmd.CommandType = CommandType.Text;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable CheckDataForUpdate(int DebitAcc, int CreditAcc)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select * from CashReceipt_Voucher where DebitAccount_Id = @DebitAcc and CreditAccount_Id = @CreditAcc and Active = 1", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@DebitAcc", DebitAcc);
            cmd.Parameters.AddWithValue("@CreditAcc", CreditAcc);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public void InsertCashReceiptVoucher( DataTable dttable, int InsertUser)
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
                            SqlCommand cmd = new SqlCommand("AdminInsertCashReceiptVoucher", con);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@CRVCode", dttable.Rows[i]["CRV_Code"].ToString());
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
        public void InsertCashReceiptVoucher(string CRVCode, int DebitAccount_Id, int CreditAccount_Id, decimal Amount, string Description, DateTime VoucherDate, int InsertUser, int BranchId, int CreditReceive, int FromEmployee, int EmployeeId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand("AdminInsertCashReceiptVoucher", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CRVCode", CRVCode);
                    cmd.Parameters.AddWithValue("@DebitAccountId", DebitAccount_Id);
                    cmd.Parameters.AddWithValue("@CreditAccountId", CreditAccount_Id);
                    cmd.Parameters.AddWithValue("@Amount", Amount);
                    cmd.Parameters.AddWithValue("@Description", Description);
                    cmd.Parameters.AddWithValue("@VoucherDate", VoucherDate);
                    cmd.Parameters.AddWithValue("@InsertUser", InsertUser);
                    cmd.Parameters.AddWithValue("@BranchId", BranchId);
                    cmd.Parameters.AddWithValue("@CreditReceive", CreditReceive);
                    cmd.Parameters.AddWithValue("@FromEmployee", FromEmployee);
                    cmd.Parameters.AddWithValue("@EmployeeId", EmployeeId);
                    cmd.ExecuteNonQuery();
                    con.Close();
                }
                catch (Exception ex)
                {

                    throw ex;
                }
            }
        }
        public void UpdateCashReceiptVoucher( DataTable dttable, int InsertUser)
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
                            SqlCommand cmd = new SqlCommand("AdminUpdateCashReceiptVoucher", con);
                            cmd.CommandType = CommandType.StoredProcedure;
                            //cmd.Parameters.AddWithValue("@CRVCode", CRVCode);
                            cmd.Parameters.AddWithValue("@CRVCode", dttable.Rows[i]["CRV_Code"].ToString());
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
        public void UpdateCashReceiptVoucher(string CRVCode, int DebitAccount_Id, int CreditAccount_Id, decimal Amount, string Description, DateTime VoucherDate, int InsertUser, int BranchId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand("AdminUpdateCashReceiptVoucher", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CRVCode", CRVCode);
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
        public DataTable GetCashReceiptVoucherForEdit(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select CRV_Code, jv.DebitAccount_Id, subAD.Subsidiary_Account_Title AS DebitAccountName,  jv.CreditAccount_Id, subAC.Subsidiary_Account_Title AS CreditAccountName, jv.Amount, jv.Description, jv.VoucherDate, jv.Branch_Id, 0 as 'IsNew',jv.CreditReceive, jv.FromEmployee, jv.EmployeeId from CashReceipt_Voucher jv inner JOIN Subsidiary_Account subAD  ON subAD.Subsidiary_Account_Id = jv.DebitAccount_Id inner join Subsidiary_Account subAC  ON subAC.Subsidiary_Account_Id = jv.CreditAccount_Id where jv.CashReceiptVoucher_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetCRVCodeDateEdit(int id)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("select CRV_Code, VoucherDate from CashReceipt_Voucher where CashReceiptVoucher_Id = @id", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@id", id);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public void DeleteCashReceiptVoucher(string CRVCode, DataTable dttable, int Userid)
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

                    SqlCommand cmd = new SqlCommand("Update CashReceipt_Voucher set active = 0 , Modify_Date = Getdate() , Modify_User = " + Userid + " where DebitAccount_Id in (" + valueString + ") and CreditAccount_Id not in (" + value1String + ") and CRV_Code = @CRVCode", con);
                    cmd.CommandType = System.Data.CommandType.Text;
                    cmd.Parameters.AddWithValue("@CRVCode", CRVCode);
                    cmd.ExecuteNonQuery();
                    count += 1;
                }
                con.Close();

            }
        }


        public DataTable GetCusForRec(int Branch)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select distinct c.Customer_Id,CONCAT(c.Customer_Name,' ',c.Mobile_No) as Customer_Name From Customers c \r\nInner join ServiceSale_Master ssm on ssm.Customer_Id = c.Customer_Id\r\nwhere ssm.Credit_Amount is not null and ssm.Credit_Amount > 0 and ssm.IsEmployee = 0 and Branch_id = @Branch", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@Branch", Branch);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public DataTable GetEmployeeForRec(int Branch)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("Select distinct e.Employee_Id,CONCAT(e.Employee_Name,' ',e.Phone_No) as Employee_Name From Employees e \r\nInner join ServiceSale_Master ssm on ssm.Customer_Id = e.Employee_Id\r\nwhere ssm.Credit_Amount is not null and ssm.Credit_Amount > 0 and ssm.IsEmployee = 1 and Branch_id = @Branch", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@Branch", Branch);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }


        public void InsertCreditReceiving(int Employeeid, decimal Receiveamount, int Isemployee, string Vouchertype, string Voucherno, int Insertuser, DateTime VoucherDate)
        {
            SqlConnection con = new SqlConnection(constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("InsertCreditReceivings", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@EmployeeId", Employeeid);
            cmd.Parameters.AddWithValue("@ReceiveAmount", Receiveamount);
            cmd.Parameters.AddWithValue("@IsEmployee", Isemployee);
            cmd.Parameters.AddWithValue("@VoucherType", Vouchertype);
            cmd.Parameters.AddWithValue("@VoucherNo", Voucherno);
            cmd.Parameters.AddWithValue("@InsertUser", Insertuser);
            cmd.Parameters.AddWithValue("@voucherDate", VoucherDate);
            cmd.ExecuteNonQuery();
            con.Close();
        }


        public void UpdateCreditReceiving(decimal RecAmount, int UpdateUser, string VoucherNo, DateTime VoucherDate)
        {
            SqlConnection con = new SqlConnection (constr);
            con.Open();
            SqlCommand cmd = new SqlCommand("Update CreditServiceReceivings set Receive_Amount = @RecAmount , Update_User = @UpdateUser , Update_Date = GETDATE(), VoucherDate = @VoucherDate where Voucher_No = @VoucherNo", con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@RecAmount", RecAmount);
            cmd.Parameters.AddWithValue("@UpdateUser", UpdateUser);
            cmd.Parameters.AddWithValue("@VoucherNo", VoucherNo);
            cmd.Parameters.AddWithValue("@VoucherDate", VoucherDate);
            cmd.ExecuteNonQuery();
            con.Close();


        }
    }
}
