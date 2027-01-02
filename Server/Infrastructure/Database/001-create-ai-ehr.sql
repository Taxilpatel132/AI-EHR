-- AI-EHR database initialization script
-- Target: Microsoft SQL Server 2025 Express (.\SQLEXPRESS)
-- Run with Windows Authentication, e.g.:
--   sqlcmd -S ".\SQLEXPRESS" -E -i 001-create-ai-ehr.sql
-- The script is idempotent: safe to run multiple times.

-- Required for filtered indexes.
SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF DB_ID('AI_EHR') IS NULL
BEGIN
    CREATE DATABASE AI_EHR;
    PRINT 'Database AI_EHR created.';
END
ELSE
BEGIN
    PRINT 'Database AI_EHR already exists.';
END
GO

USE AI_EHR;
GO

IF OBJECT_ID('dbo.Doctors', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Doctors (
        DoctorId        INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_Doctors PRIMARY KEY,
        DoctorName      NVARCHAR(200)     NOT NULL,
        Specialization  NVARCHAR(200)     NOT NULL,
        IsActive        BIT               NOT NULL
            CONSTRAINT DF_Doctors_IsActive DEFAULT (1)
    );
    PRINT 'Table Doctors created.';
END
GO

IF OBJECT_ID('dbo.DoctorAvailability', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.DoctorAvailability (
        AvailabilityId      INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_DoctorAvailability PRIMARY KEY,
        DoctorId            INT               NOT NULL
            CONSTRAINT FK_DoctorAvailability_Doctors
                REFERENCES dbo.Doctors (DoctorId)
                ON DELETE CASCADE,
        DayOfWeek           TINYINT           NOT NULL,          -- 0 = Sunday .. 6 = Saturday
        StartTime           TIME(0)           NOT NULL,
        EndTime             TIME(0)           NOT NULL,
        SlotDurationMinutes INT               NOT NULL
            CONSTRAINT DF_DoctorAvailability_SlotDuration DEFAULT (30),
        IsAvailable         BIT               NOT NULL
            CONSTRAINT DF_DoctorAvailability_IsAvailable DEFAULT (1),
        CONSTRAINT CK_DoctorAvailability_DayOfWeek
            CHECK (DayOfWeek BETWEEN 0 AND 6),
        CONSTRAINT CK_DoctorAvailability_TimeRange
            CHECK (EndTime > StartTime),
        CONSTRAINT CK_DoctorAvailability_SlotDuration
            CHECK (SlotDurationMinutes > 0)
    );

    CREATE INDEX IX_DoctorAvailability_DoctorId_DayOfWeek
        ON dbo.DoctorAvailability (DoctorId, DayOfWeek)
        INCLUDE (StartTime, EndTime, SlotDurationMinutes, IsAvailable);

    PRINT 'Table DoctorAvailability created.';
END
GO

IF OBJECT_ID('dbo.Patients', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Patients (
        PatientId   INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_Patients PRIMARY KEY,
        FullName    NVARCHAR(200) NOT NULL,
        Age         INT           NOT NULL
            CONSTRAINT CK_Patients_Age CHECK (Age BETWEEN 0 AND 130),
        Gender      NVARCHAR(20)  NOT NULL,
        PhoneNumber NVARCHAR(50)  NOT NULL,
        Email       NVARCHAR(200) NULL,
        CreatedAt   DATETIME2     NOT NULL
            CONSTRAINT DF_Patients_CreatedAt DEFAULT (SYSUTCDATETIME())
    );

    CREATE INDEX IX_Patients_PhoneNumber
        ON dbo.Patients (PhoneNumber);

    PRINT 'Table Patients created.';
END
GO

IF OBJECT_ID('dbo.Appointments', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Appointments (
        AppointmentId    INT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_Appointments PRIMARY KEY,
        PatientId        INT           NOT NULL
            CONSTRAINT FK_Appointments_Patients
                REFERENCES dbo.Patients (PatientId),
        DoctorId         INT           NOT NULL
            CONSTRAINT FK_Appointments_Doctors
                REFERENCES dbo.Doctors (DoctorId),
        AppointmentDate  DATE          NOT NULL,
        StartTime        TIME(0)       NOT NULL,
        EndTime          TIME(0)       NOT NULL,
        ReasonForVisit   NVARCHAR(500) NULL,
        Status           NVARCHAR(20)  NOT NULL
            CONSTRAINT DF_Appointments_Status DEFAULT ('Confirmed'),
        CreatedAt        DATETIME2     NOT NULL
            CONSTRAINT DF_Appointments_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT CK_Appointments_TimeRange
            CHECK (EndTime > StartTime),
        CONSTRAINT CK_Appointments_Status
            CHECK (Status IN ('Confirmed', 'Cancelled'))
    );

    CREATE INDEX IX_Appointments_DoctorId_Date
        ON dbo.Appointments (DoctorId, AppointmentDate)
        INCLUDE (StartTime, EndTime, PatientId, Status);

    CREATE INDEX IX_Appointments_PatientId
        ON dbo.Appointments (PatientId);

    PRINT 'Table Appointments created.';
END
GO

-- Database-level double-booking protection:
-- at most one Confirmed appointment per doctor per date per start time.
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'UX_Appointments_ConfirmedSlot'
      AND object_id = OBJECT_ID('dbo.Appointments')
)
BEGIN
    CREATE UNIQUE INDEX UX_Appointments_ConfirmedSlot
        ON dbo.Appointments (DoctorId, AppointmentDate, StartTime)
        WHERE Status = 'Confirmed';
END
GO

-- Seed doctors and default availability (10:00 - 17:00, 30-minute slots, every day).
IF NOT EXISTS (SELECT 1 FROM dbo.Doctors WHERE DoctorName = N'Dr. Priya Shah')
BEGIN
    INSERT INTO dbo.Doctors (DoctorName, Specialization, IsActive)
    VALUES (N'Dr. Priya Shah', N'General Physician', 1);
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Doctors WHERE DoctorName = N'Dr. Rahul Mehta')
BEGIN
    INSERT INTO dbo.Doctors (DoctorName, Specialization, IsActive)
    VALUES (N'Dr. Rahul Mehta', N'General Physician', 1);
END
GO

INSERT INTO dbo.DoctorAvailability
    (DoctorId, DayOfWeek, StartTime, EndTime, SlotDurationMinutes, IsAvailable)
SELECT d.DoctorId, dow.DayOfWeek, '10:00', '17:00', 30, 1
FROM dbo.Doctors d
CROSS JOIN (VALUES (0),(1),(2),(3),(4),(5),(6)) AS dow (DayOfWeek)
WHERE d.IsActive = 1
  AND NOT EXISTS (
      SELECT 1 FROM dbo.DoctorAvailability a
      WHERE a.DoctorId = d.DoctorId
        AND a.DayOfWeek = dow.DayOfWeek
        AND a.StartTime = '10:00'
        AND a.EndTime = '17:00'
  );
GO

PRINT 'AI-EHR initialization complete.';
GO
