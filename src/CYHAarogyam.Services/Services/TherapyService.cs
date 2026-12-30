using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces;
using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Services.Fallback;

namespace CYHAarogyam.Services.Services;

public sealed class TherapyService(IUnitOfWork unitOfWork, FallbackRunner fallback) : ITherapyService
{
    public Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync() =>
        fallback.RunAsync(
            () => unitOfWork.Common.GetCategoriesByModuleAsync(ModuleTypes.Therapy),
            () => SampleFallbackData.Categories(ModuleTypes.Therapy));

    public Task<PagedResult<TherapySummaryDto>> GetTherapiesAsync(
        string? categorySlug,
        string? searchTerm,
        int pageNumber = 1,
        int pageSize = 24) =>
        fallback.RunAsync(
            () => unitOfWork.Therapies.GetListAsync(categorySlug, searchTerm, pageNumber, pageSize),
            () =>
            {
                var items = SampleFallbackData.Therapies()
                    .Where(x => string.IsNullOrWhiteSpace(categorySlug) || x.CategorySlug.Equals(categorySlug, StringComparison.OrdinalIgnoreCase))
                    .Where(x => string.IsNullOrWhiteSpace(searchTerm) || x.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) || x.ShortSummary.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                return new PagedResult<TherapySummaryDto> { Items = items, TotalCount = items.Count, PageNumber = 1, PageSize = pageSize };
            });

    public Task<TherapyDetailPageDto?> GetTherapyDetailAsync(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug)) return Task.FromResult<TherapyDetailPageDto?>(null);

        return fallback.RunAsync(
            () => unitOfWork.Therapies.GetBySlugAsync(slug.Trim()),
            () =>
            {
                var match = SampleFallbackData.Therapies().FirstOrDefault(x => x.Slug.Equals(slug.Trim(), StringComparison.OrdinalIgnoreCase));
                if (match is null) return null;
                return new TherapyDetailPageDto
                {
                    Therapy = new TherapyDetailDto
                    {
                        Id = match.Id, CategoryId = match.CategoryId, CategoryName = match.CategoryName, CategorySlug = match.CategorySlug,
                        Title = match.Title, Slug = match.Slug, ShortSummary = match.ShortSummary, Description = match.ShortSummary,
                        PricePerSitting = match.PricePerSitting, DurationText = match.DurationText, ImageUrl = match.ImageUrl,
                        Benefits = "Calms Dosha balance|Supports deep relaxation|Doctor-guided care"
                    },
                    RelatedTherapies = SampleFallbackData.Therapies().Where(x => x.Id != match.Id).ToList(),
                    Faqs = SampleFallbackData.Faqs().Take(2).ToList()
                };
            });
    }
}
