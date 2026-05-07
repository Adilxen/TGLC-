/* ================================================================================
   Executive Customer Module - SP (renamed): dbo.Executive_GetQrBatchQrs
   Original: dbo.spExecutive_GetQrBatchQrs
   ================================================================================ */

IF OBJECT_ID(N'dbo.Executive_GetQrBatchQrs', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Executive_GetQrBatchQrs;
GO

CREATE PROCEDURE dbo.Executive_GetQrBatchQrs
    @BatchId   BIGINT,
    @QrStatus  VARCHAR(20) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        q.QrId,
        q.QrCode,
        q.QrStatus,
        b.BatchNo,
        b.GeneratedAt
    FROM dbo.ExecutiveQrMaster q
    INNER JOIN dbo.ExecutiveQrGenerationBatch b ON b.BatchId = q.GeneratedBatchId
    WHERE q.GeneratedBatchId = @BatchId
      AND (@QrStatus IS NULL OR q.QrStatus = @QrStatus)
    ORDER BY q.QrId ASC;
END;
GO

