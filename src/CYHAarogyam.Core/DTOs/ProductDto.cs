namespace CYHAarogyam.Core.DTOs;

public sealed class ProductSummaryDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategorySlug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ShortSummary { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? Mrp { get; set; }
    public string? PackSize { get; set; }
    public string? ImageUrl { get; set; }
    public bool InStock { get; set; }
    public int DisplayOrder { get; set; }
}

public sealed class ProductDetailDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategorySlug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string ShortSummary { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string? KeyIngredients { get; set; }
    public string? DosageNote { get; set; }
    public decimal Price { get; set; }
    public decimal? Mrp { get; set; }
    public string? PackSize { get; set; }
    public string? ImageUrl { get; set; }
    public bool InStock { get; set; }
}
