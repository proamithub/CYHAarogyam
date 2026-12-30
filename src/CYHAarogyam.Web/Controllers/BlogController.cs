using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.Web.Controllers;

[Route("blog")]
public sealed class BlogController(IBlogService blogService) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(
        [FromQuery] string? category,
        [FromQuery] string? lang,
        [FromQuery] string? search,
        [FromQuery] int page = 1)
    {
        var categories = await blogService.GetCategoriesAsync();
        var posts = await blogService.GetPostsAsync(category, lang, search, page, pageSize: 12);

        return View(new BlogListViewModel
        {
            Categories = categories,
            Posts = posts,
            ActiveCategory = category,
            LanguageCode = lang,
            SearchTerm = search
        });
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> Details(string slug)
    {
        var model = await blogService.GetPostDetailAsync(slug);
        return model is null ? NotFound() : View(model);
    }
}
