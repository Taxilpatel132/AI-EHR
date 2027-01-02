-- AI-EHR schema update: roles, auth, extended appointment statuses
-- Run with Windows Authentication:
--   sqlcmd -S ".\SQLEXPRESS" -E -i 002-roles-and-auth.sql
-- Idempotent: safe to run multiple times.

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

USE AI_EHR;
GO

-- Admins ---------------------------------------------------------------------
IF OBJECT_ID('dbo.Admins', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Admins (
        AdminId      INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_Admins PRIMARY KEY,
        Username     NVARCHAR(100) NOT NULL,
        PasswordHash NVARCHAR(128) NOT NULL,
        FullName     NVARCHAR(200) NOT NULL,
        IsActive     BIT NOT NULL CONSTRAINT DF_Admins_IsActive DEFAULT (1),
        CONSTRAINT UQ_Admins_Username UNIQUE (Username)
    );
    PRINT 'Table Admins created.';
END
GO

-- Doctor contact fields ------------------------------------------------------
IF COL_LENGTH('dbo.Doctors', 'Email') IS NULL
    ALTER TABLE dbo.Doctors ADD Email NVARCHAR(200) NULL;
GO
IF COL_LENGTH('dbo.Doctors', 'PhoneNumber') IS NULL
    ALTER TABLE dbo.Doctors ADD PhoneNumber NVARCHAR(50) NULL;
GO

-- Patient password -----------------------------------------------------------
IF COL_LENGTH('dbo.Patients', 'PasswordHash') IS NULL
    ALTER TABLE dbo.Patients ADD PasswordHash NVARCHAR(128) NULL;
GO

-- Appointment statuses: Pending/Confirmed/Rejected/Completed/Cancelled --------
IF EXISTS (
    SELECT 1 FROM sys.check_constraints
    WHERE name = 'CK_Appointments_Status'
      AND parent_object_id = OBJECT_ID('dbo.Appointments')
      AND definition NOT LIKE '%Completed%'
)
BEGIN
    ALTER TABLE dbo.Appointments DROP CONSTRAINT CK_Appointments_Status;
    ALTER TABLE dbo.Appointments ADD CONSTRAINT CK_Appointments_Status
        CHECK (Status IN ('Pending','Confirmed','Rejected','Completed','Cancelled'));
    PRINT 'Appointment status constraint updated.';
END
GO

-- Default new bookings to Pending (admin approves) -----------------------------
IF EXISTS (
    SELECT 1 FROM sys.default_constraints
    WHERE name = 'DF_Appointments_Status'
      AND parent_object_id = OBJECT_ID('dbo.Appointments')
      AND definition NOT LIKE '%Pending%'
)
BEGIN
    ALTER TABLE dbo.Appointments DROP CONSTRAINT DF_Appointments_Status;
    ALTER TABLE dbo.Appointments ADD CONSTRAINT DF_Appointments_Status
        DEFAULT ('Pending') FOR Status;
    PRINT 'Appointment status default updated.';
END
GO

-- Slot-holding index: Pending and Confirmed appointments block a slot ---------
IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Appointments_ConfirmedSlot'
           AND object_id = OBJECT_ID('dbo.Appointments'))
    DROP INDEX UX_Appointments_ConfirmedSlot ON dbo.Appointments;
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UX_Appointments_ActiveSlot'
               AND object_id = OBJECT_ID('dbo.Appointments'))
BEGIN
    CREATE UNIQUE INDEX UX_Appointments_ActiveSlot
        ON dbo.Appointments (DoctorId, AppointmentDate, StartTime)
        WHERE Status IN ('Pending', 'Confirmed');
    PRINT 'Active-slot unique index created.';
END
GO

-- Seed default admin: admin / admin123 ----------------------------------------
IF NOT EXISTS (SELECT 1 FROM dbo.Admins WHERE Username = 'admin')
BEGIN
    -- SHA256('admin123') = 240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9
    INSERT INTO dbo.Admins (Username, PasswordHash, FullName, IsActive)
    VALUES ('admin', '240be518fabd2724ddb6f04eeb1da5967448d7e831c08c8fa822809f74c720a9',
            N'System Administrator', 1);
    PRINT 'Default admin seeded (admin / admin123).';
END
GO

-- Backfill doctor contact info for existing seed doctors ----------------------
UPDATE dbo.Doctors SET Email = N'priya.shah@aiehr.local', PhoneNumber = N'9000000001'
WHERE DoctorName = N'Dr. Priya Shah' AND Email IS NULL;
UPDATE dbo.Doctors SET Email = N'rahul.mehta@aiehr.local', PhoneNumber = N'9000000002'
WHERE DoctorName = N'Dr. Rahul Mehta' AND Email IS NULL;
GO

PRINT 'Schema update complete.';
GO
