using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskEFC.Data;
using TaskEFC.Models;
namespace TaskEFC.Controllers;
public class ProductsController(ShoppingContext db) : Controller
{
    public async Task<IActionResult> Index() => View(await db.Products.AsNoTracking().OrderBy(p=>p.Id).ToListAsync());
    public async Task<IActionResult> Details(int id)
    {
        var item=await db.Products.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);
        return item==null ? NotFound() : View(item);
    }
    [HttpGet] public IActionResult Create() => View(new Product());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Price")] Product input)
    {
        if (!ModelState.IsValid) return View(input);
        db.Products.Add(input); await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Edit(int id)
    {
        var item=await db.Products.FindAsync(id);
        return item==null ? NotFound() : View(item);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Name,Price")] Product input)
    {
        var item=await db.Products.FindAsync(id);
        if (item==null) return NotFound();
        input.Id=id;
        if (!ModelState.IsValid) return View(input);
        item.Name=input.Name; item.Price=input.Price;
        await db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Delete(int id)
    {
        var item=await db.Products.FindAsync(id);
        return item==null ? NotFound() : View(item);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item=await db.Products.FindAsync(id);
        if (item==null) return NotFound();
        db.Products.Remove(item);
        try { await db.SaveChangesAsync(); }
        catch(DbUpdateException) {
            ModelState.AddModelError("", "This item is used in an order and cannot be deleted.");
            return View("Delete",item);
        }
        return RedirectToAction(nameof(Index));
    }
}