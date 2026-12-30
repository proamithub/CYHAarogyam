using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.Web.Controllers;

/// <summary>
/// Handles both the dedicated /consultation page and global modal AJAX bookings.
/// </summary>
[Route("consultation")]
public sealed class ConsultationController(IConsultationService consultationService) : Controller
{
    [HttpGet("")]
    public IActionResult Index([FromQuery] string? interest, [FromQuery] string? module)
    {
        return View(new ConsultationPageViewModel
        {
            Form = new ConsultationCreateDto
            {
                InterestTitle = interest,
                InterestModule = module
            }
        });
    }

    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ConsultationPageViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        model.Form.SourceChannel = "Web";
        var created = await consultationService.BookConsultationAsync(model.Form);

        return View(new ConsultationPageViewModel
        {
            Form = new ConsultationCreateDto(),
            CreatedBooking = created
        });
    }

    [HttpPost("book-ajax")]
    public async Task<IActionResult> BookAjax([FromBody] ConsultationCreateDto request)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .ToList();

            return BadRequest(ApiResponse<ConsultationResultDto>.Fail("Please check your consultation details.", errors));
        }

        request.SourceChannel = "Web";
        var result = await consultationService.BookConsultationAsync(request);
        return Ok(ApiResponse<ConsultationResultDto>.Ok(result, "Consultation booked successfully."));
    }

    [HttpGet("leads")]
    public IActionResult Leads() =>
        RedirectToAction("Index", "Leads", new { area = "Admin" });
}
