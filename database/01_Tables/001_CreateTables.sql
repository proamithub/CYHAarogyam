-- ============================================================================
-- CYHAarogyam Database Schema (SQL Server)
-- Run inside target database (e.g., CYHAarogyamDb)
-- ============================================================================

IF DB_ID(N'CYHAarogyamDb') IS NULL
BEGIN
    CREATE DATABASE [CYHAarogyamDb];
END
GO

USE [CYHAarogyamDb];
GO

-- 1. Categories (Shared across Therapy, Treatment, Blog, Product)
IF OBJECT_ID(N'dbo.Categories', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Categories
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Categories PRIMARY KEY,
        ModuleType NVARCHAR(30) NOT NULL, -- 'Therapy', 'Treatment', 'Blog', 'Product'
        Name NVARCHAR(120) NOT NULL,
        Slug NVARCHAR(140) NOT NULL,
        Description NVARCHAR(400) NULL,
        DisplayOrder INT NOT NULL CONSTRAINT DF_Categories_DisplayOrder DEFAULT (0),
        IsActive BIT NOT NULL CONSTRAINT DF_Categories_IsActive DEFAULT (1),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Categories_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt DATETIME2 NULL
    );

    CREATE UNIQUE INDEX UX_Categories_ModuleType_Slug
        ON dbo.Categories (ModuleType, Slug);
END
GO

-- 2. Therapies (Classical Panchakarma & External Therapies)
IF OBJECT_ID(N'dbo.Therapies', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Therapies
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Therapies PRIMARY KEY,
        CategoryId INT NOT NULL CONSTRAINT FK_Therapies_Categories FOREIGN KEY REFERENCES dbo.Categories(Id),
        Title NVARCHAR(160) NOT NULL,
        Slug NVARCHAR(180) NOT NULL,
        ShortSummary NVARCHAR(400) NOT NULL,
        Description NVARCHAR(MAX) NOT NULL,
        HowItIsDone NVARCHAR(MAX) NULL,
        Suitability NVARCHAR(MAX) NULL,
        Precautions NVARCHAR(MAX) NULL,
        Benefits NVARCHAR(MAX) NULL,
        PricePerSitting DECIMAL(10, 2) NOT NULL,
        DurationText NVARCHAR(60) NOT NULL,
        ImageUrl NVARCHAR(300) NULL,
        IconKey NVARCHAR(60) NULL,
        IsFeaturedDaily BIT NOT NULL CONSTRAINT DF_Therapies_IsFeaturedDaily DEFAULT (0),
        DisplayOrder INT NOT NULL CONSTRAINT DF_Therapies_DisplayOrder DEFAULT (0),
        IsActive BIT NOT NULL CONSTRAINT DF_Therapies_IsActive DEFAULT (1),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Therapies_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt DATETIME2 NULL
    );

    CREATE UNIQUE INDEX UX_Therapies_Slug ON dbo.Therapies (Slug);
    CREATE INDEX IX_Therapies_Active_Category ON dbo.Therapies (IsActive, CategoryId, DisplayOrder);
END
GO

-- 3. Treatments (Clinical Treatment Programs & Conditions Treated)
IF OBJECT_ID(N'dbo.Treatments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Treatments
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Treatments PRIMARY KEY,
        CategoryId INT NOT NULL CONSTRAINT FK_Treatments_Categories FOREIGN KEY REFERENCES dbo.Categories(Id),
        Title NVARCHAR(160) NOT NULL,
        Slug NVARCHAR(180) NOT NULL,
        ShortSummary NVARCHAR(400) NOT NULL,
        SymptomsOverview NVARCHAR(MAX) NULL,
        TreatmentApproach NVARCHAR(MAX) NOT NULL,
        DietAndLifestyle NVARCHAR(MAX) NULL,
        StartingPrice DECIMAL(10, 2) NULL,
        ImageUrl NVARCHAR(300) NULL,
        IsFeaturedTop BIT NOT NULL CONSTRAINT DF_Treatments_IsFeaturedTop DEFAULT (0),
        DisplayOrder INT NOT NULL CONSTRAINT DF_Treatments_DisplayOrder DEFAULT (0),
        IsActive BIT NOT NULL CONSTRAINT DF_Treatments_IsActive DEFAULT (1),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Treatments_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt DATETIME2 NULL
    );

    CREATE UNIQUE INDEX UX_Treatments_Slug ON dbo.Treatments (Slug);
    CREATE INDEX IX_Treatments_Active_Category ON dbo.Treatments (IsActive, CategoryId, DisplayOrder);
