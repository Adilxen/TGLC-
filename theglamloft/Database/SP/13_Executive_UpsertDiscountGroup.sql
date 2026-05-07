/* ================================================================================
   Executive Customer Module - SP (renamed): dbo.Executive_UpsertDiscountGroup
   Original: dbo.spExecutive_UpsertDiscountGroup
   ================================================================================ */

IF OBJECT_ID(N'dbo.Executive_UpsertDiscountGroup', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Executive_UpsertDiscountGroup;
GO

CREATE PROCEDURE dbo.Executive_UpsertDiscountGroup
    @DiscountGroupId           BIGINT = NULL,
    @BranchId                  INT,
    @GroupName                 VARCHAR(100),
    @MonthlyDiscountPercent    DECIMAL(5,2),
    @RegularDiscountPercent    DECIMAL(5,2),
    @Notes                     NVARCHAR(500) = NULL,
    @IsActive                  BIT = 1,
    @ChangedBy                 INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @BranchId IS NULL OR @BranchId <= 0
    BEGIN
        RAISERROR('Branch is required.', 16, 1);
        RETURN;
    END;

    SET @Notes = NULLIF(LTRIM(RTRIM(@Notes)), N'');
    DECLARE @ExistingInactiveId BIGINT = NULL;

    IF @MonthlyDiscountPercent < 0 OR @MonthlyDiscountPercent > 100 OR @RegularDiscountPercent < 0 OR @RegularDiscountPercent > 100
    BEGIN
        RAISERROR('Invalid percent ranges.', 16, 1);
        RETURN;
    END;

    IF LTRIM(RTRIM(@GroupName)) = ''
    BEGIN
        RAISERROR('Policy name cannot be empty.', 16, 1);
        RETURN;
    END;

    /* Insert mode: if same-name group exists but inactive, reactivate it instead of erroring. */
    IF @DiscountGroupId IS NULL OR @DiscountGroupId = 0
    BEGIN
        SELECT TOP (1) @ExistingInactiveId = DiscountGroupId
        FROM dbo.ExecutiveDiscountGroup
        WHERE BranchId = @BranchId
          AND LOWER(LTRIM(RTRIM(GroupName))) = LOWER(LTRIM(RTRIM(@GroupName)))
          AND IsActive = 0;

        IF @ExistingInactiveId IS NOT NULL
        BEGIN
            UPDATE dbo.ExecutiveDiscountGroup
               SET GroupName = @GroupName,
                   MonthlyDiscountPercent = @MonthlyDiscountPercent,
                   RegularDiscountPercent = @RegularDiscountPercent,
                   Notes = @Notes,
                   IsActive = 1,
                   UpdatedAt = SYSUTCDATETIME(),
                   UpdatedBy = @ChangedBy
             WHERE DiscountGroupId = @ExistingInactiveId AND BranchId = @BranchId;

            SELECT DiscountGroupId = @ExistingInactiveId;
            RETURN;
        END;
    END;

    -- Duplicate name within the same branch (matches UQ_ExecutiveDiscountGroup_Branch_GroupName)
    IF EXISTS (
        SELECT 1 FROM dbo.ExecutiveDiscountGroup
        WHERE BranchId = @BranchId
          AND LOWER(LTRIM(RTRIM(GroupName))) = LOWER(LTRIM(RTRIM(@GroupName)))
          AND (@DiscountGroupId IS NULL OR @DiscountGroupId = 0 OR DiscountGroupId <> @DiscountGroupId)
    )
    BEGIN
        RAISERROR('A discount policy with the name ''%s'' already exists. Please choose a different name.', 16, 1, @GroupName);
        RETURN;
    END;

    IF @DiscountGroupId IS NULL OR @DiscountGroupId = 0
    BEGIN
        INSERT INTO dbo.ExecutiveDiscountGroup (BranchId, GroupName, MonthlyDiscountPercent, RegularDiscountPercent, IsActive, CreatedAt, CreatedBy, Notes)
        VALUES (@BranchId, @GroupName, @MonthlyDiscountPercent, @RegularDiscountPercent, @IsActive, SYSUTCDATETIME(), @ChangedBy, @Notes);

        SELECT DiscountGroupId = SCOPE_IDENTITY();
        RETURN;
    END;

    UPDATE dbo.ExecutiveDiscountGroup
       SET GroupName = @GroupName,
           MonthlyDiscountPercent = @MonthlyDiscountPercent,
           RegularDiscountPercent = @RegularDiscountPercent,
           Notes = @Notes,
           IsActive = @IsActive,
           UpdatedAt = SYSUTCDATETIME(),
           UpdatedBy = @ChangedBy
     WHERE DiscountGroupId = @DiscountGroupId AND BranchId = @BranchId;

    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR(N'Discount policy was not found for this branch.', 16, 1);
        RETURN;
    END;

    SELECT DiscountGroupId = @DiscountGroupId;
END;
GO

