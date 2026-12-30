using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Web.Areas.Admin.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.Web.Areas.Admin.Controllers;

public sealed class BlogsController(
    IAdminService adminService,
    IWebHostEnvironment environment) : AdminBaseController
{
    public async Task<IActionResult> Index([FromQuery] string? search)
    {
        ViewData["SearchTerm"] = search;
        return View(await adminService.GetBlogsAsync(search));
    }

    public async Task<IActionResult> Edit(int id = 0)
    {
        await PopulateFormListsAsync();

        if (id > 0)
        {
            var existing = await adminService.GetBlogByIdAsync(id);
            return existing is null ? NotFound() : View(existing);
        }

        return View(new AdminBlogSaveDto
        {
            IsActive = true,
            PublishedDate = DateTime.Today,
            ReadMinutes = 5,
            ImageUrl = "/images/blog/wellness.svg"
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AdminBlogSaveDto model, IFormFile? imageFile)
    {
        var (uploadedUrl, uploadErr) = await AdminMediaHelper.SaveUploadedImageAsync(imageFile, environment, "blog");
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

        var result = await adminService.SaveBlogAsync(model);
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
        var result = await adminService.DeleteBlogAsync(id);
        if (result.Success) SetSuccess(result.Message); else SetError(result.Message);
        return RedirectToAction(nameof(Index));
    }

    private async Task PopulateFormListsAsync()
    {
        ViewData["Categories"] = await adminService.GetCategoriesAsync(ModuleTypes.Blog);
        ViewData["PresetImages"] = AdminMediaHelper.GetPresetImages(environment, "blog");
    }
}
