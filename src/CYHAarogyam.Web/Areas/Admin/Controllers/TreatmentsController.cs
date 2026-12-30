using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Web.Areas.Admin.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.Web.Areas.Admin.Controllers;

public sealed class TreatmentsController(
    IAdminService adminService,
    IWebHostEnvironment environment) : AdminBaseController
{
    public async Task<IActionResult> Index([FromQuery] string? search)
    {
        ViewData["SearchTerm"] = search;
        var items = await adminService.GetTreatmentsAsync(search);
        return View(items);
    }

    public async Task<IActionResult> Edit(int id = 0)
    {
        await PopulateFormListsAsync();

        if (id > 0)
        {
            var existing = await adminService.GetTreatmentByIdAsync(id);
            return existing is null ? NotFound() : View(existing);
        }

        return View(new AdminTreatmentSaveDto
        {
            IsActive = true,
            StartingPrice = 500,
            ImageUrl = "/images/treatments/piles.svg"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AdminTreatmentSaveDto model, IFormFile? imageFile)
    {
        var (uploadedUrl, uploadErr) = await AdminMediaHelper.SaveUploadedImageAsync(imageFile, environment, "treatments");
        if (!string.IsNullOrWhiteSpace(uploadErr))
        {
            ModelState.AddModelError(string.Empty, uploadErr);
        }
        else if (!string.IsNullOrWhiteSpace(uploadedUrl))
        {
            model.ImageUrl = uploadedUrl;
        }

        if (!ModelState.IsValid)
        {
            await PopulateFormListsAsync();
            return View(model);
        }

        var result = await adminService.SaveTreatmentAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            await PopulateFormListsAsync();
            return View(model);
        }

        SetSuccess(result.Message);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await adminService.DeleteTreatmentAsync(id);
        if (result.Success) SetSuccess(result.Message); else SetError(result.Message);
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateFormListsAsync()
    {
        ViewData["Categories"] = await adminService.GetCategoriesAsync(ModuleTypes.Treatment);
        ViewData["PresetImages"] = AdminMediaHelper.GetPresetImages(environment, "treatments");
    }
}
