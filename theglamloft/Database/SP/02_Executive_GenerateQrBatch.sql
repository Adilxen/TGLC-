/* ================================================================================
   Executive Customer Module - SP (renamed): dbo.Executive_GenerateQrBatch
   Original: dbo.spExecutive_GenerateQrBatch
   ================================================================================ */

IF OBJECT_ID(N'dbo.Executive_GenerateQrBatch', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Executive_GenerateQrBatch;
GO

CREATE PROCEDURE dbo.Executive_GenerateQrBatch
    @Quantity     INT,
    @BranchId     INT,
    @GeneratedBy  INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    IF @BranchId IS NULL OR @BranchId <= 0
    BEGIN
        RAISERROR('BranchId is required: executive QR batches are created per branch.', 16, 1);
        RETURN;
    END;

    IF OBJECT_ID(N'dbo.Branch', N'U') IS NOT NULL
       AND NOT EXISTS (SELECT 1 FROM dbo.Branch WHERE Id = @BranchId)
    BEGIN
        RAISERROR('Invalid branch.', 16, 1);
        RETURN;
    END;

    IF @Quantity IS NULL OR @Quantity <= 0 OR @Quantity > 5000
    BEGIN
        RAISERROR('Quantity must be between 1 and 5000.', 16, 1);
        RETURN;
    END;

    DECLARE @BatchId BIGINT;
    /* Store generation instant in UTC (consistent with SYSUTCDATETIME() elsewhere, e.g. AssignedAt).
       Batch label uses Pakistan local date/time so it matches business calendar for operators. */
    DECLARE @NowUtc DATETIME2(0) = CAST(SYSUTCDATETIME() AS DATETIME2(0));
    DECLARE @NowPk DATETIME2(0) = CAST(
        TODATETIMEOFFSET(@NowUtc, N'+00:00') AT TIME ZONE N'Pakistan Standard Time' AS DATETIME2(0));
    DECLARE @BatchNo NVARCHAR(50) = CONCAT(
        N'BATCH_',
        FORMAT(@NowPk, N'yyyy-MM-dd'),
        N'_',
        FORMAT(@NowPk, N'HHmmss'),
        N'_',
        RIGHT(REPLACE(CONVERT(NVARCHAR(36), NEWID()), N'-', N''), 8));
    DECLARE @Inserted INT = 0;
    DECLARE @Try INT;
    DECLARE @QrCode NVARCHAR(100);
    DECLARE @DigitPos INT;

    BEGIN TRANSACTION;

    INSERT INTO dbo.ExecutiveQrGenerationBatch (BatchNo, Quantity, GeneratedAt, GeneratedBy, BranchId)
    VALUES (@BatchNo, @Quantity, @NowUtc, @GeneratedBy, @BranchId);

    SET @BatchId = SCOPE_IDENTITY();

    /* Collision-resilient: insert rows one-by-one with retry on duplicate key */
    WHILE @Inserted < @Quantity
    BEGIN
        SET @Try = 0;
        WHILE @Try < 10
        BEGIN
            SET @Try = @Try + 1;
            /* 32 random decimal digits (0–9); CRYPT_GEN_RANDOM per digit. Batch linkage is via GeneratedBatchId. */
            SET @QrCode = N'';
            SET @DigitPos = 0;
            WHILE @DigitPos < 32
            BEGIN
                SET @DigitPos = @DigitPos + 1;
                SET @QrCode = @QrCode + SUBSTRING(
                    N'0123456789',
                    (CONVERT(INT, SUBSTRING(CRYPT_GEN_RANDOM(1), 1, 1)) & 255) % 10 + 1,
                    1);
            END;

            BEGIN TRY
                INSERT INTO dbo.ExecutiveQrMaster
                (
                    GeneratedBatchId, QrCode, QrStatus, GeneratedAt, GeneratedBy, IsActive
                )
                VALUES
                (
                    @BatchId, @QrCode, 'Unused', @NowUtc, @GeneratedBy, 1
                );

                SET @Inserted = @Inserted + 1;
                BREAK;
            END TRY
            BEGIN CATCH
                IF ERROR_NUMBER() IN (2601, 2627)
                BEGIN
                    CONTINUE;
                END
                ELSE
                BEGIN
                    DECLARE @ErrMsg2 NVARCHAR(4000);
                    SET @ErrMsg2 = ERROR_MESSAGE();
                    RAISERROR(@ErrMsg2, 16, 1);
                    ROLLBACK TRANSACTION;
                    RETURN;
                END
            END CATCH
        END

        IF @Try >= 10
        BEGIN
            RAISERROR('QR generation collision retries exceeded.', 16, 1);
        END
    END

    IF @Inserted <> @Quantity
    BEGIN
        RAISERROR('Batch generation incomplete.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END;

    COMMIT TRANSACTION;

    SELECT BatchId = @BatchId, BatchNo = @BatchNo, Quantity = @Quantity;
END;
GO

