using System.ComponentModel.DataAnnotations;

namespace ViewTask.Models;

public class ShoppingOrder
{
    [Required(ErrorMessage = "Enter your full name.")]
    [StringLength(120)]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Enter your address.")]
    [StringLength(250)]
    public string Address { get; set; } = "";

    [Required]
    public string Supermarket { get; set; } = "";

    [Required]
    public string ShippingDate { get; set; } = "";

    [MinLength(1, ErrorMessage = "Select at least one product.")]
    public string[] Products { get; set; } = Array.Empty<string>();
}
