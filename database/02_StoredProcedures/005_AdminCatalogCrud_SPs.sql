USE [CYHAarogyamDb];
GO

-- ============================================================================
-- Admin Panel CRUD Stored Procedures for All Website & Mobile API Modules
-- ============================================================================

-- ----------------------------------------------------------------------------
-- 1. Consultation Leads
-- ----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.usp_Admin_Consultation_GetList
    @Status NVARCHAR(30) = NULL,
    @PreferredMode NVARCHAR(30) = NULL,
    @SourceChannel NVARCHAR(30) = NULL,
    @SearchTerm NVARCHAR(150) = NULL,
    @PageNumber INT = 1,
    @PageSize INT = 20
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1 OR @PageSize > 100 SET @PageSize = 20;
    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

    DECLARE @StatusFilter NVARCHAR(30) = NULLIF(LTRIM(RTRIM(@Status)), N'');
    DECLARE @ModeFilter NVARCHAR(30) = NULLIF(LTRIM(RTRIM(@PreferredMode)), N'');
    DECLARE @SourceFilter NVARCHAR(30) = NULLIF(LTRIM(RTRIM(@SourceChannel)), N'');
    DECLARE @Search NVARCHAR(154) = CASE WHEN NULLIF(LTRIM(RTRIM(@SearchTerm)), N'') IS NULL THEN NULL ELSE N'%' + LTRIM(RTRIM(@SearchTerm)) + N'%' END;

    SELECT
        Id, BookingCode, FullName, PhoneNumber, Email, City,
        PreferredMode, PreferredDate, InterestModule, InterestTitle,
        HealthConcern, SourceChannel, Status, AdminNotes, CreatedAt
    FROM dbo.ConsultationRequests
    WHERE (@StatusFilter IS NULL OR Status = @StatusFilter)
      AND (@ModeFilter IS NULL OR PreferredMode = @ModeFilter)
      AND (@SourceFilter IS NULL OR SourceChannel = @SourceFilter)
      AND (@Search IS NULL OR FullName LIKE @Search OR PhoneNumber LIKE @Search OR BookingCode LIKE @Search OR ISNULL(InterestTitle, N'') LIKE @Search)
    ORDER BY CreatedAt DESC, Id DESC
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

    SELECT COUNT(1)
    FROM dbo.ConsultationRequests
    WHERE (@StatusFilter IS NULL OR Status = @StatusFilter)
      AND (@ModeFilter IS NULL OR PreferredMode = @ModeFilter)
      AND (@SourceFilter IS NULL OR SourceChannel = @SourceFilter)
      AND (@Search IS NULL OR FullName LIKE @Search OR PhoneNumber LIKE @Search OR BookingCode LIKE @Search OR ISNULL(InterestTitle, N'') LIKE @Search);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Consultation_UpdateStatus
    @Id INT,
    @Status NVARCHAR(30),
    @AdminNotes NVARCHAR(500) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.ConsultationRequests
    SET Status = @Status,
        AdminNotes = NULLIF(LTRIM(RTRIM(@AdminNotes)), N''),
        UpdatedAt = SYSUTCDATETIME()
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Consultation_Delete
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.ConsultationRequests WHERE Id = @Id;
END
GO

