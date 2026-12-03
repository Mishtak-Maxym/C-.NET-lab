using System.ComponentModel.DataAnnotations;
using ShoppingSystemWeb.Models;
using Xunit;

namespace ShoppingSystemWebTest;
public class ProductValidationTests
{
    private static Product Item() => new() { Title="Oat cakes", Category="Grocery", Price=50m, ExpiredDate=new DateTime(2027,1,1) };
    private static List<ValidationResult> Validate(Product p)
    {
        var errors = new List<ValidationResult>();
        Validator.TryValidateObject(p, new ValidationContext(p), errors, true);
        return errors;
    }

    [Fact] public void ValidProduct_HasNoErrors() => Assert.Empty(Validate(Item()));

    [Theory]
    [InlineData(0)]
    [InlineData(1001)]
    public void InvalidPrice_ReturnsError(int price)
    {
        var p = Item(); p.Price = price;
        Assert.Contains(Validate(p), e => e.MemberNames.Contains(nameof(Product.Price)));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(1000)]
    public void BoundaryPrice_IsAccepted(int price)
    {
        var p = Item(); p.Price = price;
        Assert.Empty(Validate(p));
    }

    [Theory]
    [InlineData("")]
    [InlineData("Milk")]
    public void InvalidTitle_ReturnsError(string title)
    {
        var p = Item(); p.Title = title;
        Assert.Contains(Validate(p), e => e.MemberNames.Contains(nameof(Product.Title)));
    }

    [Fact] public void MissingCategory_ReturnsError()
    {
        var p = Item(); p.Category = "";
        Assert.Contains(Validate(p), e => e.MemberNames.Contains(nameof(Product.Category)));
    }
}