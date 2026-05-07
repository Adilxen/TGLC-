/* ================================================================================
   Executive Customer Module - Table: dbo.ExecutiveDiscountHistory
   ================================================================================ */

IF OBJECT_ID(N'dbo.ExecutiveDiscountHistory', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ExecutiveDiscountHistory
    (
        HistoryId           BIGINT           NOT NULL IDENTITY(1,1),
        OperationId         UNIQUEIDENTIFIER NOT NULL CONSTRAINT DF_ExecutiveDiscountHistory_OperationId DEFAULT (NEWID()),
        CustomerId          INT              NULL,
        DiscountGroupId     BIGINT           NULL,
        ChangeType          VARCHAR(20)      NOT NULL,
        OldMonthlyPercent   DECIMAL(5,2)     NULL,
        NewMonthlyPercent   DECIMAL(5,2)     NULL,
        OldRegularPercent   DECIMAL(5,2)     NULL,
        NewRegularPercent   DECIMAL(5,2)     NULL,
        ChangedAt           DATETIME2(0)     NOT NULL CONSTRAINT DF_ExecutiveDiscountHistory_ChangedAt DEFAULT (SYSUTCDATETIME()),
        ChangedBy           BIGINT           NULL,
        Remarks             NVARCHAR(500)    NULL,
        RowVersion          ROWVERSION       NOT NULL,

        CONSTRAINT PK_ExecutiveDiscountHistory PRIMARY KEY CLUSTERED (HistoryId),
        CONSTRAINT CK_ExecutiveDiscountHistory_ChangeType CHECK (ChangeType IN ('Individual','Group','MassUpdate')),
        CONSTRAINT CK_ExecutiveDiscountHistory_Ranges CHECK
        (
            (OldMonthlyPercent IS NULL OR (OldMonthlyPercent >= 0 AND OldMonthlyPercent <= 100))
            AND (NewMonthlyPercent IS NULL OR (NewMonthlyPercent >= 0 AND NewMonthlyPercent <= 100))
            AND (OldRegularPercent IS NULL OR (OldRegularPercent >= 0 AND OldRegularPercent <= 100))
            AND (NewRegularPercent IS NULL OR (NewRegularPercent >= 0 AND NewRegularPercent <= 100))
        ),
        CONSTRAINT CK_ExecutiveDiscountHistory_SomethingChanged CHECK
        (
            (OldMonthlyPercent IS NULL AND NewMonthlyPercent IS NOT NULL)
            OR (OldMonthlyPercent IS NOT NULL AND NewMonthlyPercent IS NULL)
            OR (OldMonthlyPercent <> NewMonthlyPercent)
            OR (OldRegularPercent IS NULL AND NewRegularPercent IS NOT NULL)
            OR (OldRegularPercent IS NOT NULL AND NewRegularPercent IS NULL)
            OR (OldRegularPercent <> NewRegularPercent)
        ),
        CONSTRAINT CK_ExecutiveDiscountHistory_Targets CHECK
        (
            (ChangeType = 'Individual' AND CustomerId IS NOT NULL)
            OR (ChangeType = 'Group' AND DiscountGroupId IS NOT NULL AND CustomerId IS NULL)
            OR (ChangeType = 'MassUpdate')
        ),
        CONSTRAINT FK_ExecutiveDiscountHistory_Customer FOREIGN KEY (CustomerId) REFERENCES dbo.Customers (Customer_Id),
        CONSTRAINT FK_ExecutiveDiscountHistory_DiscountGroup FOREIGN KEY (DiscountGroupId) REFERENCES dbo.ExecutiveDiscountGroup (DiscountGroupId)
    );
END;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ExecutiveDiscountHistory_ChangedAt' AND object_id = OBJECT_ID(N'dbo.ExecutiveDiscountHistory'))
    CREATE NONCLUSTERED INDEX IX_ExecutiveDiscountHistory_ChangedAt ON dbo.ExecutiveDiscountHistory (ChangedAt DESC)
        INCLUDE (ChangeType, CustomerId, DiscountGroupId, OperationId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ExecutiveDiscountHistory_Customer' AND object_id = OBJECT_ID(N'dbo.ExecutiveDiscountHistory'))
    CREATE NONCLUSTERED INDEX IX_ExecutiveDiscountHistory_Customer ON dbo.ExecutiveDiscountHistory (CustomerId, ChangedAt DESC)
        INCLUDE (OldMonthlyPercent, NewMonthlyPercent, OldRegularPercent, NewRegularPercent, ChangeType, OperationId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ExecutiveDiscountHistory_Group' AND object_id = OBJECT_ID(N'dbo.ExecutiveDiscountHistory'))
    CREATE NONCLUSTERED INDEX IX_ExecutiveDiscountHistory_Group ON dbo.ExecutiveDiscountHistory (DiscountGroupId, ChangedAt DESC)
        INCLUDE (OldMonthlyPercent, NewMonthlyPercent, OldRegularPercent, NewRegularPercent, ChangeType, OperationId);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ExecutiveDiscountHistory_Operation' AND object_id = OBJECT_ID(N'dbo.ExecutiveDiscountHistory'))
    CREATE NONCLUSTERED INDEX IX_ExecutiveDiscountHistory_Operation ON dbo.ExecutiveDiscountHistory (OperationId, HistoryId);
GO

