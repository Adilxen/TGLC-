/* ================================================================================
   Executive Customer Module - SP (renamed): dbo.Executive_ReplaceCard
   Original: dbo.spExecutive_ReplaceCard
   ================================================================================ */

IF OBJECT_ID(N'dbo.Executive_ReplaceCard', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Executive_ReplaceCard;
GO

CREATE PROCEDURE dbo.Executive_ReplaceCard
    @CustomerId     INT,
    @OldQrId        BIGINT,
    @NewQrId        BIGINT,
    @Reason         NVARCHAR(200) = NULL,
    @ReplacedBy     INT = NULL,
    @OldNewStatus   VARCHAR(20) = 'Lost'  -- Lost or Blocked (business choice)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @OldQrId = @NewQrId
    BEGIN
        RAISERROR('Old and new QR cannot be the same.', 16, 1);
        RETURN;
    END;

    IF @OldNewStatus NOT IN ('Lost','Blocked')
    BEGIN
        RAISERROR('OldNewStatus must be Lost or Blocked.', 16, 1);
        RETURN;
    END;

    BEGIN TRANSACTION;

    /* Validate current profile ownership */
    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.ExecutiveCustomerProfile p
        WHERE p.CustomerId = @CustomerId AND p.QrId = @OldQrId AND p.IsCurrent = 1
    )
    BEGIN
        RAISERROR('Old QR is not the current card for this customer.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    /* Validate new QR availability */
    IF EXISTS
    (
        SELECT 1
        FROM dbo.ExecutiveQrMaster q
        WHERE q.QrId = @NewQrId AND q.QrStatus <> 'Unused'
    )
    BEGIN
        RAISERROR('New QR must be Unused.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    DECLARE @CustBranchId INT =
    (
        SELECT c.Branch_Id FROM dbo.Customers c WHERE c.Customer_Id = @CustomerId
    );
    DECLARE @NewBatchBranchId INT =
    (
        SELECT b.BranchId
        FROM dbo.ExecutiveQrMaster q
        INNER JOIN dbo.ExecutiveQrGenerationBatch b ON b.BatchId = q.GeneratedBatchId
        WHERE q.QrId = @NewQrId
    );
    IF @NewBatchBranchId IS NOT NULL AND @CustBranchId IS NOT NULL AND @NewBatchBranchId <> @CustBranchId
    BEGIN
        RAISERROR('New QR was generated for a different branch than the customer''s home branch.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    /* Record replacement */
    INSERT INTO dbo.ExecutiveCardReplacement (OldQrId, NewQrId, CustomerId, Reason, ReplacedBy, Remarks)
    VALUES (@OldQrId, @NewQrId, @CustomerId, @Reason, @ReplacedBy, N'Transactional replace');

    /* Mark old profile not current */
    UPDATE dbo.ExecutiveCustomerProfile
       SET IsCurrent = 0,
           UpdatedAt = SYSUTCDATETIME(),
           UpdatedBy = @ReplacedBy
     WHERE CustomerId = @CustomerId AND QrId = @OldQrId AND IsCurrent = 1;

    /* Create new current profile copying discount config from last current row */
    INSERT INTO dbo.ExecutiveCustomerProfile
    (
        CustomerId, QrId, EnrollmentDate, CardIssueDate, CardExpiryDate, ExecutiveStatus,
        MonthlyDiscountPercent, RegularDiscountPercent, DiscountGroupId,
        Notes, IsCurrent, CreatedAt, CreatedBy, EnrollmentBranchId
    )
    SELECT TOP (1)
        p.CustomerId,
        @NewQrId,
        SYSUTCDATETIME(),
        SYSUTCDATETIME(),
        p.CardExpiryDate,
        p.ExecutiveStatus,
        p.MonthlyDiscountPercent,
        p.RegularDiscountPercent,
        p.DiscountGroupId,
        CONCAT(ISNULL(p.Notes, N''), CASE WHEN p.Notes IS NULL OR p.Notes = N'' THEN N'' ELSE N' | ' END, N'Replaced card: ', ISNULL(@Reason, N'')),
        1,
        SYSUTCDATETIME(),
        @ReplacedBy,
        COALESCE(p.EnrollmentBranchId, @CustBranchId)
    FROM dbo.ExecutiveCustomerProfile p
    WHERE p.CustomerId = @CustomerId AND p.QrId = @OldQrId
    ORDER BY p.ExecutiveCustomerId DESC;

    /* Old QR: close out; clear assignment cache so Lost/Blocked card is not tied to customer */
    UPDATE dbo.ExecutiveQrMaster
       SET QrStatus = @OldNewStatus,
           AssignedCustomerId = NULL,
           AssignedAt = NULL
     WHERE QrId = @OldQrId;

    /* New QR: assignment (may already be set by profile trigger; keep idempotent) */
    UPDATE dbo.ExecutiveQrMaster
       SET QrStatus = 'Assigned',
           AssignedCustomerId = @CustomerId,
           AssignedAt = SYSUTCDATETIME()
     WHERE QrId = @NewQrId;

    /* Status logs */
    INSERT INTO dbo.ExecutiveQrStatusLog (QrId, OldStatus, NewStatus, ChangedAt, ChangedBy, CustomerId, Remarks)
    VALUES
        (@OldQrId, 'Assigned', @OldNewStatus, SYSUTCDATETIME(), @ReplacedBy, @CustomerId, 'Card replacement'),
        (@NewQrId, 'Unused',   'Assigned',    SYSUTCDATETIME(), @ReplacedBy, @CustomerId, 'Card replacement');

    COMMIT TRANSACTION;
END;
GO

