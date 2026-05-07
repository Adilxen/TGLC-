/* ================================================================================
   Executive Customer Module - Table: dbo.CustomerCategory
   ================================================================================ */

IF OBJECT_ID(N'dbo.CustomerCategory', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CustomerCategory
    (
        CustomerCategoryId INT           NOT NULL IDENTITY(1,1),
        CategoryName       VARCHAR(50)   NOT NULL,
        IsActive           BIT           NOT NULL CONSTRAINT DF_CustomerCategory_IsActive DEFAULT (1),
        CreatedAt          DATETIME2(0)  NOT NULL CONSTRAINT DF_CustomerCategory_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CreatedBy          INT           NULL,
        RowVersion         ROWVERSION    NOT NULL,

        CONSTRAINT PK_CustomerCategory PRIMARY KEY CLUSTERED (CustomerCategoryId),
        CONSTRAINT UQ_CustomerCategory_CategoryName UNIQUE (CategoryName)
    );
END;
GO

/* Seed values (idempotent) */
IF NOT EXISTS (SELECT 1 FROM dbo.CustomerCategory WHERE CategoryName = 'Regular')
    INSERT INTO dbo.CustomerCategory (CategoryName) VALUES ('Regular');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.CustomerCategory WHERE CategoryName = 'Executive')
    INSERT INTO dbo.CustomerCategory (CategoryName) VALUES ('Executive');
GO

