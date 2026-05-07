/* ================================================================================
   Executive Customer Module - Table: dbo.ExecutiveDiscountUsage
   ================================================================================ */

IF OBJECT_ID(N'dbo.ExecutiveDiscountUsage', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ExecutiveDiscountUsage
    (
        UsageId         BIGINT        NOT NULL IDENTITY(1,1),
        ServiceSaleId   INT           NOT NULL,
        CustomerId      INT           NOT NULL,
        BranchId        INT           NOT NULL,
        QrId            BIGINT        NULL,
        DiscountType    VARCHAR(20)   NOT NULL,
        DiscountPercent DECIMAL(5,2)  NOT NULL,
        DiscountAmount  DECIMAL(18,2) NOT NULL,
        UsageYear       INT           NOT NULL,
        UsageMonth      INT           NOT NULL,
        SaleDate        DATETIME2(0)  NOT NULL,
        UsedBy          INT           NULL,
        IsVoided        BIT           NOT NULL CONSTRAINT DF_ExecutiveDiscountUsage_IsVoided DEFAULT (0),
        VoidedAt        DATETIME2(0)  NULL,
        VoidedBy        INT           NULL,
        VoidReason      NVARCHAR(200) NULL,
        CreatedAt       DATETIME2(0)  NOT NULL CONSTRAINT DF_ExecutiveDiscountUsage_CreatedAt DEFAULT (SYSUTCDATETIME()),
        Remarks         NVARCHAR(500) NULL,
        RowVersion      ROWVERSION    NOT NULL,

        /* Traceability / snapshots (added by PART 12 in master script) */
        DiscountSource          VARCHAR(20) NULL,
        DiscountGroupIdSnapshot BIGINT      NULL,

        CONSTRAINT PK_ExecutiveDiscountUsage PRIMARY KEY CLUSTERED (UsageId),
        CONSTRAINT CK_ExecutiveDiscountUsage_DiscountType CHECK (DiscountType IN ('Monthly','Regular')),
        CONSTRAINT CK_ExecutiveDiscountUsage_DiscountPercent CHECK (DiscountPercent >= 0 AND DiscountPercent <= 100),
        CONSTRAINT CK_ExecutiveDiscountUsage_DiscountAmount CHECK (DiscountAmount >= 0),
        CONSTRAINT CK_ExecutiveDiscountUsage_UsageMonth CHECK (UsageMonth >= 1 AND UsageMonth <= 12),
        CONSTRAINT CK_ExecutiveDiscountUsage_UsageYear CHECK (UsageYear >= 2000 AND UsageYear <= 2100),
        CONSTRAINT CK_ExecutiveDiscountUsage_DateConsistency CHECK
        (
            UsageYear = DATEPART(YEAR, SaleDate) AND UsageMonth = DATEPART(MONTH, SaleDate)
        ),
        CONSTRAINT CK_ExecutiveDiscountUsage_DiscountSource CHECK (DiscountSource IS NULL OR DiscountSource IN ('Individual','Group','MassUpdate')),
        CONSTRAINT FK_ExecutiveDiscountUsage_Customer FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Customer_Id),
        CONSTRAINT FK_ExecutiveDiscountUsage_Qr FOREIGN KEY (QrId) REFERENCES dbo.ExecutiveQrMaster (QrId),
        CONSTRAINT FK_ExecutiveDiscountUsage_ServiceSale FOREIGN KEY (ServiceSaleId) REFERENCES dbo.ServiceSale_Master (Service_Id),
        CONSTRAINT FK_ExecutiveDiscountUsage_DiscountGroupSnapshot FOREIGN KEY (DiscountGroupIdSnapshot) REFERENCES dbo.ExecutiveDiscountGroup (DiscountGroupId)
    );
END;
GO

/* Enforce one usage row per sale */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_ExecutiveDiscountUsage_ServiceSaleId' AND object_id = OBJECT_ID(N'dbo.ExecutiveDiscountUsage'))
    CREATE UNIQUE NONCLUSTERED INDEX UX_ExecutiveDiscountUsage_ServiceSaleId ON dbo.ExecutiveDiscountUsage (ServiceSaleId);
GO

/* Enforce monthly once per month (non-voided) */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_ExecutiveDiscountUsage_MonthlyOncePerMonth' AND object_id = OBJECT_ID(N'dbo.ExecutiveDiscountUsage'))
BEGIN
    CREATE UNIQUE NONCLUSTERED INDEX UX_ExecutiveDiscountUsage_MonthlyOncePerMonth
        ON dbo.ExecutiveDiscountUsage (CustomerId, BranchId, UsageYear, UsageMonth)
        WHERE DiscountType = 'Monthly' AND IsVoided = 0;
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ExecutiveDiscountUsage_CustomerMonth' AND object_id = OBJECT_ID(N'dbo.ExecutiveDiscountUsage'))
    CREATE NONCLUSTERED INDEX IX_ExecutiveDiscountUsage_CustomerMonth ON dbo.ExecutiveDiscountUsage (CustomerId, UsageYear DESC, UsageMonth DESC)
        INCLUDE (DiscountType, DiscountPercent, DiscountAmount, SaleDate, BranchId, IsVoided);
GO

