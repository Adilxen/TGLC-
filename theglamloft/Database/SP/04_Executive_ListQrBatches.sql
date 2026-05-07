/* ================================================================================
   Executive Customer Module - SP (renamed): dbo.Executive_ListQrBatches
   Original: dbo.spExecutive_ListQrBatches
   ================================================================================ */

IF OBJECT_ID(N'dbo.Executive_ListQrBatches', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Executive_ListQrBatches;
GO

CREATE PROCEDURE dbo.Executive_ListQrBatches
    @TopN INT = 200,
    @BranchId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    IF @TopN IS NULL OR @TopN < 1 SET @TopN = 200;
    IF @TopN > 2000 SET @TopN = 2000;

    SELECT TOP (@TopN)
        b.BatchId,
        b.BatchNo,
        b.GeneratedAt,
        b.Quantity,
        b.BranchId
    FROM dbo.ExecutiveQrGenerationBatch b
    WHERE (@BranchId IS NULL OR @BranchId <= 0 OR b.BranchId = @BranchId OR b.BranchId IS NULL)
    ORDER BY b.GeneratedAt DESC;
END;
GO

