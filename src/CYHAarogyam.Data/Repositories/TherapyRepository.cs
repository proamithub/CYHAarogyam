using System.Data;
using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Repositories;

namespace CYHAarogyam.Data.Repositories;

public sealed class TherapyRepository(
    Func<IDbConnection> getOpenConnection,
    Func<IDbTransaction?> getTransaction)
    : BaseRepository(getOpenConnection, getTransaction), ITherapyRepository
{
    public Task<PagedResult<TherapySummaryDto>> GetListAsync(
        string? categorySlug,
        string? searchTerm,
        int pageNumber,
        int pageSize) =>
        QueryPagedAsync<TherapySummaryDto>(
            "dbo.usp_Therapy_GetList",
            new { CategorySlug = categorySlug, SearchTerm = searchTerm, PageNumber = pageNumber, PageSize = pageSize },
            pageNumber,
            pageSize);

    public Task<TherapyDetailPageDto?> GetBySlugAsync(string slug) =>
        QueryMultipleAsync<TherapyDetailPageDto?>("dbo.usp_Therapy_GetBySlug", async reader =>
        {
            var therapy = await reader.ReadFirstOrDefaultAsync<TherapyDetailDto>();
            if (therapy is null)
            {
                return null;
            }

            var related = (await reader.ReadAsync<TherapySummaryDto>()).ToList();
            var faqs = (await reader.ReadAsync<FaqItemDto>()).ToList();

            return new TherapyDetailPageDto
            {
                Therapy = therapy,
                RelatedTherapies = related,
                Faqs = faqs
            };
        }, new { Slug = slug });
}
