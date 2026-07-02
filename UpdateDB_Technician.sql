-- ============================================================
-- Technician Coordination System - Database Setup Script
-- Run this script once to set up required columns and queries
-- ============================================================

-- Step 1: Add required columns to ClientRequest table
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('ClientRequest') AND name = 'IsConfirmed')
    ALTER TABLE ClientRequest ADD IsConfirmed BIT DEFAULT 0;

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('ClientRequest') AND name = 'TechnicianId')
    ALTER TABLE ClientRequest ADD TechnicianId INT NULL;

IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('ClientRequest') AND name = 'ConfirmedAt')
    ALTER TABLE ClientRequest ADD ConfirmedAt DATETIME NULL;

-- Step 2: Add Email column to Client table if not exists
IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID('Client') AND name = 'Email')
    ALTER TABLE Client ADD Email NVARCHAR(100) NULL;

-- ============================================================
-- QUERY 1: Discover Clients (TechnicianFindClient form)
-- Shows all pending/unconfirmed client requests with full data
-- ============================================================
/*
SELECT cr.Id,
       c.Username   AS ClientName,
       c.Phone,
       c.Email,
       cr.ProblemType,
       cr.Description,
       cr.Location,
       cr.Budget,
       cr.SubmittedAt
FROM ClientRequest cr
INNER JOIN Client c ON cr.ClientId = c.Id
WHERE cr.IsConfirmed = 0 OR cr.IsConfirmed IS NULL
ORDER BY cr.SubmittedAt DESC;
*/

-- ============================================================
-- QUERY 2: Confirm a Client Request
-- Called when technician clicks "Confirm" button
-- @techId = logged-in technician ID, @reqId = selected request ID
-- ============================================================
/*
UPDATE ClientRequest
SET IsConfirmed = 1,
    TechnicianId = @techId,
    ConfirmedAt  = GETDATE()
WHERE Id = @reqId;
*/

-- ============================================================
-- QUERY 3: Service History (TechnicianHistory form)
-- Shows all confirmed requests by a specific technician
-- @techId = logged-in technician ID
-- ============================================================
/*
SELECT cr.Id,
       c.Username   AS ClientName,
       c.Phone,
       c.Email,
       cr.ProblemType,
       cr.Description,
       cr.Location,
       cr.Budget,
       cr.ConfirmedAt
FROM ClientRequest cr
INNER JOIN Client c ON cr.ClientId = c.Id
WHERE cr.TechnicianId = @techId
  AND cr.IsConfirmed = 1
ORDER BY cr.ConfirmedAt DESC;
*/

-- ============================================================
-- QUERY 4: Load Technician Profile
-- @id = logged-in technician ID
-- ============================================================
/*
SELECT Username, Email, Phone, Gender, Age
FROM Technician
WHERE Id = @id;
*/

-- ============================================================
-- QUERY 5: Verify all columns after setup
-- ============================================================
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'ClientRequest'
ORDER BY ORDINAL_POSITION;
