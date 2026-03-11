-- Admin management schema for NeoLogicApi
-- Run against your database (e.g. pub) after applying the new entities.

-- 1. Add Role and SubscriptionEndDate to Users (if columns don't exist)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'Role')
    ALTER TABLE Users ADD Role INT NOT NULL DEFAULT 0;
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Users') AND name = 'SubscriptionEndDate')
    ALTER TABLE Users ADD SubscriptionEndDate DATETIME2 NULL;

-- 2. AuditLog table
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'AuditLogs')
BEGIN
    CREATE TABLE AuditLogs (
        Id BIGINT IDENTITY(1,1) PRIMARY KEY,
        AdminId INT NOT NULL,
        Action NVARCHAR(64) NOT NULL,
        TargetUserId INT NULL,
        Details NVARCHAR(2000) NULL,
        Timestamp DATETIME2 NOT NULL DEFAULT GETUTCDATE()
    );
    CREATE INDEX IX_AuditLogs_AdminId ON AuditLogs(AdminId);
    CREATE INDEX IX_AuditLogs_TargetUserId ON AuditLogs(TargetUserId);
    CREATE INDEX IX_AuditLogs_Timestamp ON AuditLogs(Timestamp);
END

-- 3. GlobalSettings table
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'GlobalSettings')
BEGIN
    CREATE TABLE GlobalSettings (
        [Key] NVARCHAR(64) NOT NULL PRIMARY KEY,
        Value NVARCHAR(512) NOT NULL,
        UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
    );
END

-- 4. Promote first user to Admin (replace 1 with your user Id)
-- UPDATE Users SET Role = 1 WHERE Id = 1;
