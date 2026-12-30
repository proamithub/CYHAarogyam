using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;

namespace CYHAarogyam.Core.Interfaces.Repositories;

public interface IProductRepository
{
    Task<PagedResult<ProductSummaryDto>> GetListAsync(string? categorySlug, string? searchTerm, int pageNumber, int pageSize);
    Task<ProductDetailDto?> GetBySlugAsync(string slug);
}
