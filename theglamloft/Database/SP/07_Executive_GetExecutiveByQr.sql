/* ================================================================================
   Executive Customer Module - SP (renamed): dbo.Executive_GetExecutiveByQr
   Original: dbo.spExecutive_GetExecutiveByQr
   ================================================================================ */

IF OBJECT_ID(N'dbo.Executive_GetExecutiveByQr', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Executive_GetExecutiveByQr;
GO

CREATE PROCEDURE dbo.Executive_GetExecutiveByQr
    @QrCode   NVARCHAR(100),
    @BranchId INT,
    @AsOfDate DATETIME2(0) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @RefUtc DATETIME2(0) = COALESCE(@AsOfDate, SYSUTCDATETIME());
    DECLARE @RefLocal DATE = CONVERT(date, @RefUtc); /* branch timezone not modeled; using passed date as-is */

    ;WITH execRow AS
    (
        SELECT TOP (1)
            q.QrId,
            q.QrCode,
            q.QrStatus,
            p.CustomerId,
            p.ExecutiveStatus,
            MonthlyDiscountPercent = COALESCE(p.MonthlyDiscountPercent, g.MonthlyDiscountPercent),
            RegularDiscountPercent = COALESCE(p.RegularDiscountPercent, g.RegularDiscountPercent)
        FROM dbo.ExecutiveQrMaster q
        INNER JOIN dbo.ExecutiveCustomerProfile p ON p.QrId = q.QrId AND p.IsCurrent = 1
        INNER JOIN dbo.Customers c ON c.Customer_Id = p.CustomerId
        LEFT JOIN dbo.ExecutiveDiscountGroup g ON g.DiscountGroupId = p.DiscountGroupId AND g.IsActive = 1 AND g.BranchId = c.Branch_Id
        WHERE q.QrCode = @QrCode AND q.QrStatus = 'Assigned' AND q.IsActive = 1
          AND (@BranchId IS NULL OR @BranchId <= 0 OR c.Branch_Id = @BranchId)
        ORDER BY p.ExecutiveCustomerId DESC
    )
    SELECT
        e.QrId,
        c.Customer_Id,
        c.Customer_Name,
        c.Mobile_No,
        e.ExecutiveStatus,
        e.MonthlyDiscountPercent,
        e.RegularDiscountPercent,
        IsMonthlyEligible = CASE
            WHEN EXISTS
            (
                SELECT 1
                FROM dbo.ExecutiveDiscountUsage u
                WHERE u.CustomerId = e.CustomerId
                  AND u.DiscountType = 'Monthly'
                  AND u.UsageYear = YEAR(@RefLocal)
                  AND u.UsageMonth = MONTH(@RefLocal)
                  AND u.IsVoided = 0
                  AND (@BranchId IS NULL OR @BranchId <= 0 OR u.BranchId = @BranchId)
            ) THEN CAST(0 AS bit)
            ELSE CAST(1 AS bit)
        END
    FROM execRow e
    INNER JOIN dbo.Customers c ON c.Customer_Id = e.CustomerId
        AND (@BranchId IS NULL OR @BranchId <= 0 OR c.Branch_Id = @BranchId);
END;
GO

