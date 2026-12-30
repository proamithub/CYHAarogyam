using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.API.Controllers.v1;

[Route("api/v1/treatments")]
public sealed class TreatmentsController(ITreatmentService treatmentService) : ApiControllerBase
{
    [HttpGet("categories")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CategoryDto>>>> GetCategories() =>
        Success(await treatmentService.GetCategoriesAsync());

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<TreatmentSummaryDto>>>> GetList(
        [FromQuery] string? category,
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 24) =>
        Success(await treatmentService.GetTreatmentsAsync(category, search, page, pageSize));

    [HttpGet("{slug}")]
    public async Task<ActionResult<ApiResponse<TreatmentDetailPageDto>>> GetBySlug(string slug) =>
        SuccessOrNotFound(await treatmentService.GetTreatmentDetailAsync(slug), "Treatment program not found.");
}
