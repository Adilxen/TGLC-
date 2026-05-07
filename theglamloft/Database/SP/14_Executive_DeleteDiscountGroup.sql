/* ================================================================================
   Executive Customer Module - SP (renamed): dbo.Executive_DeleteDiscountGroup
   Original: dbo.spExecutive_DeleteDiscountGroup
   ================================================================================ */

IF OBJECT_ID(N'dbo.Executive_DeleteDiscountGroup', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Executive_DeleteDiscountGroup;
GO

CREATE PROCEDURE dbo.Executive_DeleteDiscountGroup
    @DiscountGroupId BIGINT,
    @BranchId        INT,
    @ChangedBy       INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @BranchId IS NULL OR @BranchId <= 0
    BEGIN
        RAISERROR('Branch is required.', 16, 1);
        RETURN;
    END;

    IF NOT EXISTS (SELECT 1 FROM dbo.ExecutiveDiscountGroup WHERE DiscountGroupId = @DiscountGroupId AND BranchId = @BranchId)
    BEGIN
        RAISERROR(N'Discount policy was not found.', 16, 1);
        RETURN;
    END;

    IF EXISTS (
        SELECT 1
        FROM dbo.ExecutiveCustomerProfile
        WHERE DiscountGroupId = @DiscountGroupId
          AND IsCurrent = 1
    )
    BEGIN
        RAISERROR(N'This discount policy cannot be deleted because one or more executive customers are still assigned to it. Reassign those customers to another policy or custom percentages first.', 16, 1);
        RETURN;
    END;

    /* Soft delete: set IsActive = 0 */
    UPDATE dbo.ExecutiveDiscountGroup
       SET IsActive = 0,
           UpdatedAt = SYSUTCDATETIME(),
           UpdatedBy = @ChangedBy
     WHERE DiscountGroupId = @DiscountGroupId AND BranchId = @BranchId;
END;
GO

