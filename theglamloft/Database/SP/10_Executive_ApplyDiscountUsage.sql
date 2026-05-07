/* ================================================================================
   Executive Customer Module - SP (renamed): dbo.Executive_ApplyDiscountUsage
   Original: dbo.spExecutive_ApplyDiscountUsage
   ================================================================================ */

IF OBJECT_ID(N'dbo.Executive_ApplyDiscountUsage', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Executive_ApplyDiscountUsage;
GO

CREATE PROCEDURE dbo.Executive_ApplyDiscountUsage
    @ServiceSaleId    INT,
    @CustomerId       INT,
    @BranchId         INT,
    @QrId             BIGINT = NULL,
    @DiscountType     VARCHAR(20),          -- Monthly / Regular
    @DiscountPercent  DECIMAL(5,2),
    @DiscountAmount   DECIMAL(18,2),
    @SaleDate         DATETIME2(0),
    @UsedBy           INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @DiscountType NOT IN ('Monthly','Regular')
    BEGIN
        RAISERROR('Invalid DiscountType', 16, 1);
        RETURN;
    END;

    IF @DiscountPercent < 0 OR @DiscountPercent > 100 OR @DiscountAmount < 0
    BEGIN
        RAISERROR('Invalid discount values', 16, 1);
        RETURN;
    END;

    BEGIN TRANSACTION;

    /* 1 row per sale protection (unique index will enforce too) */
    IF EXISTS (SELECT 1 FROM dbo.ExecutiveDiscountUsage WITH (UPDLOCK, HOLDLOCK) WHERE ServiceSaleId = @ServiceSaleId)
    BEGIN
        RAISERROR('Executive discount already recorded for this sale.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    /* Monthly can be availed only once per calendar month (branch-scoped). */
    IF @DiscountType = 'Monthly'
       AND EXISTS
       (
           SELECT 1
           FROM dbo.ExecutiveDiscountUsage u WITH (UPDLOCK, HOLDLOCK)
           WHERE u.CustomerId = @CustomerId
             AND u.BranchId = @BranchId
             AND u.DiscountType = 'Monthly'
             AND u.UsageYear = DATEPART(YEAR, @SaleDate)
             AND u.UsageMonth = DATEPART(MONTH, @SaleDate)
             AND u.IsVoided = 0
       )
    BEGIN
        RAISERROR('Monthly executive discount already used for this customer in the selected month.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    DECLARE @DiscountGroupIdSnapshot BIGINT = NULL;
    DECLARE @DiscountSource VARCHAR(20) = NULL;

    /* Snapshot source (override vs group) for auditability */
    SELECT TOP (1)
        @DiscountGroupIdSnapshot = p.DiscountGroupId,
        @DiscountSource =
            CASE
                WHEN @DiscountType = 'Monthly' AND p.MonthlyDiscountPercent IS NOT NULL THEN 'Individual'
                WHEN @DiscountType = 'Regular' AND p.RegularDiscountPercent IS NOT NULL THEN 'Individual'
                WHEN p.DiscountGroupId IS NOT NULL THEN 'Group'
                ELSE NULL
            END
    FROM dbo.ExecutiveCustomerProfile p
    WHERE p.CustomerId = @CustomerId AND p.IsCurrent = 1
    ORDER BY p.ExecutiveCustomerId DESC;

    INSERT INTO dbo.ExecutiveDiscountUsage
    (
        ServiceSaleId, CustomerId, BranchId, QrId,
        DiscountType, DiscountPercent, DiscountAmount,
        UsageYear, UsageMonth, SaleDate,
        UsedBy, DiscountSource, DiscountGroupIdSnapshot, Remarks
    )
    VALUES
    (
        @ServiceSaleId, @CustomerId, @BranchId, @QrId,
        @DiscountType, @DiscountPercent, @DiscountAmount,
        DATEPART(YEAR, @SaleDate), DATEPART(MONTH, @SaleDate), @SaleDate,
        @UsedBy, @DiscountSource, @DiscountGroupIdSnapshot, N'POS apply'
    );

    COMMIT TRANSACTION;
END;
GO

