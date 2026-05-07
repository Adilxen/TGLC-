/* ================================================================================
   Executive Customer Module - Table: dbo.ExecutiveQrMaster
   ================================================================================ */

IF OBJECT_ID(N'dbo.ExecutiveQrMaster', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ExecutiveQrMaster
    (
        QrId               BIGINT         NOT NULL IDENTITY(1, 1),
        GeneratedBatchId   BIGINT         NOT NULL,
        QrCode             NVARCHAR(100)  NOT NULL,
        QrStatus           VARCHAR(20)    NOT NULL,
        GeneratedAt        DATETIME2(0)   NOT NULL CONSTRAINT DF_ExecutiveQrMaster_GeneratedAt DEFAULT (SYSUTCDATETIME()),
        GeneratedBy        BIGINT         NULL,
        AssignedCustomerId INT            NULL,
        AssignedAt         DATETIME2(0)   NULL,
        IsActive           BIT            NOT NULL CONSTRAINT DF_ExecutiveQrMaster_IsActive DEFAULT (1),

        CONSTRAINT PK_ExecutiveQrMaster PRIMARY KEY CLUSTERED (QrId),
        CONSTRAINT UQ_ExecutiveQrMaster_QrCode UNIQUE (QrCode),
        CONSTRAINT CK_ExecutiveQrMaster_Status CHECK (QrStatus IN (N'Unused', N'Assigned', N'Blocked', N'Lost', N'Expired')),
        CONSTRAINT CK_ExecutiveQrMaster_AssignedPair CHECK
        (
            (AssignedCustomerId IS NULL AND AssignedAt IS NULL)
            OR (AssignedCustomerId IS NOT NULL AND AssignedAt IS NOT NULL)
        ),
        CONSTRAINT CK_ExecutiveQrMaster_StatusAssignment CHECK
        (
            (QrStatus = N'Unused' AND AssignedCustomerId IS NULL AND AssignedAt IS NULL)
            OR (QrStatus = N'Assigned' AND AssignedCustomerId IS NOT NULL AND AssignedAt IS NOT NULL)
            OR (
                QrStatus IN (N'Blocked', N'Lost', N'Expired')
                AND (AssignedCustomerId IS NULL AND AssignedAt IS NULL)
            )
        ),
        CONSTRAINT FK_ExecutiveQrMaster_Batch FOREIGN KEY (GeneratedBatchId) REFERENCES dbo.ExecutiveQrGenerationBatch (BatchId),
        CONSTRAINT FK_ExecutiveQrMaster_Customer FOREIGN KEY (AssignedCustomerId) REFERENCES dbo.Customers (Customer_Id)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ExecutiveQrMaster_Status' AND object_id = OBJECT_ID(N'dbo.ExecutiveQrMaster'))
    CREATE NONCLUSTERED INDEX IX_ExecutiveQrMaster_Status ON dbo.ExecutiveQrMaster (QrStatus) INCLUDE (QrCode, GeneratedBatchId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ExecutiveQrMaster_AssignedCustomer' AND object_id = OBJECT_ID(N'dbo.ExecutiveQrMaster'))
    CREATE NONCLUSTERED INDEX IX_ExecutiveQrMaster_AssignedCustomer ON dbo.ExecutiveQrMaster (AssignedCustomerId) WHERE AssignedCustomerId IS NOT NULL;
GO

/* Defaults: enforce UTC default where present */
IF EXISTS (SELECT 1 FROM sys.default_constraints WHERE name = N'DF_ExecutiveQrMaster_GeneratedAt' AND parent_object_id = OBJECT_ID(N'dbo.ExecutiveQrMaster'))
BEGIN
    ALTER TABLE dbo.ExecutiveQrMaster DROP CONSTRAINT DF_ExecutiveQrMaster_GeneratedAt;
    ALTER TABLE dbo.ExecutiveQrMaster ADD CONSTRAINT DF_ExecutiveQrMaster_GeneratedAt DEFAULT (SYSUTCDATETIME()) FOR GeneratedAt;
END;
GO

