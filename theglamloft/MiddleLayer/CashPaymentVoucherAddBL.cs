using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class CashPaymentVoucherAddBL
    {
        CashPaymentVoucherAddDAL addCpvDAL = new CashPaymentVoucherAddDAL();
        public string GetCPVCode()
        {
            return addCpvDAL.GetCPVCode();
        }
        public DataTable GetDebitAccount()
        {
            return addCpvDAL.GetDebitAccount();
        }
        public DataTable GetCreditAccount()
        {
            return addCpvDAL.GetCreditAccount();
        }
        public DataTable CheckDataForUpdate(int DebitAcc, int CreditAcc)
        {
            return addCpvDAL.CheckDataForUpdate(DebitAcc, CreditAcc);
        }
        public void InsertCashPaymentVoucher(DataTable dttable, int InsertUser)
        {
            addCpvDAL.InsertCashPaymentVoucher(dttable, InsertUser);
        }
        public void InsertCashPaymentVoucher(string CPVCode, int DebitAccount_Id, int CreditAccount_Id, decimal Amount, string Description, DateTime VoucherDate, int InsertUser, int Employeeid, int BranchId)
        {
            addCpvDAL.InsertCashPaymentVoucher(CPVCode, DebitAccount_Id, CreditAccount_Id, Amount, Description, VoucherDate, InsertUser, Employeeid, BranchId);
        }
        public void UpdateCashPaymentVoucher(DataTable dttable, int InsertUser)
        {
            addCpvDAL.UpdateCashPaymentVoucher(dttable, InsertUser);
        }
        public void UpdateCashPaymentVoucher(string CPVCode, int DebitAccount_Id, int CreditAccount_Id, decimal Amount, string Description, DateTime VoucherDate, int InsertUser, int Employeeid, int BranchId)
        {
            addCpvDAL.UpdateCashPaymentVoucher(CPVCode, DebitAccount_Id, CreditAccount_Id, Amount, Description, VoucherDate, InsertUser,Employeeid, BranchId);
        }
        public DataTable GetCashPaymentVoucherForEdit(int id)
        {
            return addCpvDAL.GetCashPaymentVoucherForEdit(id);
        }
        public DataTable GetCPVCodeDateEdit(int id)
        {
            return addCpvDAL.GetCPVCodeDateEdit(id);
        }
        public void DeleteCashPaymentVoucher(string CPVCode, DataTable dttable, int Userid)
        {
            addCpvDAL.DeleteCashPaymentVoucher(CPVCode, dttable, Userid);
        }

        public DataTable GetAccountType(int AccountId)
        {
            return addCpvDAL.GetAccountType(AccountId);
        }
        public DataTable GetEmployee(int Branchid)
        {
            return addCpvDAL.GetEmployee(Branchid);
        }
    }
}