-- ----------------------------------------------------------------------------
-- 2. Categories
-- ----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.usp_Admin_Category_GetList
    @ModuleType NVARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Mod NVARCHAR(30) = NULLIF(LTRIM(RTRIM(@ModuleType)), N'');

    SELECT Id, ModuleType, Name, Slug, Description, DisplayOrder, IsActive, CreatedAt, UpdatedAt
    FROM dbo.Categories
    WHERE (@Mod IS NULL OR ModuleType = @Mod)
    ORDER BY ModuleType, DisplayOrder, Name;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Category_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT Id, ModuleType, Name, Slug, Description, DisplayOrder, IsActive
    FROM dbo.Categories
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Category_Save
    @Id INT = 0,
    @ModuleType NVARCHAR(30),
    @Name NVARCHAR(120),
    @Slug NVARCHAR(140),
    @Description NVARCHAR(400) = NULL,
    @DisplayOrder INT = 0,
    @IsActive BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CleanSlug NVARCHAR(140) = LOWER(LTRIM(RTRIM(@Slug)));
    IF EXISTS (SELECT 1 FROM dbo.Categories WHERE ModuleType = @ModuleType AND Slug = @CleanSlug AND Id <> @Id)
    BEGIN
        THROW 50001, N'A category with this slug already exists in the selected module.', 1;
    END

    IF @Id > 0
    BEGIN
        UPDATE dbo.Categories
        SET ModuleType = @ModuleType,
            Name = LTRIM(RTRIM(@Name)),
            Slug = @CleanSlug,
            Description = NULLIF(LTRIM(RTRIM(@Description)), N''),
            DisplayOrder = @DisplayOrder,
            IsActive = @IsActive,
            UpdatedAt = SYSUTCDATETIME()
        WHERE Id = @Id;

        SELECT @Id AS SavedId;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.Categories (ModuleType, Name, Slug, Description, DisplayOrder, IsActive)
        VALUES (@ModuleType, LTRIM(RTRIM(@Name)), @CleanSlug, NULLIF(LTRIM(RTRIM(@Description)), N''), @DisplayOrder, @IsActive);

        SELECT CAST(SCOPE_IDENTITY() AS INT) AS SavedId;
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Category_Delete
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.Therapies WHERE CategoryId = @Id)
       OR EXISTS (SELECT 1 FROM dbo.Treatments WHERE CategoryId = @Id)
       OR EXISTS (SELECT 1 FROM dbo.BlogPosts WHERE CategoryId = @Id)
       OR EXISTS (SELECT 1 FROM dbo.Products WHERE CategoryId = @Id)
    BEGIN
        THROW 50002, N'Cannot delete this category because items are assigned to it. Reassign or deactivate it instead.', 1;
    END

    DELETE FROM dbo.Categories WHERE Id = @Id;
END
GO

