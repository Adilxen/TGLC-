/* ================================================================================
   Executive Customer Module - SP (renamed): dbo.Executive_MassAssignDiscountGroup
   Original: dbo.spExecutive_MassAssignDiscountGroup
   ================================================================================ */

IF OBJECT_ID(N'dbo.Executive_MassAssignDiscountGroup', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Executive_MassAssignDiscountGroup;
GO

CREATE PROCEDURE dbo.Executive_MassAssignDiscountGroup
    @CustomerIdsCsv  NVARCHAR(MAX),
    @DiscountGroupId BIGINT,
    @BranchId        INT,
    @ChangedBy       INT = NULL,
    @Remarks         NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @BranchId IS NULL OR @BranchId <= 0
    BEGIN
        RAISERROR('Branch is required.', 16, 1);
        RETURN;
    END;

    DECLARE @Op UNIQUEIDENTIFIER = NEWID();
    DECLARE @NewMonthly DECIMAL(5,2);
    DECLARE @NewRegular DECIMAL(5,2);

    ;WITH ids AS
    (
        SELECT TRY_CONVERT(INT, LTRIM(RTRIM(value))) AS CustomerId
        FROM STRING_SPLIT(@CustomerIdsCsv, ',')
    )
    SELECT DISTINCT CustomerId INTO #ids FROM ids WHERE CustomerId IS NOT NULL;

    IF NOT EXISTS (SELECT 1 FROM #ids)
    BEGIN
        RAISERROR('Please provide at least one valid customer id.', 16, 1);
        RETURN;
    END;

    BEGIN TRANSACTION;

    SELECT
        @NewMonthly = g.MonthlyDiscountPercent,
        @NewRegular = g.RegularDiscountPercent
    FROM dbo.ExecutiveDiscountGroup g
    WHERE g.DiscountGroupId = @DiscountGroupId
      AND g.IsActive = 1
      AND g.BranchId = @BranchId;

    IF @NewMonthly IS NULL OR @NewRegular IS NULL
    BEGIN
        RAISERROR('Selected discount group is invalid or inactive.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    IF EXISTS
    (
        SELECT 1
        FROM #ids i
        WHERE NOT EXISTS
        (
            SELECT 1
            FROM dbo.ExecutiveCustomerProfile p
            INNER JOIN dbo.Customers c ON c.Customer_Id = p.CustomerId
            WHERE p.CustomerId = i.CustomerId
              AND p.IsCurrent = 1
              AND c.Branch_Id = @BranchId
              AND c.Active = 1
        )
    )
    BEGIN
        RAISERROR('One or more selected customers do not have an active executive profile.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    INSERT INTO dbo.ExecutiveDiscountHistory
    (
        OperationId, ChangeType, CustomerId, DiscountGroupId,
        OldMonthlyPercent, NewMonthlyPercent, OldRegularPercent, NewRegularPercent,
        ChangedAt, ChangedBy, Remarks
    )
    SELECT
        @Op, 'MassUpdate', i.CustomerId, @DiscountGroupId,
        COALESCE(p.MonthlyDiscountPercent, gOld.MonthlyDiscountPercent),
        @NewMonthly,
        COALESCE(p.RegularDiscountPercent, gOld.RegularDiscountPercent),
        @NewRegular,
        SYSUTCDATETIME(), @ChangedBy, @Remarks
    FROM #ids i
    INNER JOIN dbo.ExecutiveCustomerProfile p ON p.CustomerId = i.CustomerId AND p.IsCurrent = 1
    INNER JOIN dbo.Customers c ON c.Customer_Id = p.CustomerId AND c.Active = 1
        AND c.Branch_Id = @BranchId
    LEFT JOIN dbo.ExecutiveDiscountGroup gOld ON gOld.DiscountGroupId = p.DiscountGroupId AND gOld.BranchId = c.Branch_Id
    /* Skip no-op rows: history constraint requires a real change */
    WHERE
        ISNULL(COALESCE(p.MonthlyDiscountPercent, gOld.MonthlyDiscountPercent), -1) <> ISNULL(@NewMonthly, -1)
        OR ISNULL(COALESCE(p.RegularDiscountPercent, gOld.RegularDiscountPercent), -1) <> ISNULL(@NewRegular, -1)
        OR ISNULL(p.DiscountGroupId, -1) <> ISNULL(@DiscountGroupId, -1);

    /* Clear individual overrides so assigned policy rates take effect (matches spExecutive_SetCustomerDiscount policy path). */
    UPDATE p
       SET DiscountGroupId = @DiscountGroupId,
           MonthlyDiscountPercent = NULL,
           RegularDiscountPercent = NULL,
           UpdatedAt = SYSUTCDATETIME(),
           UpdatedBy = @ChangedBy
    FROM dbo.ExecutiveCustomerProfile p
    INNER JOIN dbo.Customers c ON c.Customer_Id = p.CustomerId AND c.Active = 1
        AND c.Branch_Id = @BranchId
    INNER JOIN #ids i ON i.CustomerId = p.CustomerId
    WHERE p.IsCurrent = 1;

    INSERT INTO dbo.ExecutiveDiscountMassUpdateDetail (HistoryId, OperationId, CustomerId, AddedBy)
    SELECT h.HistoryId, h.OperationId, h.CustomerId, @ChangedBy
    FROM dbo.ExecutiveDiscountHistory h
    WHERE h.OperationId = @Op;

    COMMIT TRANSACTION;
END;
GO

