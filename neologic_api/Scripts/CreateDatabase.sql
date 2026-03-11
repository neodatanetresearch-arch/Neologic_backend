-- Run this in SQL Server (SSMS, sqlcmd, or Azure Data Studio).
-- Targets database "pub". Only creates tables that don't exist (Users, Trades, BotSessions are left as-is).

USE pub;
GO

-- AuditLogs
IF OBJECT_ID('AuditLogs', 'U') IS NULL
CREATE TABLE AuditLogs (
    Id bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    AdminId int NOT NULL,
    Action nvarchar(64) NOT NULL,
    TargetUserId int NULL,
    Details nvarchar(2000) NULL,
    Timestamp datetime2 NOT NULL
);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_AuditLogs_AdminId') CREATE INDEX IX_AuditLogs_AdminId ON AuditLogs(AdminId);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_AuditLogs_TargetUserId') CREATE INDEX IX_AuditLogs_TargetUserId ON AuditLogs(TargetUserId);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_AuditLogs_Timestamp') CREATE INDEX IX_AuditLogs_Timestamp ON AuditLogs(Timestamp);
GO

-- GlobalSettings
IF OBJECT_ID('GlobalSettings', 'U') IS NULL
CREATE TABLE GlobalSettings (
    [Key] nvarchar(64) NOT NULL PRIMARY KEY,
    Value nvarchar(512) NOT NULL,
    UpdatedAt datetime2 NOT NULL
);
GO

-- Notifications
IF OBJECT_ID('Notifications', 'U') IS NULL
CREATE TABLE Notifications (
    Id bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    UserId int NOT NULL,
    Type nvarchar(50) NOT NULL,
    Title nvarchar(200) NOT NULL,
    Message nvarchar(1000) NULL,
    IsRead bit NOT NULL,
    CreatedAt datetime2 NOT NULL
);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Notifications_UserId') CREATE INDEX IX_Notifications_UserId ON Notifications(UserId);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Notifications_UserId_IsRead') CREATE INDEX IX_Notifications_UserId_IsRead ON Notifications(UserId, IsRead);
GO

-- ChatMessages
IF OBJECT_ID('ChatMessages', 'U') IS NULL
CREATE TABLE ChatMessages (
    Id bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    UserId int NOT NULL,
    Content nvarchar(2000) NOT NULL,
    IsFromBot bit NOT NULL,
    CreatedAt datetime2 NOT NULL
);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_ChatMessages_UserId') CREATE INDEX IX_ChatMessages_UserId ON ChatMessages(UserId);
GO

-- SupportTickets
IF OBJECT_ID('SupportTickets', 'U') IS NULL
CREATE TABLE SupportTickets (
    Id bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    UserId int NOT NULL,
    Subject nvarchar(200) NOT NULL,
    Body nvarchar(max) NOT NULL,
    Status nvarchar(20) NOT NULL,
    Priority nvarchar(20) NOT NULL,
    CreatedAt datetime2 NOT NULL,
    UpdatedAt datetime2 NOT NULL
);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_SupportTickets_UserId') CREATE INDEX IX_SupportTickets_UserId ON SupportTickets(UserId);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_SupportTickets_Status') CREATE INDEX IX_SupportTickets_Status ON SupportTickets(Status);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_SupportTickets_CreatedAt') CREATE INDEX IX_SupportTickets_CreatedAt ON SupportTickets(CreatedAt);
GO

-- TicketReplies
IF OBJECT_ID('TicketReplies', 'U') IS NULL
CREATE TABLE TicketReplies (
    Id bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    TicketId bigint NOT NULL,
    UserId int NOT NULL,
    IsStaffReply bit NOT NULL,
    Body nvarchar(max) NOT NULL,
    CreatedAt datetime2 NOT NULL,
    CONSTRAINT FK_TicketReplies_SupportTickets FOREIGN KEY (TicketId) REFERENCES SupportTickets(Id) ON DELETE CASCADE
);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_TicketReplies_TicketId') CREATE INDEX IX_TicketReplies_TicketId ON TicketReplies(TicketId);
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_TicketReplies_UserId') CREATE INDEX IX_TicketReplies_UserId ON TicketReplies(UserId);
GO

PRINT 'Missing tables created (AuditLogs, GlobalSettings, Notifications, ChatMessages, SupportTickets, TicketReplies). Existing tables unchanged.';
