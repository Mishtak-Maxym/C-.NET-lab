using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskEFC.Data;
using TaskEFC.Models;
namespace TaskEFC.Controllers;
public class SupermarketsController(ShoppingContext db) : Controller
{
    public async Task<IActionResult> Index(int page=1)
    {
        const int size=3;
        var count=await db.Supermarkets.CountAsync();
        int total=Math.Max(1,(int)Math.Ceiling(count/(double)size));
        page=Math.Clamp(page,1,total);
        ViewBag.Page=page; ViewBag.TotalPages=total;
        return View(await db.Supermarkets.AsNoTracking().OrderBy(s=>s.Name).ThenBy(s=>s.Id).Skip((page-1)*size).Take(size).ToListAsync());
    }
    public async Task<IActionResult> Details(int id)
    {
        var item=await db.Supermarkets.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);
        return item==null ? NotFound() : View(item);
    }
    [HttpGet] public IActionResult Create() => View(new Supermarket());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Address")] Supermarket input)
    {
        if (!ModelState.IsValid) return View(input);
        db.Supermarkets.Add(input); await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Edit(int id)
    {
        var item=await db.Supermarkets.FindAsync(id);
        return item==null ? NotFound() : View(item);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Name,Address")] Supermarket input)
    {
        var item=await db.Supermarkets.FindAsync(id);
        if (item==null) return NotFound();
        input.Id=id;
        if (!ModelState.IsValid) return View(input);
        item.Name=input.Name; item.Address=input.Address;
        await db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Delete(int id)
    {
        var item=await db.Supermarkets.FindAsync(id);
        return item==null ? NotFound() : View(item);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item=await db.Supermarkets.FindAsync(id);
        if (item==null) return NotFound();
        db.Supermarkets.Remove(item);
        try { await db.SaveChangesAsync(); }
        catch(DbUpdateException) {
            ModelState.AddModelError("", "This item is used in an order and cannot be deleted.");
            return View("Delete",item);
        }
        return RedirectToAction(nameof(Index));
    }
}