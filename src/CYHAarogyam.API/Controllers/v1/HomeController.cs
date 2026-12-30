using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.API.Controllers.v1;

[Route("api/v1/home")]
public sealed class HomeController(IHomeService homeService) : ApiControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<HomeDashboardDto>>> GetDashboard() =>
        Success(await homeService.GetDashboardAsync());

    [HttpGet("settings")]
    public async Task<ActionResult<ApiResponse<Dictionary<string, string>>>> GetSettings() =>
        Success(await homeService.GetSiteSettingsAsync());
}
