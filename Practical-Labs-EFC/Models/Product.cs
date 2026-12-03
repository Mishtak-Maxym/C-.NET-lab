using System.ComponentModel.DataAnnotations;
namespace TaskEFC.Models;
public class Product
{
    public int Id { get; set; }
    [Required, StringLength(50)] public string Name { get; set; } = "";
    [Range(0, 100000000)] public double Price { get; set; }
    public ICollection<OrderDetails> OrderDetails { get; set; } = new List<OrderDetails>();
}