using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskEFC.Data;
using TaskEFC.Models;
namespace TaskEFC.Controllers;
public class CustomersController(ShoppingContext db) : Controller
{
    public async Task<IActionResult> Index(string? sortOrder, string? searchString)
    {
        ViewBag.Search=searchString;
        ViewBag.NameSort=sortOrder=="name_desc" || sortOrder=="address" || sortOrder=="address_desc" ? "name" : "name_desc";
        ViewBag.AddressSort=sortOrder=="address" ? "address_desc" : "address";
        IQueryable<Customer> query=db.Customers.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(searchString)) query=query.Where(c=>c.LastName.ToLower().Contains(searchString.ToLower()) || c.FirstName.ToLower().Contains(searchString.ToLower()));
        query=sortOrder switch { "name_desc"=>query.OrderByDescending(c=>c.LastName).ThenBy(c=>c.Id), "address"=>query.OrderBy(c=>c.Address).ThenBy(c=>c.Id), "address_desc"=>query.OrderByDescending(c=>c.Address).ThenBy(c=>c.Id), _=>query.OrderBy(c=>c.LastName).ThenBy(c=>c.Id) };
        return View(await query.ToListAsync());
    }
    public async Task<IActionResult> Details(int id)
    {
        var item=await db.Customers.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);
        return item==null ? NotFound() : View(item);
    }
    [HttpGet] public IActionResult Create() => View(new Customer());
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("LastName,FirstName,Address,Discount")] Customer input)
    {
        if (!ModelState.IsValid) return View(input);
        db.Customers.Add(input); await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Edit(int id)
    {
        var item=await db.Customers.FindAsync(id);
        return item==null ? NotFound() : View(item);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("LastName,FirstName,Address,Discount")] Customer input)
    {
        var item=await db.Customers.FindAsync(id);
        if (item==null) return NotFound();
        input.Id=id;
        if (!ModelState.IsValid) return View(input);
        item.LastName=input.LastName; item.FirstName=input.FirstName; item.Address=input.Address; item.Discount=input.Discount;
        await db.SaveChangesAsync(); return RedirectToAction(nameof(Index));
    }
    [HttpGet] public async Task<IActionResult> Delete(int id)
    {
        var item=await db.Customers.FindAsync(id);
        return item==null ? NotFound() : View(item);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var item=await db.Customers.FindAsync(id);
        if (item==null) return NotFound();
        db.Customers.Remove(item);
        try { await db.SaveChangesAsync(); }
        catch(DbUpdateException) {
            ModelState.AddModelError("", "This item is used in an order and cannot be deleted.");
            return View("Delete",item);
        }
        return RedirectToAction(nameof(Index));
    }
}