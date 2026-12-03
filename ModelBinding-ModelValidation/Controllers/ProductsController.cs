using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProductsValidation.Models;
using ProductsValidation.Services;

namespace ProductsValidation.Controllers;

public class ProductsController(Data data) : Controller
{
    private void Categories(Product.Category selected)
    {
        ViewBag.Categories = new SelectList(Enum.GetValues<Product.Category>(), selected);
    }

    public IActionResult Index(int? filterId, string? filtername)
    {
        IEnumerable<Product> list = data.Products();
        if (filterId.HasValue) list = list.Where(p => p.Id == filterId);
        if (!string.IsNullOrWhiteSpace(filtername))
            list = list.Where(p => p.Name.Contains(filtername, StringComparison.OrdinalIgnoreCase));
        return View(list);
    }

    public IActionResult Details(int id)
    {
        var p = data.Find(id);
        return p == null ? Missing() : View("View", p);
    }

    [ActionName("View")]
    public IActionResult ProductView(int id) => Details(id);

    [HttpGet]
    public IActionResult Create()
    {
        Categories(Product.Category.Toy);
        return View(new Product());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create([Bind("Name,Description,Price,Type")] Product product)
    {
        if (!ModelState.IsValid)
        {
            Categories(product.Type);
            return View(product);
        }
        return RedirectToAction(nameof(Details), new { id = data.Add(product) });
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var product = data.Find(id);
        if (product == null) return Missing();
        Categories(product.Type);
        return View(product);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(int id, [Bind("Name,Description,Price,Type")] Product product)
    {
        if (data.Find(id) == null) return Missing();
        product.Id = id;
        if (!ModelState.IsValid)
        {
            Categories(product.Type);
            return View(product);
        }
        return data.Edit(id, product) ? RedirectToAction(nameof(Details), new { id }) : Missing();
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var p = data.Find(id);
        return p == null ? Missing() : View(p);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id) => data.Delete(id) ? RedirectToAction(nameof(Index)) : Missing();

    private IActionResult Missing()
    {
        Response.StatusCode = 404;
        return View("NotExists");
    }

    [HttpGet]
    public IActionResult EditPrices([FromQuery] Product.Category category)
    {
        if (!ModelState.IsValid || !Enum.IsDefined(category) || !Request.Query.ContainsKey("category")) return BadRequest();
        ViewBag.Category = category;
        return View(data.Prices(category));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult EditPrices([FromQuery] Product.Category category, [FromForm] List<PriceEdit> rows)
    {
        if (!Enum.IsDefined(category) || !Request.Query.ContainsKey("category") || ModelState.ContainsKey("category") && ModelState["category"]!.Errors.Count > 0) return BadRequest();
        ViewBag.Category = category;
        var original = data.Prices(category);
        bool sameIds = rows.Count == original.Count && rows.Select(r => r.Id).SequenceEqual(original.Select(r => r.Id));
        if (!sameIds)
        {
            ModelState.Clear();
            ModelState.AddModelError("", "Product list has changed. Please enter prices again.");
            return View(original);
        }
        for (int i = 0; i < rows.Count; i++)
        {
            rows[i].Name = original[i].Name;
            ModelState.Remove($"rows[{i}].Name");
        }
        if (!ModelState.IsValid) return View(rows);
        if (!data.UpdatePrices(category, rows))
        {
            ModelState.AddModelError("", "Prices were not saved. Please try again.");
            return View(rows);
        }
        return RedirectToAction(nameof(Index));
    }
}
