using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class JournalVoucherAddBL
    {
        JournalVoucherAddDAL AddJournalVoucherDAL = new JournalVoucherAddDAL();
        
        public string GetJVCode()
        {
            return AddJournalVoucherDAL.GetJVCode();
        }
        public DataTable GetSubsidiaryAccount()
        {
            return AddJournalVoucherDAL.GetSubsidiaryAccount();
        }
        public DataTable CheckDataForUpdate(int DebitAcc, int CreditAcc)
        {
            return AddJournalVoucherDAL.CheckDataForUpdate(DebitAcc, CreditAcc);
        }
        public void InsertJournalVoucher(string JVCode, DataTable dttable, DateTime VoucherDate, int InsertUser)
        {
            AddJournalVoucherDAL.InsertJournalVoucher(JVCode, dttable, VoucherDate, InsertUser);
        }
        public void InsertJournalVoucher(string JVCode, int DebitAccount_Id, int CreditAccount_Id, decimal Amount, string Description, DateTime VoucherDate, int InsertUser, int BranchId)
        {
            AddJournalVoucherDAL.InsertJournalVoucher(JVCode, DebitAccount_Id, CreditAccount_Id, Amount, Description, VoucherDate, InsertUser, BranchId);
        }
        public void UpdateJournalVoucher(string JVCode, DataTable dttable, DateTime VoucherDate, int InsertUser)
        {
            AddJournalVoucherDAL.UpdateJournalVoucher(JVCode, dttable, VoucherDate, InsertUser);
        }
        public void UpdateJournalVoucher(string JVCode, int DebitAccount_Id, int CreditAccount_Id, decimal Amount, string Description, DateTime VoucherDate, int InsertUser, int BranchId)
        {
            AddJournalVoucherDAL.UpdateJournalVoucher(JVCode, DebitAccount_Id, CreditAccount_Id, Amount, Description, VoucherDate, InsertUser, BranchId);
        }
        public DataTable GetJournalVoucherForEdit(int id)
        {
            return AddJournalVoucherDAL.GetJournalVoucherForEdit(id);
        }
        public DataTable GetJVCodeDateEdit(int id)
        {
            return AddJournalVoucherDAL.GetJVCodeDateEdit(id);
        }
        public void DeleteJournalVoucher(string JVCode, DataTable dttable, int Userid)
        {
            AddJournalVoucherDAL.DeleteJournalVoucher(JVCode, dttable, Userid);
        }
    }
}
