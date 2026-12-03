using Microsoft.AspNetCore.Mvc;

namespace ProductsWithRouting.Controllers;

public class HomeController : Controller
{
    [HttpGet("/")]
    [HttpGet("/home/index")]
    public IActionResult Index() => View();
}
