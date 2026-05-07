/*
    TGL-0187 - Customer Feedback Module
    - New table + indexes
    - Stored procedures (no sp_ prefix)
    - PK timezone standard:
      SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time'
*/

IF OBJECT_ID('dbo.CustomerFeedback', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CustomerFeedback
    (
        CustomerFeedback_Id      INT IDENTITY(1,1) NOT NULL
        CONSTRAINT PK_CustomerFeedback PRIMARY KEY,
        Service_Master_Id        INT NOT NULL,
        Service_No               VARCHAR(6) NOT NULL,
        Sale_Date                DATETIME NULL,
        Branch_Id                INT NOT NULL,
        Customer_Id              INT NULL,
        Customer_Name            VARCHAR(50) NULL,
        Customer_Phone_No        NVARCHAR(50) NULL,
        Feedback_Text            NVARCHAR(1000) NULL,
        Collected_By_UserId      INT NULL,
        Collected_By_UserName    NVARCHAR(50) NULL,
        IsFeedbackReceived       BIT NOT NULL CONSTRAINT DF_CustomerFeedback_IsFeedbackReceived DEFAULT (0),
        Feedback_Submit_Date     DATETIMEOFFSET(7) NULL,
        Active                   BIT NOT NULL CONSTRAINT DF_CustomerFeedback_Active DEFAULT (1),
        Insert_User              INT NOT NULL,
        Insert_Date              DATETIMEOFFSET(7) NOT NULL,
        Update_User              INT NULL,
        Update_Date              DATETIMEOFFSET(7) NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'UX_CustomerFeedback_ServiceMaster'
      AND object_id = OBJECT_ID('dbo.CustomerFeedback')
)
BEGIN
    CREATE UNIQUE INDEX UX_CustomerFeedback_ServiceMaster
        ON dbo.CustomerFeedback(Service_Master_Id);
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_CustomerFeedback_Pending'
      AND object_id = OBJECT_ID('dbo.CustomerFeedback')
)
BEGIN
    CREATE INDEX IX_CustomerFeedback_Pending
        ON dbo.CustomerFeedback(IsFeedbackReceived, Branch_Id, Sale_Date);
END;
GO

IF NOT EXISTS (
    SELECT 1
    FROM sys.indexes
    WHERE name = 'IX_CustomerFeedback_Report'
      AND object_id = OBJECT_ID('dbo.CustomerFeedback')
)
BEGIN
    CREATE INDEX IX_CustomerFeedback_Report
        ON dbo.CustomerFeedback(Feedback_Submit_Date, Branch_Id, Collected_By_UserId);
END;
GO

