using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;

namespace CYHAarogyam.Core.Interfaces.Repositories;

public interface ITherapyRepository
{
    Task<PagedResult<TherapySummaryDto>> GetListAsync(string? categorySlug, string? searchTerm, int pageNumber, int pageSize);
    Task<TherapyDetailPageDto?> GetBySlugAsync(string slug);
}
