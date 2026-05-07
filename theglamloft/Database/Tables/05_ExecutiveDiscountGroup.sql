/* ================================================================================
   Executive Customer Module - Table: dbo.ExecutiveDiscountGroup
   ================================================================================ */

IF OBJECT_ID(N'dbo.ExecutiveDiscountGroup', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ExecutiveDiscountGroup
    (
        DiscountGroupId        BIGINT        NOT NULL IDENTITY(1, 1),
        BranchId               INT           NOT NULL,
        GroupName              VARCHAR(100)  NOT NULL,
        MonthlyDiscountPercent DECIMAL(5,2)  NOT NULL,
        RegularDiscountPercent DECIMAL(5,2)  NOT NULL,
        Notes                  NVARCHAR(500) NULL,
        IsActive               BIT           NOT NULL CONSTRAINT DF_ExecutiveDiscountGroup_IsActive DEFAULT (1),
        CreatedAt              DATETIME2(0)  NOT NULL CONSTRAINT DF_ExecutiveDiscountGroup_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedBy              INT           NULL,
        UpdatedAt              DATETIME2(0)  NULL,
        UpdatedBy              INT           NULL,
        RowVersion             ROWVERSION    NOT NULL,

        CONSTRAINT PK_ExecutiveDiscountGroup PRIMARY KEY CLUSTERED (DiscountGroupId),
        CONSTRAINT UQ_ExecutiveDiscountGroup_Branch_GroupName UNIQUE (BranchId, GroupName),
        CONSTRAINT CK_ExecutiveDiscountGroup_MonthlyRange CHECK (MonthlyDiscountPercent >= 0 AND MonthlyDiscountPercent <= 100),
        CONSTRAINT CK_ExecutiveDiscountGroup_RegularRange CHECK (RegularDiscountPercent >= 0 AND RegularDiscountPercent <= 100),
        CONSTRAINT FK_ExecutiveDiscountGroup_Branch FOREIGN KEY (BranchId) REFERENCES dbo.Branch (Id)
    );
END;
GO

/* Indexes */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_ExecutiveDiscountGroup_IsActive' AND object_id = OBJECT_ID(N'dbo.ExecutiveDiscountGroup'))
    CREATE NONCLUSTERED INDEX IX_ExecutiveDiscountGroup_IsActive ON dbo.ExecutiveDiscountGroup (BranchId, IsActive) INCLUDE (GroupName, MonthlyDiscountPercent, RegularDiscountPercent);
GO