END
GO

-- 4. Doctors (Ayurvedic Specialists Directory)
IF OBJECT_ID(N'dbo.Doctors', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Doctors
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Doctors PRIMARY KEY,
        FullName NVARCHAR(150) NOT NULL,
        Slug NVARCHAR(170) NOT NULL,
        Qualification NVARCHAR(180) NOT NULL,
        Specialization NVARCHAR(180) NOT NULL,
        City NVARCHAR(80) NOT NULL,
        ExperienceYears INT NOT NULL CONSTRAINT DF_Doctors_ExperienceYears DEFAULT (0),
        Bio NVARCHAR(MAX) NULL,
        ConsultationTiming NVARCHAR(120) NULL,
        PhotoUrl NVARCHAR(300) NULL,
        IsFeatured BIT NOT NULL CONSTRAINT DF_Doctors_IsFeatured DEFAULT (0),
        DisplayOrder INT NOT NULL CONSTRAINT DF_Doctors_DisplayOrder DEFAULT (0),
        IsActive BIT NOT NULL CONSTRAINT DF_Doctors_IsActive DEFAULT (1),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Doctors_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt DATETIME2 NULL
    );

    CREATE UNIQUE INDEX UX_Doctors_Slug ON dbo.Doctors (Slug);
END
GO

-- 5. BlogPosts (Bilingual Hindi & English Ayurveda Journal)
IF OBJECT_ID(N'dbo.BlogPosts', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BlogPosts
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_BlogPosts PRIMARY KEY,
        CategoryId INT NOT NULL CONSTRAINT FK_BlogPosts_Categories FOREIGN KEY REFERENCES dbo.Categories(Id),
        Title NVARCHAR(250) NOT NULL,
        Slug NVARCHAR(220) NOT NULL,
        LanguageCode NVARCHAR(10) NOT NULL CONSTRAINT DF_BlogPosts_LanguageCode DEFAULT ('en'),
        Excerpt NVARCHAR(500) NOT NULL,
        AtAGlance NVARCHAR(1000) NULL,
        ContentHtml NVARCHAR(MAX) NOT NULL,
        AuthorName NVARCHAR(120) NOT NULL CONSTRAINT DF_BlogPosts_AuthorName DEFAULT (N'Aarogyam Editorial Team'),
        PublishedDate DATE NOT NULL,
        ReadMinutes INT NOT NULL CONSTRAINT DF_BlogPosts_ReadMinutes DEFAULT (5),
        ImageUrl NVARCHAR(300) NULL,
        IsEditorsPick BIT NOT NULL CONSTRAINT DF_BlogPosts_IsEditorsPick DEFAULT (0),
        IsFeaturedHome BIT NOT NULL CONSTRAINT DF_BlogPosts_IsFeaturedHome DEFAULT (0),
        IsActive BIT NOT NULL CONSTRAINT DF_BlogPosts_IsActive DEFAULT (1),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_BlogPosts_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt DATETIME2 NULL
    );

    CREATE UNIQUE INDEX UX_BlogPosts_Slug ON dbo.BlogPosts (Slug);
    CREATE INDEX IX_BlogPosts_Active_Date ON dbo.BlogPosts (IsActive, PublishedDate DESC);
END
GO

-- 6. Testimonials (Google & Patient Reviews)
IF OBJECT_ID(N'dbo.Testimonials', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Testimonials
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Testimonials PRIMARY KEY,
        PatientName NVARCHAR(120) NOT NULL,
        ConditionTreated NVARCHAR(140) NULL,
        Rating TINYINT NOT NULL CONSTRAINT DF_Testimonials_Rating DEFAULT (5),
        ReviewText NVARCHAR(1500) NOT NULL,
        SourcePlatform NVARCHAR(50) NOT NULL CONSTRAINT DF_Testimonials_SourcePlatform DEFAULT ('Google'),
        ReviewDateLabel NVARCHAR(40) NULL,
        IsFeaturedHome BIT NOT NULL CONSTRAINT DF_Testimonials_IsFeaturedHome DEFAULT (1),
        DisplayOrder INT NOT NULL CONSTRAINT DF_Testimonials_DisplayOrder DEFAULT (0),
        IsActive BIT NOT NULL CONSTRAINT DF_Testimonials_IsActive DEFAULT (1),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Testimonials_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt DATETIME2 NULL
    );
END
GO

