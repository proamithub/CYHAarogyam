namespace CYHAarogyam.Core.DTOs;

public sealed class TreatmentSummaryDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategorySlug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ShortSummary { get; set; } = string.Empty;
    public decimal? StartingPrice { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsFeaturedTop { get; set; }
    public int DisplayOrder { get; set; }
}

public sealed class TreatmentDetailDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategorySlug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ShortSummary { get; set; } = string.Empty;
    public string? SymptomsOverview { get; set; }
    public string TreatmentApproach { get; set; } = string.Empty;
    public string? DietAndLifestyle { get; set; }
    public decimal? StartingPrice { get; set; }
    public string? ImageUrl { get; set; }
}

public sealed class TreatmentDetailPageDto
{
    public TreatmentDetailDto Treatment { get; set; } = new();
    public IReadOnlyList<TreatmentSummaryDto> RelatedTreatments { get; set; } = [];
    public IReadOnlyList<FaqItemDto> Faqs { get; set; } = [];
}
