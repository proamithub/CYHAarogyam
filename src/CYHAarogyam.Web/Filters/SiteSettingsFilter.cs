using CYHAarogyam.Core.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CYHAarogyam.Web.Filters;

/// <summary>
/// Populates dynamic SiteSettings from SQL Server for shared layout navigation and footer.
/// Skips database lookup when the action already loaded SiteSettings (such as HomeController.Index).
/// </summary>
public sealed class SiteSettingsFilter(IHomeService homeService) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var executed = await next();

        if (executed.Result is ViewResult viewResult && !viewResult.ViewData.ContainsKey("SiteSettings"))
        {
            viewResult.ViewData["SiteSettings"] = await homeService.GetSiteSettingsAsync();
        }
    }
}
