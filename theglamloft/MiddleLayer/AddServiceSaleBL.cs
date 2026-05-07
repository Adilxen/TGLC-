using DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MiddleLayer
{
    public class AddServiceSaleBL
    {
        AddServiceSaleDAL servicesaledl = new AddServiceSaleDAL();

        public string ValidateReferral(string customerPhone, string referralCode, int companyId, out DataTable result)
        {
            result = servicesaledl.VerifyReferral(customerPhone, referralCode, companyId);

            if (result == null || result.Rows.Count == 0)
                return "Invalid referral code or company.";

            return result.Rows[0]["Message"].ToString();
        }
        public DataTable GetCustomerType()
        {
            return servicesaledl.GetCustomerType();
        }
        public DataTable GetBranch(string id)
        {
            return servicesaledl.GetBranch(id);
        }
        public DataTable GetLastSaleMasterData()
        {
            try
            {
                DataTable dt = servicesaledl.GetLastSaleMasterData();

                if (dt != null && dt.Rows.Count > 0)
                {
                    Debug.WriteLine($"✅ Last SaleMaster record retrieved successfully. Service_Id: {dt.Rows[0]["Service_Id"]}");
                }
                else
                {
                    Debug.WriteLine("⚠️ No records found in ServiceSale_Master.");
                }

                return dt;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ Error in GetLastSaleMasterData (BL): {ex.Message}");
                throw;
            }
        }

        public DataTable GetBranch()
        {
            return servicesaledl.GetBranch();
        }
        public DataTable GetService()
        {
            return servicesaledl.GetService();
        }

        public DataTable GetDeal()
        {
            return servicesaledl.GetDeal();
        }

        public DataTable GetServicePerson(int id)
        {
            return servicesaledl.GetServicePerson(id);
        }

        public DataTable GetCustomer(string mobileno)
        {
            return servicesaledl.GetCustomer(mobileno);
        }

        public DataTable GetCustomermid(int customerid)
        {
            return servicesaledl.GetCustomermid(customerid);
        }

        public DataTable GetServicePrice(int id)
        {
            return servicesaledl.GetServicePrice(id);
        }

        public DataTable GetDealPrice(int id)
        {
            return servicesaledl.GetDealPrice(id);
        }

        public DataTable CheckCashSaleAccount(string AccountTitle)
        {
            return servicesaledl.CheckCashSaleAccount(AccountTitle);
        }

        public int SaveSaleMaster(int CustomerType, int Customerid, string CustomerName, string CustomerPhoneNo, string CustomerCode, string AccountNo, int Branch, decimal Total, decimal Discount, int InsertUser, int PersonId, decimal RecAmount, DateTime SaleDate, int PaymentMethodId, string ReferenceNo, decimal CashAmount, decimal BankAmount, decimal CreditAmount, string AccountNoBank, DateTime StartTime, DateTime EndTime, string AppointmentNo, decimal AdvanceAmount, DataTable dttable, DataTable dttable1, int isemployee, int points, decimal tip, int auto, string BookingNo)
        {
            return servicesaledl.SaveSaleMaster(CustomerType, Customerid, CustomerName, CustomerPhoneNo, CustomerCode, AccountNo, Branch, Total, Discount, InsertUser, PersonId, RecAmount, SaleDate, PaymentMethodId, ReferenceNo, CashAmount, BankAmount, CreditAmount, AccountNoBank, StartTime, EndTime, AppointmentNo, AdvanceAmount, dttable, dttable1, isemployee, points, tip, auto, BookingNo);
        }
        public string GetCustomerCode()
        {
            return servicesaledl.GetCustomerCode();
        }
        public DataTable GetAgentSubAccountDetail()
        {
            DataTable dt = servicesaledl.GetAgentSubAccountDetail();
            return dt;
        }
        public DataTable UseReferralCode(string referralCode, string customerPhone, int companyId, decimal saleAmount, int createdBy, string refValue)
        {
            try
            {
                return servicesaledl.UseReferralCode(referralCode, customerPhone, companyId, saleAmount, createdBy, refValue);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"❌ Error in BL.UseReferralCode: {ex.Message}");
                throw;
            }
        }

        public DataTable GetMasterDataForEdit(int id)
        {
            return servicesaledl.GetMasterDataForEdit(id);
        }

        public DataTable GetUserPhone(int id)
        {
            return servicesaledl.GetUserPhone(id);
        }
        public DataTable GetEmployeePhone(int id)
        {
            return servicesaledl.GetEmployeePhone(id);
        }

        public DataTable GetDetailDataForEdit(int id)
        {
            return servicesaledl.GetDetailDataForEdit(id);
        }

        public DataTable GetServicePerson(int BranchId, DateTime SaleDate)
        {
            return servicesaledl.GetServicePerson(BranchId, SaleDate);
        }
        public DataTable GetServicePersonEdit(int BranchId)//Adding this because, when you delete the service person but, that service had gave the service so its detail will be showing on listing.
        {
            return servicesaledl.GetServicePersonEdit(BranchId);
        }

        public DataTable GetProducts(int BranchId)
        {
            return servicesaledl.GetProducts(BranchId);
        }

        public DataTable GetServiceName(int serviceid)
        {
            return servicesaledl.GetServiceName(serviceid);
        }

        public DataTable GetServiceProducts(int Serviceid)
        {
            return servicesaledl.GetServiceProducts(Serviceid);
        }
        public DataTable GetPaymentMethod()
        {
            return servicesaledl.GetPaymentMethod();
        }
        public DataTable GetServiceDetail(int ServiceId)
        {
            return servicesaledl.GetServiceDetail(ServiceId);
        }
        public DataTable GetProductCost(int ProductId, int BranchId)
        {
            return servicesaledl.GetProductCost(ProductId, BranchId);
        }

        public DataTable GetCustomerName(int BranchId)
        {
            return servicesaledl.GetCustomerName(BranchId);
        }

        public DataTable GetCustomerNameSearch(string CustomerName, int BranchId)
        {
            return servicesaledl.GetCustomerNameSearch(CustomerName, BranchId);
        }

        public DataTable CheckIssuance(int serviceid)
        {
            return servicesaledl.CheckIssuance(serviceid);
        }

        public DataTable checkproductstock(int product_id, int noofuse, int branch)
        {
            return servicesaledl.checkproductstock(product_id, noofuse, branch);
        }

        public DataTable ServiceCheckProducts(int serviceid)
        {
            return servicesaledl.ServiceCheckProducts(serviceid);
        }
        public DataTable AdminGetAppointment(int BranchId, string SaleDate)
        {
            return servicesaledl.AdminGetAppointment(BranchId, SaleDate);
        }
        public DataTable FilterCustomer(string AppointmentNo, string CustomerName, string MobileNo, int BranchId, string SaleDate, int PageNo, int NoofRecord)
        {
            return servicesaledl.FilterCustomer(AppointmentNo, CustomerName, MobileNo, BranchId, SaleDate, PageNo, NoofRecord);
        }
        public DataTable GetAppointmentServices(string AppointmentNo)
        {
            return servicesaledl.GetAppointmentServices(AppointmentNo);
        }

        public DataTable GetEmployeesForSale(int Branchid)
        {
            return servicesaledl.GetEmployeesForSale(Branchid);
        }

        public DataTable GetEmployeeFilter(string EmployeeCode, string EmployeeName, string PhoneNo, int Branchid)
        {
            return servicesaledl.GetEmployeeFilter(EmployeeCode, EmployeeName, PhoneNo, Branchid);
        }

        public DataTable GetEmployeeid(string mobileno)
        {
            return servicesaledl.GetEmployeeid(mobileno);
        }

        public DataTable GetEmployeeServiceTotal(int Employeeid, int IsEmployee)
        {
            return servicesaledl.GetEmployeeServiceTotal(Employeeid, IsEmployee);
        }

        //public void InsertEmployeeCredit(int Employeeid, decimal RecableAmount, decimal RecAmount, int IsEmployee)
        //{
        //    servicesaledl.InsertEmployeeCredit(Employeeid,RecableAmount, RecAmount,IsEmployee);
        //}

        //public void UpdateEmployeeCredit(decimal Amount, int Employeeid, int IsEmployee)
        //{
        //    servicesaledl.UpdateEmployeeCredit(Amount, Employeeid, IsEmployee);
        //}

        public decimal GetRemCredit(int id, int Isemp)
        {
            return servicesaledl.GetRemCredit(id, Isemp);
        }

        public decimal GetRemPoints(int id)
        {
            return servicesaledl.GetRemPoints(id);
        }

        public int GetServiceTotalPoints(string serviceid)
        {
            return servicesaledl.GetServiceTotalPoints(serviceid);
        }

        public decimal GetServiceDiscountPrice(string serviceid)
        {
            return servicesaledl.GetServiceDiscountPrice(serviceid);
        }

        public DataTable AppointmentDetails(int appointmentid)
        {
            return servicesaledl.AppointmentDetails(appointmentid);
        }

        public DataTable GetNonAppUsers(int CustomerId)
        {
            return servicesaledl.GetNonAppUsers(CustomerId);
        }

        public decimal TaxCharges(string settingkey)
        {
            return servicesaledl.TaxCharges(settingkey);
        }

        public DataTable GetBookingByNo(string bookingNo, string BookingDate, out string resultMessage)
        {
            return GetBookingByNo(bookingNo, BookingDate, false, out resultMessage);
        }

        public DataTable GetBookingByNo(string bookingNo, string BookingDate, bool ignoreDateValidation, out string resultMessage)
        {
            resultMessage = null;
            DataTable dtBooking = servicesaledl.GetBooking(bookingNo, BookingDate, ignoreDateValidation, out resultMessage);
            return dtBooking;
        }

        // 🔹 Get Booking List for Lookup (Confirmed Bookings Only)
        public DataTable GetBookingForLookup(int branchId, string bookingDate)
        {
            return servicesaledl.GetBookingForLookup(branchId, bookingDate);
        }

        // 🔹 Filter Booking for Lookup
        public DataTable FilterBookingForLookup(string bookingNo, string customerName, string customerPhone, int branchId, string bookingDate)
        {
            return servicesaledl.FilterBookingForLookup(bookingNo, customerName, customerPhone, branchId, bookingDate);
        }

    }
}
