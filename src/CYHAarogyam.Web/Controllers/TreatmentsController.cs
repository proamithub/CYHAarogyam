using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.Web.Controllers;

public sealed class TreatmentsController(ITreatmentService treatmentService) : Controller
{
    [HttpGet("treatments")]
    public async Task<IActionResult> Index(
        [FromQuery] string? category,
        [FromQuery] string? search,
        [FromQuery] int page = 1)
    {
        var categories = await treatmentService.GetCategoriesAsync();
        var treatments = await treatmentService.GetTreatmentsAsync(category, search, page, pageSize: 12);

        return View(new TreatmentListViewModel
        {
            Categories = categories,
            Treatments = treatments,
            ActiveCategory = category,
            SearchTerm = search
        });
    }

    [HttpGet("treatments/{slug}")]
    public async Task<IActionResult> Details(string slug)
    {
        var model = await treatmentService.GetTreatmentDetailAsync(slug);
        return model is null ? NotFound() : View(model);
    }

    [HttpGet("diseases")]
    public IActionResult DiseasesRedirect() => RedirectToActionPermanent(nameof(Index));
}
