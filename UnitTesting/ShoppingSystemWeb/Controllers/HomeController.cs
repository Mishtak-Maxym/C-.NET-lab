using Microsoft.AspNetCore.Mvc;
namespace ShoppingSystemWeb.Controllers;
public class HomeController : Controller
{
    public IActionResult Index() => View();
}