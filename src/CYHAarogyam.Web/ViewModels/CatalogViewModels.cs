using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;

namespace CYHAarogyam.Web.ViewModels;

public sealed class TherapyListViewModel
{
    public IReadOnlyList<CategoryDto> Categories { get; init; } = [];
    public PagedResult<TherapySummaryDto> Therapies { get; init; } = new();
    public string? ActiveCategory { get; init; }
    public string? SearchTerm { get; init; }
}

public sealed class TreatmentListViewModel
{
    public IReadOnlyList<CategoryDto> Categories { get; init; } = [];
    public PagedResult<TreatmentSummaryDto> Treatments { get; init; } = new();
    public string? ActiveCategory { get; init; }
    public string? SearchTerm { get; init; }
}

public sealed class ConsultationPageViewModel
{
    public ConsultationCreateDto Form { get; set; } = new();
    public ConsultationResultDto? CreatedBooking { get; set; }
}

public sealed class PaginationViewModel
{
    public int PageNumber { get; init; }
    public int TotalPages { get; init; }
    public string BaseUrl { get; init; } = "/";
    public Dictionary<string, string?> QueryParams { get; init; } = [];
}

public sealed class DoctorListViewModel
{
    public PagedResult<DoctorDto> Doctors { get; init; } = new();
    public IReadOnlyList<string> AvailableCities { get; init; } = [];
    public string? SearchTerm { get; init; }
    public string? City { get; init; }
}

public sealed class BlogListViewModel
{
    public IReadOnlyList<CategoryDto> Categories { get; init; } = [];
    public PagedResult<BlogPostSummaryDto> Posts { get; init; } = new();
    public string? ActiveCategory { get; init; }
    public string? LanguageCode { get; init; }
    public string? SearchTerm { get; init; }
}

public sealed class ProductListViewModel
{
    public IReadOnlyList<CategoryDto> Categories { get; init; } = [];
    public PagedResult<ProductSummaryDto> Products { get; init; } = new();
    public string? ActiveCategory { get; init; }
    public string? SearchTerm { get; init; }
}
