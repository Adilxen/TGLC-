/* ================================================================================
   Executive Customer Module - SP (renamed): dbo.Executive_GetInvoiceHistory12Months
   Original: dbo.spExecutive_GetInvoiceHistory12Months
   ================================================================================ */

IF OBJECT_ID(N'dbo.Executive_GetInvoiceHistory12Months', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Executive_GetInvoiceHistory12Months;
GO

CREATE PROCEDURE dbo.Executive_GetInvoiceHistory12Months
    @CustomerId INT,
    @BranchId   INT,
    @AsOfDate   DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @StartDate DATE = DATEADD(MONTH, -12, CONVERT(date, @AsOfDate));
    DECLARE @EndDate   DATE = CONVERT(date, @AsOfDate);

    SELECT
        sm.Service_Id,
        sm.Service_No,
        sm.Sale_Date,
        sm.Total_Amount,
        sm.Receive_Amount
    FROM dbo.ServiceSale_Master sm
    WHERE sm.Customer_Id = @CustomerId
      AND sm.Branch = @BranchId
      AND sm.Sale_Date >= @StartDate
      AND sm.Sale_Date < DATEADD(DAY, 1, @EndDate)
      AND (sm.Active = 1 OR sm.Active IS NULL)
    ORDER BY sm.Sale_Date DESC, sm.Service_Id DESC;
END;
GO

