/* ================================================================================
   Executive Customer Module - SP (renamed): dbo.Executive_GetDiscountGroups
   Original: dbo.spExecutive_GetDiscountGroups
   ================================================================================ */

IF OBJECT_ID(N'dbo.Executive_GetDiscountGroups', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Executive_GetDiscountGroups;
GO

CREATE PROCEDURE dbo.Executive_GetDiscountGroups
    @BranchId   INT,
    @ActiveOnly BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    IF @BranchId IS NULL OR @BranchId <= 0
    BEGIN
        SELECT TOP (0)
            DiscountGroupId,
            GroupName,
            MonthlyDiscountPercent,
            RegularDiscountPercent,
            IsActive,
            CreatedAt,
            Notes
        FROM dbo.ExecutiveDiscountGroup;
        RETURN;
    END;

    SELECT DiscountGroupId, GroupName, MonthlyDiscountPercent, RegularDiscountPercent, IsActive, CreatedAt, Notes
    FROM dbo.ExecutiveDiscountGroup
    WHERE BranchId = @BranchId
      AND (@ActiveOnly = 0 OR IsActive = 1)
    ORDER BY GroupName ASC;
END;
GO

