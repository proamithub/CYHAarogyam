using CYHAarogyam.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.Web.Areas.Admin.Controllers;

public sealed class LeadsController(IAdminService adminService) : AdminBaseController
{
    public async Task<IActionResult> Index(
        [FromQuery] string? status,
        [FromQuery] string? mode,
        [FromQuery] string? source,
        [FromQuery] string? search,
        [FromQuery] int page = 1)
    {
        ViewData["FilterStatus"] = status;
        ViewData["FilterMode"] = mode;
        ViewData["FilterSource"] = source;
        ViewData["FilterSearch"] = search;

        var leads = await adminService.GetLeadsAsync(status, mode, source, search, page, pageSize: 20);
        return View(leads);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, string status, string? adminNotes, bool returnToDashboard = false)
    {
        var result = await adminService.UpdateLeadStatusAsync(id, status, adminNotes);
        if (result.Success) SetSuccess(result.Message); else SetError(result.Message);

        return returnToDashboard
            ? RedirectToAction("Index", "Dashboard", new { area = "Admin" })
            : RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await adminService.DeleteLeadAsync(id);
        if (result.Success) SetSuccess(result.Message); else SetError(result.Message);
        return RedirectToAction(nameof(Index));
    }
}
