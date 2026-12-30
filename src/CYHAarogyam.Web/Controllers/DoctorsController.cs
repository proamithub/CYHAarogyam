using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.Web.Controllers;

public sealed class DoctorsController(IDoctorService doctorService) : Controller
{
    [HttpGet("doctors")]
    public async Task<IActionResult> Index(
        [FromQuery] string? search,
        [FromQuery] string? city,
        [FromQuery] int page = 1)
    {
        var allDoctors = await doctorService.GetDoctorsAsync(null, null, 1, 100);
        var cities = allDoctors.Items
            .Select(d => d.City)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(c => c)
            .ToList();

        var doctors = (string.IsNullOrWhiteSpace(search) && string.IsNullOrWhiteSpace(city) && page == 1 && allDoctors.TotalCount <= 12)
            ? allDoctors
            : await doctorService.GetDoctorsAsync(search, city, page, pageSize: 12);

        return View(new DoctorListViewModel
        {
            Doctors = doctors,
            AvailableCities = cities,
            SearchTerm = search,
            City = city
        });
    }

    [HttpGet("doctors/{slug}")]
    public async Task<IActionResult> Details(string slug)
    {
        var doctor = await doctorService.GetDoctorBySlugAsync(slug);
        return doctor is null ? NotFound() : View(doctor);
    }

    [HttpGet("doctor")]
    public IActionResult DoctorAliasRedirect() => RedirectToActionPermanent(nameof(Index));
}
