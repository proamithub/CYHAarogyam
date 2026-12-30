using CYHAarogyam.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.Web.Areas.Admin.Controllers;

public sealed class DashboardController(IAdminService adminService) : AdminBaseController
{
    public async Task<IActionResult> Index()
    {
        var dashboard = await adminService.GetDashboardAsync();
        return View(dashboard);
    }
}
