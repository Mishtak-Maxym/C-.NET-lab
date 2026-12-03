using Microsoft.AspNetCore.Mvc;
using ProductsWithRouting.Services;

namespace ProductsWithRouting.Controllers;

public class UsersController(Data data) : Controller
{
    [HttpGet("/users/index")]
    [HttpGet("/users")]
    public IActionResult Index() => Unauthorized();

    [HttpPost("/users/index")]
    public IActionResult Index([FromForm] string? id)
    {
        if (id != "df2323eoT") return Unauthorized();
        Response.Headers.CacheControl = "no-store";
        return View(data.Users);
    }
}
