using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.Web.Areas.Admin.Controllers;

public sealed class FaqsController(IAdminService adminService) : AdminBaseController
{
    public async Task<IActionResult> Index([FromQuery] string? module)
    {
        ViewData["FilterModule"] = module;
        return View(await adminService.GetFaqsAsync(module));
    }

    public async Task<IActionResult> Edit(int id = 0, [FromQuery] string? module = null)
    {
        if (id > 0)
        {
            var existing = await adminService.GetFaqByIdAsync(id);
            return existing is null ? NotFound() : View(existing);
        }

        return View(new AdminFaqSaveDto
        {
            ModuleType = string.IsNullOrWhiteSpace(module) ? ModuleTypes.Home : module,
            IsActive = true
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(AdminFaqSaveDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await adminService.SaveFaqAsync(model);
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
        var result = await adminService.DeleteFaqAsync(id);
        if (result.Success) SetSuccess(result.Message); else SetError(result.Message);
        return RedirectToAction(nameof(Index));
    }
}