-- 7. Products (Ayurvedic Shop Catalog)
IF OBJECT_ID(N'dbo.Products', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Products
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Products PRIMARY KEY,
        CategoryId INT NOT NULL CONSTRAINT FK_Products_Categories FOREIGN KEY REFERENCES dbo.Categories(Id),
        Name NVARCHAR(160) NOT NULL,
        Slug NVARCHAR(180) NOT NULL,
        ShortSummary NVARCHAR(400) NOT NULL,
        Description NVARCHAR(MAX) NOT NULL,
        KeyIngredients NVARCHAR(500) NULL,
        DosageNote NVARCHAR(300) NULL,
        Price DECIMAL(10, 2) NOT NULL,
        Mrp DECIMAL(10, 2) NULL,
        PackSize NVARCHAR(60) NULL,
        ImageUrl NVARCHAR(300) NULL,
        InStock BIT NOT NULL CONSTRAINT DF_Products_InStock DEFAULT (1),
        DisplayOrder INT NOT NULL CONSTRAINT DF_Products_DisplayOrder DEFAULT (0),
        IsActive BIT NOT NULL CONSTRAINT DF_Products_IsActive DEFAULT (1),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Products_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt DATETIME2 NULL
    );

    CREATE UNIQUE INDEX UX_Products_Slug ON dbo.Products (Slug);
END
GO

-- 8. Faqs (Home & Module-specific FAQs)
IF OBJECT_ID(N'dbo.Faqs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Faqs
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Faqs PRIMARY KEY,
        ModuleType NVARCHAR(30) NOT NULL CONSTRAINT DF_Faqs_ModuleType DEFAULT ('Home'),
        ReferenceId INT NULL,
        Question NVARCHAR(400) NOT NULL,
        Answer NVARCHAR(MAX) NOT NULL,
        DisplayOrder INT NOT NULL CONSTRAINT DF_Faqs_DisplayOrder DEFAULT (0),
        IsActive BIT NOT NULL CONSTRAINT DF_Faqs_IsActive DEFAULT (1),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Faqs_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt DATETIME2 NULL
    );

    CREATE INDEX IX_Faqs_Module ON dbo.Faqs (ModuleType, ReferenceId, IsActive, DisplayOrder);
END
GO

-- 9. ConsultationRequests (Lead / Appointment Bookings from Web & Mobile App)
IF OBJECT_ID(N'dbo.ConsultationRequests', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ConsultationRequests
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ConsultationRequests PRIMARY KEY,
        BookingCode NVARCHAR(30) NOT NULL,
        FullName NVARCHAR(150) NOT NULL,
        PhoneNumber NVARCHAR(25) NOT NULL,
        Email NVARCHAR(150) NULL,
        City NVARCHAR(80) NULL,
        PreferredMode NVARCHAR(30) NOT NULL CONSTRAINT DF_ConsultationRequests_PreferredMode DEFAULT ('In-Person'),
        PreferredDate DATE NULL,
        InterestModule NVARCHAR(40) NULL,
        InterestTitle NVARCHAR(160) NULL,
        HealthConcern NVARCHAR(1000) NULL,
        SourceChannel NVARCHAR(30) NOT NULL CONSTRAINT DF_ConsultationRequests_SourceChannel DEFAULT ('Web'),
        Status NVARCHAR(30) NOT NULL CONSTRAINT DF_ConsultationRequests_Status DEFAULT ('Pending'),
        CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_ConsultationRequests_CreatedAt DEFAULT (SYSUTCDATETIME()),
        UpdatedAt DATETIME2 NULL
    );

    CREATE UNIQUE INDEX UX_ConsultationRequests_BookingCode ON dbo.ConsultationRequests (BookingCode);
    CREATE INDEX IX_ConsultationRequests_CreatedAt ON dbo.ConsultationRequests (CreatedAt DESC);
END
GO

-- 10. SiteSettings (Single source of truth for clinic info, contact & stats)
IF OBJECT_ID(N'dbo.SiteSettings', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.SiteSettings
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SiteSettings PRIMARY KEY,
        SettingKey NVARCHAR(80) NOT NULL,
        SettingValue NVARCHAR(1000) NOT NULL,
        Description NVARCHAR(200) NULL,
        UpdatedAt DATETIME2 NOT NULL CONSTRAINT DF_SiteSettings_UpdatedAt DEFAULT (SYSUTCDATETIME())
    );

    CREATE UNIQUE INDEX UX_SiteSettings_Key ON dbo.SiteSettings (SettingKey);
END
GO
