using System.Diagnostics;
using LaxmiPolyadditives.Data;
using LaxmiPolyadditives.Models;
using Microsoft.AspNetCore.Mvc;

namespace LaxmiPolyadditives.Controllers;

public class HomeController : Controller
{
    private readonly IProductRepository _products;
    private readonly IEnquiryStore _enquiries;
    private readonly ILogger<HomeController> _logger;

    public HomeController(IProductRepository products, IEnquiryStore enquiries, ILogger<HomeController> logger)
    {
        _products = products;
        _enquiries = enquiries;
        _logger = logger;
    }

    [HttpGet("/")]
    public IActionResult Index() => View(_products.GetAll());

    [HttpGet("/about")]
    public IActionResult About() => View(_products.GetAll());

    [HttpGet("/contact")]
    public IActionResult Contact(string? product)
    {
        ViewBag.Products = _products.GetAll();
        return View(new Enquiry { ProductSlug = _products.GetBySlug(product ?? "")?.Slug });
    }

    [HttpPost("/contact")]
    [ValidateAntiForgeryToken]
    public IActionResult Contact(Enquiry model)
    {
        if (!ModelState.IsValid)
        {
            ViewBag.Products = _products.GetAll();
            return View(model);
        }

        var saved = _enquiries.Add(model);
        _logger.LogInformation("Enquiry #{Id} received from {Name} ({Email}) for {Product}",
            saved.Id, saved.Name, saved.Email, saved.ProductSlug ?? "general");

        TempData["EnquirySent"] = model.Name;
        return Redirect("/contact#enquiry");
    }

    // Old static-site URLs keep working.
    [HttpGet("/index.html")] public IActionResult LegacyHome() => RedirectPermanent("/");
    [HttpGet("/about.html")] public IActionResult LegacyAbout() => RedirectPermanent("/about");
    [HttpGet("/contact.html")] public IActionResult LegacyContact() => RedirectPermanent("/contact");

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [Route("/error")]
    public IActionResult Error() => View(model: Activity.Current?.Id ?? HttpContext.TraceIdentifier);

    [Route("/not-found")]
    public IActionResult NotFoundPage()
    {
        Response.StatusCode = 404;
        return View("NotFound", _products.GetAll());
    }
}
