/* ================================================================================
   Executive Customer Module - SP (renamed): dbo.Executive_AssignQrToCustomer
   Original: dbo.spExecutive_AssignQrToCustomer
   ================================================================================ */

IF OBJECT_ID(N'dbo.Executive_AssignQrToCustomer', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Executive_AssignQrToCustomer;
GO

CREATE PROCEDURE dbo.Executive_AssignQrToCustomer
    @CustomerId INT,
    @QrId       BIGINT,
    @ChangedBy  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE Customer_Id = @CustomerId AND Active = 1)
    BEGIN
        RAISERROR('Customer not found/active.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    DECLARE @CustBranchId INT =
    (
        SELECT c.Branch_Id FROM dbo.Customers c WHERE c.Customer_Id = @CustomerId
    );
    DECLARE @QrBatchBranchId INT =
    (
        SELECT b.BranchId
        FROM dbo.ExecutiveQrMaster q
        INNER JOIN dbo.ExecutiveQrGenerationBatch b ON b.BatchId = q.GeneratedBatchId
        WHERE q.QrId = @QrId
    );
    IF @QrBatchBranchId IS NOT NULL AND @CustBranchId IS NOT NULL AND @QrBatchBranchId <> @CustBranchId
    BEGIN
        RAISERROR('This QR was generated for a different branch than the customer''s home branch.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    DECLARE @PreviousQrId BIGINT = NULL;
    DECLARE @OldStatus VARCHAR(20);
    DECLARE @PrevMasterStatus VARCHAR(20);

    SELECT TOP (1) @PreviousQrId = p.QrId
    FROM dbo.ExecutiveCustomerProfile p WITH (UPDLOCK, HOLDLOCK)
    WHERE p.CustomerId = @CustomerId AND p.IsCurrent = 1
    ORDER BY p.ExecutiveCustomerId DESC;

    SELECT @OldStatus = QrStatus
    FROM dbo.ExecutiveQrMaster WITH (UPDLOCK, HOLDLOCK)
    WHERE QrId = @QrId;

    IF @OldStatus IS NULL
    BEGIN
        RAISERROR('QR not found.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    IF @OldStatus <> 'Unused'
    BEGIN
        RAISERROR('QR is not Unused.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    /* Mark customer as Executive category BEFORE profile insert
       (trigger trg_ExecutiveCustomerProfile_EnforceAndSync validates category on INSERT) */
    IF COL_LENGTH(N'dbo.Customers', N'CustomerCategoryId') IS NOT NULL
    BEGIN
        DECLARE @ExecCatId INT = (SELECT TOP (1) CustomerCategoryId FROM dbo.CustomerCategory WHERE CategoryName = 'Executive');
        IF @ExecCatId IS NOT NULL
            UPDATE dbo.Customers SET CustomerCategoryId = @ExecCatId WHERE Customer_Id = @CustomerId;
    END;

    /* Close any current profile for this customer (history-friendly) */
    UPDATE dbo.ExecutiveCustomerProfile
       SET IsCurrent = 0,
           UpdatedAt = SYSUTCDATETIME(),
           UpdatedBy = @ChangedBy
     WHERE CustomerId = @CustomerId AND IsCurrent = 1;

    /* When switching to another unused QR, release the previous code so master row is not left
       "Assigned" with no current profile (report join would show blank customer). */
    IF @PreviousQrId IS NOT NULL AND @PreviousQrId <> @QrId
    BEGIN
        SELECT @PrevMasterStatus = q.QrStatus
        FROM dbo.ExecutiveQrMaster q WITH (UPDLOCK, HOLDLOCK)
        WHERE q.QrId = @PreviousQrId;

        IF @PrevMasterStatus IS NOT NULL
        BEGIN
            UPDATE dbo.ExecutiveQrMaster
               SET QrStatus = 'Unused',
                   AssignedCustomerId = NULL,
                   AssignedAt = NULL
             WHERE QrId = @PreviousQrId
               AND (AssignedCustomerId = @CustomerId OR AssignedCustomerId IS NULL);

            INSERT INTO dbo.ExecutiveQrStatusLog (QrId, OldStatus, NewStatus, ChangedAt, ChangedBy, CustomerId, Remarks)
            VALUES (@PreviousQrId, @PrevMasterStatus, 'Unused', SYSUTCDATETIME(), @ChangedBy, @CustomerId, N'Executive QR reassigned: previous code released to pool');
        END;
    END;

    INSERT INTO dbo.ExecutiveCustomerProfile (CustomerId, QrId, EnrollmentDate, ExecutiveStatus, IsCurrent, CreatedAt, CreatedBy, EnrollmentBranchId)
    VALUES (@CustomerId, @QrId, SYSUTCDATETIME(), 'Active', 1, SYSUTCDATETIME(), @ChangedBy, @CustBranchId);

    UPDATE dbo.ExecutiveQrMaster
       SET QrStatus = 'Assigned',
           AssignedCustomerId = @CustomerId,
           AssignedAt = SYSUTCDATETIME()
     WHERE QrId = @QrId;

    INSERT INTO dbo.ExecutiveQrStatusLog (QrId, OldStatus, NewStatus, ChangedAt, ChangedBy, CustomerId, Remarks)
    VALUES (@QrId, @OldStatus, 'Assigned', SYSUTCDATETIME(), @ChangedBy, @CustomerId, N'Assigned to customer');

    COMMIT TRANSACTION;

    SELECT Result = 'OK';
END;
GO

