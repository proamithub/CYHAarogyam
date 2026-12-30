using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.API.Controllers.v1;

[Route("api/v1/search")]
public sealed class SearchController(ISearchService searchService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<GlobalSearchItemDto>>>> Search(
        [FromQuery] string q,
        [FromQuery] int limit = 5) =>
        Success(await searchService.SearchAsync(q, limit));
}
