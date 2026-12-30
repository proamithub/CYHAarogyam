using System.Data;
using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Repositories;

namespace CYHAarogyam.Data.Repositories;

public sealed class TreatmentRepository(
    Func<IDbConnection> getOpenConnection,
    Func<IDbTransaction?> getTransaction)
    : BaseRepository(getOpenConnection, getTransaction), ITreatmentRepository
{
    public Task<PagedResult<TreatmentSummaryDto>> GetListAsync(
        string? categorySlug,
        string? searchTerm,
        int pageNumber,
        int pageSize) =>
        QueryPagedAsync<TreatmentSummaryDto>(
            "dbo.usp_Treatment_GetList",
            new { CategorySlug = categorySlug, SearchTerm = searchTerm, PageNumber = pageNumber, PageSize = pageSize },
            pageNumber,
            pageSize);

    public Task<TreatmentDetailPageDto?> GetBySlugAsync(string slug) =>
        QueryMultipleAsync<TreatmentDetailPageDto?>("dbo.usp_Treatment_GetBySlug", async reader =>
        {
            var treatment = await reader.ReadFirstOrDefaultAsync<TreatmentDetailDto>();
            if (treatment is null)
            {
                return null;
            }

            var related = (await reader.ReadAsync<TreatmentSummaryDto>()).ToList();
            var faqs = (await reader.ReadAsync<FaqItemDto>()).ToList();

            return new TreatmentDetailPageDto
            {
                Treatment = treatment,
                RelatedTreatments = related,
                Faqs = faqs
            };
        }, new { Slug = slug });
}
