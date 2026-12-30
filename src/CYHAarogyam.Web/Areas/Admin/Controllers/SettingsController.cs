using CYHAarogyam.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.Web.Areas.Admin.Controllers;

public sealed class SettingsController(IAdminService adminService) : AdminBaseController
{
    public async Task<IActionResult> Index()
    {
        var settings = await adminService.GetSiteSettingsAsync();
        return View(settings);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(Dictionary<string, string> settings)
    {
        var result = await adminService.SaveSiteSettingsAsync(settings);
        if (result.Success) SetSuccess(result.Message); else SetError(result.Message);
        return RedirectToAction(nameof(Index));
    }
}
