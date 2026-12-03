using Microsoft.AspNetCore.Mvc;
using Moq;
using ShoppingSystemWeb.Controllers;
using ShoppingSystemWeb.Models;
using ShoppingSystemWeb.Services;
using Xunit;

namespace ShoppingSystemWebTest;

public class ProductsControllerTests
{
    private readonly Mock<IProductRepository> repository = new(MockBehavior.Strict);
    private ProductsController Controller() => new(repository.Object);
    private static Product Item(int id = 1) => new() { Id=id, Title="Oat cakes", Category="Grocery", Price=48.60m, ExpiredDate=new DateTime(2027,1,1) };

    [Fact]
    public async Task Index_ReturnsPageAndPassesFilter()
    {
        var page = new PaginatedList<Product>(new[] { Item() }, 4, 2, 3);
        repository.Setup(r => r.ListAsync(2, "Oat")).ReturnsAsync(page);
        var result = Assert.IsType<ViewResult>(await Controller().Index(2, "Oat"));
        Assert.Same(page, result.Model);
        repository.Verify(r => r.ListAsync(2, "Oat"), Times.Once);
    }

    [Fact]
    public async Task Index_DefaultsToFirstPage()
    {
        repository.Setup(r => r.ListAsync(1, null)).ReturnsAsync(new PaginatedList<Product>(Array.Empty<Product>(),0,1,3));
        Assert.IsType<ViewResult>(await Controller().Index(null, null));
        repository.Verify(r => r.ListAsync(1,null), Times.Once);
    }

    [Fact]
    public async Task Details_ReturnsProduct()
    {
        var product = Item();
        repository.Setup(r => r.FindAsync(1)).ReturnsAsync(product);
        Assert.Same(product, Assert.IsType<ViewResult>(await Controller().Details(1)).Model);
        repository.Verify(r => r.FindAsync(1), Times.Once);
    }

    [Fact]
    public async Task Details_NullId_Returns404()
    {
        Assert.IsType<NotFoundResult>(await Controller().Details(null));
        repository.VerifyNoOtherCalls();
    }

    [Theory]
    [InlineData("Details")]
    [InlineData("Edit")]
    [InlineData("Delete")]
    public async Task ReadActions_MissingProduct_Return404(string action)
    {
        repository.Setup(r => r.FindAsync(99)).ReturnsAsync((Product?)null);
        var controller = Controller();
        var result = action switch { "Details" => await controller.Details(99), "Edit" => await controller.Edit(99), _ => await controller.Delete(99) };
        Assert.IsType<NotFoundResult>(result);
        repository.Verify(r => r.FindAsync(99), Times.Once);
    }

    [Fact]
    public void Create_Get_ReturnsEmptyProduct()
    {
        var result = Assert.IsType<ViewResult>(Controller().Create());
        Assert.Equal(0, Assert.IsType<Product>(result.Model).Id);
        repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Create_ValidModel_SavesAndRedirects()
    {
        var product = Item(0);
        repository.Setup(r => r.AddAsync(product)).Returns(Task.CompletedTask);
        var result = Assert.IsType<RedirectToActionResult>(await Controller().Create(product));
        Assert.Equal("Index", result.ActionName);
        repository.Verify(r => r.AddAsync(product), Times.Once);
    }

    [Fact]
    public async Task Create_InvalidModel_ReturnsFormWithoutSaving()
    {
        var product = Item(0);
        var controller = Controller();
        controller.ModelState.AddModelError("Title", "Required");
        Assert.Same(product, Assert.IsType<ViewResult>(await controller.Create(product)).Model);
        repository.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Never);
        repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Edit_Get_ReturnsProduct()
    {
        var product = Item();
        repository.Setup(r => r.FindAsync(1)).ReturnsAsync(product);
        Assert.Same(product, Assert.IsType<ViewResult>(await Controller().Edit(1)).Model);
        repository.Verify(r => r.FindAsync(1), Times.Once);
    }

    [Fact]
    public async Task Edit_IdMismatch_Returns404WithoutSaving()
    {
        Assert.IsType<NotFoundResult>(await Controller().Edit(2, Item(1)));
        repository.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task Edit_InvalidModel_ReturnsFormWithoutSaving()
    {
        var product = Item();
        var controller = Controller();
        controller.ModelState.AddModelError("Price", "Invalid price");
        Assert.Same(product, Assert.IsType<ViewResult>(await controller.Edit(1, product)).Model);
        repository.Verify(r => r.UpdateAsync(It.IsAny<int>(), It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task Edit_ValidModel_SavesAndRedirects()
    {
        var product = Item();
        repository.Setup(r => r.UpdateAsync(1, product)).ReturnsAsync(true);
        Assert.Equal("Index", Assert.IsType<RedirectToActionResult>(await Controller().Edit(1, product)).ActionName);
        repository.Verify(r => r.UpdateAsync(1, product), Times.Once);
    }

    [Fact]
    public async Task Edit_MissingProduct_Returns404()
    {
        var product = Item(99);
        repository.Setup(r => r.UpdateAsync(99, product)).ReturnsAsync(false);
        Assert.IsType<NotFoundResult>(await Controller().Edit(99, product));
    }

    [Fact]
    public async Task Delete_Get_ReturnsConfirmationModel()
    {
        var product = Item();
        repository.Setup(r => r.FindAsync(1)).ReturnsAsync(product);
        Assert.Same(product, Assert.IsType<ViewResult>(await Controller().Delete(1)).Model);
        repository.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task DeleteConfirmed_DeletesAndRedirects()
    {
        repository.Setup(r => r.DeleteAsync(1)).ReturnsAsync(true);
        Assert.Equal("Index", Assert.IsType<RedirectToActionResult>(await Controller().DeleteConfirmed(1)).ActionName);
        repository.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task DeleteConfirmed_MissingProduct_Returns404()
    {
        repository.Setup(r => r.DeleteAsync(99)).ReturnsAsync(false);
        Assert.IsType<NotFoundResult>(await Controller().DeleteConfirmed(99));
    }
}