-- ----------------------------------------------------------------------------
-- 3. Therapies
-- ----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.usp_Admin_Therapy_GetList
    @SearchTerm NVARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Search NVARCHAR(154) = CASE WHEN NULLIF(LTRIM(RTRIM(@SearchTerm)), N'') IS NULL THEN NULL ELSE N'%' + LTRIM(RTRIM(@SearchTerm)) + N'%' END;

    SELECT
        th.Id, th.CategoryId, c.Name AS CategoryName, th.Title, th.Slug,
        th.ShortSummary, th.PricePerSitting, th.DurationText, th.ImageUrl,
        th.IsFeaturedDaily, th.DisplayOrder, th.IsActive, th.UpdatedAt, th.CreatedAt
    FROM dbo.Therapies th
    INNER JOIN dbo.Categories c ON c.Id = th.CategoryId
    WHERE (@Search IS NULL OR th.Title LIKE @Search OR c.Name LIKE @Search OR th.Slug LIKE @Search)
    ORDER BY th.DisplayOrder, th.Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Therapy_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id, CategoryId, Title, Slug, ShortSummary, Description,
        HowItIsDone, Suitability, Precautions, Benefits,
        PricePerSitting, DurationText, ImageUrl, IconKey,
        IsFeaturedDaily, DisplayOrder, IsActive
    FROM dbo.Therapies
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Therapy_Save
    @Id INT = 0,
    @CategoryId INT,
    @Title NVARCHAR(160),
    @Slug NVARCHAR(180),
    @ShortSummary NVARCHAR(400),
    @Description NVARCHAR(MAX),
    @HowItIsDone NVARCHAR(MAX) = NULL,
    @Suitability NVARCHAR(MAX) = NULL,
    @Precautions NVARCHAR(MAX) = NULL,
    @Benefits NVARCHAR(MAX) = NULL,
    @PricePerSitting DECIMAL(10, 2),
    @DurationText NVARCHAR(60),
    @ImageUrl NVARCHAR(300) = NULL,
    @IconKey NVARCHAR(60) = NULL,
    @IsFeaturedDaily BIT = 0,
    @DisplayOrder INT = 0,
    @IsActive BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CleanSlug NVARCHAR(180) = LOWER(LTRIM(RTRIM(@Slug)));
    IF EXISTS (SELECT 1 FROM dbo.Therapies WHERE Slug = @CleanSlug AND Id <> @Id)
    BEGIN
        THROW 50001, N'A therapy with this URL slug already exists.', 1;
    END

    IF @Id > 0
    BEGIN
        UPDATE dbo.Therapies
        SET CategoryId = @CategoryId,
            Title = LTRIM(RTRIM(@Title)),
            Slug = @CleanSlug,
            ShortSummary = LTRIM(RTRIM(@ShortSummary)),
            Description = LTRIM(RTRIM(@Description)),
            HowItIsDone = NULLIF(LTRIM(RTRIM(@HowItIsDone)), N''),
            Suitability = NULLIF(LTRIM(RTRIM(@Suitability)), N''),
            Precautions = NULLIF(LTRIM(RTRIM(@Precautions)), N''),
            Benefits = NULLIF(LTRIM(RTRIM(@Benefits)), N''),
            PricePerSitting = @PricePerSitting,
            DurationText = LTRIM(RTRIM(@DurationText)),
            ImageUrl = NULLIF(LTRIM(RTRIM(@ImageUrl)), N''),
            IconKey = NULLIF(LTRIM(RTRIM(@IconKey)), N''),
            IsFeaturedDaily = @IsFeaturedDaily,
            DisplayOrder = @DisplayOrder,
            IsActive = @IsActive,
            UpdatedAt = SYSUTCDATETIME()
        WHERE Id = @Id;

        SELECT @Id AS SavedId;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.Therapies
        (CategoryId, Title, Slug, ShortSummary, Description, HowItIsDone, Suitability, Precautions, Benefits, PricePerSitting, DurationText, ImageUrl, IconKey, IsFeaturedDaily, DisplayOrder, IsActive)
        VALUES
        (@CategoryId, LTRIM(RTRIM(@Title)), @CleanSlug, LTRIM(RTRIM(@ShortSummary)), LTRIM(RTRIM(@Description)),
         NULLIF(LTRIM(RTRIM(@HowItIsDone)), N''), NULLIF(LTRIM(RTRIM(@Suitability)), N''),
         NULLIF(LTRIM(RTRIM(@Precautions)), N''), NULLIF(LTRIM(RTRIM(@Benefits)), N''),
         @PricePerSitting, LTRIM(RTRIM(@DurationText)), NULLIF(LTRIM(RTRIM(@ImageUrl)), N''),
         NULLIF(LTRIM(RTRIM(@IconKey)), N''), @IsFeaturedDaily, @DisplayOrder, @IsActive);

        SELECT CAST(SCOPE_IDENTITY() AS INT) AS SavedId;
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Therapy_Delete
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Therapies WHERE Id = @Id;
END
GO

