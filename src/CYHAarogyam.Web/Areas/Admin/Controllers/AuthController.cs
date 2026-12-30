using System.Security.Claims;
using CYHAarogyam.Core.Common;
using CYHAarogyam.Core.DTOs;
using CYHAarogyam.Core.Interfaces.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.Web.Areas.Admin.Controllers;

[Area("Admin")]
[Route("Admin/[controller]/[action]")]
public sealed class AuthController(
    IAdminAuthService authService,
    AdminDemoSettings demoSettings) : Controller
{
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Login([FromQuery] string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true && User.Identity.AuthenticationType == "AdminCookie")
        {
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        }

        ViewData["NeedsInitialSetup"] = await authService.NeedsInitialSetupAsync();
        ViewData["DemoSettings"] = demoSettings;
        ViewData["ReturnUrl"] = returnUrl;
        return View(new AdminLoginDto());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(AdminLoginDto model, [FromForm] string? returnUrl = null)
    {
        ViewData["NeedsInitialSetup"] = await authService.NeedsInitialSetupAsync();
        ViewData["DemoSettings"] = demoSettings;
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await authService.LoginAsync(model);
        if (!result.Success || result.User is null)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        await SignInAdminCookieAsync(result.User, model.RememberMe);

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DemoLogin([FromForm] string? returnUrl = null)
    {
        var result = authService.DemoBypassLogin();
        if (!result.Success || result.User is null)
        {
            TempData["AdminError"] = result.Message;
            return RedirectToAction(nameof(Login));
        }

        await SignInAdminCookieAsync(result.User, rememberMe: false);
        TempData["AdminSuccess"] = result.Message;

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Register()
    {
        if (User.Identity?.IsAuthenticated == true && User.Identity.AuthenticationType == "AdminCookie")
        {
            return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
        }

        ViewData["NeedsInitialSetup"] = await authService.NeedsInitialSetupAsync();
        return View(new AdminRegisterDto());
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(AdminRegisterDto model)
    {
        var needsSetup = await authService.NeedsInitialSetupAsync();
        ViewData["NeedsInitialSetup"] = needsSetup;

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await authService.RegisterAsync(model, demoSettings.InviteCode);

        if (!result.Success || result.User is null)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        await SignInAdminCookieAsync(result.User, rememberMe: false);
        TempData["AdminSuccess"] = result.Message;
        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
    }

    [HttpPost]
    [Authorize(AuthenticationSchemes = "AdminCookie")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("AdminCookie");
        return RedirectToAction(nameof(Login));
    }

    [HttpGet]
    [Authorize(AuthenticationSchemes = "AdminCookie")]
    public IActionResult ChangePassword() => View(new AdminChangePasswordDto());

    [HttpPost]
    [Authorize(AuthenticationSchemes = "AdminCookie")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword(AdminChangePasswordDto model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idClaim, out var adminId))
        {
            return RedirectToAction(nameof(Login));
        }

        var result = await authService.ChangePasswordAsync(adminId, model);
        if (!result.Success)
        {
            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        TempData["AdminSuccess"] = result.Message;
        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
    }

    private async Task SignInAdminCookieAsync(AdminUserDto user, bool rememberMe)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };

        var identity = new ClaimsIdentity(claims, "AdminCookie");
        var principal = new ClaimsPrincipal(identity);
        var props = new AuthenticationProperties
        {
            IsPersistent = rememberMe,
            ExpiresUtc = DateTimeOffset.UtcNow.AddDays(rememberMe ? 7 : 1)
        };

        await HttpContext.SignInAsync("AdminCookie", principal, props);
    }
}
