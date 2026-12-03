using Microsoft.AspNetCore.Mvc;
using ShoppingSystemWeb.Models;
using ShoppingSystemWeb.Services;

namespace ShoppingSystemWeb.Controllers;
public class ProductsController(IProductRepository repository) : Controller
{
    public async Task<IActionResult> Index(int? pageNumber, string? searchString)
    {
        ViewBag.Search = searchString;
        return View(await repository.ListAsync(pageNumber ?? 1, searchString));
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (!id.HasValue) return NotFound();
        var product = await repository.FindAsync(id.Value);
        return product == null ? NotFound() : View(product);
    }

    [HttpGet]
    public IActionResult Create() => View(new Product());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Title,ExpiredDate,Category,Price")] Product product)
    {
        if (!ModelState.IsValid) return View(product);
        await repository.AddAsync(product);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int? id)
    {
        if (!id.HasValue) return NotFound();
        var product = await repository.FindAsync(id.Value);
        return product == null ? NotFound() : View(product);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Title,ExpiredDate,Category,Price")] Product product)
    {
        if (id != product.Id) return NotFound();
        if (!ModelState.IsValid) return View(product);
        return await repository.UpdateAsync(id, product) ? RedirectToAction(nameof(Index)) : NotFound();
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int? id)
    {
        if (!id.HasValue) return NotFound();
        var product = await repository.FindAsync(id.Value);
        return product == null ? NotFound() : View(product);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id) =>
        await repository.DeleteAsync(id) ? RedirectToAction(nameof(Index)) : NotFound();
}