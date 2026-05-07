/* ================================================================================
   Executive Customer Module - Table: dbo.ExecutiveQrStatusLog
   ================================================================================ */

IF OBJECT_ID(N'dbo.ExecutiveQrStatusLog', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ExecutiveQrStatusLog
    (
        LogId      BIGINT        NOT NULL IDENTITY(1,1),
        QrId       BIGINT        NOT NULL,
        OldStatus  VARCHAR(20)   NOT NULL,
        NewStatus  VARCHAR(20)   NOT NULL,
        ChangedAt  DATETIME2(0)  NOT NULL CONSTRAINT DF_ExecutiveQrStatusLog_ChangedAt DEFAULT (SYSUTCDATETIME()),
        ChangedBy  INT           NULL,
        CustomerId INT           NULL,
        Remarks    NVARCHAR(200) NULL,
        RowVersion ROWVERSION    NOT NULL,

        CONSTRAINT PK_ExecutiveQrStatusLog PRIMARY KEY CLUSTERED (LogId),
        CONSTRAINT CK_ExecutiveQrStatusLog_Status CHECK (OldStatus IN ('Unused','Assigned','Blocked','Lost','Expired') AND NewStatus IN ('Unused','Assigned','Blocked','Lost','Expired')),
        CONSTRAINT FK_ExecutiveQrStatusLog_Qr FOREIGN KEY (QrId) REFERENCES dbo.ExecutiveQrMaster (QrId),
        CONSTRAINT FK_ExecutiveQrStatusLog_Customer FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Customer_Id)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ExecutiveQrStatusLog_QrId_ChangedAt' AND object_id = OBJECT_ID(N'dbo.ExecutiveQrStatusLog'))
    CREATE NONCLUSTERED INDEX IX_ExecutiveQrStatusLog_QrId_ChangedAt ON dbo.ExecutiveQrStatusLog (QrId, ChangedAt DESC)
        INCLUDE (OldStatus, NewStatus, CustomerId, ChangedBy);
GO

