USE [CYHAarogyamDb];
GO

-- ============================================================================
-- Therapy & Treatment Stored Procedures
-- ============================================================================

CREATE OR ALTER PROCEDURE dbo.usp_Therapy_GetList
    @CategorySlug NVARCHAR(140) = NULL,
    @SearchTerm NVARCHAR(150) = NULL,
    @PageNumber INT = 1,
    @PageSize INT = 24
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1 OR @PageSize > 100 SET @PageSize = 24;

    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;
    DECLARE @Search NVARCHAR(154) = CASE WHEN NULLIF(LTRIM(RTRIM(@SearchTerm)), N'') IS NULL THEN NULL ELSE N'%' + LTRIM(RTRIM(@SearchTerm)) + N'%' END;
    DECLARE @CatSlug NVARCHAR(140) = NULLIF(LTRIM(RTRIM(@CategorySlug)), N'');

    -- Result Set 1: Paged therapies
    SELECT
        th.Id, th.CategoryId, c.Name AS CategoryName, c.Slug AS CategorySlug,
        th.Title, th.Slug, th.ShortSummary, th.PricePerSitting, th.DurationText,
        th.ImageUrl, th.IconKey, th.IsFeaturedDaily, th.DisplayOrder
    FROM dbo.Therapies th
    INNER JOIN dbo.Categories c ON c.Id = th.CategoryId
    WHERE th.IsActive = 1
      AND (@CatSlug IS NULL OR c.Slug = @CatSlug)
      AND (@Search IS NULL OR th.Title LIKE @Search OR th.ShortSummary LIKE @Search OR c.Name LIKE @Search)
    ORDER BY th.DisplayOrder, th.Id
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

    -- Result Set 2: Total count
    SELECT COUNT(1) AS TotalCount
    FROM dbo.Therapies th
    INNER JOIN dbo.Categories c ON c.Id = th.CategoryId
    WHERE th.IsActive = 1
      AND (@CatSlug IS NULL OR c.Slug = @CatSlug)
      AND (@Search IS NULL OR th.Title LIKE @Search OR th.ShortSummary LIKE @Search OR c.Name LIKE @Search);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Therapy_GetBySlug
    @Slug NVARCHAR(180)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TherapyId INT;
    DECLARE @CategoryId INT;

    SELECT @TherapyId = Id, @CategoryId = CategoryId
    FROM dbo.Therapies
    WHERE Slug = @Slug AND IsActive = 1;

    -- Result Set 1: Therapy details
    SELECT
        th.Id, th.CategoryId, c.Name AS CategoryName, c.Slug AS CategorySlug,
        th.Title, th.Slug, th.ShortSummary, th.Description,
        th.HowItIsDone, th.Suitability, th.Precautions, th.Benefits,
        th.PricePerSitting, th.DurationText, th.ImageUrl, th.IconKey
    FROM dbo.Therapies th
    INNER JOIN dbo.Categories c ON c.Id = th.CategoryId
    WHERE th.Id = @TherapyId;

    -- Result Set 2: Related Therapies
    SELECT TOP (4)
        th.Id, th.CategoryId, c.Name AS CategoryName, c.Slug AS CategorySlug,
        th.Title, th.Slug, th.ShortSummary, th.PricePerSitting, th.DurationText, th.ImageUrl, th.IconKey
    FROM dbo.Therapies th
    INNER JOIN dbo.Categories c ON c.Id = th.CategoryId
    WHERE th.IsActive = 1 AND th.Id <> ISNULL(@TherapyId, 0) AND th.CategoryId = @CategoryId
    ORDER BY th.DisplayOrder, th.Id;

    -- Result Set 3: Therapy-specific FAQs
    SELECT Id, ModuleType, ReferenceId, Question, Answer, DisplayOrder
    FROM dbo.Faqs
    WHERE IsActive = 1 AND ModuleType = N'Therapy' AND (ReferenceId IS NULL OR ReferenceId = @TherapyId)
    ORDER BY DisplayOrder, Id;
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Treatment_GetList
    @CategorySlug NVARCHAR(140) = NULL,
    @SearchTerm NVARCHAR(150) = NULL,
    @PageNumber INT = 1,
    @PageSize INT = 24
