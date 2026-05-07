/* ================================================================================
   Executive Customer Module - SP (renamed): dbo.Executive_UnassignCustomer
   Original: dbo.spExecutive_UnassignCustomer
   ================================================================================ */

IF OBJECT_ID(N'dbo.Executive_UnassignCustomer', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Executive_UnassignCustomer;
GO

CREATE PROCEDURE dbo.Executive_UnassignCustomer
    @CustomerId INT,
    @ChangedBy  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    /* 1) Find the current executive profile for this customer */
    DECLARE @QrId BIGINT = NULL;
    DECLARE @ProfileId BIGINT = NULL;

    SELECT TOP (1)
        @ProfileId = p.ExecutiveCustomerId,
        @QrId = p.QrId
    FROM dbo.ExecutiveCustomerProfile p WITH (UPDLOCK, HOLDLOCK)
    WHERE p.CustomerId = @CustomerId AND p.IsCurrent = 1
    ORDER BY p.ExecutiveCustomerId DESC;

    IF @ProfileId IS NULL
    BEGIN
        /* No active profile — just update category to Regular and exit */
        DECLARE @RegCatId1 INT = (SELECT TOP (1) CustomerCategoryId FROM dbo.CustomerCategory WHERE CategoryName = 'Regular');
        IF @RegCatId1 IS NOT NULL
            UPDATE dbo.Customers SET CustomerCategoryId = @RegCatId1 WHERE Customer_Id = @CustomerId;

        COMMIT TRANSACTION;
        SELECT Result = 'OK', Message = 'No active profile found; category set to Regular.';
        RETURN;
    END;

    /* 2) Deactivate the executive profile (IsCurrent = 0) */
    UPDATE dbo.ExecutiveCustomerProfile
       SET IsCurrent = 0,
           ExecutiveStatus = 'Suspended',
           UpdatedAt = SYSUTCDATETIME(),
           UpdatedBy = @ChangedBy,
           Notes = CONCAT(ISNULL(Notes, N''), CASE WHEN Notes IS NULL OR Notes = N'' THEN N'' ELSE N' | ' END, N'Downgraded to Regular by user ', CAST(@ChangedBy AS NVARCHAR(20)), N' on ', CONVERT(NVARCHAR(20), SYSUTCDATETIME(), 120))
     WHERE ExecutiveCustomerId = @ProfileId;

    /* 3) Release the QR: set status back to Unused, clear assignment cache */
    IF @QrId IS NOT NULL
    BEGIN
        DECLARE @OldStatus VARCHAR(20);
        SELECT @OldStatus = QrStatus FROM dbo.ExecutiveQrMaster WHERE QrId = @QrId;

        UPDATE dbo.ExecutiveQrMaster
           SET QrStatus = 'Unused',
               AssignedCustomerId = NULL,
               AssignedAt = NULL
         WHERE QrId = @QrId;

        /* 4) Log the QR status change */
        INSERT INTO dbo.ExecutiveQrStatusLog (QrId, OldStatus, NewStatus, ChangedAt, ChangedBy, CustomerId, Remarks)
        VALUES (@QrId, @OldStatus, 'Unused', SYSUTCDATETIME(), @ChangedBy, @CustomerId, N'Category downgrade: Executive to Regular');
    END;

    /* 5) Update customer category to Regular */
    DECLARE @RegCatId INT = (SELECT TOP (1) CustomerCategoryId FROM dbo.CustomerCategory WHERE CategoryName = 'Regular');
    IF @RegCatId IS NOT NULL
        UPDATE dbo.Customers SET CustomerCategoryId = @RegCatId WHERE Customer_Id = @CustomerId;

    COMMIT TRANSACTION;

    SELECT Result = 'OK', Message = 'Customer downgraded to Regular. QR released.';
END;
GO

