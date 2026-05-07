/* ================================================================================
   Executive Customer Module - SP (renamed): dbo.Executive_SearchExecutiveCustomers
   Original: dbo.spExecutive_SearchExecutiveCustomers
   ================================================================================ */

IF OBJECT_ID(N'dbo.Executive_SearchExecutiveCustomers', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Executive_SearchExecutiveCustomers;
GO

CREATE PROCEDURE dbo.Executive_SearchExecutiveCustomers
    @BranchId   INT,
    @SearchText NVARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ExecCatId INT = (SELECT TOP (1) CustomerCategoryId FROM dbo.CustomerCategory WHERE CategoryName = 'Executive');

    SELECT
        c.Customer_Id,
        c.Customer_Name,
        c.Customer_Code,
        c.Mobile_No,
        p.EnrollmentBranchId,
        EnrollmentBranch_Name = br.Branch_Name,
        CurrentQrCode = q.QrCode,
        p.DiscountGroupId,
        GroupName = g.GroupName,
        GroupMonthlyPercent = g.MonthlyDiscountPercent,
        GroupRegularPercent = g.RegularDiscountPercent,
        IndividualMonthlyPercent = p.MonthlyDiscountPercent,
        IndividualRegularPercent = p.RegularDiscountPercent,
        /* Effective %: individual overrides win; else active policy rates only */
        MonthlyDiscountPercent = COALESCE(
            p.MonthlyDiscountPercent,
            CASE WHEN g.DiscountGroupId IS NOT NULL AND g.IsActive = 1 THEN g.MonthlyDiscountPercent END
        ),
        RegularDiscountPercent = COALESCE(
            p.RegularDiscountPercent,
            CASE WHEN g.DiscountGroupId IS NOT NULL AND g.IsActive = 1 THEN g.RegularDiscountPercent END
        ),
        DiscountSource =
            CASE
                WHEN p.MonthlyDiscountPercent IS NOT NULL OR p.RegularDiscountPercent IS NOT NULL THEN 'Individual'
                WHEN p.DiscountGroupId IS NOT NULL AND g.DiscountGroupId IS NOT NULL AND g.IsActive = 1 THEN 'Group'
                WHEN p.DiscountGroupId IS NOT NULL THEN 'NotConfigured'
                ELSE 'NotConfigured'
            END
    FROM dbo.Customers c
    INNER JOIN dbo.ExecutiveCustomerProfile p ON p.CustomerId = c.Customer_Id AND p.IsCurrent = 1
    LEFT JOIN dbo.ExecutiveQrMaster q ON q.QrId = p.QrId
    LEFT JOIN dbo.ExecutiveDiscountGroup g ON g.DiscountGroupId = p.DiscountGroupId AND g.BranchId = c.Branch_Id
    LEFT JOIN dbo.Branch br ON br.Id = p.EnrollmentBranchId
    WHERE c.Active = 1
      AND (@ExecCatId IS NULL OR c.CustomerCategoryId = @ExecCatId)
      AND (@BranchId IS NULL OR @BranchId <= 0 OR c.Branch_Id = @BranchId)
      AND
      (
          @SearchText IS NULL OR @SearchText = N'' OR
          c.Customer_Name LIKE N'%' + @SearchText + N'%' OR
          c.Mobile_No LIKE N'%' + @SearchText + N'%'
      )
    ORDER BY c.Customer_Id DESC;
END;
GO

