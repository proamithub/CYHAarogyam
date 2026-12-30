USE [CYHAarogyamDb];
GO

-- ============================================================================
-- Common, Home Dashboard & Search Stored Procedures
-- ============================================================================

CREATE OR ALTER PROCEDURE dbo.usp_System_HealthCheck
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        DB_NAME() AS DatabaseName,
        SYSUTCDATETIME() AS UtcTimestamp,
        CAST(1 AS BIT) AS IsHealthy;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_SiteSetting_GetAll
AS
BEGIN
    SET NOCOUNT ON;

    SELECT SettingKey, SettingValue
    FROM dbo.SiteSettings
    ORDER BY SettingKey;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Category_GetByModule
    @ModuleType NVARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, ModuleType, Name, Slug, Description, DisplayOrder
    FROM dbo.Categories
    WHERE IsActive = 1 AND ModuleType = @ModuleType
    ORDER BY DisplayOrder, Name;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Faq_GetByModule
    @ModuleType NVARCHAR(30),
    @ReferenceId INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT Id, ModuleType, ReferenceId, Question, Answer, DisplayOrder
    FROM dbo.Faqs
    WHERE IsActive = 1
      AND ModuleType = @ModuleType
      AND (@ReferenceId IS NULL OR ReferenceId = @ReferenceId)
    ORDER BY DisplayOrder, Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Home_GetDashboardData
