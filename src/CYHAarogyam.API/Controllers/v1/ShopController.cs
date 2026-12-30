using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.API.Controllers.v1;

[Route("api/v1/shop")]
public sealed class ShopController(IProductService productService) : ApiControllerBase
{
    [HttpGet("categories")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CategoryDto>>>> GetCategories() =>
        Success(await productService.GetCategoriesAsync());

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<ProductSummaryDto>>>> GetList(
        [FromQuery] string? category,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12) =>
        Success(await productService.GetProductsAsync(category, search, page, pageSize));

    [HttpGet("{slug}")]
    public async Task<ActionResult<ApiResponse<ProductDetailDto>>> GetBySlug(string slug) =>
        SuccessOrNotFound(await productService.GetProductDetailAsync(slug), "Product not found.");
}
