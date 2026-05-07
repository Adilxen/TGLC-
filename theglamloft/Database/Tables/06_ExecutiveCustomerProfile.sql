/* ================================================================================
   Executive Customer Module - Table: dbo.ExecutiveCustomerProfile
   ================================================================================ */

IF OBJECT_ID(N'dbo.ExecutiveCustomerProfile', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ExecutiveCustomerProfile
    (
        ExecutiveCustomerId     BIGINT        NOT NULL IDENTITY(1,1),
        CustomerId              INT           NOT NULL,
        QrId                    BIGINT        NOT NULL,
        EnrollmentDate          DATETIME2(0)  NULL,
        CardIssueDate           DATETIME2(0)  NULL,
        CardExpiryDate          DATETIME2(0)  NULL,
        ExecutiveStatus         VARCHAR(20)   NOT NULL CONSTRAINT DF_ExecutiveCustomerProfile_Status DEFAULT ('Active'),
        MonthlyDiscountPercent  DECIMAL(5,2)  NULL,
        RegularDiscountPercent  DECIMAL(5,2)  NULL,
        DiscountGroupId         BIGINT        NULL,
        Notes                   NVARCHAR(1000) NULL,
        IsCurrent               BIT           NOT NULL CONSTRAINT DF_ExecutiveCustomerProfile_IsCurrent DEFAULT (1),
        CreatedAt               DATETIME2(0)  NOT NULL CONSTRAINT DF_ExecutiveCustomerProfile_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedBy               INT           NULL,
        UpdatedAt               DATETIME2(0)  NULL,
        UpdatedBy               INT           NULL,
        EnrollmentBranchId      INT           NULL,
        RowVersion              ROWVERSION    NOT NULL,

        CONSTRAINT PK_ExecutiveCustomerProfile PRIMARY KEY CLUSTERED (ExecutiveCustomerId),
        CONSTRAINT CK_ExecutiveCustomerProfile_DiscountRange CHECK
        (
            (MonthlyDiscountPercent IS NULL OR (MonthlyDiscountPercent >= 0 AND MonthlyDiscountPercent <= 100))
            AND (RegularDiscountPercent IS NULL OR (RegularDiscountPercent >= 0 AND RegularDiscountPercent <= 100))
        ),
        CONSTRAINT CK_ExecutiveCustomerProfile_CardDates CHECK
        (
            (CardIssueDate IS NULL OR CardExpiryDate IS NULL OR CardExpiryDate >= CardIssueDate)
        ),
        CONSTRAINT CK_ExecutiveCustomerProfile_ExpiredHasDate CHECK
        (
            ExecutiveStatus <> 'Expired' OR CardExpiryDate IS NOT NULL
        ),
        CONSTRAINT FK_ExecutiveCustomerProfile_Customer FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Customer_Id),
        CONSTRAINT FK_ExecutiveCustomerProfile_Qr FOREIGN KEY (QrId) REFERENCES dbo.ExecutiveQrMaster (QrId),
        CONSTRAINT FK_ExecutiveCustomerProfile_DiscountGroup FOREIGN KEY (DiscountGroupId) REFERENCES dbo.ExecutiveDiscountGroup (DiscountGroupId),
        CONSTRAINT FK_ExecutiveCustomerProfile_EnrollmentBranch FOREIGN KEY (EnrollmentBranchId) REFERENCES dbo.Branch (Id)
    );
END;
GO

/* History-safe uniqueness: only CURRENT rows must be unique */
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_ExecutiveCustomerProfile_QrId' AND object_id = OBJECT_ID(N'dbo.ExecutiveCustomerProfile'))
    DROP INDEX UX_ExecutiveCustomerProfile_QrId ON dbo.ExecutiveCustomerProfile;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_ExecutiveCustomerProfile_QrId_Current' AND object_id = OBJECT_ID(N'dbo.ExecutiveCustomerProfile'))
    CREATE UNIQUE NONCLUSTERED INDEX UX_ExecutiveCustomerProfile_QrId_Current
        ON dbo.ExecutiveCustomerProfile (QrId) WHERE IsCurrent = 1;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ExecutiveCustomerProfile_CustomerId' AND object_id = OBJECT_ID(N'dbo.ExecutiveCustomerProfile'))
    CREATE NONCLUSTERED INDEX IX_ExecutiveCustomerProfile_CustomerId ON dbo.ExecutiveCustomerProfile (CustomerId)
        INCLUDE (ExecutiveStatus, IsCurrent, QrId, DiscountGroupId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_ExecutiveCustomerProfile_Customer_Current' AND object_id = OBJECT_ID(N'dbo.ExecutiveCustomerProfile'))
    CREATE UNIQUE NONCLUSTERED INDEX UX_ExecutiveCustomerProfile_Customer_Current ON dbo.ExecutiveCustomerProfile (CustomerId) WHERE IsCurrent = 1;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ExecutiveCustomerProfile_EnrollmentBranchId' AND object_id = OBJECT_ID(N'dbo.ExecutiveCustomerProfile'))
    CREATE NONCLUSTERED INDEX IX_ExecutiveCustomerProfile_EnrollmentBranchId ON dbo.ExecutiveCustomerProfile (EnrollmentBranchId)
        WHERE EnrollmentBranchId IS NOT NULL;
GO

/* Backfill enrollment branch from customer home branch (idempotent) */
IF COL_LENGTH(N'dbo.ExecutiveCustomerProfile', N'EnrollmentBranchId') IS NOT NULL
BEGIN
    UPDATE p
    SET p.EnrollmentBranchId = c.Branch_Id
    FROM dbo.ExecutiveCustomerProfile p
    INNER JOIN dbo.Customers c ON c.Customer_Id = p.CustomerId
    WHERE p.EnrollmentBranchId IS NULL
      AND c.Branch_Id IS NOT NULL;
END;
GO

