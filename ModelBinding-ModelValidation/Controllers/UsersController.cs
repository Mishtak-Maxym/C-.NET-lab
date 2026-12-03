using Microsoft.AspNetCore.Mvc;
using ProductsValidation.Models;
using ProductsValidation.Services;

namespace ProductsValidation.Controllers;

public class UsersController(Data data) : Controller
{
    public IActionResult Index() => View(data.Users());

    [HttpGet]
    public IActionResult Create([FromQuery] User user)
    {
        return View(user);
    }

    [HttpPost, ActionName("Create"), ValidateAntiForgeryToken]
    public IActionResult Save([FromQuery] User user)
    {
        if (!ModelState.IsValid) return View("Create", user);
        if (!data.AddUser(user))
        {
            ModelState.AddModelError(nameof(User.Id), "A user with this ID already exists.");
            return View("Create", user);
        }
        return RedirectToAction(nameof(Details), new { id = user.Id });
    }

    public IActionResult Details(int id)
    {
        var user = data.FindUser(id);
        return user == null ? NotFound() : View(user);
    }
}
