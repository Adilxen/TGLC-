/* ================================================================================
   Executive Customer Module - SP (renamed): dbo.Executive_GetInvoiceDetail
   Original: dbo.spExecutive_GetInvoiceDetail
   ================================================================================ */

IF OBJECT_ID(N'dbo.Executive_GetInvoiceDetail', N'P') IS NOT NULL
    DROP PROCEDURE dbo.Executive_GetInvoiceDetail;
GO

CREATE PROCEDURE dbo.Executive_GetInvoiceDetail
    @ServiceSaleId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        d.Service_Id,
        s.Service_Name,
        d.Price,
        d.Service_Person_Id,
        e.Employee_Name
    FROM dbo.ServiceSale_Detail d
    INNER JOIN dbo.Services s ON s.Service_Id = d.Service_Id
    LEFT JOIN dbo.Employees e ON e.Employee_Id = d.Service_Person_Id
    WHERE d.Service_Master_Id = @ServiceSaleId
      AND (d.Active = 1 OR d.Active IS NULL)
    ORDER BY d.Service_Detail_Id ASC;
END;
GO