-- ----------------------------------------------------------------------------
-- 4. Treatments
-- ----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.usp_Admin_Treatment_GetList
    @SearchTerm NVARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Search NVARCHAR(154) = CASE WHEN NULLIF(LTRIM(RTRIM(@SearchTerm)), N'') IS NULL THEN NULL ELSE N'%' + LTRIM(RTRIM(@SearchTerm)) + N'%' END;

    SELECT
        tr.Id, tr.CategoryId, c.Name AS CategoryName, tr.Title, tr.Slug,
        tr.ShortSummary, tr.StartingPrice, tr.ImageUrl,
        tr.IsFeaturedTop, tr.DisplayOrder, tr.IsActive, tr.UpdatedAt, tr.CreatedAt
    FROM dbo.Treatments tr
    INNER JOIN dbo.Categories c ON c.Id = tr.CategoryId
    WHERE (@Search IS NULL OR tr.Title LIKE @Search OR c.Name LIKE @Search OR tr.Slug LIKE @Search)
    ORDER BY tr.DisplayOrder, tr.Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Treatment_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id, CategoryId, Title, Slug, ShortSummary, SymptomsOverview,
        TreatmentApproach, DietAndLifestyle, StartingPrice, ImageUrl,
        IsFeaturedTop, DisplayOrder, IsActive
    FROM dbo.Treatments
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Treatment_Save
    @Id INT = 0,
    @CategoryId INT,
    @Title NVARCHAR(160),
    @Slug NVARCHAR(180),
    @ShortSummary NVARCHAR(400),
    @SymptomsOverview NVARCHAR(MAX) = NULL,
    @TreatmentApproach NVARCHAR(MAX),
    @DietAndLifestyle NVARCHAR(MAX) = NULL,
    @StartingPrice DECIMAL(10, 2) = NULL,
    @ImageUrl NVARCHAR(300) = NULL,
    @IsFeaturedTop BIT = 0,
    @DisplayOrder INT = 0,
    @IsActive BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CleanSlug NVARCHAR(180) = LOWER(LTRIM(RTRIM(@Slug)));
    IF EXISTS (SELECT 1 FROM dbo.Treatments WHERE Slug = @CleanSlug AND Id <> @Id)
    BEGIN
        THROW 50001, N'A treatment program with this URL slug already exists.', 1;
    END

    IF @Id > 0
    BEGIN
        UPDATE dbo.Treatments
        SET CategoryId = @CategoryId,
            Title = LTRIM(RTRIM(@Title)),
            Slug = @CleanSlug,
            ShortSummary = LTRIM(RTRIM(@ShortSummary)),
            SymptomsOverview = NULLIF(LTRIM(RTRIM(@SymptomsOverview)), N''),
            TreatmentApproach = LTRIM(RTRIM(@TreatmentApproach)),
            DietAndLifestyle = NULLIF(LTRIM(RTRIM(@DietAndLifestyle)), N''),
            StartingPrice = @StartingPrice,
            ImageUrl = NULLIF(LTRIM(RTRIM(@ImageUrl)), N''),
            IsFeaturedTop = @IsFeaturedTop,
            DisplayOrder = @DisplayOrder,
            IsActive = @IsActive,
            UpdatedAt = SYSUTCDATETIME()
        WHERE Id = @Id;

        SELECT @Id AS SavedId;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.Treatments
        (CategoryId, Title, Slug, ShortSummary, SymptomsOverview, TreatmentApproach, DietAndLifestyle, StartingPrice, ImageUrl, IsFeaturedTop, DisplayOrder, IsActive)
        VALUES
        (@CategoryId, LTRIM(RTRIM(@Title)), @CleanSlug, LTRIM(RTRIM(@ShortSummary)),
         NULLIF(LTRIM(RTRIM(@SymptomsOverview)), N''), LTRIM(RTRIM(@TreatmentApproach)),
         NULLIF(LTRIM(RTRIM(@DietAndLifestyle)), N''), @StartingPrice,
         NULLIF(LTRIM(RTRIM(@ImageUrl)), N''), @IsFeaturedTop, @DisplayOrder, @IsActive);

        SELECT CAST(SCOPE_IDENTITY() AS INT) AS SavedId;
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Treatment_Delete
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Treatments WHERE Id = @Id;
END
GO

