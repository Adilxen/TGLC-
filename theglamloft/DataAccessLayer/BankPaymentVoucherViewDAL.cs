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
    public class BankPaymentVoucherViewDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetBankPaymentVoucher(int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetBankPaymentVoucher", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@BankPaymentVoucherId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@BPVCode", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@DebitAccountName", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@CreditAccountName", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@VoucherDate", Convert.ToString(""));
            cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Number", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Size", Convert.ToInt32("10"));
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }
        public DataTable GetBankPaymentVoucherSearchFilter(string BPVCode, string DebitAccountName, string CreditAccountName, string VoucherDate, int BranchId, int PageNo, int NoofRecord)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetBankPaymentVoucher", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@BankPaymentVoucherId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@BPVCode", BPVCode);
            cmd.Parameters.AddWithValue("@DebitAccountName", DebitAccountName);
            cmd.Parameters.AddWithValue("@CreditAccountName", CreditAccountName);
            cmd.Parameters.AddWithValue("@VoucherDate", VoucherDate);
            cmd.Parameters.AddWithValue("@BranchId", Convert.ToInt32(BranchId));
            cmd.Parameters.AddWithValue("@Active", Convert.ToInt32("1"));
            cmd.Parameters.AddWithValue("@Page_Number", PageNo);
            cmd.Parameters.AddWithValue("@Page_Size", NoofRecord);
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            return dt;
        }

        public void DeleteBankPaymentVoucher(int user, int id)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("AdminDeleteBankPaymentVoucher", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@user", user);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
