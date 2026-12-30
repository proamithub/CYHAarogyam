using CYHAarogyam.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.Web.Controllers;

[Route("testimonials")]
public sealed class TestimonialsController(ITestimonialService testimonialService) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index([FromQuery] int page = 1)
    {
        var reviews = await testimonialService.GetTestimonialsAsync(page, pageSize: 18);
        return View(reviews);
    }
}
