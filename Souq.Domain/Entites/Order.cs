using Souq.Domain.Consts;

namespace Souq.Domain.Entites;

public class Order
{
    public int Id { get; set; }
    public DateTime OrderdDate { get; set; }
    public DateTime RequiredDate { get; set; }
    public DateTime ShippedDate { get; set; }
    public OrderStatus Status { get; set; }
    public ICollection<OrderItem> OrderItems { get; set; } = [];
    // customer id 
    public ApplicationUser Customer { get; set; } = null!;
    public string CustomerId { get; set; } = string.Empty;
    // Staff id
    public ApplicationUser Staff { get; set; } = null!;
    public string StaffId { get; set; } = string.Empty;
}
