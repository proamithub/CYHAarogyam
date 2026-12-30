using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.API.Controllers.v1;

[Route("api/v1/blogs")]
public sealed class BlogsController(IBlogService blogService) : ApiControllerBase
{
    [HttpGet("categories")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CategoryDto>>>> GetCategories() =>
        Success(await blogService.GetCategoriesAsync());

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<BlogPostSummaryDto>>>> GetList(
        [FromQuery] string? category,
        [FromQuery] string? lang,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 12) =>
        Success(await blogService.GetPostsAsync(category, lang, search, page, pageSize));

    [HttpGet("{slug}")]
    public async Task<ActionResult<ApiResponse<BlogDetailPageDto>>> GetBySlug(string slug) =>
        SuccessOrNotFound(await blogService.GetPostDetailAsync(slug), "Article not found.");
}
