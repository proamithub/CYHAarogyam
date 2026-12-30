using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces;
using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Services.Fallback;

namespace CYHAarogyam.Services.Services;

public sealed class SearchService(IUnitOfWork unitOfWork, FallbackRunner fallback) : ISearchService
{
    public Task<IReadOnlyList<GlobalSearchItemDto>> SearchAsync(string query, int maxPerGroup = 5)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Task.FromResult<IReadOnlyList<GlobalSearchItemDto>>([]);
        }

        var term = query.Trim();
        return fallback.RunAsync(
            () => unitOfWork.Common.GlobalSearchAsync(term, maxPerGroup),
            () => SearchSamples(term));
    }

    private static IReadOnlyList<GlobalSearchItemDto> SearchSamples(string term)
    {
        var list = new List<GlobalSearchItemDto>();

        list.AddRange(SampleFallbackData.Therapies()
            .Where(t => t.Title.Contains(term, StringComparison.OrdinalIgnoreCase))
            .Select(t => new GlobalSearchItemDto { ItemType = "Therapy", Id = t.Id, Title = t.Title, Slug = t.Slug, Subtitle = t.ShortSummary, CategoryName = t.CategoryName, Price = t.PricePerSitting }));

        list.AddRange(SampleFallbackData.Treatments()
            .Where(t => t.Title.Contains(term, StringComparison.OrdinalIgnoreCase))
            .Select(t => new GlobalSearchItemDto { ItemType = "Treatment", Id = t.Id, Title = t.Title, Slug = t.Slug, Subtitle = t.ShortSummary, CategoryName = t.CategoryName, Price = t.StartingPrice }));

        list.AddRange(SampleFallbackData.Doctors()
            .Where(d => d.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) || d.Specialization.Contains(term, StringComparison.OrdinalIgnoreCase))
            .Select(d => new GlobalSearchItemDto { ItemType = "Doctor", Id = d.Id, Title = d.FullName, Slug = d.Slug, Subtitle = $"{d.Qualification} — {d.Specialization}", CategoryName = d.City }));

        return list;
    }
}
