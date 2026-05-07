using DataAccessLayer;
using System;
using System.Data;

namespace MiddleLayer
{
    public class ExecutiveCustomerBL
    {
        private readonly ExecutiveCustomerDAL dal = new ExecutiveCustomerDAL();

        public DataTable GetCustomerCategory()
        {
            return dal.GetCustomerCategory();
        }

        public DataTable GetUnusedExecutiveQrs(int branchId, int topN = 500)
        {
            return dal.GetUnusedExecutiveQrs(branchId, topN);
        }

        public DataTable AssignQrToCustomer(int customerId, long qrId, int changedBy)
        {
            return dal.AssignQrToCustomer(customerId, qrId, changedBy);
        }

        public DataTable GetExecutiveByQr(string qrCode, int branchId, DateTime asOfDate)
        {
            return dal.GetExecutiveByQr(qrCode, branchId, asOfDate);
        }

        public DataTable GetExecutiveHistory12Months(int customerId, int branchId, DateTime asOfDate)
        {
            return dal.GetExecutiveHistory12Months(customerId, branchId, asOfDate);
        }

        public DataTable GetInvoiceDetail(int serviceSaleId)
        {
            return dal.GetInvoiceDetail(serviceSaleId);
        }

        public DataTable GetInvoiceMasterSnapshot(int serviceSaleId)
        {
            return dal.GetInvoiceMasterSnapshot(serviceSaleId);
        }

        public DataTable GenerateQrBatch(int quantity, int branchId, int generatedBy)
        {
            return dal.GenerateQrBatch(quantity, branchId, generatedBy);
        }

        public DataTable GetQrBatchQrs(long batchId, string qrStatus = null)
        {
            return dal.GetQrBatchQrs(batchId, qrStatus);
        }

        public DataTable GetExecutiveQrsByGeneratedDateRange(DateTime generatedFrom, DateTime generatedTo, string qrStatus = null, int branchId = 0)
        {
            return dal.GetExecutiveQrsByGeneratedDateRange(generatedFrom, generatedTo, qrStatus, branchId);
        }

        public DataTable GetQrStatusSummary(long? batchId, DateTime? generatedFrom, DateTime? generatedTo, int branchId = 0)
        {
            return dal.GetQrStatusSummary(batchId, generatedFrom, generatedTo, branchId);
        }

        public DataTable GetExecutiveQrsForReport(long? batchId, DateTime? generatedFrom, DateTime? generatedTo, string qrStatus = null, int maxRows = 10000, int branchId = 0)
        {
            return dal.GetExecutiveQrsForReport(batchId, generatedFrom, generatedTo, qrStatus, maxRows, branchId);
        }

        public DataTable ListExecutiveQrBatches(int topN = 200, int branchId = 0)
        {
            return dal.ListExecutiveQrBatches(topN, branchId);
        }

        public DataTable ListExecutiveQrBatchesFiltered(string batchSearch, DateTime? generatedFrom, DateTime? generatedTo, int topN = 500, int branchId = 0)
        {
            return dal.ListExecutiveQrBatchesFiltered(batchSearch, generatedFrom, generatedTo, topN, branchId);
        }

        public DataTable GetExecutiveQrsByStatus(string qrStatus, int topN)
        {
            return dal.GetExecutiveQrsByStatus(qrStatus, topN);
        }

        public DataTable GetDiscountGroups(bool activeOnly, int branchId)
        {
            return dal.GetDiscountGroups(activeOnly, branchId);
        }

        public DataTable UpsertDiscountGroup(long discountGroupId, string groupName, decimal monthlyPercent, decimal regularPercent, string notes, bool isActive, int branchId, int changedBy)
        {
            if (string.IsNullOrWhiteSpace(groupName))
            {
                throw new ArgumentException("Group name cannot be empty.", nameof(groupName));
            }

            if (groupName.Trim().Length > 100)
            {
                throw new ArgumentException("Group name cannot exceed 100 characters.", nameof(groupName));
            }

            string trimmedGroupName = groupName.Trim();

            try
            {
                return dal.UpsertDiscountGroup(discountGroupId, trimmedGroupName, monthlyPercent, regularPercent, notes, isActive, branchId, changedBy);
            }
            catch (ApplicationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new ApplicationException("An error occurred while saving the discount group. Please try again.", ex);
            }
        }

        public void DeleteDiscountGroup(long discountGroupId, int branchId, int changedBy)
        {
            dal.DeleteDiscountGroup(discountGroupId, branchId, changedBy);
        }

        public DataTable SearchExecutiveCustomers(int branchId, string searchText)
        {
            return dal.SearchExecutiveCustomers(branchId, searchText);
        }

        public void SetCustomerDiscount(int customerId, long discountGroupId, decimal? monthlyPercent, decimal? regularPercent, int changedBy)
        {
            dal.SetCustomerDiscount(customerId, discountGroupId, monthlyPercent, regularPercent, changedBy);
        }

        public void MassAssignDiscountGroup(string customerIdsCsv, long discountGroupId, int branchId, int changedBy, string remarks)
        {
            dal.MassAssignDiscountGroup(customerIdsCsv, discountGroupId, branchId, changedBy, remarks);
        }

        public void ReplaceCard(int customerId, long oldQrId, long newQrId, string reason, int replacedBy, string oldNewStatus)
        {
            dal.ReplaceCard(customerId, oldQrId, newQrId, reason, replacedBy, oldNewStatus);
        }

        public DataTable UnassignCustomer(int customerId, int changedBy)
        {
            return dal.UnassignCustomer(customerId, changedBy);
        }

        public DataTable GetExecutiveProfileByCustomerId(int customerId)
        {
            return dal.GetExecutiveProfileByCustomerId(customerId);
        }

        public void ApplyDiscountUsage(int serviceSaleId, int customerId, int branchId, long? qrId, string discountType, decimal discountPercent, decimal discountAmount, DateTime saleDate, int usedBy)
        {
            dal.ApplyDiscountUsage(serviceSaleId, customerId, branchId, qrId, discountType, discountPercent, discountAmount, saleDate, usedBy);
        }
    }
}
