using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.Web.Areas.Admin.Controllers;

public sealed class TestimonialsController(IAdminService adminService) : AdminBaseController
{
    public async Task<IActionResult> Index() =>
        View(await adminService.GetTestimonialsAsync());

    public async Task<IActionResult> Edit(int id = 0)
    {
        if (id > 0)
        {
            var existing = await adminService.GetTestimonialByIdAsync(id);
            return existing is null ? NotFound() : View(existing);
        }

        return View(new AdminTestimonialSaveDto
        {
            Rating = 5,
            SourcePlatform = "Google",
            IsFeaturedHome = true,
            IsActive = true
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AdminTestimonialSaveDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await adminService.SaveTestimonialAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        SetSuccess(result.Message);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await adminService.DeleteTestimonialAsync(id);
        if (result.Success) SetSuccess(result.Message); else SetError(result.Message);
        return RedirectToAction(nameof(Index));
    }
}
