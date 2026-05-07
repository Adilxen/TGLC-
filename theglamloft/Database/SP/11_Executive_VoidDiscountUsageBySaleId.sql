/* ================================================================================
   Executive Customer Module - SP (renamed): dbo.Executive_VoidDiscountUsageBySaleId
   Original: dbo.spExecutive_VoidDiscountUsageBySaleId
   ================================================================================ */

IF OBJECT_ID(N'dbo.Executive_VoidDiscountUsageBySaleId', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Executive_VoidDiscountUsageBySaleId;
GO

CREATE PROCEDURE dbo.Executive_VoidDiscountUsageBySaleId
    @ServiceSaleId INT,
    @VoidedBy      INT = NULL,
    @VoidReason    NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    UPDATE dbo.ExecutiveDiscountUsage
       SET IsVoided = 1,
           VoidedAt = SYSUTCDATETIME(),
           VoidedBy = @VoidedBy,
           VoidReason = @VoidReason
     WHERE ServiceSaleId = @ServiceSaleId
       AND IsVoided = 0;
END;
GO

