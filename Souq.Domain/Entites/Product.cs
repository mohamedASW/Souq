using Microsoft.EntityFrameworkCore;
namespace Souq.Domain.Entites;

public class Product : BaseEntity
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public int BrandId { get; set; }
    public Brand Brand { get; set; } = null!;
    public int Quantity { get; set; }
    public double Price { get; set; }
    public ICollection<Tag> Tags { get; set; } = [];
    public ICollection<ProductImage> ProductImages { get; set; } = [];
    public ICollection<OrderItem> OrderItems { get; set; } = [];
}
[Owned]
public class ProductImage
{
    public string ImageUrl { get; set; } = string.Empty;
}
[Owned]
public class Tag
{
    public string Title { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
}
[Owned]
public class Address
{
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
}
