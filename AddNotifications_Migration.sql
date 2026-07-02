-- ============================================================
-- Run this in SQL Server Object Explorer > New Query
-- Make sure TechnicalPlatform is selected as the database
-- ============================================================

USE TechnicalPlatform;

-- 1. Add ScheduledTime column to ClientRequest (for reschedule feature)
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ClientRequest') AND name = 'ScheduledTime')
    ALTER TABLE dbo.ClientRequest ADD ScheduledTime DATETIME NULL;

-- 2. Create ClientNotifications table
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('dbo.ClientNotifications'))
BEGIN
    CREATE TABLE dbo.ClientNotifications (
        Id            INT IDENTITY(1,1) PRIMARY KEY,
        ClientId      INT NOT NULL,
        TechnicianId  INT NOT NULL,
        RequestId     INT NOT NULL,
        Message       NVARCHAR(500) NOT NULL,
        CreatedAt     DATETIME DEFAULT GETDATE(),
        IsRead        BIT DEFAULT 0
    );
    PRINT 'ClientNotifications table created successfully.';
END
ELSE
    PRINT 'ClientNotifications table already exists, skipped.';

-- 3. Verify
SELECT 'Tables in DB:' AS Info;
SELECT name FROM sys.tables ORDER BY name;
