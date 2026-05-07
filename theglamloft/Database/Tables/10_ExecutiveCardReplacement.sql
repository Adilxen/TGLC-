/* ================================================================================
   Executive Customer Module - Table: dbo.ExecutiveCardReplacement
   ================================================================================ */

IF OBJECT_ID(N'dbo.ExecutiveCardReplacement', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ExecutiveCardReplacement
    (
        ReplacementId BIGINT        NOT NULL IDENTITY(1,1),
        OldQrId        BIGINT        NOT NULL,
        NewQrId        BIGINT        NOT NULL,
        CustomerId     INT           NOT NULL,
        Reason         NVARCHAR(200) NULL,
        ReplacedAt     DATETIME2(0)  NOT NULL CONSTRAINT DF_ExecutiveCardReplacement_ReplacedAt DEFAULT (SYSUTCDATETIME()),
        ReplacedBy     INT           NULL,
        Remarks        NVARCHAR(200) NULL,
        RowVersion     ROWVERSION    NOT NULL,

        CONSTRAINT PK_ExecutiveCardReplacement PRIMARY KEY CLUSTERED (ReplacementId),
        CONSTRAINT CK_ExecutiveCardReplacement_NotSame CHECK (OldQrId <> NewQrId),
        CONSTRAINT FK_ExecutiveCardReplacement_OldQr FOREIGN KEY (OldQrId) REFERENCES dbo.ExecutiveQrMaster (QrId),
        CONSTRAINT FK_ExecutiveCardReplacement_NewQr FOREIGN KEY (NewQrId) REFERENCES dbo.ExecutiveQrMaster (QrId),
        CONSTRAINT FK_ExecutiveCardReplacement_Customer FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Customer_Id)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ExecutiveCardReplacement_Customer_Desc' AND object_id = OBJECT_ID(N'dbo.ExecutiveCardReplacement'))
    CREATE NONCLUSTERED INDEX IX_ExecutiveCardReplacement_Customer_Desc ON dbo.ExecutiveCardReplacement (CustomerId, ReplacedAt DESC)
        INCLUDE (OldQrId, NewQrId, ReplacedBy);
GO

/* One replacement row per new QR (parity with executive module). */
IF OBJECT_ID(N'dbo.ExecutiveCardReplacement', N'U') IS NOT NULL
   AND NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_ExecutiveCardReplacement_NewQrId' AND object_id = OBJECT_ID(N'dbo.ExecutiveCardReplacement'))
    CREATE UNIQUE NONCLUSTERED INDEX UX_ExecutiveCardReplacement_NewQrId ON dbo.ExecutiveCardReplacement (NewQrId);
GO

