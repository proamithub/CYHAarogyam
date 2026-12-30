USE [CYHAarogyamDb];
GO

-- ============================================================================
-- Admin Panel Schema Extensions
-- ============================================================================

IF OBJECT_ID(N'dbo.AdminUsers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.AdminUsers
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_AdminUsers PRIMARY KEY,
        FullName NVARCHAR(150) NOT NULL,
        Email NVARCHAR(180) NOT NULL,
        PhoneNumber NVARCHAR(25) NULL,
        PasswordHash NVARCHAR(500) NOT NULL,
        Role NVARCHAR(30) NOT NULL CONSTRAINT DF_AdminUsers_Role DEFAULT (N'Staff'),
        IsActive BIT NOT NULL CONSTRAINT DF_AdminUsers_IsActive DEFAULT (1),
        LastLoginAt DATETIME2 NULL,
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_AdminUsers_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt DATETIME2 NULL
    );

    CREATE UNIQUE INDEX UX_AdminUsers_Email ON dbo.AdminUsers (Email);
END
GO

IF COL_LENGTH(N'dbo.ConsultationRequests', N'AdminNotes') IS NULL
BEGIN
    ALTER TABLE dbo.ConsultationRequests
        ADD AdminNotes NVARCHAR(500) NULL;
END
GO
