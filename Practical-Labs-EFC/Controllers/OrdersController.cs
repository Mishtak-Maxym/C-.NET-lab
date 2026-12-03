using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TaskEFC.Data;
using TaskEFC.Models;

namespace TaskEFC.Controllers;
public class OrdersController(ShoppingContext db) : Controller
{
    private IQueryable<Order> Related() => db.Orders.Include(o => o.Customer).Include(o => o.Supermarket)
        .Include(o => o.OrderDetails).ThenInclude(d => d.Product);
    public async Task<IActionResult> Index(int? id)
    {
        ViewBag.Selected = id.HasValue ? await Related().AsNoTracking().FirstOrDefaultAsync(o => o.Id == id) : null;
        if (id.HasValue && ViewBag.Selected == null) return NotFound();
        return View(await Related().AsNoTracking().OrderByDescending(o => o.OrderDate).ThenBy(o => o.Id).ToListAsync());
    }
    public async Task<IActionResult> Details(int id)
    {
        var order = await Related().AsNoTracking().FirstOrDefaultAsync(o => o.Id == id);
        return order == null ? NotFound() : View(order);
    }
    private async Task Prepare()
    {
        var customers = await db.Customers.AsNoTracking().OrderBy(c => c.LastName).ToListAsync();
        ViewBag.Customers = new SelectList(customers.Select(c => new { c.Id, Name = c.FirstName + " " + c.LastName }), "Id", "Name");
        ViewBag.Supermarkets = new SelectList(await db.Supermarkets.AsNoTracking().OrderBy(s => s.Name).ToListAsync(), "Id", "Name");
        ViewBag.Products = await db.Products.AsNoTracking().OrderBy(p => p.Id).ToListAsync();
    }
    private async Task ValidateOrder(OrderForm form)
    {
        if (!await db.Customers.AnyAsync(c => c.Id == form.CustomerId))
            ModelState.AddModelError(nameof(form.CustomerId), "Select an existing customer.");
        if (!await db.Supermarkets.AnyAsync(s => s.Id == form.SupermarketId))
            ModelState.AddModelError(nameof(form.SupermarketId), "Select an existing supermarket.");
        if (form.OrderDate == default) ModelState.AddModelError(nameof(form.OrderDate), "Enter a valid date.");
        var ids = await db.Products.Select(p => p.Id).ToListAsync();
        if (form.Lines.Count == 0 || !form.Lines.Any(l => l.Quantity > 0))
            ModelState.AddModelError("", "Choose at least one product with positive quantity.");
        if (form.Lines.Any(l => !ids.Contains(l.ProductId) || !double.IsFinite(l.Quantity)) ||
            form.Lines.Select(l => l.ProductId).Distinct().Count() != form.Lines.Count)
            ModelState.AddModelError("", "Invalid product selection.");
    }
    private async Task Normalize(OrderForm form)
    {
        var ids = await db.Products.OrderBy(p => p.Id).Select(p => p.Id).ToListAsync();
        var quantities = form.Lines.GroupBy(l => l.ProductId).ToDictionary(g => g.Key, g => g.First().Quantity);
        form.Lines = ids.Select(id => new OrderLine { ProductId = id, Quantity = quantities.GetValueOrDefault(id) }).ToList();
        await Prepare();
    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var form = new OrderForm();
        await Normalize(form);
        return View(form);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(OrderForm form)
    {
        await ValidateOrder(form);
        if (!ModelState.IsValid) { await Normalize(form); return View(form); }
        var order = new Order { CustomerId=form.CustomerId, SupermarketId=form.SupermarketId, OrderDate=form.OrderDate,
            OrderDetails=form.Lines.Where(l => l.Quantity > 0).Select(l => new OrderDetails { ProductId=l.ProductId, Quantity=l.Quantity }).ToList() };
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id=order.Id });
    }
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var order = await Related().AsNoTracking().FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        var form = new OrderForm { Id=id, CustomerId=order.CustomerId, SupermarketId=order.SupermarketId, OrderDate=order.OrderDate,
            Lines=order.OrderDetails.Select(l => new OrderLine { ProductId=l.ProductId, Quantity=l.Quantity }).ToList() };
        await Normalize(form);
        return View(form);
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, OrderForm form)
    {
        var order = await Related().FirstOrDefaultAsync(o => o.Id == id);
        if (order == null) return NotFound();
        form.Id=id;
        await ValidateOrder(form);
        if (!ModelState.IsValid) { await Normalize(form); return View(form); }
        order.CustomerId=form.CustomerId; order.SupermarketId=form.SupermarketId; order.OrderDate=form.OrderDate;
        var quantities = form.Lines.Where(l => l.Quantity > 0).ToDictionary(l => l.ProductId, l => l.Quantity);
        foreach (var line in order.OrderDetails.ToList())
        {
            if (quantities.Remove(line.ProductId, out double q)) line.Quantity=q;
            else db.OrderDetails.Remove(line);
        }
        foreach (var line in quantities) order.OrderDetails.Add(new OrderDetails { ProductId=line.Key, Quantity=line.Value });
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }
    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var order = await Related().AsNoTracking().FirstOrDefaultAsync(o => o.Id == id);
        return order == null ? NotFound() : View(order);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var order = await db.Orders.FindAsync(id);
        if (order == null) return NotFound();
        db.Orders.Remove(order); await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}