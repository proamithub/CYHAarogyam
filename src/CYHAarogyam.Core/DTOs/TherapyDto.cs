namespace CYHAarogyam.Core.DTOs;

public sealed class TherapySummaryDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategorySlug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ShortSummary { get; set; } = string.Empty;
    public decimal PricePerSitting { get; set; }
    public string DurationText { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string? IconKey { get; set; }
    public bool IsFeaturedDaily { get; set; }
    public int DisplayOrder { get; set; }
}

public sealed class TherapyDetailDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategorySlug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ShortSummary { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? HowItIsDone { get; set; }
    public string? Suitability { get; set; }
    public string? Precautions { get; set; }
    public string? Benefits { get; set; }
    public decimal PricePerSitting { get; set; }
    public string DurationText { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public string? IconKey { get; set; }

    public IReadOnlyList<string> BenefitList =>
        string.IsNullOrWhiteSpace(Benefits)
            ? []
            : Benefits.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}

public sealed class TherapyDetailPageDto
{
    public TherapyDetailDto Therapy { get; set; } = new();
    public IReadOnlyList<TherapySummaryDto> RelatedTherapies { get; set; } = [];
    public IReadOnlyList<FaqItemDto> Faqs { get; set; } = [];
}
