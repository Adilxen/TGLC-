/* ================================================================================
   Executive Customer Module - SP (renamed): dbo.Executive_SetCustomerDiscount
   Original: dbo.spExecutive_SetCustomerDiscount
   ================================================================================ */

IF OBJECT_ID(N'dbo.Executive_SetCustomerDiscount', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Executive_SetCustomerDiscount;
GO

CREATE PROCEDURE dbo.Executive_SetCustomerDiscount
    @CustomerId              INT,
    @DiscountGroupId         BIGINT = NULL,
    @MonthlyDiscountPercent  DECIMAL(5,2) = NULL,
    @RegularDiscountPercent  DECIMAL(5,2) = NULL,
    @ChangedBy               INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @MonthlyDiscountPercent IS NOT NULL AND (@MonthlyDiscountPercent < 0 OR @MonthlyDiscountPercent > 100)
    BEGIN RAISERROR('Invalid monthly percent',16,1); RETURN; END;
    IF @RegularDiscountPercent IS NOT NULL AND (@RegularDiscountPercent < 0 OR @RegularDiscountPercent > 100)
    BEGIN RAISERROR('Invalid regular percent',16,1); RETURN; END;

    DECLARE @CustBranch INT = (SELECT Branch_Id FROM dbo.Customers WHERE Customer_Id = @CustomerId);
    IF @CustBranch IS NULL
    BEGIN
        RAISERROR('Customer not found.', 16, 1);
        RETURN;
    END;

    BEGIN TRANSACTION;

    DECLARE @OldGroupId BIGINT = NULL;
    DECLARE @OldMonthly DECIMAL(5,2) = NULL;
    DECLARE @OldRegular DECIMAL(5,2) = NULL;
    DECLARE @ResolvedGroupId BIGINT = NULL;

    SELECT TOP (1)
        @OldGroupId = DiscountGroupId,
        @OldMonthly = MonthlyDiscountPercent,
        @OldRegular = RegularDiscountPercent
    FROM dbo.ExecutiveCustomerProfile WITH (UPDLOCK, HOLDLOCK)
    WHERE CustomerId = @CustomerId AND IsCurrent = 1
    ORDER BY ExecutiveCustomerId DESC;

    SET @ResolvedGroupId = ISNULL(@DiscountGroupId, @OldGroupId);

    /* Active policy row must belong to the customer's home branch when a group is assigned. */
    IF @ResolvedGroupId IS NOT NULL
       AND NOT EXISTS (
               SELECT 1
               FROM dbo.ExecutiveDiscountGroup g
               WHERE g.DiscountGroupId = @ResolvedGroupId AND g.IsActive = 1 AND g.BranchId = @CustBranch
           )
    BEGIN
        RAISERROR('Selected discount group is invalid or inactive.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    UPDATE dbo.ExecutiveCustomerProfile
       SET DiscountGroupId = @ResolvedGroupId,
           MonthlyDiscountPercent = @MonthlyDiscountPercent,
           RegularDiscountPercent = @RegularDiscountPercent,
           UpdatedAt = SYSUTCDATETIME(),
           UpdatedBy = @ChangedBy
     WHERE CustomerId = @CustomerId AND IsCurrent = 1;

    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('No active executive profile found for customer.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    IF ISNULL(@OldMonthly, -1) <> ISNULL(@MonthlyDiscountPercent, -1)
       OR ISNULL(@OldRegular, -1) <> ISNULL(@RegularDiscountPercent, -1)
    BEGIN
        INSERT INTO dbo.ExecutiveDiscountHistory
        (
            ChangeType, CustomerId, DiscountGroupId, OldMonthlyPercent, NewMonthlyPercent, OldRegularPercent, NewRegularPercent,
            ChangedAt, ChangedBy, Remarks
        )
        VALUES
        (
            'Individual',
            @CustomerId,
            @ResolvedGroupId,
            @OldMonthly,
            @MonthlyDiscountPercent,
            @OldRegular,
            @RegularDiscountPercent,
            SYSUTCDATETIME(),
            @ChangedBy,
            N'Portal update'
        );
    END;

    COMMIT TRANSACTION;
END;
GO

