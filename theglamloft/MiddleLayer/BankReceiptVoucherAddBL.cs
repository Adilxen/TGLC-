using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class BankReceiptVoucherAddBL
    {
        BankReceiptVoucherAddDAL addBrvDAL = new BankReceiptVoucherAddDAL();
        public string GetBRVCode()
        {
            return addBrvDAL.GetBRVCode();
        }
        public DataTable GetDebitAccount()
        {
            return addBrvDAL.GetDebitAccount();
        }
        public DataTable GetCreditAccount()
        {
            return addBrvDAL.GetCreditAccount();
        }
        public DataTable CheckDataForUpdate(int DebitAcc, int CreditAcc)
        {
            return addBrvDAL.CheckDataForUpdate(DebitAcc, CreditAcc);
        }
        public void InsertBankReceiptVoucher(DataTable dttable, int InsertUser)
        {
            addBrvDAL.InsertBankReceiptVoucher(dttable, InsertUser);
        }
        public void InsertBankReceiptVoucher(string BRVCode, int DebitAccount_Id, int CreditAccount_Id, decimal Amount, string Description, DateTime VoucherDate, int InsertUser, int BranchId, int Creditrec, int Fromemp, int Employeeid)
        {
            addBrvDAL.InsertBankReceiptVoucher(BRVCode, DebitAccount_Id, CreditAccount_Id, Amount, Description, VoucherDate, InsertUser, BranchId, Creditrec, Fromemp, Employeeid);
        }
        public void UpdateBankReceiptVoucher(DataTable dttable, int InsertUser)
        {
            addBrvDAL.UpdateBankReceiptVoucher(dttable, InsertUser);
        }
        public void UpdateBankReceiptVoucher(string BRVCode, int DebitAccount_Id, int CreditAccount_Id, decimal Amount, string Description, DateTime VoucherDate, int InsertUser, int BranchId)
        {
            addBrvDAL.UpdateBankReceiptVoucher(BRVCode, DebitAccount_Id, CreditAccount_Id, Amount, Description, VoucherDate, InsertUser, BranchId);
        }
        public DataTable GetBankReceiptVoucherForEdit(int id)
        {
            return addBrvDAL.GetBankReceiptVoucherForEdit(id);
        }
        public DataTable GetBRVCodeDateEdit(int id)
        {
            return addBrvDAL.GetBRVCodeDateEdit(id);
        }
        public void DeleteBankReceiptVoucher(string BRVCode, DataTable dttable, int Userid)
        {
            addBrvDAL.DeleteBankReceiptVoucher(BRVCode, dttable, Userid);
        }
        public DataTable GetLoanReceivableEmployees(int CreditId)
        {
            return addBrvDAL.GetLoanReceivableEmployees(CreditId);
        }
    }
}
