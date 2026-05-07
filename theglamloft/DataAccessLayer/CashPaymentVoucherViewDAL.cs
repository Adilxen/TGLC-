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
    public class CashPaymentVoucherViewDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetCashPaymentVoucher(int BranchId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("AdminGetCashPaymentVoucher", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CashPaymentVoucherId", Convert.ToInt32("0"));
                    cmd.Parameters.AddWithValue("@CPVCode", Convert.ToString(""));
                    cmd.Parameters.AddWithValue("@DebitAccountName", Convert.ToString(""));
                    cmd.Parameters.AddWithValue("@CreditAccountName", Convert.ToString(""));
                    cmd.Parameters.AddWithValue("@VoucherDate", Convert.ToString(""));
                    cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
                    cmd.Parameters.AddWithValue("@Active", Convert.ToInt32("1"));
                    cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32("1"));
                    cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32("10"));
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        return dt;
                    }
                }
            }
        }
        public DataTable GetCashPaymentVoucherSearchFilter(string CPVCode, string DebitAccountName, string CreditAccountName, string VoucherDate, int BranchId, int PageNo, int NoofRecord)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("AdminGetCashPaymentVoucher", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CashPaymentVoucherId", Convert.ToInt32("0"));
                    cmd.Parameters.AddWithValue("@CPVCode", CPVCode);
                    cmd.Parameters.AddWithValue("@DebitAccountName", DebitAccountName);
                    cmd.Parameters.AddWithValue("@CreditAccountName", CreditAccountName);
                    cmd.Parameters.AddWithValue("@VoucherDate", VoucherDate);
                    cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
                    cmd.Parameters.AddWithValue("@Active", Convert.ToInt32("1"));
                    cmd.Parameters.AddWithValue("@Page_Number", PageNo);
                    cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        return dt;
                    }
                }
            }
        }

        public void DeleteCashPaymentVoucher(int user, int id)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("AdminDeleteCashPaymentVoucher", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@user", user);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public DataTable AdminCheckLoanCPVoucher(int CPVid)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("AdminCheckLoanCPVoucher", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@CPVid", CPVid);
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        sda.Fill(dt);
                        return dt;
                    }
                }
            }
        }
    }
}
