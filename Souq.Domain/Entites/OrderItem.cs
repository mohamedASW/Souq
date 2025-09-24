namespace Souq.Domain.Entites;

public class OrderItem
{
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public int ProductId { get; set; }
    public Product Product { get; set; } = null!;
    public int Quntity { get; set; }
    public double Price { get; set; }
    public float Discount { get; set; }
}
