namespace Souq.Domain.Entites;

public class Brand : BaseEntity
{
    public int Id { get; set; }
    public ICollection<Product> Products { get; set; } = [];
}
