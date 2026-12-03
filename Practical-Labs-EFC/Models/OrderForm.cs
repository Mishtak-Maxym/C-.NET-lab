using System.ComponentModel.DataAnnotations;
namespace TaskEFC.Models;
public class OrderForm
{
    public int Id { get; set; }
    [Range(1, int.MaxValue)] public int CustomerId { get; set; }
    [Range(1, int.MaxValue)] public int SupermarketId { get; set; }
    [DataType(DataType.Date)] public DateTime OrderDate { get; set; } = DateTime.Today;
    public List<OrderLine> Lines { get; set; } = new();
}
public class OrderLine
{
    public int ProductId { get; set; }
    [Range(0, 1000000)] public double Quantity { get; set; }
}