using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.API.Controllers.v1;

[Route("api/v1/therapies")]
public sealed class TherapiesController(ITherapyService therapyService) : ApiControllerBase
{
    [HttpGet("categories")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CategoryDto>>>> GetCategories() =>
        Success(await therapyService.GetCategoriesAsync());

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<TherapySummaryDto>>>> GetList(
        [FromQuery] string? category,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 24) =>
        Success(await therapyService.GetTherapiesAsync(category, search, page, pageSize));

    [HttpGet("{slug}")]
    public async Task<ActionResult<ApiResponse<TherapyDetailPageDto>>> GetBySlug(string slug) =>
        SuccessOrNotFound(await therapyService.GetTherapyDetailAsync(slug), "Therapy not found.");
}
