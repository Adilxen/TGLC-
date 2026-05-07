using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class LoanAddBL
    {
        LoanAddDAL addloandal = new LoanAddDAL();
        public DataTable AdminGetEmployees(int BranchId)
        {
            return addloandal.AdminGetEmployees(BranchId); 
        }

        public DataTable FilterEmployee(string EmployeeCode, string EmployeeName, string PhoneNo, string JoiningDate, string EmpCategory, int BranchId, int PageNo, int NoofRecord)
        {
            return addloandal.FilterEmployee(EmployeeCode, EmployeeName, PhoneNo, JoiningDate, EmpCategory, BranchId, PageNo, NoofRecord);
        }
        public DataTable CheckEmpLoan(int EmployeeId)
        {
            return addloandal.CheckEmpLoan(EmployeeId);
        }
        public DataTable GetEmpSalary(int EmployeeId)
        {
            return addloandal.GetEmpSalary(EmployeeId);
        }
        public DataTable GetPaymentMode()
        {
            return addloandal.GetPaymentMode();
        }
        public void SaveLoanMaster(int EmployeeId, decimal LoanAmount, DateTime LoanApproveMonth, int ApporvalPerson, string AttachmentImgDoc, int PaymentModeId, DateTime LoanPaymentDate, int LoanTypeId, int BranchId, int InsertUser)
        {
            addloandal.SaveLoanMaster(EmployeeId, LoanAmount, LoanApproveMonth, ApporvalPerson, AttachmentImgDoc, PaymentModeId, LoanPaymentDate, LoanTypeId, BranchId, InsertUser);
        }
        public DataTable GetMasterDataForView(int LoanId)
        {
            return addloandal.GetMasterDataForView(LoanId);
        }
        public DataTable GetLoanInstallments(int LoanId)
        {
            return addloandal.GetLoanInstallments(LoanId);
        }
        public DataTable CheckEmpLoanLastMonth(int EmployeeId)
        {
            return addloandal.CheckEmpLoanLastMonth(EmployeeId);
        }
        public DataTable GetLoanType()
        {
            return addloandal.GetLoanType();
        }
    }
}
