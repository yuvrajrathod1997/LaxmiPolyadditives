using LaxmiPolyadditives.Data;
using Microsoft.AspNetCore.Mvc;

namespace LaxmiPolyadditives.Controllers;

public class ProductsController : Controller
{
    private readonly IProductRepository _products;

    public ProductsController(IProductRepository products) => _products = products;

    [HttpGet("/products")]
    public IActionResult Index()
    {
        ViewBag.Grades = _products.GetAllGrades();
        return View(_products.GetAll());
    }

    [HttpGet("/products/{slug}")]
    public IActionResult Detail(string slug)
    {
        var product = _products.GetBySlug(slug);
        if (product is null) return NotFound();

        // Canonical lower-case URL.
        if (slug != product.Slug) return RedirectPermanent($"/products/{product.Slug}");

        ViewBag.Others = _products.GetAll().Where(p => p.Slug != product.Slug).ToList();
        return View(product);
    }

    // Old static-site URLs, e.g. /Ca-Zn-one-pack.html -> /products/ca-zn-one-pack
    [HttpGet("/{page}.html")]
    public IActionResult Legacy(string page)
    {
        var product = _products.GetBySlug(page);
        return product is null ? NotFound() : RedirectPermanent($"/products/{product.Slug}");
    }
}
