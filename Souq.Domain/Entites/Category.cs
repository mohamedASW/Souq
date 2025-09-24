namespace Souq.Domain.Entites;

public class Category : BaseEntity
{
    public int Id { get; set; }
    public ICollection<Product> Products { get; set; } = [];
}
