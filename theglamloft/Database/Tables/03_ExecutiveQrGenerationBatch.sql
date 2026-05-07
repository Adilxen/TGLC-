/* ================================================================================
   Executive Customer Module - Table: dbo.ExecutiveQrGenerationBatch
   ================================================================================ */

IF OBJECT_ID(N'dbo.ExecutiveQrGenerationBatch', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ExecutiveQrGenerationBatch
    (
        BatchId       BIGINT        NOT NULL IDENTITY(1, 1),
        BatchNo       NVARCHAR(50)  NOT NULL,
        Quantity      INT           NOT NULL,
        GeneratedAt   DATETIME2(0)  NOT NULL CONSTRAINT DF_ExecutiveQrGenerationBatch_GeneratedAt DEFAULT (SYSUTCDATETIME()),
        GeneratedBy   BIGINT        NULL,

        CONSTRAINT PK_ExecutiveQrGenerationBatch PRIMARY KEY CLUSTERED (BatchId),
        CONSTRAINT UQ_ExecutiveQrGenerationBatch_BatchNo UNIQUE (BatchNo),
        CONSTRAINT CK_ExecutiveQrGenerationBatch_Quantity CHECK (Quantity > 0)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ExecutiveQrGenerationBatch_GeneratedAt' AND object_id = OBJECT_ID(N'dbo.ExecutiveQrGenerationBatch'))
    CREATE NONCLUSTERED INDEX IX_ExecutiveQrGenerationBatch_GeneratedAt ON dbo.ExecutiveQrGenerationBatch (GeneratedAt DESC);
GO

/* Branch scope */
IF COL_LENGTH(N'dbo.ExecutiveQrGenerationBatch', N'BranchId') IS NULL
BEGIN
    ALTER TABLE dbo.ExecutiveQrGenerationBatch ADD BranchId INT NULL;
END;
GO

IF OBJECT_ID(N'dbo.Branch', N'U') IS NOT NULL
   AND COL_LENGTH(N'dbo.ExecutiveQrGenerationBatch', N'BranchId') IS NOT NULL
   AND NOT EXISTS (
       SELECT 1 FROM sys.foreign_keys
       WHERE name = N'FK_ExecutiveQrGenerationBatch_Branch'
         AND parent_object_id = OBJECT_ID(N'dbo.ExecutiveQrGenerationBatch')
   )
BEGIN
    ALTER TABLE dbo.ExecutiveQrGenerationBatch
        ADD CONSTRAINT FK_ExecutiveQrGenerationBatch_Branch FOREIGN KEY (BranchId) REFERENCES dbo.Branch (Id);
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ExecutiveQrGenerationBatch_BranchId' AND object_id = OBJECT_ID(N'dbo.ExecutiveQrGenerationBatch'))
    CREATE NONCLUSTERED INDEX IX_ExecutiveQrGenerationBatch_BranchId ON dbo.ExecutiveQrGenerationBatch (BranchId)
        WHERE BranchId IS NOT NULL;
GO

/* Defaults: enforce UTC default where present */
IF EXISTS (SELECT 1 FROM sys.default_constraints WHERE name = N'DF_ExecutiveQrGenerationBatch_GeneratedAt' AND parent_object_id = OBJECT_ID(N'dbo.ExecutiveQrGenerationBatch'))
BEGIN
    ALTER TABLE dbo.ExecutiveQrGenerationBatch DROP CONSTRAINT DF_ExecutiveQrGenerationBatch_GeneratedAt;
    ALTER TABLE dbo.ExecutiveQrGenerationBatch ADD CONSTRAINT DF_ExecutiveQrGenerationBatch_GeneratedAt DEFAULT (SYSUTCDATETIME()) FOR GeneratedAt;
END;
GO

