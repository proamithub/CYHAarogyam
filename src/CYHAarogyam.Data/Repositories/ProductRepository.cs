using System.Data;
using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Repositories;

namespace CYHAarogyam.Data.Repositories;

public sealed class ProductRepository(
    Func<IDbConnection> getOpenConnection,
    Func<IDbTransaction?> getTransaction)
    : BaseRepository(getOpenConnection, getTransaction), IProductRepository
{
    public Task<PagedResult<ProductSummaryDto>> GetListAsync(
        string? categorySlug,
        string? searchTerm,
        int pageNumber,
        int pageSize) =>
        QueryPagedAsync<ProductSummaryDto>(
            "dbo.usp_Product_GetList",
            new { CategorySlug = categorySlug, SearchTerm = searchTerm, PageNumber = pageNumber, PageSize = pageSize },
            pageNumber,
            pageSize);

    public Task<ProductDetailDto?> GetBySlugAsync(string slug) =>
        QueryFirstOrDefaultAsync<ProductDetailDto>("dbo.usp_Product_GetBySlug", new { Slug = slug });
}
