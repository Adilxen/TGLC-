/* ================================================================================
   Executive Customer Module - ALTER TABLE: dbo.Customers (CustomerCategoryId)
   ================================================================================ */

/* Add column */
IF COL_LENGTH(N'dbo.Customers', N'CustomerCategoryId') IS NULL
BEGIN
    ALTER TABLE dbo.Customers
        ADD CustomerCategoryId INT NULL;
END;
GO

/* Add default constraint (Regular) */
IF NOT EXISTS
(
    SELECT 1
    FROM sys.default_constraints dc
    INNER JOIN sys.columns c ON c.default_object_id = dc.object_id
    INNER JOIN sys.tables t ON t.object_id = c.object_id
    INNER JOIN sys.schemas s ON s.schema_id = t.schema_id
    WHERE s.name = N'dbo' AND t.name = N'Customers' AND c.name = N'CustomerCategoryId'
)
BEGIN
    DECLARE @RegularId INT = (SELECT TOP (1) CustomerCategoryId FROM dbo.CustomerCategory WHERE CategoryName = 'Regular');
    IF @RegularId IS NOT NULL
    BEGIN
        DECLARE @sql NVARCHAR(MAX);
        SET @sql = N'ALTER TABLE dbo.Customers ADD CONSTRAINT DF_Customers_CustomerCategoryId DEFAULT (' + CONVERT(NVARCHAR(20), @RegularId) + N') FOR CustomerCategoryId;';
        EXEC(@sql);
    END
END;
GO

/* Backfill NULLs */
DECLARE @RegularId2 INT = (SELECT TOP (1) CustomerCategoryId FROM dbo.CustomerCategory WHERE CategoryName = 'Regular');
IF @RegularId2 IS NOT NULL
BEGIN
    UPDATE dbo.Customers SET CustomerCategoryId = @RegularId2 WHERE CustomerCategoryId IS NULL;
END;
GO

/* FK */
IF NOT EXISTS
(
    SELECT 1 FROM sys.foreign_keys
    WHERE name = N'FK_Customers_CustomerCategory' AND parent_object_id = OBJECT_ID(N'dbo.Customers')
)
BEGIN
    ALTER TABLE dbo.Customers
        ADD CONSTRAINT FK_Customers_CustomerCategory FOREIGN KEY (CustomerCategoryId)
            REFERENCES dbo.CustomerCategory (CustomerCategoryId);
END;
GO

/* Index */
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Customers_CustomerCategoryId' AND object_id = OBJECT_ID(N'dbo.Customers'))
    CREATE NONCLUSTERED INDEX IX_Customers_CustomerCategoryId ON dbo.Customers (CustomerCategoryId);
GO

/* Optional hardening */
IF EXISTS (SELECT 1 FROM dbo.Customers WHERE CustomerCategoryId IS NULL)
BEGIN
    PRINT 'CustomerCategoryId still has NULLs; skipping NOT NULL hardening.';
END
ELSE
BEGIN
    IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.Customers') AND name = N'CustomerCategoryId' AND is_nullable = 1)
    BEGIN
        IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Customers_CustomerCategoryId' AND object_id = OBJECT_ID(N'dbo.Customers'))
            DROP INDEX IX_Customers_CustomerCategoryId ON dbo.Customers;

        ALTER TABLE dbo.Customers ALTER COLUMN CustomerCategoryId INT NOT NULL;

        IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Customers_CustomerCategoryId' AND object_id = OBJECT_ID(N'dbo.Customers'))
            CREATE NONCLUSTERED INDEX IX_Customers_CustomerCategoryId ON dbo.Customers (CustomerCategoryId);
    END
END;
GO