-- ----------------------------------------------------------------------------
-- 5. Doctors
-- ----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.usp_Admin_Doctor_GetList
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id, FullName, Slug, Qualification, Specialization, City,
        ExperienceYears, Bio, ConsultationTiming, PhotoUrl,
        IsFeatured, DisplayOrder, IsActive, CreatedAt, UpdatedAt
    FROM dbo.Doctors
    ORDER BY DisplayOrder, Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Doctor_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id, FullName, Slug, Qualification, Specialization, City,
        ExperienceYears, Bio, ConsultationTiming, PhotoUrl,
        IsFeatured, DisplayOrder, IsActive
    FROM dbo.Doctors
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Doctor_Save
    @Id INT = 0,
    @FullName NVARCHAR(150),
    @Slug NVARCHAR(170),
    @Qualification NVARCHAR(180),
    @Specialization NVARCHAR(180),
    @City NVARCHAR(80),
    @ExperienceYears INT = 0,
    @Bio NVARCHAR(MAX) = NULL,
    @ConsultationTiming NVARCHAR(120) = NULL,
    @PhotoUrl NVARCHAR(300) = NULL,
    @IsFeatured BIT = 0,
    @DisplayOrder INT = 0,
    @IsActive BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CleanSlug NVARCHAR(170) = LOWER(LTRIM(RTRIM(@Slug)));
    IF EXISTS (SELECT 1 FROM dbo.Doctors WHERE Slug = @CleanSlug AND Id <> @Id)
    BEGIN
        THROW 50001, N'A doctor profile with this URL slug already exists.', 1;
    END

    IF @Id > 0
    BEGIN
        UPDATE dbo.Doctors
        SET FullName = LTRIM(RTRIM(@FullName)),
            Slug = @CleanSlug,
            Qualification = LTRIM(RTRIM(@Qualification)),
            Specialization = LTRIM(RTRIM(@Specialization)),
            City = LTRIM(RTRIM(@City)),
            ExperienceYears = @ExperienceYears,
            Bio = NULLIF(LTRIM(RTRIM(@Bio)), N''),
            ConsultationTiming = NULLIF(LTRIM(RTRIM(@ConsultationTiming)), N''),
            PhotoUrl = NULLIF(LTRIM(RTRIM(@PhotoUrl)), N''),
            IsFeatured = @IsFeatured,
            DisplayOrder = @DisplayOrder,
            IsActive = @IsActive,
            UpdatedAt = SYSUTCDATETIME()
        WHERE Id = @Id;

        SELECT @Id AS SavedId;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.Doctors
        (FullName, Slug, Qualification, Specialization, City, ExperienceYears, Bio, ConsultationTiming, PhotoUrl, IsFeatured, DisplayOrder, IsActive)
        VALUES
        (LTRIM(RTRIM(@FullName)), @CleanSlug, LTRIM(RTRIM(@Qualification)), LTRIM(RTRIM(@Specialization)),
         LTRIM(RTRIM(@City)), @ExperienceYears, NULLIF(LTRIM(RTRIM(@Bio)), N''),
         NULLIF(LTRIM(RTRIM(@ConsultationTiming)), N''), NULLIF(LTRIM(RTRIM(@PhotoUrl)), N''),
         @IsFeatured, @DisplayOrder, @IsActive);

        SELECT CAST(SCOPE_IDENTITY() AS INT) AS SavedId;
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Doctor_Delete
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Doctors WHERE Id = @Id;
END
GO

