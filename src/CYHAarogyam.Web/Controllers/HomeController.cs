using System.Diagnostics;
using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.Web.Controllers;

/// <summary>
/// Serves the public home experience, live search endpoint, and error view.
/// </summary>
public sealed class HomeController(
    IHomeService homeService,
    ISearchService searchService) : Controller
{
    public async Task<IActionResult> Index()
    {
        var dashboard = await homeService.GetDashboardAsync();
        ViewData["SiteSettings"] = dashboard.Settings;
        return View(dashboard);
    }

    [HttpGet("prakriti-check")]
    public IActionResult PrakritiCheck() => View();

    [HttpGet("search/suggest")]
    public async Task<IActionResult> Search([FromQuery] string q)
    {
        var items = await searchService.SearchAsync(q, maxPerGroup: 4);
        return Json(ApiResponse<IReadOnlyList<GlobalSearchItemDto>>.Ok(items));
    }

    [HttpGet("/Home/NotFoundPage")]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult NotFoundPage([FromQuery] int? statusCode)
    {
        Response.StatusCode = statusCode ?? 404;
        return View("NotFound");
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