AS
BEGIN
    SET NOCOUNT ON;

    -- Result Set 1: Site Settings
    SELECT SettingKey, SettingValue
    FROM dbo.SiteSettings;

    -- Result Set 2: Top Featured Treatments (8 cards)
    SELECT TOP (8)
        t.Id, t.CategoryId, c.Name AS CategoryName, c.Slug AS CategorySlug,
        t.Title, t.Slug, t.ShortSummary, t.StartingPrice, t.ImageUrl, t.DisplayOrder
    FROM dbo.Treatments t
    INNER JOIN dbo.Categories c ON c.Id = t.CategoryId
    WHERE t.IsActive = 1 AND t.IsFeaturedTop = 1
    ORDER BY t.DisplayOrder, t.Id;

    -- Result Set 3: Daily Panchakarma & Featured Therapies (up to 10 cards)
    SELECT TOP (10)
        th.Id, th.CategoryId, c.Name AS CategoryName, c.Slug AS CategorySlug,
        th.Title, th.Slug, th.ShortSummary, th.PricePerSitting, th.DurationText,
        th.ImageUrl, th.IconKey, th.DisplayOrder
    FROM dbo.Therapies th
    INNER JOIN dbo.Categories c ON c.Id = th.CategoryId
    WHERE th.IsActive = 1 AND th.IsFeaturedDaily = 1
    ORDER BY th.DisplayOrder, th.Id;

    -- Result Set 4: Featured Patient Reviews
    SELECT TOP (8)
        Id, PatientName, ConditionTreated, Rating, ReviewText,
        SourcePlatform, ReviewDateLabel, DisplayOrder
    FROM dbo.Testimonials
    WHERE IsActive = 1 AND IsFeaturedHome = 1
    ORDER BY DisplayOrder, Id;

    -- Result Set 5: Latest Featured Blogs (3 cards)
    SELECT TOP (3)
        b.Id, b.CategoryId, c.Name AS CategoryName, c.Slug AS CategorySlug,
        b.Title, b.Slug, b.LanguageCode, b.Excerpt, b.AuthorName,
        b.PublishedDate, b.ReadMinutes, b.ImageUrl
    FROM dbo.BlogPosts b
    INNER JOIN dbo.Categories c ON c.Id = b.CategoryId
    WHERE b.IsActive = 1 AND b.IsFeaturedHome = 1
    ORDER BY b.PublishedDate DESC, b.Id DESC;

    -- Result Set 6: Home FAQs
    SELECT Id, ModuleType, ReferenceId, Question, Answer, DisplayOrder
    FROM dbo.Faqs
    WHERE IsActive = 1 AND ModuleType = N'Home'
    ORDER BY DisplayOrder, Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Global_Search
    @Query NVARCHAR(150),
    @MaxPerGroup INT = 5
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Term NVARCHAR(154) = N'%' + LTRIM(RTRIM(ISNULL(@Query, N''))) + N'%';

    IF LEN(LTRIM(RTRIM(ISNULL(@Query, N'')))) = 0
    BEGIN
        SELECT TOP (0) N'' AS ItemType, 0 AS Id, N'' AS Title, N'' AS Slug, N'' AS Subtitle, N'' AS CategoryName, CAST(NULL AS DECIMAL(10,2)) AS Price;
        RETURN;
    END

    -- Unified Search Results across Therapies, Treatments, Doctors, Blogs, and Products
    SELECT ItemType, Id, Title, Slug, Subtitle, CategoryName, Price
    FROM (
        SELECT * FROM (
            SELECT TOP (@MaxPerGroup)
                N'Therapy' AS ItemType, th.Id, th.Title, th.Slug, th.ShortSummary AS Subtitle, c.Name AS CategoryName, th.PricePerSitting AS Price
            FROM dbo.Therapies th
            INNER JOIN dbo.Categories c ON c.Id = th.CategoryId
            WHERE th.IsActive = 1 AND (th.Title LIKE @Term OR th.ShortSummary LIKE @Term OR c.Name LIKE @Term)
            ORDER BY th.DisplayOrder, th.Id
        ) AS T1

        UNION ALL

        SELECT * FROM (
            SELECT TOP (@MaxPerGroup)
                N'Treatment' AS ItemType, tr.Id, tr.Title, tr.Slug, tr.ShortSummary AS Subtitle, c.Name AS CategoryName, tr.StartingPrice AS Price
            FROM dbo.Treatments tr
            INNER JOIN dbo.Categories c ON c.Id = tr.CategoryId
            WHERE tr.IsActive = 1 AND (tr.Title LIKE @Term OR tr.ShortSummary LIKE @Term OR c.Name LIKE @Term)
            ORDER BY tr.DisplayOrder, tr.Id
        ) AS T2

        UNION ALL

        SELECT * FROM (
            SELECT TOP (@MaxPerGroup)
                N'Doctor' AS ItemType, d.Id, d.FullName AS Title, d.Slug, d.Qualification + N' — ' + d.Specialization AS Subtitle, d.City AS CategoryName, CAST(NULL AS DECIMAL(10,2)) AS Price
            FROM dbo.Doctors d
            WHERE d.IsActive = 1 AND (d.FullName LIKE @Term OR d.Specialization LIKE @Term OR d.City LIKE @Term)
            ORDER BY d.DisplayOrder, d.Id
        ) AS T3

        UNION ALL

        SELECT * FROM (
            SELECT TOP (@MaxPerGroup)
                N'Blog' AS ItemType, b.Id, b.Title, b.Slug, b.Excerpt AS Subtitle, c.Name AS CategoryName, CAST(NULL AS DECIMAL(10,2)) AS Price
            FROM dbo.BlogPosts b
            INNER JOIN dbo.Categories c ON c.Id = b.CategoryId
            WHERE b.IsActive = 1 AND (b.Title LIKE @Term OR b.Excerpt LIKE @Term OR c.Name LIKE @Term)
            ORDER BY b.PublishedDate DESC, b.Id DESC
        ) AS T4

        UNION ALL

        SELECT * FROM (
            SELECT TOP (@MaxPerGroup)
                N'Product' AS ItemType, p.Id, p.Name AS Title, p.Slug, p.ShortSummary AS Subtitle, c.Name AS CategoryName, p.Price
            FROM dbo.Products p
            INNER JOIN dbo.Categories c ON c.Id = p.CategoryId
            WHERE p.IsActive = 1 AND (p.Name LIKE @Term OR p.ShortSummary LIKE @Term OR c.Name LIKE @Term)
            ORDER BY p.DisplayOrder, p.Id
        ) AS T5
    ) AS Combined;
END
GO
