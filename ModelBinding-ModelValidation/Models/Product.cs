using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ProductsValidation.Models;

public class Product : IValidatableObject
{
    public enum Category { Toy, Technique, Clothes, Transport }
    public int Id { get; set; }
    [BindRequired, EnumDataType(typeof(Category))]
    public Category Type { get; set; }
    [Required(ErrorMessage = "Name is required.")]
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    [BindRequired, Range(typeof(decimal), "0", "100000", ErrorMessage = "Price must be between 0 and 100000.")]
    public decimal Price { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (string.IsNullOrEmpty(Description)) yield break;
        if (Description.Length <= 2)
            yield return new ValidationResult("Description must contain more than 2 characters.", new[] { nameof(Description) });
        if (!string.IsNullOrEmpty(Name) &&
            (Description == Name || !Description.StartsWith(Name, StringComparison.Ordinal)))
            yield return new ValidationResult("Description must start with Name and must not equal Name.", new[] { nameof(Description) });
    }
}
