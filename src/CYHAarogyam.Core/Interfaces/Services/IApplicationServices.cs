using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;

namespace CYHAarogyam.Core.Interfaces.Services;

public interface IHomeService
{
    Task<HomeDashboardDto> GetDashboardAsync();
    Task<Dictionary<string, string>> GetSiteSettingsAsync();
}

public interface ITherapyService
{
    Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync();
    Task<PagedResult<TherapySummaryDto>> GetTherapiesAsync(string? categorySlug, string? searchTerm, int pageNumber = 1, int pageSize = 24);
    Task<TherapyDetailPageDto?> GetTherapyDetailAsync(string slug);
}

public interface ITreatmentService
{
    Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync();
    Task<PagedResult<TreatmentSummaryDto>> GetTreatmentsAsync(string? categorySlug, string? searchTerm, int pageNumber = 1, int pageSize = 24);
    Task<TreatmentDetailPageDto?> GetTreatmentDetailAsync(string slug);
}

public interface IDoctorService
{
    Task<PagedResult<DoctorDto>> GetDoctorsAsync(string? searchTerm, string? city, int pageNumber = 1, int pageSize = 12);
    Task<DoctorDto?> GetDoctorBySlugAsync(string slug);
}

public interface IBlogService
{
    Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync();
    Task<PagedResult<BlogPostSummaryDto>> GetPostsAsync(string? categorySlug, string? languageCode, string? searchTerm, int pageNumber = 1, int pageSize = 12);
    Task<BlogDetailPageDto?> GetPostDetailAsync(string slug);
}

public interface ITestimonialService
{
    Task<PagedResult<TestimonialDto>> GetTestimonialsAsync(int pageNumber = 1, int pageSize = 20);
}

public interface IProductService
{
    Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync();
    Task<PagedResult<ProductSummaryDto>> GetProductsAsync(string? categorySlug, string? searchTerm, int pageNumber = 1, int pageSize = 12);
    Task<ProductDetailDto?> GetProductDetailAsync(string slug);
}

public interface IConsultationService
{
    Task<ConsultationResultDto> BookConsultationAsync(ConsultationCreateDto request);
    Task<IReadOnlyList<ConsultationResultDto>> GetRecentConsultationsAsync(int topCount = 50);
}

public interface ISearchService
{
    Task<IReadOnlyList<GlobalSearchItemDto>> SearchAsync(string query, int maxPerGroup = 5);
}