-- ----------------------------------------------------------------------------
-- 6. Blog Posts
-- ----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.usp_Admin_Blog_GetList
    @SearchTerm NVARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Search NVARCHAR(154) = CASE WHEN NULLIF(LTRIM(RTRIM(@SearchTerm)), N'') IS NULL THEN NULL ELSE N'%' + LTRIM(RTRIM(@SearchTerm)) + N'%' END;

    SELECT
        b.Id, b.CategoryId, c.Name AS CategoryName, b.Title, b.Slug,
        b.LanguageCode, b.AuthorName, b.PublishedDate, b.ReadMinutes,
        b.ImageUrl, b.IsEditorsPick, b.IsFeaturedHome, b.IsActive, b.UpdatedAt
    FROM dbo.BlogPosts b
    INNER JOIN dbo.Categories c ON c.Id = b.CategoryId
    WHERE (@Search IS NULL OR b.Title LIKE @Search OR c.Name LIKE @Search OR b.AuthorName LIKE @Search)
    ORDER BY b.PublishedDate DESC, b.Id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Blog_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id, CategoryId, Title, Slug, LanguageCode, Excerpt,
        AtAGlance, ContentHtml, AuthorName, PublishedDate,
        ReadMinutes, ImageUrl, IsEditorsPick, IsFeaturedHome, IsActive
    FROM dbo.BlogPosts
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Blog_Save
    @Id INT = 0,
    @CategoryId INT,
    @Title NVARCHAR(250),
    @Slug NVARCHAR(220),
    @LanguageCode NVARCHAR(10) = N'en',
    @Excerpt NVARCHAR(500),
    @AtAGlance NVARCHAR(1000) = NULL,
    @ContentHtml NVARCHAR(MAX),
    @AuthorName NVARCHAR(120),
    @PublishedDate DATE,
    @ReadMinutes INT = 5,
    @ImageUrl NVARCHAR(300) = NULL,
    @IsEditorsPick BIT = 0,
    @IsFeaturedHome BIT = 0,
    @IsActive BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CleanSlug NVARCHAR(220) = LOWER(LTRIM(RTRIM(@Slug)));
    IF EXISTS (SELECT 1 FROM dbo.BlogPosts WHERE Slug = @CleanSlug AND Id <> @Id)
    BEGIN
        THROW 50001, N'An article with this URL slug already exists.', 1;
    END

    IF @Id > 0
    BEGIN
        UPDATE dbo.BlogPosts
        SET CategoryId = @CategoryId,
            Title = LTRIM(RTRIM(@Title)),
            Slug = @CleanSlug,
            LanguageCode = @LanguageCode,
            Excerpt = LTRIM(RTRIM(@Excerpt)),
            AtAGlance = NULLIF(LTRIM(RTRIM(@AtAGlance)), N''),
            ContentHtml = @ContentHtml,
            AuthorName = LTRIM(RTRIM(@AuthorName)),
            PublishedDate = @PublishedDate,
            ReadMinutes = @ReadMinutes,
            ImageUrl = NULLIF(LTRIM(RTRIM(@ImageUrl)), N''),
            IsEditorsPick = @IsEditorsPick,
            IsFeaturedHome = @IsFeaturedHome,
            IsActive = @IsActive,
            UpdatedAt = SYSUTCDATETIME()
        WHERE Id = @Id;

        SELECT @Id AS SavedId;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.BlogPosts
        (CategoryId, Title, Slug, LanguageCode, Excerpt, AtAGlance, ContentHtml, AuthorName, PublishedDate, ReadMinutes, ImageUrl, IsEditorsPick, IsFeaturedHome, IsActive)
        VALUES
        (@CategoryId, LTRIM(RTRIM(@Title)), @CleanSlug, @LanguageCode, LTRIM(RTRIM(@Excerpt)),
         NULLIF(LTRIM(RTRIM(@AtAGlance)), N''), @ContentHtml, LTRIM(RTRIM(@AuthorName)),
         @PublishedDate, @ReadMinutes, NULLIF(LTRIM(RTRIM(@ImageUrl)), N''),
         @IsEditorsPick, @IsFeaturedHome, @IsActive);

        SELECT CAST(SCOPE_IDENTITY() AS INT) AS SavedId;
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Blog_Delete
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.BlogPosts WHERE Id = @Id;
END
GO

