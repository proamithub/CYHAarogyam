using System.Security.Claims;
using CYHAarogyam.Core.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Authorize(AuthenticationSchemes = "AdminCookie")]
public abstract class AdminBaseController : Controller
{
    protected int CurrentAdminId =>
        int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    protected string CurrentAdminName =>
        User.FindFirstValue(ClaimTypes.Name) ?? "Admin";

    protected string CurrentAdminRole =>
        User.FindFirstValue(ClaimTypes.Role) ?? AdminRoles.Staff;

    protected bool IsSuperAdmin =>
        string.Equals(CurrentAdminRole, AdminRoles.SuperAdmin, StringComparison.OrdinalIgnoreCase);

    protected void SetSuccess(string message) => TempData["AdminSuccess"] = message;
    protected void SetError(string message) => TempData["AdminError"] = message;
}
