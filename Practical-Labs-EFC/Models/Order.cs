namespace TaskEFC.Models;
public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public int SupermarketId { get; set; }
    public Supermarket Supermarket { get; set; } = null!;
    public DateTime OrderDate { get; set; }
    public ICollection<OrderDetails> OrderDetails { get; set; } = new List<OrderDetails>();
}