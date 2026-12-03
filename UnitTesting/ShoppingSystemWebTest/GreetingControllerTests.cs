using Microsoft.AspNetCore.Mvc;
using ShoppingSystemWeb.Controllers;
using Xunit;
namespace ShoppingSystemWebTest;
public class GreetingControllerTests
{
    [Fact] public void Index_ReturnsView() => Assert.IsType<ViewResult>(new GreetingController().Index());
}