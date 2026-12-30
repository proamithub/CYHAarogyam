USE [CYHAarogyamDb];
GO

-- ============================================================================
-- Admin Authentication, Users & Dashboard Stored Procedures
-- ============================================================================

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Auth_CountUsers
AS
BEGIN
    SET NOCOUNT ON;
    SELECT COUNT(1) AS TotalAdmins FROM dbo.AdminUsers;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Auth_GetByEmail
    @Email NVARCHAR(180)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id, FullName, Email, PhoneNumber, PasswordHash, Role,
        IsActive, LastLoginAt, CreatedAt, UpdatedAt
    FROM dbo.AdminUsers
    WHERE Email = LOWER(LTRIM(RTRIM(@Email)));
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Auth_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id, FullName, Email, PhoneNumber, PasswordHash, Role,
        IsActive, LastLoginAt, CreatedAt, UpdatedAt
    FROM dbo.AdminUsers
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Auth_Register
    @FullName NVARCHAR(150),
    @Email NVARCHAR(180),
    @PhoneNumber NVARCHAR(25) = NULL,
    @PasswordHash NVARCHAR(500),
    @Role NVARCHAR(30) = N'Staff',
    @IsActive BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @NormalizedEmail NVARCHAR(180) = LOWER(LTRIM(RTRIM(@Email)));

    IF EXISTS (SELECT 1 FROM dbo.AdminUsers WHERE Email = @NormalizedEmail)
    BEGIN
        THROW 50001, N'An admin account with this email already exists.', 1;
    END

    INSERT INTO dbo.AdminUsers (FullName, Email, PhoneNumber, PasswordHash, Role, IsActive)
    VALUES (LTRIM(RTRIM(@FullName)), @NormalizedEmail, NULLIF(LTRIM(RTRIM(@PhoneNumber)), N''), @PasswordHash, @Role, @IsActive);

    DECLARE @NewId INT = SCOPE_IDENTITY();

    SELECT
        Id, FullName, Email, PhoneNumber, PasswordHash, Role,
        IsActive, LastLoginAt, CreatedAt, UpdatedAt
    FROM dbo.AdminUsers
    WHERE Id = @NewId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Auth_RecordLogin
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.AdminUsers
    SET LastLoginAt = SYSUTCDATETIME()
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Auth_UpdatePassword
    @Id INT,
    @PasswordHash NVARCHAR(500)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.AdminUsers
    SET PasswordHash = @PasswordHash,
        UpdatedAt = SYSUTCDATETIME()
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Users_GetList
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id, FullName, Email, PhoneNumber, Role,
        IsActive, LastLoginAt, CreatedAt, UpdatedAt
    FROM dbo.AdminUsers
    ORDER BY CreatedAt ASC, Id ASC;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Users_UpdateStatusAndRole
    @Id INT,
    @Role NVARCHAR(30),
    @IsActive BIT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.AdminUsers
    SET Role = @Role,
        IsActive = @IsActive,
        UpdatedAt = SYSUTCDATETIME()
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_GetDashboardSummary
AS
BEGIN
    SET NOCOUNT ON;

    -- Result Set 1: Overall KPI counts
    SELECT
        (SELECT COUNT(1) FROM dbo.ConsultationRequests) AS TotalLeads,
        (SELECT COUNT(1) FROM dbo.ConsultationRequests WHERE Status = N'Pending') AS PendingLeads,
        (SELECT COUNT(1) FROM dbo.ConsultationRequests WHERE Status = N'Confirmed') AS ConfirmedLeads,
        (SELECT COUNT(1) FROM dbo.ConsultationRequests WHERE CAST(CreatedAt AS DATE) = CAST(SYSUTCDATETIME() AS DATE)) AS TodayLeads,
        (SELECT COUNT(1) FROM dbo.ConsultationRequests WHERE SourceChannel = N'MobileApp') AS MobileLeads,
        (SELECT COUNT(1) FROM dbo.Therapies WHERE IsActive = 1) AS ActiveTherapies,
        (SELECT COUNT(1) FROM dbo.Therapies) AS TotalTherapies,
        (SELECT COUNT(1) FROM dbo.Treatments WHERE IsActive = 1) AS ActiveTreatments,
        (SELECT COUNT(1) FROM dbo.Treatments) AS TotalTreatments,
        (SELECT COUNT(1) FROM dbo.Doctors WHERE IsActive = 1) AS ActiveDoctors,
        (SELECT COUNT(1) FROM dbo.BlogPosts WHERE IsActive = 1) AS ActiveBlogs,
        (SELECT COUNT(1) FROM dbo.BlogPosts WHERE IsActive = 1 AND LanguageCode = N'hi') AS HindiBlogs,
        (SELECT COUNT(1) FROM dbo.Testimonials WHERE IsActive = 1) AS ActiveTestimonials,
        (SELECT COUNT(1) FROM dbo.Products WHERE IsActive = 1) AS ActiveProducts,
        (SELECT COUNT(1) FROM dbo.Faqs WHERE IsActive = 1) AS ActiveFaqs,
        (SELECT COUNT(1) FROM dbo.Categories WHERE IsActive = 1) AS ActiveCategories,
        (SELECT COUNT(1) FROM dbo.AdminUsers WHERE IsActive = 1) AS ActiveAdmins;

    -- Result Set 2: Latest 8 Consultation Requests
    SELECT TOP (8)
        Id, BookingCode, FullName, PhoneNumber, Email, City,
        PreferredMode, PreferredDate, InterestModule, InterestTitle,
        HealthConcern, SourceChannel, Status, AdminNotes, CreatedAt
    FROM dbo.ConsultationRequests
    ORDER BY CreatedAt DESC, Id DESC;
END
GO
