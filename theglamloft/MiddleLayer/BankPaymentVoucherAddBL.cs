using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class BankPaymentVoucherAddBL
    {
        BankPaymentVoucherAddDAL addBpvDAL = new BankPaymentVoucherAddDAL();
        public string GetBPVCode()
        {
            return addBpvDAL.GetBPVCode();
        }
        public DataTable GetDebitAccount()
        {
            return addBpvDAL.GetDebitAccount();
        }
        public DataTable GetCreditAccount()
        {
            return addBpvDAL.GetCreditAccount();
        }
        public DataTable CheckDataForUpdate(int DebitAcc, int CreditAcc)
        {
            return addBpvDAL.CheckDataForUpdate(DebitAcc, CreditAcc);
        }
        public void InsertBankPaymentVoucher(DataTable dttable, int InsertUser)
        {
            addBpvDAL.InsertBankPaymentVoucher(dttable, InsertUser);
        }
        public void InsertBankPaymentVoucher(string BPVCode, int DebitAccount_Id, int CreditAccount_Id, decimal Amount, string Description, DateTime VoucherDate, int InsertUser, int Employeeid, int BranchId)
        {
            addBpvDAL.InsertBankPaymentVoucher(BPVCode, DebitAccount_Id, CreditAccount_Id, Amount, Description, VoucherDate, InsertUser,Employeeid, BranchId);
        }
        public void UpdateBankPaymentVoucher(DataTable dttable, int InsertUser)
        {
            addBpvDAL.UpdateBankPaymentVoucher(dttable, InsertUser);
        }
        public void UpdateBankPaymentVoucher(string BPVCode, int DebitAccount_Id, int CreditAccount_Id, decimal Amount, string Description, DateTime VoucherDate, int InsertUser, int Employeeid, int BranchId)
        {
            addBpvDAL.UpdateBankPaymentVoucher(BPVCode, DebitAccount_Id, CreditAccount_Id, Amount, Description, VoucherDate, InsertUser, Employeeid, BranchId);
        }
        public DataTable GetBankPaymentVoucherForEdit(int id)
        {
            return addBpvDAL.GetBankPaymentVoucherForEdit(id);
        }
        public DataTable GetBPVCodeDateEdit(int id)
        {
            return addBpvDAL.GetBPVCodeDateEdit(id);
        }
        public void DeleteBankPaymentVoucher(string BPVCode, DataTable dttable, int Userid)
        {
            addBpvDAL.DeleteBankPaymentVoucher(BPVCode, dttable, Userid);
        }
    }
}
