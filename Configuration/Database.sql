-- ============================================================
--  StudentAPI  –  Database Setup Script
--  SQL Server 2016+  |  Run once per environment
-- ============================================================

USE master;
GO

-- 1. Create database (skip if it already exists)
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'StudentDB')
BEGIN
    CREATE DATABASE StudentDB;
    PRINT 'Database StudentDB created.';
END
GO

USE StudentDB;
GO

-- ============================================================
-- 2. Students table
-- ============================================================
IF NOT EXISTS (
    SELECT 1 FROM sys.objects
    WHERE object_id = OBJECT_ID(N'dbo.Students') AND type = 'U'
)
BEGIN
    CREATE TABLE dbo.Students
    (
        Id          INT            NOT NULL IDENTITY(1,1),
        Name        NVARCHAR(100)  NOT NULL,
        Email       NVARCHAR(200)  NOT NULL,
        Age         INT            NOT NULL,
        Course      NVARCHAR(150)  NOT NULL,
        CreatedDate DATETIME       NOT NULL CONSTRAINT DF_Students_CreatedDate DEFAULT (GETDATE()),

        CONSTRAINT PK_Students         PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT UQ_Students_Email   UNIQUE (Email),
        CONSTRAINT CK_Students_Age     CHECK  (Age BETWEEN 1 AND 120)
    );
    PRINT 'Table Students created.';
END
GO

-- ============================================================
-- 3. Users table  (for JWT authentication)
-- ============================================================
IF NOT EXISTS (
    SELECT 1 FROM sys.objects
    WHERE object_id = OBJECT_ID(N'dbo.Users') AND type = 'U'
)
BEGIN
    CREATE TABLE dbo.Users
    (
        Id           INT           NOT NULL IDENTITY(1,1),
        Username     NVARCHAR(100) NOT NULL,
        PasswordHash NVARCHAR(256) NOT NULL,   -- SHA-256 hex string
        Role         NVARCHAR(50)  NOT NULL CONSTRAINT DF_Users_Role DEFAULT ('User'),

        CONSTRAINT PK_Users          PRIMARY KEY CLUSTERED (Id),
        CONSTRAINT UQ_Users_Username UNIQUE (Username)
    );
    PRINT 'Table Users created.';
END
GO

-- ============================================================
-- 4. Seed a default admin user
--    Password: Admin@123
--    SHA-256("Admin@123") = 7822BD6D3E42E4BD8A3BB4C57AE4E2CB9B85C7D9... (below)
--
--    To generate your own hash in C#:
--    string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("YourPassword")));
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'admin')
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash, Role)
    VALUES (
        'admin',
        -- SHA-256 of "Admin@123"
        '7822BD6D3E42E4BD8A3BB4C57AE4E2CB9B85C7D95D2EFAA5E5C68E2A462C7CC3',
        'Admin'
    );
    PRINT 'Default admin user seeded.';
END
GO

-- ============================================================
-- 5. Indexes for performance
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Students_Course')
    CREATE NONCLUSTERED INDEX IX_Students_Course ON dbo.Students (Course);

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Students_Email')
    CREATE NONCLUSTERED INDEX IX_Students_Email  ON dbo.Students (Email);
GO

-- ============================================================
-- 6. Stored procedure: usp_GetStudentsByCourse
--    Used by StudentRepository.SearchByCourseAsync()
-- ============================================================
CREATE OR ALTER PROCEDURE dbo.usp_GetStudentsByCourse
    @Course NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, Name, Email, Age, Course, CreatedDate
    FROM   dbo.Students
    WHERE  Course LIKE '%' + @Course + '%'
    ORDER  BY Name;
END
GO

-- ============================================================
-- 7. Seed sample students (for testing)
-- ============================================================
IF NOT EXISTS (SELECT 1 FROM dbo.Students)
BEGIN
    INSERT INTO dbo.Students (Name, Email, Age, Course) VALUES
        ('Alice Johnson',  'alice.johnson@example.com',  22, 'Computer Science'),
        ('Bob Smith',      'bob.smith@example.com',      24, 'Mathematics'),
        ('Carol Williams', 'carol.williams@example.com', 21, 'Physics'),
        ('David Brown',    'david.brown@example.com',    23, 'Computer Science'),
        ('Eva Davis',      'eva.davis@example.com',      20, 'Chemistry');
    PRINT '5 sample students seeded.';
END
GO

PRINT '============================================================';
PRINT ' StudentDB setup complete.';
PRINT '============================================================';
