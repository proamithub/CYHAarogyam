using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;

namespace CYHAarogyam.Core.Interfaces.Repositories;

public interface IBlogRepository
{
    Task<PagedResult<BlogPostSummaryDto>> GetListAsync(string? categorySlug, string? languageCode, string? searchTerm, int pageNumber, int pageSize);
    Task<BlogDetailPageDto?> GetBySlugAsync(string slug);
}
