/* ================================================================================
   Executive Customer Module - Table: dbo.ExecutiveDiscountMassUpdateDetail
   ================================================================================ */

IF OBJECT_ID(N'dbo.ExecutiveDiscountMassUpdateDetail', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ExecutiveDiscountMassUpdateDetail
    (
        DetailId    BIGINT           NOT NULL IDENTITY(1,1),
        HistoryId   BIGINT           NOT NULL,
        OperationId UNIQUEIDENTIFIER NOT NULL,
        CustomerId  INT              NOT NULL,
        AddedAt     DATETIME2(0)     NOT NULL CONSTRAINT DF_ExecutiveDiscountMassUpdateDetail_AddedAt DEFAULT (SYSUTCDATETIME()),
        AddedBy     INT              NULL,
        RowVersion  ROWVERSION       NOT NULL,

        CONSTRAINT PK_ExecutiveDiscountMassUpdateDetail PRIMARY KEY CLUSTERED (DetailId),
        CONSTRAINT FK_ExecutiveDiscountMassUpdateDetail_History FOREIGN KEY (HistoryId) REFERENCES dbo.ExecutiveDiscountHistory (HistoryId),
        CONSTRAINT FK_ExecutiveDiscountMassUpdateDetail_Customer FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Customer_Id)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_ExecutiveDiscountMassUpdateDetail_History_Customer' AND object_id = OBJECT_ID(N'dbo.ExecutiveDiscountMassUpdateDetail'))
    CREATE UNIQUE NONCLUSTERED INDEX UX_ExecutiveDiscountMassUpdateDetail_History_Customer
        ON dbo.ExecutiveDiscountMassUpdateDetail (HistoryId, CustomerId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ExecutiveDiscountMassUpdateDetail_OperationId' AND object_id = OBJECT_ID(N'dbo.ExecutiveDiscountMassUpdateDetail'))
    CREATE NONCLUSTERED INDEX IX_ExecutiveDiscountMassUpdateDetail_OperationId ON dbo.ExecutiveDiscountMassUpdateDetail (OperationId);
GO

