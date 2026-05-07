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
    public class CashReceiptVoucherViewDAL
    {
        string constr = ConfigurationManager.ConnectionStrings["model"].ToString();

        public DataTable GetCashReceiptVoucher(int BranchId)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetCashReceiptVoucher", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CashReceiptVoucherId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@CRVCode", Convert.ToString(""));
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
        public DataTable GetCashReceiptVoucherSearchFilter(string CRVCode, string DebitAccountName, string CreditAccountName, string VoucherDate, int BranchId, int PageNo, int NoofRecord)
        {
            SqlConnection con = new SqlConnection(constr);
            SqlCommand cmd = new SqlCommand("AdminGetCashReceiptVoucher", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@CashReceiptVoucherId", Convert.ToInt32("0"));
            cmd.Parameters.AddWithValue("@CRVCode", CRVCode);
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

        public void DeleteCashReceiptVoucher(int user, int id)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                con.Open();
                using (SqlCommand cmd = new SqlCommand("AdminDeleteCashReceiptVoucher", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@user", user);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        public DataTable CheckEditLoanReceivable(int VoucherId)
        {
            using (SqlConnection con = new SqlConnection(constr))
            {
                using (SqlCommand cmd = new SqlCommand("CheckEditLoanReceivableCRV", con))
                {
                    cmd.CommandType = System.Data.CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@VoucherId", Convert.ToInt32(VoucherId));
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