CREATE OR ALTER PROCEDURE dbo.SyncCustomerFeedbackQueue
(
    @LoginUserId INT,
    @BranchId INT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @HardcodedStartDate DATE = '2026-01-01'; -- placeholder
    DECLARE @NowPKT DATETIMEOFFSET(7) = (SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time');
    DECLARE @TodayPKT DATE = CAST((SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time') AS DATE);

    INSERT INTO dbo.CustomerFeedback
    (
        Service_Master_Id,
        Service_No,
        Sale_Date,
        Branch_Id,
        Customer_Id,
        Customer_Name,
        Customer_Phone_No,
        IsFeedbackReceived,
        Active,
        Insert_User,
        Insert_Date
    )
    SELECT
        M.Service_Id,
        M.Service_No,
        M.Sale_Date,
        M.Branch,
        M.Customer_Id,
        C.Customer_Name,
        C.Mobile_No,
        0,
        1,
        @LoginUserId,
        @NowPKT
    FROM dbo.ServiceSale_Master M
    LEFT JOIN dbo.Customers C
        ON C.Customer_Id = M.Customer_Id
    WHERE M.Active = 1
      AND CAST(M.Sale_Date AS DATE) < @TodayPKT
      AND CAST(M.Sale_Date AS DATE) >= @HardcodedStartDate
      AND (@BranchId IS NULL OR M.Branch = @BranchId)
      AND NOT EXISTS
      (
          SELECT 1
          FROM dbo.CustomerFeedback CF
          WHERE CF.Service_Master_Id = M.Service_Id
      );
END;
GO

CREATE OR ALTER PROCEDURE dbo.GetPendingCustomerFeedbackGrid
(
    @BranchId INT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH RankedPending AS
    (
        SELECT
            CF.CustomerFeedback_Id,
            CF.Sale_Date,
            CF.Customer_Name,
            CF.Customer_Phone_No,
            CF.Service_No,
            CF.Service_Master_Id,
            ROW_NUMBER() OVER
            (
                PARTITION BY
                    CF.Branch_Id,
                    CASE
                        WHEN CF.Customer_Id IS NOT NULL AND CF.Customer_Id > 0
                            THEN CAST(CF.Customer_Id AS NVARCHAR(50))
                        WHEN ISNULL(LTRIM(RTRIM(CF.Customer_Phone_No)), '') <> ''
                            THEN 'P:' + LTRIM(RTRIM(CF.Customer_Phone_No))
                        ELSE 'N:' + LTRIM(RTRIM(ISNULL(CF.Customer_Name, '')))
                    END
                ORDER BY CF.Sale_Date DESC, CF.CustomerFeedback_Id DESC
            ) AS RN
        FROM dbo.CustomerFeedback CF
        WHERE CF.Active = 1
          AND CF.IsFeedbackReceived = 0
          AND (@BranchId IS NULL OR CF.Branch_Id = @BranchId)
    )
    SELECT
        RP.CustomerFeedback_Id,
        CAST(RP.Sale_Date AS DATE) AS [Date],
        ISNULL(RP.Customer_Name, '') AS Customer_Name,
        ISNULL(RP.Customer_Phone_No, '') AS Customer_Phone_No,
        RP.Service_No AS Sale_No,
        STUFF(
            (
                SELECT ', ' + S.Service_Name
                FROM dbo.ServiceSale_Detail D
                INNER JOIN dbo.Services S
                    ON S.Service_Id = D.Service_Id
                WHERE D.Service_Master_Id = RP.Service_Master_Id
                  AND D.Active = 1
                  AND S.Active = 1
                FOR XML PATH(''), TYPE
            ).value('.', 'NVARCHAR(MAX)'),
            1,
            2,
            ''
        ) AS Services
    FROM RankedPending RP
    WHERE RP.RN = 1
    ORDER BY RP.Sale_Date DESC, RP.CustomerFeedback_Id DESC;
END;
GO

CREATE OR ALTER PROCEDURE dbo.GetFeedbackReceptionists
(
    @BranchId INT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @ReceptionistRoleId INT = 1012; -- placeholder

    SELECT DISTINCT
        U.User_Id,
        U.User_Name
    FROM dbo.Users U
    INNER JOIN dbo.UserRoles UR
        ON UR.User_Id = U.User_Id
    WHERE U.Active = 1
      AND UR.Active = 1
      AND UR.Role_Id = @ReceptionistRoleId
      AND (@BranchId IS NULL OR U.Branch_Id = @BranchId)
    ORDER BY U.User_Name;
END;
GO

CREATE OR ALTER PROCEDURE dbo.SubmitCustomerFeedback
(
    @CustomerFeedbackId INT,
    @FeedbackText NVARCHAR(1000),
    @CollectedByUserId INT,
    @LoginUserId INT
)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @NowPKT DATETIMEOFFSET(7) = (SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time');

    IF ISNULL(LTRIM(RTRIM(@FeedbackText)), '') = ''
    BEGIN
        RAISERROR('Feedback required.', 16, 1);
        RETURN;
    END;

    UPDATE CF
    SET
        CF.Feedback_Text = @FeedbackText,
        CF.Collected_By_UserId = @CollectedByUserId,
        CF.Collected_By_UserName = U.User_Name,
        CF.IsFeedbackReceived = 1,
        CF.Feedback_Submit_Date = @NowPKT,
        CF.Update_User = @LoginUserId,
        CF.Update_Date = @NowPKT
    FROM dbo.CustomerFeedback CF
    INNER JOIN dbo.Users U
        ON U.User_Id = @CollectedByUserId
    WHERE CF.CustomerFeedback_Id = @CustomerFeedbackId
      AND CF.Active = 1
      AND CF.IsFeedbackReceived = 0;

    IF @@ROWCOUNT = 0
    BEGIN
        RAISERROR('Record not found or already submitted.', 16, 1);
    END;
END;
GO

CREATE OR ALTER PROCEDURE dbo.GetCustomerFeedbackSummary
(
    @ReportDate DATE,
    @BranchId INT = NULL
)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        COUNT(1) AS FeedbackCount,
        ISNULL(CF.Collected_By_UserName, 'N/A') AS FeedbackReceivedBy
    FROM dbo.CustomerFeedback CF
    WHERE CF.Active = 1
      AND CF.IsFeedbackReceived = 1
      AND CAST(CF.Feedback_Submit_Date AS DATE) = @ReportDate
      AND (@BranchId IS NULL OR CF.Branch_Id = @BranchId)
    GROUP BY CF.Collected_By_UserName
    ORDER BY FeedbackReceivedBy;
END;
GO

CREATE OR ALTER PROCEDURE dbo.GetCustomerFeedbackWhatsAppRecipients
AS
BEGIN
    SET NOCOUNT ON;

    SELECT PhoneNo
    FROM (VALUES
        ('+923202078195'),
        ('+923141010950')
    ) V(PhoneNo);
END;
GO

CREATE OR ALTER PROCEDURE dbo.GetCustomerFeedbackFailureEmailRecipients
AS
BEGIN
    SET NOCOUNT ON;

    /*
        Dedicated recipient list for feedback-summary WhatsApp failure alerts.
        Replace placeholders with actual emails or switch to table-backed retrieval.
    */
    SELECT Email
    FROM (VALUES
        ('Adil.xenasys@gmail.com'),
        ('subhan.xenasys@gmail.com')
    ) V(Email)
    WHERE Email IS NOT NULL
      AND LTRIM(RTRIM(Email)) <> '';
END;
GO


INSERT INTO WebForms(Form_Id,Form_Name,Active,Insert_User,Insert_Date)
VALUES('CustomerFeedbackQueueLink', 'Customer Feedback Queue',1,1,GETDATE())

INSERT INTO WebForms(Form_Id,Form_Name,Active,Insert_User,Insert_Date)
VALUES('CustomerFeedbackSummaryLink', 'Customer Feedback Summary',1,1,GETDATE())
SELECT * FROM WebForms