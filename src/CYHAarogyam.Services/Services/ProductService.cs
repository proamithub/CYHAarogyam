using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces;
using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Services.Fallback;

namespace CYHAarogyam.Services.Services;

public sealed class ProductService(IUnitOfWork unitOfWork, FallbackRunner fallback) : IProductService
{
    public Task<IReadOnlyList<CategoryDto>> GetCategoriesAsync() =>
        fallback.RunAsync(
            () => unitOfWork.Common.GetCategoriesByModuleAsync(ModuleTypes.Product),
            () => SampleFallbackData.Categories(ModuleTypes.Product));

    public Task<PagedResult<ProductSummaryDto>> GetProductsAsync(
        string? categorySlug,
        string? searchTerm,
        int pageNumber = 1,
        int pageSize = 12) =>
        fallback.RunAsync(
            () => unitOfWork.Products.GetListAsync(categorySlug, searchTerm, pageNumber, pageSize),
            () =>
            {
                var items = SampleFallbackData.Products()
                    .Where(p => string.IsNullOrWhiteSpace(categorySlug) || p.CategorySlug.Equals(categorySlug, StringComparison.OrdinalIgnoreCase))
                    .Where(p => string.IsNullOrWhiteSpace(searchTerm) || p.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) || p.ShortSummary.Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
                    .ToList();
                return new PagedResult<ProductSummaryDto> { Items = items, TotalCount = items.Count, PageNumber = 1, PageSize = pageSize };
            });

    public Task<ProductDetailDto?> GetProductDetailAsync(string slug)
    {
        if (string.IsNullOrWhiteSpace(slug)) return Task.FromResult<ProductDetailDto?>(null);

        return fallback.RunAsync(
            () => unitOfWork.Products.GetBySlugAsync(slug.Trim()),
            () =>
            {
                var match = SampleFallbackData.Products().FirstOrDefault(p => p.Slug.Equals(slug.Trim(), StringComparison.OrdinalIgnoreCase));
                if (match is null) return null;
                return new ProductDetailDto
                {
                    Id = match.Id, CategoryId = match.CategoryId, CategoryName = match.CategoryName, CategorySlug = match.CategorySlug,
                    Name = match.Name, Slug = match.Slug, ShortSummary = match.ShortSummary, Description = match.ShortSummary,
                    Price = match.Price, Mrp = match.Mrp, PackSize = match.PackSize, ImageUrl = match.ImageUrl, InStock = match.InStock
                };
            });
    }
}
