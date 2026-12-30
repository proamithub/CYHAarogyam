namespace CYHAarogyam.Core.DTOs;

public sealed class BlogPostSummaryDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategorySlug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string LanguageCode { get; set; } = "en";
    public string Excerpt { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public DateTime PublishedDate { get; set; }
    public int ReadMinutes { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsEditorsPick { get; set; }
}

public sealed class BlogPostDetailDto
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategorySlug { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string LanguageCode { get; set; } = "en";
    public string Excerpt { get; set; } = string.Empty;
    public string? AtAGlance { get; set; }
    public string ContentHtml { get; set; } = string.Empty;
    public string AuthorName { get; set; } = string.Empty;
    public DateTime PublishedDate { get; set; }
    public int ReadMinutes { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsEditorsPick { get; set; }

    public IReadOnlyList<string> KeyHighlights =>
        string.IsNullOrWhiteSpace(AtAGlance)
            ? []
            : AtAGlance.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}

public sealed class BlogDetailPageDto
{
    public BlogPostDetailDto Post { get; set; } = new();
    public IReadOnlyList<BlogPostSummaryDto> RelatedPosts { get; set; } = [];
}