-- ----------------------------------------------------------------------------
-- 7. Testimonials
-- ----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.usp_Admin_Testimonial_GetList
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id, PatientName, ConditionTreated, Rating, ReviewText,
        SourcePlatform, ReviewDateLabel, IsFeaturedHome, DisplayOrder, IsActive
    FROM dbo.Testimonials
    ORDER BY DisplayOrder, Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Testimonial_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id, PatientName, ConditionTreated, Rating, ReviewText,
        SourcePlatform, ReviewDateLabel, IsFeaturedHome, DisplayOrder, IsActive
    FROM dbo.Testimonials
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Testimonial_Save
    @Id INT = 0,
    @PatientName NVARCHAR(120),
    @ConditionTreated NVARCHAR(140) = NULL,
    @Rating TINYINT = 5,
    @ReviewText NVARCHAR(1500),
    @SourcePlatform NVARCHAR(50) = N'Google',
    @ReviewDateLabel NVARCHAR(40) = NULL,
    @IsFeaturedHome BIT = 1,
    @DisplayOrder INT = 0,
    @IsActive BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    IF @Id > 0
    BEGIN
        UPDATE dbo.Testimonials
        SET PatientName = LTRIM(RTRIM(@PatientName)),
            ConditionTreated = NULLIF(LTRIM(RTRIM(@ConditionTreated)), N''),
            Rating = @Rating,
            ReviewText = LTRIM(RTRIM(@ReviewText)),
            SourcePlatform = LTRIM(RTRIM(@SourcePlatform)),
            ReviewDateLabel = NULLIF(LTRIM(RTRIM(@ReviewDateLabel)), N''),
            IsFeaturedHome = @IsFeaturedHome,
            DisplayOrder = @DisplayOrder,
            IsActive = @IsActive,
            UpdatedAt = SYSUTCDATETIME()
        WHERE Id = @Id;

        SELECT @Id AS SavedId;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.Testimonials
        (PatientName, ConditionTreated, Rating, ReviewText, SourcePlatform, ReviewDateLabel, IsFeaturedHome, DisplayOrder, IsActive)
        VALUES
        (LTRIM(RTRIM(@PatientName)), NULLIF(LTRIM(RTRIM(@ConditionTreated)), N''), @Rating,
         LTRIM(RTRIM(@ReviewText)), LTRIM(RTRIM(@SourcePlatform)),
         NULLIF(LTRIM(RTRIM(@ReviewDateLabel)), N''), @IsFeaturedHome, @DisplayOrder, @IsActive);

        SELECT CAST(SCOPE_IDENTITY() AS INT) AS SavedId;
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Testimonial_Delete
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Testimonials WHERE Id = @Id;
END
GO

-- ----------------------------------------------------------------------------
-- 8. Shop Products
-- ----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.usp_Admin_Product_GetList
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.Id, p.CategoryId, c.Name AS CategoryName, p.Name, p.Slug,
        p.Price, p.Mrp, p.PackSize, p.ImageUrl, p.InStock, p.DisplayOrder, p.IsActive
    FROM dbo.Products p
    INNER JOIN dbo.Categories c ON c.Id = p.CategoryId
    ORDER BY p.DisplayOrder, p.Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Product_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id, CategoryId, Name, Slug, ShortSummary, Description,
        KeyIngredients, DosageNote, Price, Mrp, PackSize, ImageUrl,
        InStock, DisplayOrder, IsActive
    FROM dbo.Products
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Product_Save
    @Id INT = 0,
    @CategoryId INT,
    @Name NVARCHAR(160),
    @Slug NVARCHAR(180),
    @ShortSummary NVARCHAR(400),
    @Description NVARCHAR(MAX),
    @KeyIngredients NVARCHAR(500) = NULL,
    @DosageNote NVARCHAR(300) = NULL,
    @Price DECIMAL(10, 2),
    @Mrp DECIMAL(10, 2) = NULL,
    @PackSize NVARCHAR(60) = NULL,
    @ImageUrl NVARCHAR(300) = NULL,
    @InStock BIT = 1,
    @DisplayOrder INT = 0,
    @IsActive BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @CleanSlug NVARCHAR(180) = LOWER(LTRIM(RTRIM(@Slug)));
    IF EXISTS (SELECT 1 FROM dbo.Products WHERE Slug = @CleanSlug AND Id <> @Id)
    BEGIN
        THROW 50001, N'A product with this URL slug already exists.', 1;
    END

    IF @Id > 0
    BEGIN
        UPDATE dbo.Products
        SET CategoryId = @CategoryId,
            Name = LTRIM(RTRIM(@Name)),
            Slug = @CleanSlug,
            ShortSummary = LTRIM(RTRIM(@ShortSummary)),
            Description = LTRIM(RTRIM(@Description)),
            KeyIngredients = NULLIF(LTRIM(RTRIM(@KeyIngredients)), N''),
            DosageNote = NULLIF(LTRIM(RTRIM(@DosageNote)), N''),
            Price = @Price,
            Mrp = @Mrp,
            PackSize = NULLIF(LTRIM(RTRIM(@PackSize)), N''),
            ImageUrl = NULLIF(LTRIM(RTRIM(@ImageUrl)), N''),
            InStock = @InStock,
            DisplayOrder = @DisplayOrder,
            IsActive = @IsActive,
            UpdatedAt = SYSUTCDATETIME()
        WHERE Id = @Id;

        SELECT @Id AS SavedId;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.Products
        (CategoryId, Name, Slug, ShortSummary, Description, KeyIngredients, DosageNote, Price, Mrp, PackSize, ImageUrl, InStock, DisplayOrder, IsActive)
        VALUES
        (@CategoryId, LTRIM(RTRIM(@Name)), @CleanSlug, LTRIM(RTRIM(@ShortSummary)), LTRIM(RTRIM(@Description)),
         NULLIF(LTRIM(RTRIM(@KeyIngredients)), N''), NULLIF(LTRIM(RTRIM(@DosageNote)), N''),
         @Price, @Mrp, NULLIF(LTRIM(RTRIM(@PackSize)), N''), NULLIF(LTRIM(RTRIM(@ImageUrl)), N''),
         @InStock, @DisplayOrder, @IsActive);

        SELECT CAST(SCOPE_IDENTITY() AS INT) AS SavedId;
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Product_Delete
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Products WHERE Id = @Id;
END
GO

