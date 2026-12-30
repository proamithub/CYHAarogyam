namespace CYHAarogyam.Core.DTOs;

/// <summary>
/// Category option returned from Categories table for filtering across modules.
/// </summary>
public sealed class CategoryDto
{
    public int Id { get; set; }
    public string ModuleType { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
}

/// <summary>
/// Key-value site configuration row from SiteSettings.
/// </summary>
public sealed class SiteSettingDto
{
    public string SettingKey { get; set; } = string.Empty;
    public string SettingValue { get; set; } = string.Empty;
}

/// <summary>
/// Frequently Asked Question row used on Home, Therapy, and Treatment pages.
/// </summary>
public sealed class FaqItemDto
{
    public int Id { get; set; }
    public string ModuleType { get; set; } = string.Empty;
    public int? ReferenceId { get; set; }
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public int DisplayOrder { get; set; }
}

/// <summary>
/// Aggregated payload powering the 12-section Homepage and Mobile Home Dashboard.
/// </summary>
public sealed class HomeDashboardDto
{
    public Dictionary<string, string> Settings { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public IReadOnlyList<TreatmentSummaryDto> TopTreatments { get; set; } = [];
    public IReadOnlyList<TherapySummaryDto> DailyTherapies { get; set; } = [];
    public IReadOnlyList<TestimonialDto> Testimonials { get; set; } = [];
    public IReadOnlyList<BlogPostSummaryDto> LatestBlogs { get; set; } = [];
    public IReadOnlyList<FaqItemDto> Faqs { get; set; } = [];

    public string GetSetting(string key, string fallback = "") =>
        Settings.TryGetValue(key, out var value) && !string.IsNullOrWhiteSpace(value) ? value : fallback;
}

/// <summary>
/// Unified global search result across therapies, treatments, doctors, blogs, and products.
/// </summary>
public sealed class GlobalSearchItemDto
{
    public string ItemType { get; set; } = string.Empty;
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public decimal? Price { get; set; }
}
