using CYHAarogyam.Core.Interfaces.Services;
using CYHAarogyam.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CYHAarogyam.Web.Controllers;

[Route("shop")]
public sealed class ShopController(IProductService productService) : Controller
{
    [HttpGet("")]
    public async Task<IActionResult> Index(
        [FromQuery] string? category,
        [FromQuery] string? search,
        [FromQuery] int page = 1)
    {
        var categories = await productService.GetCategoriesAsync();
        var products = await productService.GetProductsAsync(category, search, page, pageSize: 12);

        return View(new ProductListViewModel
        {
            Categories = categories,
            Products = products,
            ActiveCategory = category,
            SearchTerm = search
        });
    }

    [HttpGet("{slug}")]
    public async Task<IActionResult> Details(string slug)
    {
        var product = await productService.GetProductDetailAsync(slug);
        return product is null ? NotFound() : View(product);
    }
}
