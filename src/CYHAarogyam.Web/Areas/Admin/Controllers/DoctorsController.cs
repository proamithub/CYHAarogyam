using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Web.Areas.Admin.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.Web.Areas.Admin.Controllers;

public sealed class DoctorsController(
    IAdminService adminService,
    IWebHostEnvironment environment) : AdminBaseController
{
    public async Task<IActionResult> Index() =>
        View(await adminService.GetDoctorsAsync());

    public async Task<IActionResult> Edit(int id = 0)
    {
        ViewData["PresetImages"] = AdminMediaHelper.GetPresetImages(environment, "doctors");

        if (id > 0)
        {
            var existing = await adminService.GetDoctorByIdAsync(id);
            return existing is null ? NotFound() : View(existing);
        }

        return View(new AdminDoctorSaveDto
        {
            IsActive = true,
            PhotoUrl = "/images/doctors/doctor-male.svg"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AdminDoctorSaveDto model, IFormFile? imageFile)
    {
        var (uploadedUrl, uploadErr) = await AdminMediaHelper.SaveUploadedImageAsync(imageFile, environment, "doctors");
        if (!string.IsNullOrWhiteSpace(uploadErr))
        {
            ModelState.AddModelError(string.Empty, uploadErr);
        }
        else if (!string.IsNullOrWhiteSpace(uploadedUrl))
        {
            model.PhotoUrl = uploadedUrl;
        }

        if (!ModelState.IsValid)
        {
            ViewData["PresetImages"] = AdminMediaHelper.GetPresetImages(environment, "doctors");
            return View(model);
        }

        var result = await adminService.SaveDoctorAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            ViewData["PresetImages"] = AdminMediaHelper.GetPresetImages(environment, "doctors");
            return View(model);
        }

        SetSuccess(result.Message);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await adminService.DeleteDoctorAsync(id);
        if (result.Success) SetSuccess(result.Message); else SetError(result.Message);
        return RedirectToAction(nameof(Index));
    }
}
