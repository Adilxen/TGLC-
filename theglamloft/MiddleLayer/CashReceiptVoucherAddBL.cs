using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class CashReceiptVoucherAddBL
    {
        CashReceiptVoucherAddDAL addCrvDAL = new CashReceiptVoucherAddDAL();
        public string GetCRVCode()
        {
            return addCrvDAL.GetCRVCode();
        }
        public DataTable GetDebitAccount()
        {
            return addCrvDAL.GetDebitAccount();
        }
        public DataTable GetCreditAccount()
        {
            return addCrvDAL.GetCreditAccount();
        }
        public DataTable CheckDataForUpdate(int DebitAcc, int CreditAcc)
        {
            return addCrvDAL.CheckDataForUpdate(DebitAcc, CreditAcc);
        }
        public void InsertCashReceiptVoucher(DataTable dttable, int InsertUser)
        {
            addCrvDAL.InsertCashReceiptVoucher( dttable, InsertUser);
        }
        public void InsertCashReceiptVoucher(string CRVCode, int DebitAccount_Id, int CreditAccount_Id, decimal Amount, string Description, DateTime VoucherDate, int InsertUser, int BranchId, int CreditReceive, int FromEmployee, int EmployeeId)
        {
            addCrvDAL.InsertCashReceiptVoucher(CRVCode, DebitAccount_Id, CreditAccount_Id, Amount, Description, VoucherDate, InsertUser, BranchId, CreditReceive, FromEmployee, EmployeeId);
        }
        public void UpdateCashReceiptVoucher(DataTable dttable, int InsertUser)
        {
            addCrvDAL.UpdateCashReceiptVoucher(dttable, InsertUser);
        }
        public void UpdateCashReceiptVoucher(string CRVCode, int DebitAccount_Id, int CreditAccount_Id, decimal Amount, string Description, DateTime VoucherDate, int InsertUser, int BranchId)
        {
            addCrvDAL.UpdateCashReceiptVoucher(CRVCode, DebitAccount_Id, CreditAccount_Id, Amount, Description, VoucherDate, InsertUser , BranchId);
        }
        public DataTable GetCashReceiptVoucherForEdit(int id)
        {
            return addCrvDAL.GetCashReceiptVoucherForEdit(id);
        }
        public DataTable GetCRVCodeDateEdit(int id)
        {
            return addCrvDAL.GetCRVCodeDateEdit(id);
        }
        public void DeleteCashReceiptVoucher(string CRVCode, DataTable dttable, int Userid)
        {
            addCrvDAL.DeleteCashReceiptVoucher(CRVCode, dttable, Userid);
        }


        public DataTable GetCusForRec(int Branch)
        {
            return addCrvDAL.GetCusForRec(Branch);
        }

        public DataTable GetEmployeeForRec(int Branch)
        {
            return addCrvDAL.GetEmployeeForRec(Branch);
        }

        public void InsertCreditReceiving(int Employeeid, decimal Receiveamount, int Isemployee, string Vouchertype, string Voucherno, int Insertuser, DateTime VoucherDate)
        {
            addCrvDAL.InsertCreditReceiving(Employeeid, Receiveamount, Isemployee, Vouchertype, Voucherno, Insertuser, VoucherDate);
        }

        public void UpdateCreditReceiving(decimal RecAmount, int UpdateUser, string VoucherNo, DateTime VoucherDate)
        {
            addCrvDAL.UpdateCreditReceiving(RecAmount, UpdateUser, VoucherNo,VoucherDate);
        }
    }
}
