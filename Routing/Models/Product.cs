using System.ComponentModel.DataAnnotations;

namespace ProductsWithRouting.Models;

public class Product
{
    public int Id { get; set; }
    [Required, StringLength(100)]
    public string Name { get; set; } = "";
    [Required, StringLength(500)]
    public string Description { get; set; } = "";
}
