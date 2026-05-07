/*
Call Logs Dashboard - Database Implementation Script
*/

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

IF OBJECT_ID('dbo.CallMasterNumber', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CallMasterNumber
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        MasterNumber VARCHAR(30) NOT NULL,
        Active BIT NOT NULL CONSTRAINT DF_CallMasterNumber_Active DEFAULT(1),
        Insert_User INT NOT NULL CONSTRAINT DF_CallMasterNumber_InsertUser DEFAULT(1),
        Insert_Date DATETIME NOT NULL CONSTRAINT DF_CallMasterNumber_InsertDate DEFAULT(GETDATE()),
        Update_User INT NULL,
        Update_Date DATETIME NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.CallMasterNumber') AND name = 'UX_CallMasterNumber_MasterNumber')
BEGIN
    CREATE UNIQUE INDEX UX_CallMasterNumber_MasterNumber ON dbo.CallMasterNumber(MasterNumber);
END
GO

IF OBJECT_ID('dbo.CallExtensionMap', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CallExtensionMap
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        ExtensionNo VARCHAR(30) NOT NULL,
        PersonName NVARCHAR(100) NOT NULL,
        MasterNumberId INT NULL,
        Active BIT NOT NULL CONSTRAINT DF_CallExtensionMap_Active DEFAULT(1),
        Insert_User INT NOT NULL CONSTRAINT DF_CallExtensionMap_InsertUser DEFAULT(1),
        Insert_Date DATETIME NOT NULL CONSTRAINT DF_CallExtensionMap_InsertDate DEFAULT(GETDATE()),
        Update_User INT NULL,
        Update_Date DATETIME NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_CallExtensionMap_CallMasterNumber')
BEGIN
    ALTER TABLE dbo.CallExtensionMap
    ADD CONSTRAINT FK_CallExtensionMap_CallMasterNumber
        FOREIGN KEY (MasterNumberId) REFERENCES dbo.CallMasterNumber(Id);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.CallExtensionMap') AND name = 'UX_CallExtensionMap_ExtensionNo')
BEGIN
    CREATE UNIQUE INDEX UX_CallExtensionMap_ExtensionNo ON dbo.CallExtensionMap(ExtensionNo);
END
GO

IF OBJECT_ID('dbo.CallStakeholder', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CallStakeholder
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        PersonName NVARCHAR(100) NOT NULL,
        PhoneNumber VARCHAR(30) NOT NULL,
        Active BIT NOT NULL CONSTRAINT DF_CallStakeholder_Active DEFAULT(1),
        Insert_User INT NOT NULL CONSTRAINT DF_CallStakeholder_InsertUser DEFAULT(1),
        Insert_Date DATETIME NOT NULL CONSTRAINT DF_CallStakeholder_InsertDate DEFAULT(GETDATE()),
        Update_User INT NULL,
        Update_Date DATETIME NULL
    );
END
GO

IF OBJECT_ID('dbo.CallHeaderAlias', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CallHeaderAlias
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Direction VARCHAR(20) NOT NULL, -- Incoming / Outgoing / Both
        LogicalField VARCHAR(50) NOT NULL,
        AliasName VARCHAR(100) NOT NULL,
        IsRequired BIT NOT NULL CONSTRAINT DF_CallHeaderAlias_IsRequired DEFAULT(0),
        Active BIT NOT NULL CONSTRAINT DF_CallHeaderAlias_Active DEFAULT(1)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.CallHeaderAlias') AND name = 'UX_CallHeaderAlias_UniqueAlias')
BEGIN
    CREATE UNIQUE INDEX UX_CallHeaderAlias_UniqueAlias
        ON dbo.CallHeaderAlias(Direction, LogicalField, AliasName);
END
GO

IF OBJECT_ID('dbo.CallStatusMapping', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CallStatusMapping
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Direction VARCHAR(20) NOT NULL, -- Incoming / Outgoing
        RawStatus VARCHAR(100) NOT NULL,
        NormalizedStatus VARCHAR(50) NOT NULL,
        Active BIT NOT NULL CONSTRAINT DF_CallStatusMapping_Active DEFAULT(1)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.CallStatusMapping') AND name = 'UX_CallStatusMapping_Unique')
BEGIN
    CREATE UNIQUE INDEX UX_CallStatusMapping_Unique
        ON dbo.CallStatusMapping(Direction, RawStatus);
END
GO

IF OBJECT_ID('dbo.CallUploadBatch', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CallUploadBatch
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Direction VARCHAR(20) NOT NULL,
        FileName NVARCHAR(260) NOT NULL,
        TotalRows INT NOT NULL CONSTRAINT DF_CallUploadBatch_TotalRows DEFAULT(0),
        AcceptedRows INT NOT NULL CONSTRAINT DF_CallUploadBatch_AcceptedRows DEFAULT(0),
        RejectedRows INT NOT NULL CONSTRAINT DF_CallUploadBatch_RejectedRows DEFAULT(0),
        Insert_User INT NOT NULL CONSTRAINT DF_CallUploadBatch_InsertUser DEFAULT(1),
        Insert_Date DATETIME NOT NULL CONSTRAINT DF_CallUploadBatch_InsertDate DEFAULT(GETDATE()),
        Completed_Date DATETIME NULL
    );
END
GO

IF OBJECT_ID('dbo.CallLogFact', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CallLogFact
    (
        Id BIGINT IDENTITY(1,1) PRIMARY KEY,
        UploadBatchId INT NULL,
        Direction VARCHAR(20) NOT NULL,
        EventTimeUtc DATETIME2(0) NOT NULL,
        EventTimeLocal DATETIME2(0) NOT NULL,
        CallerNumber VARCHAR(60) NOT NULL,
        CustomerNumber VARCHAR(60) NULL,
        CustomerName NVARCHAR(150) NULL,
        MasterNumber VARCHAR(60) NULL,
        ExtensionNo VARCHAR(60) NULL,
        ResponsiblePerson NVARCHAR(100) NULL,
        PrefixValue VARCHAR(80) NULL,
        RawStatus VARCHAR(100) NOT NULL,
        NormalizedStatus VARCHAR(50) NOT NULL,
        AgentDurationSec INT NOT NULL CONSTRAINT DF_CallLogFact_AgentDurationSec DEFAULT(0),
        TotalDurationSec INT NOT NULL CONSTRAINT DF_CallLogFact_TotalDurationSec DEFAULT(0),
        TalkDurationSec INT NOT NULL CONSTRAINT DF_CallLogFact_TalkDurationSec DEFAULT(0),
        RecordingUrl NVARCHAR(500) NULL,
        IsUnmappedExtension BIT NOT NULL CONSTRAINT DF_CallLogFact_IsUnmappedExtension DEFAULT(0),
        IsUnknownMaster BIT NOT NULL CONSTRAINT DF_CallLogFact_IsUnknownMaster DEFAULT(0),
        DedupeHash VARCHAR(64) NOT NULL,
        Insert_Date DATETIME NOT NULL CONSTRAINT DF_CallLogFact_InsertDate DEFAULT(GETDATE())
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.CallLogFact') AND name = 'UX_CallLogFact_DedupeHash')
BEGIN
    CREATE UNIQUE INDEX UX_CallLogFact_DedupeHash ON dbo.CallLogFact(DedupeHash);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('dbo.CallLogFact') AND name = 'IX_CallLogFact_Analytics')
BEGIN
    CREATE INDEX IX_CallLogFact_Analytics
        ON dbo.CallLogFact(EventTimeLocal, Direction, NormalizedStatus, ExtensionNo, MasterNumber);
END
GO

IF OBJECT_ID('dbo.CallLogReject', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CallLogReject
    (
        Id BIGINT IDENTITY(1,1) PRIMARY KEY,
        UploadBatchId INT NOT NULL,
        Direction VARCHAR(20) NOT NULL,
        RowNumber INT NULL,
        RawData NVARCHAR(MAX) NULL,
        RejectReason NVARCHAR(500) NOT NULL,
        Insert_Date DATETIME NOT NULL CONSTRAINT DF_CallLogReject_InsertDate DEFAULT(GETDATE())
    );
END
GO

IF OBJECT_ID('dbo.CallDailySummary', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CallDailySummary
    (
        SummaryDate DATE NOT NULL PRIMARY KEY,
        IncomingTotal INT NOT NULL,
        IncomingAnswered INT NOT NULL,
        IncomingMissed INT NOT NULL,
        IncomingBusy INT NOT NULL,
        IncomingCancelled INT NOT NULL,
        OutgoingTotal INT NOT NULL,
        OutgoingConnected INT NOT NULL,
        OutgoingAgentHangup INT NOT NULL,
        OutgoingUserBusy INT NOT NULL,
        OutgoingUserNotAttended INT NOT NULL,
        TotalTalkDurationSec BIGINT NOT NULL,
        TotalDurationSec BIGINT NOT NULL,
        GeneratedAt DATETIME NOT NULL CONSTRAINT DF_CallDailySummary_GeneratedAt DEFAULT(GETDATE())
    );
END
GO

IF OBJECT_ID('dbo.sp_CallMaster_Upsert', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_CallMaster_Upsert;
GO

IF OBJECT_ID('dbo.getCallMasterNumber', 'P') IS NOT NULL DROP PROCEDURE dbo.getCallMasterNumber;
GO
CREATE PROCEDURE dbo.getCallMasterNumber
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, MasterNumber, Active
    FROM dbo.CallMasterNumber
    WHERE Active = 1
    ORDER BY MasterNumber;
END
GO

IF OBJECT_ID('dbo.CreateCallMasterNumber', 'P') IS NOT NULL DROP PROCEDURE dbo.CreateCallMasterNumber;
GO
CREATE PROCEDURE dbo.CreateCallMasterNumber
    @MasterNumber VARCHAR(30),
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    SET @MasterNumber = LTRIM(RTRIM(@MasterNumber));

    IF EXISTS
    (
        SELECT 1
        FROM dbo.CallExtensionMap
        WHERE ExtensionNo = @MasterNumber
          AND Active = 1
    )
    BEGIN
        THROW 50021, 'Master number cannot be same as an active extension number.', 1;
    END

    IF EXISTS
    (
        SELECT 1
        FROM dbo.CallMasterNumber
        WHERE MasterNumber = @MasterNumber
          AND Active = 1
    )
    BEGIN
        -- Already active, nothing to change.
        RETURN;
    END

    IF EXISTS
    (
        SELECT 1
        FROM dbo.CallMasterNumber
        WHERE MasterNumber = @MasterNumber
          AND Active = 0
    )
    BEGIN
        UPDATE dbo.CallMasterNumber
        SET Active = 1,
            Update_User = @UserId,
            Update_Date = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time' AS DATETIME)
        WHERE MasterNumber = @MasterNumber;

        RETURN;
    END

    INSERT INTO dbo.CallMasterNumber (MasterNumber, Active, Insert_User)
    VALUES (@MasterNumber, 1, @UserId);
END
GO

IF OBJECT_ID('dbo.updateCallMasterNumber', 'P') IS NOT NULL DROP PROCEDURE dbo.updateCallMasterNumber;
GO
CREATE PROCEDURE dbo.updateCallMasterNumber
    @Id INT,
    @MasterNumber VARCHAR(30),
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    SET @MasterNumber = LTRIM(RTRIM(@MasterNumber));

    IF EXISTS
    (
        SELECT 1
        FROM dbo.CallExtensionMap
        WHERE ExtensionNo = @MasterNumber
          AND Active = 1
    )
    BEGIN
        THROW 50022, 'Master number cannot be same as an active extension number.', 1;
    END

    IF EXISTS
    (
        SELECT 1
        FROM dbo.CallMasterNumber
        WHERE MasterNumber = @MasterNumber
          AND Id <> @Id
    )
    BEGIN
        -- When entered number already belongs to another row, keep that row active
        -- and soft-disable the current row being edited.
        UPDATE dbo.CallMasterNumber
        SET Active = 0,
            Update_User = @UserId,
            Update_Date = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time' AS DATETIME)
        WHERE Id = @Id;

        UPDATE dbo.CallMasterNumber
        SET Active = 1,
            Update_User = @UserId,
            Update_Date = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time' AS DATETIME)
        WHERE MasterNumber = @MasterNumber
          AND Id <> @Id;

        RETURN;
    END

    UPDATE dbo.CallMasterNumber
    SET MasterNumber = @MasterNumber,
        Update_User = @UserId,
        Update_Date = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time' AS DATETIME)
    WHERE Id = @Id;
END
GO

IF OBJECT_ID('dbo.deleteCallMasterNumber', 'P') IS NOT NULL DROP PROCEDURE dbo.deleteCallMasterNumber;
GO
CREATE PROCEDURE dbo.deleteCallMasterNumber
    @Id INT,
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.CallMasterNumber
    SET Active = 0,
        Update_User = @UserId,
        Update_Date = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time' AS DATETIME)
    WHERE Id = @Id;
END
GO

IF OBJECT_ID('dbo.sp_CallExtension_Upsert', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_CallExtension_Upsert;
GO
IF OBJECT_ID('dbo.getCallExtensionMap', 'P') IS NOT NULL DROP PROCEDURE dbo.getCallExtensionMap;
GO
CREATE PROCEDURE dbo.getCallExtensionMap
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        e.Id,
        e.ExtensionNo,
        e.PersonName,
        e.MasterNumberId,
        m.MasterNumber
    FROM dbo.CallExtensionMap e
    LEFT JOIN dbo.CallMasterNumber m ON m.Id = e.MasterNumberId
    WHERE e.Active = 1
    ORDER BY e.ExtensionNo;
END
GO

IF OBJECT_ID('dbo.CreateCallExtensionMap', 'P') IS NOT NULL DROP PROCEDURE dbo.CreateCallExtensionMap;
GO
CREATE PROCEDURE dbo.CreateCallExtensionMap
    @ExtensionNo VARCHAR(30),
    @PersonName NVARCHAR(100),
    @MasterNumberId INT,
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    SET @ExtensionNo = LTRIM(RTRIM(@ExtensionNo));
    SET @PersonName = LTRIM(RTRIM(@PersonName));
    SET @MasterNumberId = NULLIF(@MasterNumberId, 0);

    IF EXISTS
    (
        SELECT 1
        FROM dbo.CallMasterNumber
        WHERE MasterNumber = @ExtensionNo
          AND Active = 1
    )
    BEGIN
        THROW 50011, 'Extension number cannot be same as an active master number.', 1;
    END

    IF EXISTS (SELECT 1 FROM dbo.CallExtensionMap WHERE ExtensionNo = @ExtensionNo AND Active = 1)
    BEGIN
        UPDATE dbo.CallExtensionMap
        SET PersonName = @PersonName,
            MasterNumberId = @MasterNumberId,
            Update_User = @UserId,
            Update_Date = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time' AS DATETIME)
        WHERE ExtensionNo = @ExtensionNo
          AND Active = 1;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.CallExtensionMap WHERE ExtensionNo = @ExtensionNo AND Active = 0)
    BEGIN
        UPDATE dbo.CallExtensionMap
        SET PersonName = @PersonName,
            MasterNumberId = @MasterNumberId,
            Active = 1,
            Update_User = @UserId,
            Update_Date = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time' AS DATETIME)
        WHERE ExtensionNo = @ExtensionNo
          AND Active = 0;
        RETURN;
    END

    INSERT INTO dbo.CallExtensionMap (ExtensionNo, PersonName, MasterNumberId, Active, Insert_User)
    VALUES (@ExtensionNo, @PersonName, @MasterNumberId, 1, @UserId);
END
GO

IF OBJECT_ID('dbo.updateCallExtensionMap', 'P') IS NOT NULL DROP PROCEDURE dbo.updateCallExtensionMap;
GO
CREATE PROCEDURE dbo.updateCallExtensionMap
    @Id INT,
    @ExtensionNo VARCHAR(30),
    @PersonName NVARCHAR(100),
    @MasterNumberId INT,
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    SET @ExtensionNo = LTRIM(RTRIM(@ExtensionNo));
    SET @PersonName = LTRIM(RTRIM(@PersonName));
    SET @MasterNumberId = NULLIF(@MasterNumberId, 0);

    IF EXISTS
    (
        SELECT 1
        FROM dbo.CallMasterNumber
        WHERE MasterNumber = @ExtensionNo
          AND Active = 1
    )
    BEGIN
        THROW 50012, 'Extension number cannot be same as an active master number.', 1;
    END

    IF EXISTS (SELECT 1 FROM dbo.CallExtensionMap WHERE ExtensionNo = @ExtensionNo AND Id <> @Id)
    BEGIN
        UPDATE dbo.CallExtensionMap
        SET Active = 0,
            Update_User = @UserId,
            Update_Date = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time' AS DATETIME)
        WHERE Id = @Id;

        UPDATE dbo.CallExtensionMap
        SET PersonName = @PersonName,
            MasterNumberId = @MasterNumberId,
            Active = 1,
            Update_User = @UserId,
            Update_Date = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time' AS DATETIME)
        WHERE ExtensionNo = @ExtensionNo
          AND Id <> @Id;
        RETURN;
    END

    UPDATE dbo.CallExtensionMap
    SET ExtensionNo = @ExtensionNo,
        PersonName = @PersonName,
        MasterNumberId = @MasterNumberId,
        Update_User = @UserId,
        Update_Date = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time' AS DATETIME)
    WHERE Id = @Id;
END
GO

IF OBJECT_ID('dbo.deleteCallExtensionMap', 'P') IS NOT NULL DROP PROCEDURE dbo.deleteCallExtensionMap;
GO
CREATE PROCEDURE dbo.deleteCallExtensionMap
    @Id INT,
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.CallExtensionMap
    SET Active = 0,
        Update_User = @UserId,
        Update_Date = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time' AS DATETIME)
    WHERE Id = @Id;
END
GO

IF OBJECT_ID('dbo.sp_CallStakeholder_Upsert', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_CallStakeholder_Upsert;
GO
IF OBJECT_ID('dbo.getCallStakeholder', 'P') IS NOT NULL DROP PROCEDURE dbo.getCallStakeholder;
GO
CREATE PROCEDURE dbo.getCallStakeholder
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, PersonName, PhoneNumber
    FROM dbo.CallStakeholder
    WHERE Active = 1
    ORDER BY PersonName;
END
GO

IF OBJECT_ID('dbo.CreateCallStakeholder', 'P') IS NOT NULL DROP PROCEDURE dbo.CreateCallStakeholder;
GO
CREATE PROCEDURE dbo.CreateCallStakeholder
    @PersonName NVARCHAR(100),
    @PhoneNumber VARCHAR(30),
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    SET @PersonName = LTRIM(RTRIM(@PersonName));
    SET @PhoneNumber = LTRIM(RTRIM(@PhoneNumber));

    IF EXISTS (SELECT 1 FROM dbo.CallStakeholder WHERE PhoneNumber = @PhoneNumber AND Active = 1)
    BEGIN
        UPDATE dbo.CallStakeholder
        SET PersonName = @PersonName,
            Update_User = @UserId,
            Update_Date = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time' AS DATETIME)
        WHERE PhoneNumber = @PhoneNumber
          AND Active = 1;
        RETURN;
    END

    IF EXISTS (SELECT 1 FROM dbo.CallStakeholder WHERE PhoneNumber = @PhoneNumber AND Active = 0)
    BEGIN
        UPDATE dbo.CallStakeholder
        SET PersonName = @PersonName,
            Active = 1,
            Update_User = @UserId,
            Update_Date = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time' AS DATETIME)
        WHERE PhoneNumber = @PhoneNumber
          AND Active = 0;
        RETURN;
    END

    INSERT INTO dbo.CallStakeholder(PersonName, PhoneNumber, Active, Insert_User)
    VALUES (@PersonName, @PhoneNumber, 1, @UserId);
END
GO

IF OBJECT_ID('dbo.updateCallStakeholder', 'P') IS NOT NULL DROP PROCEDURE dbo.updateCallStakeholder;
GO
CREATE PROCEDURE dbo.updateCallStakeholder
    @Id INT,
    @PersonName NVARCHAR(100),
    @PhoneNumber VARCHAR(30),
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    SET @PersonName = LTRIM(RTRIM(@PersonName));
    SET @PhoneNumber = LTRIM(RTRIM(@PhoneNumber));

    IF EXISTS (SELECT 1 FROM dbo.CallStakeholder WHERE PhoneNumber = @PhoneNumber AND Id <> @Id)
    BEGIN
        UPDATE dbo.CallStakeholder
        SET Active = 0,
            Update_User = @UserId,
            Update_Date = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time' AS DATETIME)
        WHERE Id = @Id;

        UPDATE dbo.CallStakeholder
        SET PersonName = @PersonName,
            Active = 1,
            Update_User = @UserId,
            Update_Date = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time' AS DATETIME)
        WHERE PhoneNumber = @PhoneNumber
          AND Id <> @Id;
        RETURN;
    END

    UPDATE dbo.CallStakeholder
    SET PersonName = @PersonName,
        PhoneNumber = @PhoneNumber,
        Update_User = @UserId,
        Update_Date = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time' AS DATETIME)
    WHERE Id = @Id;
END
GO

IF OBJECT_ID('dbo.deleteCallStakeholder', 'P') IS NOT NULL DROP PROCEDURE dbo.deleteCallStakeholder;
GO
CREATE PROCEDURE dbo.deleteCallStakeholder
    @Id INT,
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.CallStakeholder
    SET Active = 0,
        Update_User = @UserId,
        Update_Date = CAST(SYSDATETIMEOFFSET() AT TIME ZONE 'Pakistan Standard Time' AS DATETIME)
    WHERE Id = @Id;
END
GO

IF OBJECT_ID('dbo.sp_CallUploadBatch_Create', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_CallUploadBatch_Create;
GO
CREATE PROCEDURE dbo.sp_CallUploadBatch_Create
    @Direction VARCHAR(20),
    @FileName NVARCHAR(260),
    @UserId INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.CallUploadBatch(Direction, FileName, Insert_User)
    VALUES (@Direction, @FileName, @UserId);
    SELECT CAST(SCOPE_IDENTITY() AS INT) AS BatchId;
END
GO

IF OBJECT_ID('dbo.sp_CallUploadBatch_Complete', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_CallUploadBatch_Complete;
GO
CREATE PROCEDURE dbo.sp_CallUploadBatch_Complete
    @BatchId INT,
    @TotalRows INT,
    @AcceptedRows INT,
    @RejectedRows INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.CallUploadBatch
    SET TotalRows = @TotalRows,
        AcceptedRows = @AcceptedRows,
        RejectedRows = @RejectedRows,
        Completed_Date = GETDATE()
    WHERE Id = @BatchId;
END
GO

IF OBJECT_ID('dbo.sp_CallLogFact_Insert', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_CallLogFact_Insert;
GO
CREATE PROCEDURE dbo.sp_CallLogFact_Insert
    @UploadBatchId INT,
    @Direction VARCHAR(20),
    @EventTimeUtc DATETIME2(0),
    @EventTimeLocal DATETIME2(0),
    @CallerNumber VARCHAR(60),
    @CustomerNumber VARCHAR(60),
    @CustomerName NVARCHAR(150),
    @MasterNumber VARCHAR(60),
    @ExtensionNo VARCHAR(60),
    @ResponsiblePerson NVARCHAR(100),
    @PrefixValue VARCHAR(80),
    @RawStatus VARCHAR(100),
    @NormalizedStatus VARCHAR(50),
    @AgentDurationSec INT,
    @TotalDurationSec INT,
    @TalkDurationSec INT,
    @RecordingUrl NVARCHAR(500),
    @IsUnmappedExtension BIT,
    @IsUnknownMaster BIT,
    @DedupeHash VARCHAR(64)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS(SELECT 1 FROM dbo.CallLogFact WHERE DedupeHash = @DedupeHash)
    BEGIN
        SELECT 'DUPLICATE' AS Result;
        RETURN;
    END

    INSERT INTO dbo.CallLogFact
    (
        UploadBatchId, Direction, EventTimeUtc, EventTimeLocal, CallerNumber, CustomerNumber, CustomerName,
        MasterNumber, ExtensionNo, ResponsiblePerson, PrefixValue, RawStatus, NormalizedStatus,
        AgentDurationSec, TotalDurationSec, TalkDurationSec, RecordingUrl, IsUnmappedExtension, IsUnknownMaster, DedupeHash
    )
    VALUES
    (
        @UploadBatchId, @Direction, @EventTimeUtc, @EventTimeLocal, @CallerNumber, @CustomerNumber, @CustomerName,
        @MasterNumber, @ExtensionNo, @ResponsiblePerson, @PrefixValue, @RawStatus, @NormalizedStatus,
        @AgentDurationSec, @TotalDurationSec, @TalkDurationSec, @RecordingUrl, @IsUnmappedExtension, @IsUnknownMaster, @DedupeHash
    );

    SELECT 'INSERTED' AS Result;
END
GO

IF OBJECT_ID('dbo.sp_CallLogReject_Insert', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_CallLogReject_Insert;
GO
CREATE PROCEDURE dbo.sp_CallLogReject_Insert
    @UploadBatchId INT,
    @Direction VARCHAR(20),
    @RowNumber INT,
    @RawData NVARCHAR(MAX),
    @RejectReason NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.CallLogReject(UploadBatchId, Direction, RowNumber, RawData, RejectReason)
    VALUES (@UploadBatchId, @Direction, @RowNumber, @RawData, @RejectReason);
END
GO

IF OBJECT_ID('dbo.sp_CallLogDashboardSummary', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_CallLogDashboardSummary;
GO
CREATE PROCEDURE dbo.sp_CallLogDashboardSummary
    @StartDate DATETIME,
    @EndDate DATETIME,
    @Direction VARCHAR(20) = '',
    @Status VARCHAR(50) = '',
    @ExtensionNo VARCHAR(60) = '',
    @MasterNumber VARCHAR(60) = ''
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH F AS
    (
        SELECT *
        FROM dbo.CallLogFact
        WHERE EventTimeLocal >= @StartDate
          AND EventTimeLocal <= @EndDate
          AND (@Direction = '' OR Direction = @Direction)
          AND (@Status = '' OR NormalizedStatus = @Status)
          AND (@ExtensionNo = '' OR ExtensionNo = @ExtensionNo)
          AND (@MasterNumber = '' OR MasterNumber = @MasterNumber)
    )
    SELECT
        SUM(CASE WHEN Direction = 'Incoming' THEN 1 ELSE 0 END) AS IncomingTotalCalls,
        SUM(CASE WHEN Direction = 'Incoming' AND NormalizedStatus = 'Answered' THEN 1 ELSE 0 END) AS IncomingAnsweredCalls,
        SUM(CASE WHEN Direction = 'Incoming' AND NormalizedStatus = 'Missed' THEN 1 ELSE 0 END) AS IncomingMissedCalls,
        SUM(CASE WHEN Direction = 'Incoming' AND NormalizedStatus = 'Busy' THEN 1 ELSE 0 END) AS IncomingBusyCalls,
        SUM(CASE WHEN Direction = 'Incoming' AND NormalizedStatus = 'Cancelled' THEN 1 ELSE 0 END) AS IncomingCancelledCalls,
        SUM(CASE WHEN Direction = 'Incoming' THEN TalkDurationSec ELSE 0 END) AS IncomingTalkDurationSec,
        SUM(CASE WHEN Direction = 'Outgoing' THEN 1 ELSE 0 END) AS OutgoingTotalCalls,
        SUM(CASE WHEN Direction = 'Outgoing' AND NormalizedStatus = 'Connected' THEN 1 ELSE 0 END) AS OutgoingConnectedCalls,
        SUM(CASE WHEN Direction = 'Outgoing' AND NormalizedStatus = 'Agent Hang-up' THEN 1 ELSE 0 END) AS OutgoingAgentHangupCalls,
        SUM(CASE WHEN Direction = 'Outgoing' AND NormalizedStatus = 'User Busy' THEN 1 ELSE 0 END) AS OutgoingUserBusyCalls,
        SUM(CASE WHEN Direction = 'Outgoing' AND NormalizedStatus = 'User Not Attended' THEN 1 ELSE 0 END) AS OutgoingUserNotAttendedCalls,
        SUM(CASE WHEN Direction = 'Outgoing' THEN TalkDurationSec ELSE 0 END) AS OutgoingTalkDurationSec,
        -- Total ring/handle time (matches dashboard detail "Call Duration", which uses TotalDurationSec)
        SUM(CASE WHEN Direction = 'Incoming' THEN TotalDurationSec ELSE 0 END) AS IncomingTotalDurationSec,
        SUM(CASE WHEN Direction = 'Outgoing' THEN TotalDurationSec ELSE 0 END) AS OutgoingTotalDurationSec,
        SUM(TalkDurationSec) AS TotalTalkDurationSec,
        SUM(TotalDurationSec) AS TotalDurationSec
    FROM F;
END
GO

IF OBJECT_ID('dbo.sp_CallLogDashboardAgentMetrics', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_CallLogDashboardAgentMetrics;
GO
CREATE PROCEDURE dbo.sp_CallLogDashboardAgentMetrics
    @StartDate DATETIME,
    @EndDate DATETIME,
    @Direction VARCHAR(20) = '',
    @Status VARCHAR(50) = '',
    @ExtensionNo VARCHAR(60) = '',
    @MasterNumber VARCHAR(60) = ''
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        ISNULL(NULLIF(ResponsiblePerson, ''), 'Unknown') AS ResponsiblePerson,
        ISNULL(NULLIF(ExtensionNo, ''), '-') AS ExtensionNo,
        COUNT(1) AS TotalCalls,
        SUM(CASE WHEN NormalizedStatus = 'Connected' THEN 1 ELSE 0 END) AS ConnectedCalls,
        SUM(CASE WHEN NormalizedStatus = 'Agent Hang-up' THEN 1 ELSE 0 END) AS AgentHangupCalls,
        SUM(CASE WHEN NormalizedStatus = 'User Busy' THEN 1 ELSE 0 END) AS UserBusyCalls,
        SUM(CASE WHEN NormalizedStatus = 'User Not Attended' THEN 1 ELSE 0 END) AS UserNotAttendedCalls,
        SUM(CASE WHEN NormalizedStatus = 'Answered' THEN 1 ELSE 0 END) AS AnsweredCalls,
        SUM(CASE WHEN NormalizedStatus = 'Missed' THEN 1 ELSE 0 END) AS MissedCalls
    FROM dbo.CallLogFact
    WHERE EventTimeLocal >= @StartDate
      AND EventTimeLocal <= @EndDate
      AND (@Direction = '' OR Direction = @Direction)
      AND (@Status = '' OR NormalizedStatus = @Status)
      AND (@ExtensionNo = '' OR ExtensionNo = @ExtensionNo)
      AND (@MasterNumber = '' OR MasterNumber = @MasterNumber)
    GROUP BY ISNULL(NULLIF(ResponsiblePerson, ''), 'Unknown'), ISNULL(NULLIF(ExtensionNo, ''), '-')
    ORDER BY TotalCalls DESC;
END
GO

IF OBJECT_ID('dbo.sp_CallLogDashboardIncomingDetail', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_CallLogDashboardIncomingDetail;
GO
CREATE PROCEDURE dbo.sp_CallLogDashboardIncomingDetail
    @StartDate DATETIME,
    @EndDate DATETIME,
    @Status VARCHAR(50) = '',
    @ExtensionNo VARCHAR(60) = '',
    @MasterNumber VARCHAR(60) = ''
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1000
        EventTimeLocal,
        CallerNumber,
        CustomerNumber,
        CustomerName,
        MasterNumber,
        ExtensionNo,
        ResponsiblePerson,
        RawStatus,
        NormalizedStatus,
        TalkDurationSec,
        TotalDurationSec,
        RecordingUrl,
        IsUnmappedExtension
    FROM dbo.CallLogFact
    WHERE Direction = 'Incoming'
      AND EventTimeLocal >= @StartDate
      AND EventTimeLocal <= @EndDate
      AND (@Status = '' OR NormalizedStatus = @Status)
      AND (@ExtensionNo = '' OR ExtensionNo = @ExtensionNo)
      AND (@MasterNumber = '' OR MasterNumber = @MasterNumber)
    ORDER BY EventTimeLocal DESC;
END
GO

IF OBJECT_ID('dbo.sp_CallLogDashboardOutgoingDetail', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_CallLogDashboardOutgoingDetail;
GO
CREATE PROCEDURE dbo.sp_CallLogDashboardOutgoingDetail
    @StartDate DATETIME,
    @EndDate DATETIME,
    @Status VARCHAR(50) = '',
    @ExtensionNo VARCHAR(60) = '',
    @MasterNumber VARCHAR(60) = ''
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP 1000
        EventTimeLocal,
        CallerNumber,
        CustomerNumber,
        CustomerName,
        MasterNumber,
        ExtensionNo,
        ResponsiblePerson,
        PrefixValue,
        RawStatus,
        NormalizedStatus,
        TalkDurationSec,
        TotalDurationSec,
        RecordingUrl,
        IsUnmappedExtension
    FROM dbo.CallLogFact
    WHERE Direction = 'Outgoing'
      AND EventTimeLocal >= @StartDate
      AND EventTimeLocal <= @EndDate
      AND (@Status = '' OR NormalizedStatus = @Status)
      AND (@ExtensionNo = '' OR ExtensionNo = @ExtensionNo)
      AND (@MasterNumber = '' OR MasterNumber = @MasterNumber)
    ORDER BY EventTimeLocal DESC;
END
GO

IF OBJECT_ID('dbo.sp_CallLogDailySummary', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_CallLogDailySummary;
GO
CREATE OR ALTER PROCEDURE dbo.sp_CallLogDailySummary
    @SummaryDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH F AS
    (
        SELECT *
        FROM dbo.CallLogFact
        WHERE CAST(EventTimeLocal AS DATE) = @SummaryDate
    )
    MERGE dbo.CallDailySummary AS T
    USING
    (
        SELECT
            @SummaryDate AS SummaryDate,
            COALESCE(SUM(CASE WHEN Direction = 'Incoming' THEN 1 ELSE 0 END), 0) AS IncomingTotal,
            COALESCE(SUM(CASE WHEN Direction = 'Incoming' AND NormalizedStatus = 'Answered' THEN 1 ELSE 0 END), 0) AS IncomingAnswered,
            COALESCE(SUM(CASE WHEN Direction = 'Incoming' AND NormalizedStatus = 'Missed' THEN 1 ELSE 0 END), 0) AS IncomingMissed,
            COALESCE(SUM(CASE WHEN Direction = 'Incoming' AND NormalizedStatus = 'Busy' THEN 1 ELSE 0 END), 0) AS IncomingBusy,
            COALESCE(SUM(CASE WHEN Direction = 'Incoming' AND NormalizedStatus = 'Cancelled' THEN 1 ELSE 0 END), 0) AS IncomingCancelled,
            COALESCE(SUM(CASE WHEN Direction = 'Outgoing' THEN 1 ELSE 0 END), 0) AS OutgoingTotal,
            COALESCE(SUM(CASE WHEN Direction = 'Outgoing' AND NormalizedStatus = 'Connected' THEN 1 ELSE 0 END), 0) AS OutgoingConnected,
            COALESCE(SUM(CASE WHEN Direction = 'Outgoing' AND NormalizedStatus = 'Agent Hang-up' THEN 1 ELSE 0 END), 0) AS OutgoingAgentHangup,
            COALESCE(SUM(CASE WHEN Direction = 'Outgoing' AND NormalizedStatus = 'User Busy' THEN 1 ELSE 0 END), 0) AS OutgoingUserBusy,
            COALESCE(SUM(CASE WHEN Direction = 'Outgoing' AND NormalizedStatus = 'User Not Attended' THEN 1 ELSE 0 END), 0) AS OutgoingUserNotAttended,
            COALESCE(SUM(TalkDurationSec), 0) AS TotalTalkDurationSec,
            COALESCE(SUM(TotalDurationSec), 0) AS TotalDurationSec
        FROM F
    ) AS S
    ON T.SummaryDate = S.SummaryDate
    WHEN MATCHED THEN
        UPDATE SET
            IncomingTotal = S.IncomingTotal,
            IncomingAnswered = S.IncomingAnswered,
            IncomingMissed = S.IncomingMissed,
            IncomingBusy = S.IncomingBusy,
            IncomingCancelled = S.IncomingCancelled,
            OutgoingTotal = S.OutgoingTotal,
            OutgoingConnected = S.OutgoingConnected,
            OutgoingAgentHangup = S.OutgoingAgentHangup,
            OutgoingUserBusy = S.OutgoingUserBusy,
            OutgoingUserNotAttended = S.OutgoingUserNotAttended,
            TotalTalkDurationSec = S.TotalTalkDurationSec,
            TotalDurationSec = S.TotalDurationSec,
            GeneratedAt = GETDATE()
    WHEN NOT MATCHED THEN
        INSERT
        (
            SummaryDate, IncomingTotal, IncomingAnswered, IncomingMissed, IncomingBusy, IncomingCancelled,
            OutgoingTotal, OutgoingConnected, OutgoingAgentHangup, OutgoingUserBusy, OutgoingUserNotAttended,
            TotalTalkDurationSec, TotalDurationSec
        )
        VALUES
        (
            S.SummaryDate, S.IncomingTotal, S.IncomingAnswered, S.IncomingMissed, S.IncomingBusy, S.IncomingCancelled,
            S.OutgoingTotal, S.OutgoingConnected, S.OutgoingAgentHangup, S.OutgoingUserBusy, S.OutgoingUserNotAttended,
            S.TotalTalkDurationSec, S.TotalDurationSec
        );

    SELECT * FROM dbo.CallDailySummary WHERE SummaryDate = @SummaryDate;
END

IF OBJECT_ID('dbo.CallAutomationState', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CallAutomationState
    (
        ProcessName NVARCHAR(100) NOT NULL CONSTRAINT PK_CallAutomationState PRIMARY KEY,
        LastRunDate DATE NULL,
        LastUpdatedAt DATETIME NOT NULL CONSTRAINT DF_CallAutomationState_LastUpdatedAt DEFAULT(GETDATE())
    );
END
GO

IF OBJECT_ID('dbo.CallWhatsAppDispatchLog', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.CallWhatsAppDispatchLog
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CallWhatsAppDispatchLog PRIMARY KEY,
        SummaryDate DATE NOT NULL,
        RecipientName NVARCHAR(150) NULL,
        PhoneNumber NVARCHAR(20) NULL,
        MessageBody NVARCHAR(MAX) NULL,
        IsSuccess BIT NOT NULL,
        ResponseText NVARCHAR(MAX) NULL,
        AttemptedAt DATETIME NOT NULL CONSTRAINT DF_CallWhatsAppDispatchLog_AttemptedAt DEFAULT(GETDATE())
    );
END
GO

IF OBJECT_ID('dbo.sp_CallAutomation_ShouldRunDaily', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_CallAutomation_ShouldRunDaily;
GO
CREATE PROCEDURE dbo.sp_CallAutomation_ShouldRunDaily
    @ProcessName NVARCHAR(100),
    @RunDate DATE
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRANSACTION;
    BEGIN TRY
        DECLARE @LastRunDate DATE;

        SELECT @LastRunDate = LastRunDate
        FROM dbo.CallAutomationState WITH (UPDLOCK, HOLDLOCK)
        WHERE ProcessName = @ProcessName;

        IF @LastRunDate IS NULL
        BEGIN
            IF EXISTS (SELECT 1 FROM dbo.CallAutomationState WHERE ProcessName = @ProcessName)
            BEGIN
                UPDATE dbo.CallAutomationState
                SET LastRunDate = @RunDate,
                    LastUpdatedAt = GETDATE()
                WHERE ProcessName = @ProcessName;
            END
            ELSE
            BEGIN
                INSERT INTO dbo.CallAutomationState(ProcessName, LastRunDate, LastUpdatedAt)
                VALUES (@ProcessName, @RunDate, GETDATE());
            END

            COMMIT TRANSACTION;
            SELECT CAST(1 AS BIT) AS ShouldRun;
            RETURN;
        END

        IF @LastRunDate < @RunDate
        BEGIN
            UPDATE dbo.CallAutomationState
            SET LastRunDate = @RunDate,
                LastUpdatedAt = GETDATE()
            WHERE ProcessName = @ProcessName;

            COMMIT TRANSACTION;
            SELECT CAST(1 AS BIT) AS ShouldRun;
            RETURN;
        END

        COMMIT TRANSACTION;
        SELECT CAST(0 AS BIT) AS ShouldRun;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

IF OBJECT_ID('dbo.sp_CallWhatsAppDispatchLog_Insert', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_CallWhatsAppDispatchLog_Insert;
GO
CREATE PROCEDURE dbo.sp_CallWhatsAppDispatchLog_Insert
    @SummaryDate DATE,
    @RecipientName NVARCHAR(150) = NULL,
    @PhoneNumber NVARCHAR(20) = NULL,
    @MessageBody NVARCHAR(MAX) = NULL,
    @IsSuccess BIT,
    @ResponseText NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.CallWhatsAppDispatchLog
    (
        SummaryDate,
        RecipientName,
        PhoneNumber,
        MessageBody,
        IsSuccess,
        ResponseText,
        AttemptedAt
    )
    VALUES
    (
        @SummaryDate,
        @RecipientName,
        @PhoneNumber,
        @MessageBody,
        @IsSuccess,
        @ResponseText,
        GETDATE()
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.CallStatusMapping WHERE Direction='Incoming' AND RawStatus='ANSWERED')
    INSERT INTO dbo.CallStatusMapping(Direction, RawStatus, NormalizedStatus) VALUES ('Incoming', 'ANSWERED', 'Answered');
IF NOT EXISTS (SELECT 1 FROM dbo.CallStatusMapping WHERE Direction='Incoming' AND RawStatus='MISSED')
    INSERT INTO dbo.CallStatusMapping(Direction, RawStatus, NormalizedStatus) VALUES ('Incoming', 'MISSED', 'Missed');
IF NOT EXISTS (SELECT 1 FROM dbo.CallStatusMapping WHERE Direction='Incoming' AND RawStatus='NO ANSWER')
    INSERT INTO dbo.CallStatusMapping(Direction, RawStatus, NormalizedStatus) VALUES ('Incoming', 'NO ANSWER', 'Missed');
IF NOT EXISTS (SELECT 1 FROM dbo.CallStatusMapping WHERE Direction='Incoming' AND RawStatus='BUSY')
    INSERT INTO dbo.CallStatusMapping(Direction, RawStatus, NormalizedStatus) VALUES ('Incoming', 'BUSY', 'Busy');
IF NOT EXISTS (SELECT 1 FROM dbo.CallStatusMapping WHERE Direction='Incoming' AND RawStatus='CANCELLED')
    INSERT INTO dbo.CallStatusMapping(Direction, RawStatus, NormalizedStatus) VALUES ('Incoming', 'CANCELLED', 'Cancelled');
IF NOT EXISTS (SELECT 1 FROM dbo.CallStatusMapping WHERE Direction='Outgoing' AND RawStatus='CONNECTED')
    INSERT INTO dbo.CallStatusMapping(Direction, RawStatus, NormalizedStatus) VALUES ('Outgoing', 'CONNECTED', 'Connected');
IF NOT EXISTS (SELECT 1 FROM dbo.CallStatusMapping WHERE Direction='Outgoing' AND RawStatus='BUSY')
    INSERT INTO dbo.CallStatusMapping(Direction, RawStatus, NormalizedStatus) VALUES ('Outgoing', 'BUSY', 'User Busy');
IF NOT EXISTS (SELECT 1 FROM dbo.CallStatusMapping WHERE Direction='Outgoing' AND RawStatus='CANCELLED')
    INSERT INTO dbo.CallStatusMapping(Direction, RawStatus, NormalizedStatus) VALUES ('Outgoing', 'CANCELLED', 'User Not Attended');
IF NOT EXISTS (SELECT 1 FROM dbo.CallStatusMapping WHERE Direction='Outgoing' AND RawStatus='AGENT HANG-UP')
    INSERT INTO dbo.CallStatusMapping(Direction, RawStatus, NormalizedStatus) VALUES ('Outgoing', 'AGENT HANG-UP', 'Agent Hang-up');
IF NOT EXISTS (SELECT 1 FROM dbo.CallStatusMapping WHERE Direction='Outgoing' AND RawStatus='USER NOT ATTENDED')
    INSERT INTO dbo.CallStatusMapping(Direction, RawStatus, NormalizedStatus) VALUES ('Outgoing', 'USER NOT ATTENDED', 'User Not Attended');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.CallHeaderAlias WHERE Direction='Both' AND LogicalField='CallerNumber' AND AliasName='Caller')
BEGIN
    INSERT INTO dbo.CallHeaderAlias(Direction, LogicalField, AliasName, IsRequired)
    VALUES
    ('Both','CallerNumber','Caller',1),
    ('Both','CallerNumber','Customer_Number',1),
    ('Both','CallerNumber','CLI',1),
    ('Both','CallerNumber','MSISDN',1),
    ('Both','Timestamp','Call_Response Time',1),
    ('Both','Timestamp','Time',1),
    ('Both','Status','Status',1),
    ('Both','Status','Call_Response',1),
    ('Both','RecordingUrl','Recording',0),
    ('Both','CustomerName','Customer Name',0),
    ('Both','CustomerNumber','Customer No',0),
    ('Both','CustomerNumber','Customer_Number',0),
    ('Both','MasterNumber','Master_No',0),
    ('Both','MasterNumber','Master Number',0),
    ('Both','ExtensionNo','Extension',0),
    ('Both','ExtensionNo','Destination',0),
    ('Both','ExtensionNo','Transfer Destination',0),
    ('Both','AgentDuration','Agent Duration',0),
    ('Both','AgentDuration','Duration',0),
    ('Both','TotalDuration','Total Duration',0),
    ('Outgoing','Prefix','Prefix',0);
END
GO

-- Ensure Customer_Number alias exists for CustomerNumber even if the main seed block didn't run.
IF NOT EXISTS (SELECT 1 FROM dbo.CallHeaderAlias WHERE Direction = 'Both' AND AliasName = 'Customer_Number' AND LogicalField = 'CustomerNumber')
BEGIN
    INSERT INTO dbo.CallHeaderAlias(Direction, LogicalField, AliasName, IsRequired, Active)
    VALUES ('Both', 'CustomerNumber', 'Customer_Number', 0, 1);
END
GO

-- Ensure Customer_Number alias exists for CallerNumber (some vendor exports use it as CLI/caller).
IF NOT EXISTS (SELECT 1 FROM dbo.CallHeaderAlias WHERE Direction = 'Both' AND AliasName = 'Customer_Number' AND LogicalField = 'CallerNumber')
BEGIN
    INSERT INTO dbo.CallHeaderAlias(Direction, LogicalField, AliasName, IsRequired, Active)
    VALUES ('Both', 'CallerNumber', 'Customer_Number', 1, 1);
END
GO
