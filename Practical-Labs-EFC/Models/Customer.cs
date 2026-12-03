using System.ComponentModel.DataAnnotations;
namespace TaskEFC.Models;
public class Customer
{
    public int Id { get; set; }
    [Required, StringLength(50)] public string FirstName { get; set; } = "";
    [Required, StringLength(50)] public string LastName { get; set; } = "";
    [Required, StringLength(50)] public string Address { get; set; } = "";
    [Range(0, 100)] public int Discount { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}