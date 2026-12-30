USE [CYHAarogyamDb];
GO

-- ============================================================================
-- Doctors, Blog, Testimonials, Shop & Consultation Stored Procedures
-- ============================================================================

CREATE OR ALTER PROCEDURE dbo.usp_Doctor_GetList
    @SearchTerm NVARCHAR(150) = NULL,
    @City NVARCHAR(80) = NULL,
    @PageNumber INT = 1,
    @PageSize INT = 12
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1 OR @PageSize > 100 SET @PageSize = 12;

    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;
    DECLARE @Search NVARCHAR(154) = CASE WHEN NULLIF(LTRIM(RTRIM(@SearchTerm)), N'') IS NULL THEN NULL ELSE N'%' + LTRIM(RTRIM(@SearchTerm)) + N'%' END;
    DECLARE @CityFilter NVARCHAR(80) = NULLIF(LTRIM(RTRIM(@City)), N'');

    SELECT
        Id, FullName, Slug, Qualification, Specialization, City,
        ExperienceYears, Bio, ConsultationTiming, PhotoUrl, IsFeatured, DisplayOrder
    FROM dbo.Doctors
    WHERE IsActive = 1
      AND (@CityFilter IS NULL OR City = @CityFilter)
      AND (@Search IS NULL OR FullName LIKE @Search OR Slug LIKE @Search OR Specialization LIKE @Search OR Qualification LIKE @Search)
    ORDER BY DisplayOrder, Id
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

    SELECT COUNT(1) AS TotalCount
    FROM dbo.Doctors
    WHERE IsActive = 1
      AND (@CityFilter IS NULL OR City = @CityFilter)
      AND (@Search IS NULL OR FullName LIKE @Search OR Slug LIKE @Search OR Specialization LIKE @Search OR Qualification LIKE @Search);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Doctor_GetBySlug
    @Slug NVARCHAR(170)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id, FullName, Slug, Qualification, Specialization, City,
        ExperienceYears, Bio, ConsultationTiming, PhotoUrl, IsFeatured
    FROM dbo.Doctors
    WHERE Slug = @Slug AND IsActive = 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Blog_GetList
    @CategorySlug NVARCHAR(140) = NULL,
    @LanguageCode NVARCHAR(10) = NULL,
    @SearchTerm NVARCHAR(150) = NULL,
    @PageNumber INT = 1,
    @PageSize INT = 12
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1 OR @PageSize > 100 SET @PageSize = 12;

    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;
    DECLARE @Search NVARCHAR(154) = CASE WHEN NULLIF(LTRIM(RTRIM(@SearchTerm)), N'') IS NULL THEN NULL ELSE N'%' + LTRIM(RTRIM(@SearchTerm)) + N'%' END;
    DECLARE @CatSlug NVARCHAR(140) = NULLIF(LTRIM(RTRIM(@CategorySlug)), N'');
    DECLARE @Lang NVARCHAR(10) = NULLIF(LTRIM(RTRIM(@LanguageCode)), N'');

    SELECT
        b.Id, b.CategoryId, c.Name AS CategoryName, c.Slug AS CategorySlug,
        b.Title, b.Slug, b.LanguageCode, b.Excerpt, b.AuthorName,
        b.PublishedDate, b.ReadMinutes, b.ImageUrl, b.IsEditorsPick
    FROM dbo.BlogPosts b
    INNER JOIN dbo.Categories c ON c.Id = b.CategoryId
    WHERE b.IsActive = 1
      AND (@CatSlug IS NULL OR c.Slug = @CatSlug)
      AND (@Lang IS NULL OR b.LanguageCode = @Lang)
      AND (@Search IS NULL OR b.Title LIKE @Search OR b.Excerpt LIKE @Search OR c.Name LIKE @Search)
    ORDER BY b.IsEditorsPick DESC, b.PublishedDate DESC, b.Id DESC
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

    SELECT COUNT(1) AS TotalCount
    FROM dbo.BlogPosts b
    INNER JOIN dbo.Categories c ON c.Id = b.CategoryId
    WHERE b.IsActive = 1
      AND (@CatSlug IS NULL OR c.Slug = @CatSlug)
      AND (@Lang IS NULL OR b.LanguageCode = @Lang)
      AND (@Search IS NULL OR b.Title LIKE @Search OR b.Excerpt LIKE @Search OR c.Name LIKE @Search);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Blog_GetBySlug
    @Slug NVARCHAR(220)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @BlogId INT;
    DECLARE @CategoryId INT;

    SELECT @BlogId = Id, @CategoryId = CategoryId
    FROM dbo.BlogPosts
    WHERE Slug = @Slug AND IsActive = 1;

    -- Result Set 1: Blog Article
    SELECT
        b.Id, b.CategoryId, c.Name AS CategoryName, c.Slug AS CategorySlug,
        b.Title, b.Slug, b.LanguageCode, b.Excerpt, b.AtAGlance, b.ContentHtml,
        b.AuthorName, b.PublishedDate, b.ReadMinutes, b.ImageUrl, b.IsEditorsPick
    FROM dbo.BlogPosts b
    INNER JOIN dbo.Categories c ON c.Id = b.CategoryId
    WHERE b.Id = @BlogId;

    -- Result Set 2: Related Articles
    SELECT TOP (3)
        b.Id, b.CategoryId, c.Name AS CategoryName, c.Slug AS CategorySlug,
        b.Title, b.Slug, b.LanguageCode, b.Excerpt, b.AuthorName,
        b.PublishedDate, b.ReadMinutes, b.ImageUrl
    FROM dbo.BlogPosts b
    INNER JOIN dbo.Categories c ON c.Id = b.CategoryId
    WHERE b.IsActive = 1 AND b.Id <> ISNULL(@BlogId, 0) AND b.CategoryId = @CategoryId
    ORDER BY b.PublishedDate DESC, b.Id DESC;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Testimonial_GetList
    @PageNumber INT = 1,
    @PageSize INT = 20
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1 OR @PageSize > 100 SET @PageSize = 20;

    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;

    SELECT
        Id, PatientName, ConditionTreated, Rating, ReviewText,
        SourcePlatform, ReviewDateLabel, IsFeaturedHome, DisplayOrder
    FROM dbo.Testimonials
    WHERE IsActive = 1
    ORDER BY DisplayOrder, Id
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

    SELECT COUNT(1) AS TotalCount
    FROM dbo.Testimonials
    WHERE IsActive = 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Product_GetList
    @CategorySlug NVARCHAR(140) = NULL,
    @SearchTerm NVARCHAR(150) = NULL,
    @PageNumber INT = 1,
    @PageSize INT = 12
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1 OR @PageSize > 100 SET @PageSize = 12;

    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;
    DECLARE @Search NVARCHAR(154) = CASE WHEN NULLIF(LTRIM(RTRIM(@SearchTerm)), N'') IS NULL THEN NULL ELSE N'%' + LTRIM(RTRIM(@SearchTerm)) + N'%' END;
    DECLARE @CatSlug NVARCHAR(140) = NULLIF(LTRIM(RTRIM(@CategorySlug)), N'');

    SELECT
        p.Id, p.CategoryId, c.Name AS CategoryName, c.Slug AS CategorySlug,
        p.Name, p.Slug, p.ShortSummary, p.Price, p.Mrp, p.PackSize,
        p.ImageUrl, p.InStock, p.DisplayOrder
    FROM dbo.Products p
    INNER JOIN dbo.Categories c ON c.Id = p.CategoryId
    WHERE p.IsActive = 1
      AND (@CatSlug IS NULL OR c.Slug = @CatSlug)
      AND (@Search IS NULL OR p.Name LIKE @Search OR p.ShortSummary LIKE @Search OR p.KeyIngredients LIKE @Search)
    ORDER BY p.DisplayOrder, p.Id
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

    SELECT COUNT(1) AS TotalCount
    FROM dbo.Products p
    INNER JOIN dbo.Categories c ON c.Id = p.CategoryId
    WHERE p.IsActive = 1
      AND (@CatSlug IS NULL OR c.Slug = @CatSlug)
      AND (@Search IS NULL OR p.Name LIKE @Search OR p.ShortSummary LIKE @Search OR p.KeyIngredients LIKE @Search);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Product_GetBySlug
    @Slug NVARCHAR(180)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.Id, p.CategoryId, c.Name AS CategoryName, c.Slug AS CategorySlug,
        p.Name, p.Slug, p.ShortSummary, p.Description, p.KeyIngredients,
        p.DosageNote, p.Price, p.Mrp, p.PackSize, p.ImageUrl, p.InStock
    FROM dbo.Products p
    INNER JOIN dbo.Categories c ON c.Id = p.CategoryId
    WHERE p.Slug = @Slug AND p.IsActive = 1;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Consultation_Create
    @FullName NVARCHAR(150),
    @PhoneNumber NVARCHAR(25),
    @Email NVARCHAR(150) = NULL,
    @City NVARCHAR(80) = NULL,
    @PreferredMode NVARCHAR(30) = N'In-Person',
    @PreferredDate DATE = NULL,
    @InterestModule NVARCHAR(40) = NULL,
    @InterestTitle NVARCHAR(160) = NULL,
    @HealthConcern NVARCHAR(1000) = NULL,
    @SourceChannel NVARCHAR(30) = N'Web'
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TempCode NVARCHAR(30) = N'TMP-' + REPLACE(CONVERT(NVARCHAR(36), NEWID()), N'-', N'');
    DECLARE @NewId INT;
    DECLARE @BookingCode NVARCHAR(30);

    INSERT INTO dbo.ConsultationRequests
    (
        BookingCode, FullName, PhoneNumber, Email, City,
        PreferredMode, PreferredDate, InterestModule, InterestTitle,
        HealthConcern, SourceChannel, Status
    )
    VALUES
    (
        LEFT(@TempCode, 30),
        LTRIM(RTRIM(@FullName)),
        LTRIM(RTRIM(@PhoneNumber)),
        NULLIF(LTRIM(RTRIM(@Email)), N''),
        NULLIF(LTRIM(RTRIM(@City)), N''),
        ISNULL(NULLIF(LTRIM(RTRIM(@PreferredMode)), N''), N'In-Person'),
        @PreferredDate,
        NULLIF(LTRIM(RTRIM(@InterestModule)), N''),
        NULLIF(LTRIM(RTRIM(@InterestTitle)), N''),
        NULLIF(LTRIM(RTRIM(@HealthConcern)), N''),
        ISNULL(NULLIF(LTRIM(RTRIM(@SourceChannel)), N''), N'Web'),
        N'Pending'
    );

    SET @NewId = SCOPE_IDENTITY();
    SET @BookingCode = N'CYH-' + FORMAT(SYSUTCDATETIME(), 'yyyyMMdd') + N'-' + RIGHT(N'0000' + CAST(@NewId AS NVARCHAR(10)), 4);

    UPDATE dbo.ConsultationRequests
    SET BookingCode = @BookingCode
    WHERE Id = @NewId;

    SELECT
        Id, BookingCode, FullName, PhoneNumber, Email, City,
        PreferredMode, PreferredDate, InterestModule, InterestTitle,
        HealthConcern, SourceChannel, Status, CreatedAt
    FROM dbo.ConsultationRequests
    WHERE Id = @NewId;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Consultation_GetRecent
    @TopCount INT = 50
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@TopCount)
        Id, BookingCode, FullName, PhoneNumber, Email, City,
        PreferredMode, PreferredDate, InterestModule, InterestTitle,
        HealthConcern, SourceChannel, Status, CreatedAt
    FROM dbo.ConsultationRequests
    ORDER BY CreatedAt DESC, Id DESC;
END
GO
