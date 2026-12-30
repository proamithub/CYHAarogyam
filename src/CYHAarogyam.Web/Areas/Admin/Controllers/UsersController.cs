using CYHAarogyam.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.Web.Areas.Admin.Controllers;

public sealed class UsersController(IAdminAuthService authService) : AdminBaseController
{
    public async Task<IActionResult> Index()
    {
        ViewData["IsSuperAdmin"] = IsSuperAdmin;
        ViewData["CurrentAdminId"] = CurrentAdminId;
        var users = await authService.GetAdminUsersAsync();
        return View(users);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(int id, string role, bool isActive)
    {
        if (!IsSuperAdmin)
        {
            SetError("Only SuperAdmin accounts can modify staff permissions.");
            return RedirectToAction(nameof(Index));
        }

        var result = await authService.UpdateAdminUserAsync(id, CurrentAdminId, role, isActive);
        if (result.Success) SetSuccess(result.Message); else SetError(result.Message);
        return RedirectToAction(nameof(Index));
    }
}
