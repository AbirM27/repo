-- Run this in SQL Server Object Explorer > New Query
-- Make sure TechnicalPlatform is selected as the database

USE TechnicalPlatform;

-- 1. Add missing columns to ClientRequest
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ClientRequest') AND name = 'IsConfirmed')
    ALTER TABLE dbo.ClientRequest ADD IsConfirmed BIT NULL DEFAULT 0;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ClientRequest') AND name = 'TechnicianId')
    ALTER TABLE dbo.ClientRequest ADD TechnicianId INT NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.ClientRequest') AND name = 'ConfirmedAt')
    ALTER TABLE dbo.ClientRequest ADD ConfirmedAt DATETIME NULL;

-- 2. Add missing columns to Technician
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Technician') AND name = 'Gender')
    ALTER TABLE dbo.Technician ADD Gender NVARCHAR(10) NULL;

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.Technician') AND name = 'Age')
    ALTER TABLE dbo.Technician ADD Age INT NULL;

-- 3. NEW: Create TechnicianCancelledRequests table
--    Tracks which technician cancelled which request (hides row only for that technician)
IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('dbo.TechnicianCancelledRequests'))
BEGIN
    CREATE TABLE dbo.TechnicianCancelledRequests (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        TechnicianId INT NOT NULL,
        RequestId    INT NOT NULL,
        CancelledAt  DATETIME DEFAULT GETDATE(),
        UNIQUE (TechnicianId, RequestId)
    );
    PRINT 'TechnicianCancelledRequests table created.';
END
ELSE
    PRINT 'TechnicianCancelledRequests already exists, skipped.';

-- 4. Verify
SELECT 'All tables:' AS Info;
SELECT name FROM sys.tables ORDER BY name;
