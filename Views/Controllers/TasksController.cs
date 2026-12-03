using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ViewTask.Models;
using ViewTask.Services;

namespace ViewTask.Controllers;

public class TasksController : Controller
{
    private static readonly string[] Markets =
        { "WellMart", "Silpo", "ATB", "Furshet", "Metro" };

    private static Dictionary<string, int> CreateShoppingList() => new()
    {
        ["Milk"] = 2,
        ["Bread"] = 2,
        ["Cake"] = 1,
        ["Ice Cream"] = 5,
        ["Cola"] = 10
    };

    private static string[] GetShippingDates() =>
        Enumerable.Range(0, 3)
            .Select(i => SimpleTimeService.NowInUkraine().Date.AddDays(i)
                .ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
            .ToArray();

    private void PrepareCart()
    {
        ViewBag.Markets = new SelectList(Markets);
        ViewBag.Products = new MultiSelectList(CreateShoppingList().Keys);
        ViewBag.ShippingDates = GetShippingDates();
    }

    public IActionResult SprintTasks() => View();
    public IActionResult Greetings() => View();
    public IActionResult ProductInfo() => View();

    public IActionResult SuperMarkets()
    {
        ViewBag.SuperMarkets = Markets.ToList();
        return View();
    }

    public IActionResult ShoppingList() => View(CreateShoppingList());

    [HttpGet]
    public IActionResult ShoppingCart()
    {
        PrepareCart();
        return View(new ShoppingOrder
        {
            Supermarket = Markets[0],
            ShippingDate = GetShippingDates()[0]
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ShoppingCart(ShoppingOrder order)
    {
        if (!Markets.Contains(order.Supermarket))
            ModelState.AddModelError(nameof(order.Supermarket), "Choose a valid supermarket.");
        if (!GetShippingDates().Contains(order.ShippingDate))
            ModelState.AddModelError(nameof(order.ShippingDate), "Choose a valid shipping date.");
        var products = CreateShoppingList();
        if (order.Products == null || order.Products.Length == 0 ||
            order.Products.Any(p => !products.ContainsKey(p)))
            ModelState.AddModelError(nameof(order.Products), "Choose products from the list.");

        if (!ModelState.IsValid)
        {
            PrepareCart();
            return View(order);
        }
        return View("OrderResult", order);
    }
}
