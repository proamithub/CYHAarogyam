using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces;
using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Services.Fallback;

namespace CYHAarogyam.Services.Services;

public sealed class TreatmentService(IUnitOfWork unitOfWork, FallbackRunner fallback) : ITreatmentService
{
    public Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync() =>
        fallback.RunAsync(
            () => unitOfWork.Common.GetCategoriesByModuleAsync(ModuleTypes.Treatment),
            () => SampleFallbackData.Categories(ModuleTypes.Treatment));

    public Task<PagedResult<TreatmentSummaryDto>> GetTreatmentsAsync(
        string? categorySlug,
        string? searchTerm,
        int pageNumber = 1,
        int pageSize = 24) =>
        fallback.RunAsync(
            () => unitOfWork.Treatments.GetListAsync(categorySlug, searchTerm, pageNumber, pageSize),
            () =>
            {
                var items = SampleFallbackData.Treatments()
                    .Where(x => string.IsNullOrWhiteSpace(categorySlug) || x.CategorySlug.Equals(categorySlug, StringComparison.OrdinalIgnoreCase))
                    .Where(x => string.IsNullOrWhiteSpace(searchTerm) || x.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) || x.ShortSummary.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                return new PagedResult<TreatmentSummaryDto> { Items = items, TotalCount = items.Count, PageNumber = 1, PageSize = pageSize };
            });

    public Task<TreatmentDetailPageDto?> GetTreatmentDetailAsync(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug)) return Task.FromResult<TreatmentDetailPageDto?>(null);

        return fallback.RunAsync(
            () => unitOfWork.Treatments.GetBySlugAsync(slug.Trim()),
            () =>
            {
                var match = SampleFallbackData.Treatments().FirstOrDefault(x => x.Slug.Equals(slug.Trim(), StringComparison.OrdinalIgnoreCase));
                if (match is null) return null;
                return new TreatmentDetailPageDto
                {
                    Treatment = new TreatmentDetailDto
                    {
                        Id = match.Id, CategoryId = match.CategoryId, CategoryName = match.CategoryName, CategorySlug = match.CategorySlug,
                        Title = match.Title, Slug = match.Slug, ShortSummary = match.ShortSummary,
                        TreatmentApproach = match.ShortSummary, StartingPrice = match.StartingPrice, ImageUrl = match.ImageUrl
                    },
                    RelatedTreatments = SampleFallbackData.Treatments().Where(x => x.Id != match.Id).ToList(),
                    Faqs = SampleFallbackData.Faqs().Take(2).ToList()
                };
            });
    }
}
