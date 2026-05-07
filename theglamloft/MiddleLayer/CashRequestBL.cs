using System;
using System.Data;
using DataAccessLayer;

namespace MiddleLayer
{
    public class CashRequestBL
    {
        private readonly CashRequestDAL cashRequestDAL = new CashRequestDAL();

        // Get all cash requests (default pagination)
        public DataTable GetCashRequests(int pageNumber = 1, int pageSize = 10)
        {
            return cashRequestDAL.GetCashRequests(pageNumber, pageSize);
        }
        public DataTable GetAgentDebitAccount(string AccountNo)
        {
            return cashRequestDAL.GetAgentDebitAccount(AccountNo);
        }

        // Get filtered cash requests (search + pagination)
        public DataTable GetCashRequestsFiltered(
            int id = 0,
            int marketingDbId = 0,
            string name = "",
            string phoneNo = "",
            bool? isReceived = null,
            bool? active = true,
            int pageNumber = 1,
            int pageSize = 10)
        {
            return cashRequestDAL.GetCashRequestsFiltered(
                id,
                marketingDbId,
                name,
                phoneNo,
                isReceived,
                active,
                pageNumber,
                pageSize
            );
        }
        public DataTable SetOTP(int requestId, string otp)
        {
            return cashRequestDAL.SetOTP(requestId, otp);
        }

        public DataTable CompleteCashRequest(int requestId, int agentId, int companyId, int points, decimal cash)
        {
            return cashRequestDAL.CompleteCashRequest(requestId, agentId, companyId, points, cash);
        }

        public DataTable CompleteCashRequestMarketing(int requestId, int agentId, int companyId, int points, decimal cash)
        {
            return cashRequestDAL.CompleteCashRequestMarketing(requestId, agentId, companyId, points, cash);
        }

    }
}
