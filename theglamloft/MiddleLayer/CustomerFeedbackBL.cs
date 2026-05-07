using System;
using System.Data;
using DataAccessLayer;

namespace MiddleLayer
{
    public class CustomerFeedbackBL
    {
        private readonly CustomerFeedbackDAL customerFeedbackDAL = new CustomerFeedbackDAL();

        public DataTable SyncCustomerFeedbackQueue(int loginUserId, int? branchId)
        {
            return customerFeedbackDAL.SyncCustomerFeedbackQueue(loginUserId, branchId);
        }

        public DataTable GetPendingCustomerFeedbackGrid(int? branchId)
        {
            return customerFeedbackDAL.GetPendingCustomerFeedbackGrid(branchId);
        }

        public DataTable GetFeedbackReceptionists(int? branchId)
        {
            return customerFeedbackDAL.GetFeedbackReceptionists(branchId);
        }

        public DataTable SubmitCustomerFeedback(int customerFeedbackId, string feedbackText, int collectedByUserId, int loginUserId)
        {
            return customerFeedbackDAL.SubmitCustomerFeedback(customerFeedbackId, feedbackText, collectedByUserId, loginUserId);
        }

        public DataTable GetCustomerFeedbackSummary(DateTime reportDate, int? branchId)
        {
            return customerFeedbackDAL.GetCustomerFeedbackSummary(reportDate, branchId);
        }

        public DataTable GetCustomerFeedbackWhatsAppRecipients()
        {
            return customerFeedbackDAL.GetCustomerFeedbackWhatsAppRecipients();
        }

        public DataTable GetCustomerFeedbackFailureEmailRecipients()
        {
            return customerFeedbackDAL.GetCustomerFeedbackFailureEmailRecipients();
        }

    }
}