-- ----------------------------------------------------------------------------
-- 9. FAQs
-- ----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.usp_Admin_Faq_GetList
    @ModuleType NVARCHAR(30) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @Mod NVARCHAR(30) = NULLIF(LTRIM(RTRIM(@ModuleType)), N'');

    SELECT Id, ModuleType, ReferenceId, Question, Answer, DisplayOrder, IsActive
    FROM dbo.Faqs
    WHERE (@Mod IS NULL OR ModuleType = @Mod)
    ORDER BY ModuleType, DisplayOrder, Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Faq_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, ModuleType, ReferenceId, Question, Answer, DisplayOrder, IsActive
    FROM dbo.Faqs
    WHERE Id = @Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Faq_Save
    @Id INT = 0,
    @ModuleType NVARCHAR(30),
    @ReferenceId INT = NULL,
    @Question NVARCHAR(400),
    @Answer NVARCHAR(MAX),
    @DisplayOrder INT = 0,
    @IsActive BIT = 1
AS
BEGIN
    SET NOCOUNT ON;

    IF @Id > 0
    BEGIN
        UPDATE dbo.Faqs
        SET ModuleType = @ModuleType,
            ReferenceId = @ReferenceId,
            Question = LTRIM(RTRIM(@Question)),
            Answer = LTRIM(RTRIM(@Answer)),
            DisplayOrder = @DisplayOrder,
            IsActive = @IsActive,
            UpdatedAt = SYSUTCDATETIME()
        WHERE Id = @Id;

        SELECT @Id AS SavedId;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.Faqs (ModuleType, ReferenceId, Question, Answer, DisplayOrder, IsActive)
        VALUES (@ModuleType, @ReferenceId, LTRIM(RTRIM(@Question)), LTRIM(RTRIM(@Answer)), @DisplayOrder, @IsActive);

        SELECT CAST(SCOPE_IDENTITY() AS INT) AS SavedId;
    END
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_Faq_Delete
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Faqs WHERE Id = @Id;
END
GO

-- ----------------------------------------------------------------------------
-- 10. Site Settings
-- ----------------------------------------------------------------------------
CREATE OR ALTER PROCEDURE dbo.usp_Admin_SiteSetting_GetList
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, SettingKey, SettingValue, Description, UpdatedAt
    FROM dbo.SiteSettings
    ORDER BY Id ASC;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Admin_SiteSetting_Save
    @SettingKey NVARCHAR(80),
    @SettingValue NVARCHAR(1000)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.SiteSettings WHERE SettingKey = @SettingKey)
    BEGIN
        UPDATE dbo.SiteSettings
        SET SettingValue = @SettingValue,
            UpdatedAt = SYSUTCDATETIME()
        WHERE SettingKey = @SettingKey;
    END
    ELSE
    BEGIN
        INSERT INTO dbo.SiteSettings (SettingKey, SettingValue)
        VALUES (@SettingKey, @SettingValue);
    END
END
GO
