using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;

namespace MiddleLayer
{
    public class StockReportBL
    {
        StockReportDAL stockdal = new StockReportDAL();

        public DataTable GetProducts()
        {
            return stockdal.GetProducts();
        }

        public DataTable GetBranch()
        {
            return stockdal.GetBranch();
        }

        public DataTable GetStockReport(int ProductId,string StartDate, string EndDate, int BranchId)
        {
            return stockdal.GetStockReport(ProductId,StartDate,EndDate,BranchId);
        }

        public DataTable GetStockInUseReport(int ProductId, string StartDate, string EndDate, int BranchId)
        {
            return stockdal.GetStockInUseReport(ProductId,StartDate,EndDate,BranchId);
        }

        public DataTable GetReportSetup()
        {
            return stockdal.GetReportSetup();
        }
    }
}
