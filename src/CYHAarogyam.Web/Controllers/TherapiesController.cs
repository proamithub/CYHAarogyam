using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.Web.Controllers;

[Route("therapies")]
public sealed class TherapiesController(ITherapyService therapyService) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(
        [FromQuery] string? category,
        [FromQuery] string? search,
        [FromQuery] int page = 1)
    {
        var categories = await therapyService.GetCategoriesAsync();
        var therapies = await therapyService.GetTherapiesAsync(category, search, page, pageSize: 12);

        return View(new TherapyListViewModel
        {
            Categories = categories,
            Therapies = therapies,
            ActiveCategory = category,
            SearchTerm = search
        });
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> Details(string slug)
    {
        var model = await therapyService.GetTherapyDetailAsync(slug);
        return model is null ? NotFound() : View(model);
    }
}
