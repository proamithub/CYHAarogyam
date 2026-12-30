using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;

namespace CYHAarogyam.Core.Interfaces.Repositories;

public interface ITreatmentRepository
{
    Task<PagedResult<TreatmentSummaryDto>> GetListAsync(string? categorySlug, string? searchTerm, int pageNumber, int pageSize);
    Task<TreatmentDetailPageDto?> GetBySlugAsync(string slug);
}
