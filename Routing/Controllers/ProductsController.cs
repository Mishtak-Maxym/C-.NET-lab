using Microsoft.AspNetCore.Mvc;
using ProductsWithRouting.Models;
using ProductsWithRouting.Services;

namespace ProductsWithRouting.Controllers;

public class ProductsController(Data data) : Controller
{
    [HttpGet("/products", Name = "ProductsList")]
    [HttpGet("/products/index")]
    [HttpGet("/items")]
    [HttpGet("/items/index")]
    public IActionResult Index([FromQuery] int? filterId, [FromQuery] string? filtername)
    {
        if (!ModelState.IsValid) return BadRequest("Invalid filterId");
        IEnumerable<Product> products = data.List();
        if (filterId.HasValue) products = products.Where(p => p.Id == filterId.Value);
        if (!string.IsNullOrWhiteSpace(filtername))
            products = products.Where(p => p.Name.Contains(filtername.Trim(), StringComparison.OrdinalIgnoreCase));
        ViewBag.FilterId = filterId;
        ViewBag.FilterName = filtername;
        return View(products.ToList());
    }

    [HttpGet("/products/{id:int}", Name = "ProductDetails")]
    [HttpGet("/products/view/{id:int}")]
    public IActionResult Details(int id)
    {
        var product = data.Find(id);
        return product == null ? Missing() : View("View", product);
    }

    [HttpGet("/products/edit/{id:int}", Name = "ProductEdit")]
    public IActionResult Edit(int id)
    {
        var product = data.Find(id);
        return product == null ? Missing() : View(product);
    }

    [HttpPost("/products/edit/{id:int}")]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, [Bind("Name,Description")] Product product)
    {
        if (data.Find(id) == null) return Missing();
        product.Id = id;
        if (!ModelState.IsValid) return View(product);
        return data.Edit(id, product) ? RedirectToRoute("ProductsList") : Missing();
    }

    [HttpGet("/products/create", Name = "ProductCreate")]
    [HttpGet("/products/new")]
    public IActionResult Create() => View(new Product());

    [HttpPost("/products/create")]
    [HttpPost("/products/new")]
    [ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Name,Description")] Product product)
    {
        if (!ModelState.IsValid) return View(product);
        data.Add(product);
        return RedirectToRoute("ProductsList");
    }

    [HttpGet("/products/delete/{id:int}", Name = "ProductDelete")]
    public IActionResult Delete(int id)
    {
        var product = data.Find(id);
        return product == null ? Missing() : View(product);
    }

    [HttpPost("/products/delete/{id:int}")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id) =>
        data.Delete(id) ? RedirectToRoute("ProductsList") : Missing();

    private IActionResult Missing() => RedirectToRoute("ProductNotFound");

    [HttpGet("/products/not-found", Name = "ProductNotFound")]
    public IActionResult ProductNotFound()
    {
        Response.StatusCode = 404;
        return View("NotFound");
    }
}
