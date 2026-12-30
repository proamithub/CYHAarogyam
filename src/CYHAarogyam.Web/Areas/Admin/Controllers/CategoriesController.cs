using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.Web.Areas.Admin.Controllers;

public sealed class CategoriesController(IAdminService adminService) : AdminBaseController
{
    public async Task<IActionResult> Index([FromQuery] string? module)
    {
        ViewData["FilterModule"] = module;
        var categories = await adminService.GetCategoriesAsync(module);
        return View(categories);
    }

    public async Task<IActionResult> Edit(int id = 0, [FromQuery] string? module = null)
    {
        if (id > 0)
        {
            var existing = await adminService.GetCategoryByIdAsync(id);
            return existing is null ? NotFound() : View(existing);
        }

        return View(new AdminCategoryDto
        {
            ModuleType = string.IsNullOrWhiteSpace(module) ? "Therapy" : module,
            IsActive = true
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AdminCategoryDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await adminService.SaveCategoryAsync(model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        SetSuccess(result.Message);
        return RedirectToAction(nameof(Index), new { module = model.ModuleType });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await adminService.DeleteCategoryAsync(id);
        if (result.Success) SetSuccess(result.Message); else SetError(result.Message);
        return RedirectToAction(nameof(Index));
    }
}
