using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Souq.Infrastructure.Presistance.Configurations;

internal class OrderItemEntityConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
      builder.HasKey(oi=> new { oi.OrderId, oi.ProductId });
    }
}
