using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ProductsValidation.Models;

public class PriceEdit
{
    [BindRequired]
    public int Id { get; set; }
    public string Name { get; set; } = "";
    [BindRequired, Range(typeof(decimal), "0", "100000", ErrorMessage = "Price must be between 0 and 100000.")]
    public decimal Price { get; set; }
}