AS
BEGIN
    SET NOCOUNT ON;

    IF @PageNumber < 1 SET @PageNumber = 1;
    IF @PageSize < 1 OR @PageSize > 100 SET @PageSize = 24;

    DECLARE @Offset INT = (@PageNumber - 1) * @PageSize;
    DECLARE @Search NVARCHAR(154) = CASE WHEN NULLIF(LTRIM(RTRIM(@SearchTerm)), N'') IS NULL THEN NULL ELSE N'%' + LTRIM(RTRIM(@SearchTerm)) + N'%' END;
    DECLARE @CatSlug NVARCHAR(140) = NULLIF(LTRIM(RTRIM(@CategorySlug)), N'');

    -- Result Set 1: Paged treatments
    SELECT
        tr.Id, tr.CategoryId, c.Name AS CategoryName, c.Slug AS CategorySlug,
        tr.Title, tr.Slug, tr.ShortSummary, tr.StartingPrice,
        tr.ImageUrl, tr.IsFeaturedTop, tr.DisplayOrder
    FROM dbo.Treatments tr
    INNER JOIN dbo.Categories c ON c.Id = tr.CategoryId
    WHERE tr.IsActive = 1
      AND (@CatSlug IS NULL OR c.Slug = @CatSlug)
      AND (@Search IS NULL OR tr.Title LIKE @Search OR tr.ShortSummary LIKE @Search OR c.Name LIKE @Search)
    ORDER BY tr.DisplayOrder, tr.Id
    OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

    -- Result Set 2: Total count
    SELECT COUNT(1) AS TotalCount
    FROM dbo.Treatments tr
    INNER JOIN dbo.Categories c ON c.Id = tr.CategoryId
    WHERE tr.IsActive = 1
      AND (@CatSlug IS NULL OR c.Slug = @CatSlug)
      AND (@Search IS NULL OR tr.Title LIKE @Search OR tr.ShortSummary LIKE @Search OR c.Name LIKE @Search);
END
GO

CREATE OR ALTER PROCEDURE dbo.usp_Treatment_GetBySlug
    @Slug NVARCHAR(180)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @TreatmentId INT;
    DECLARE @CategoryId INT;

    SELECT @TreatmentId = Id, @CategoryId = CategoryId
    FROM dbo.Treatments
    WHERE Slug = @Slug AND IsActive = 1;

    -- Result Set 1: Treatment details
    SELECT
        tr.Id, tr.CategoryId, c.Name AS CategoryName, c.Slug AS CategorySlug,
        tr.Title, tr.Slug, tr.ShortSummary, tr.SymptomsOverview,
        tr.TreatmentApproach, tr.DietAndLifestyle, tr.StartingPrice, tr.ImageUrl
    FROM dbo.Treatments tr
    INNER JOIN dbo.Categories c ON c.Id = tr.CategoryId
    WHERE tr.Id = @TreatmentId;

    -- Result Set 2: Related Treatments
    SELECT TOP (4)
        tr.Id, tr.CategoryId, c.Name AS CategoryName, c.Slug AS CategorySlug,
        tr.Title, tr.Slug, tr.ShortSummary, tr.StartingPrice, tr.ImageUrl
    FROM dbo.Treatments tr
    INNER JOIN dbo.Categories c ON c.Id = tr.CategoryId
    WHERE tr.IsActive = 1 AND tr.Id <> ISNULL(@TreatmentId, 0) AND tr.CategoryId = @CategoryId
    ORDER BY tr.DisplayOrder, tr.Id;

    -- Result Set 3: Treatment-specific FAQs
    SELECT Id, ModuleType, ReferenceId, Question, Answer, DisplayOrder
    FROM dbo.Faqs
    WHERE IsActive = 1 AND ModuleType = N'Treatment' AND (ReferenceId IS NULL OR ReferenceId = @TreatmentId)
    ORDER BY DisplayOrder, Id;
END
GO
