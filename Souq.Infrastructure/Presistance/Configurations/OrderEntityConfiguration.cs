using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Souq.Infrastructure.Presistance.Configurations;

internal class OrderEntityConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.Property(o=>o.OrderdDate)
              .HasDefaultValueSql("getutcdate()");
        builder.Property(o=>o.Status)
              .HasConversion<string>()  
              .HasMaxLength(50);        
    }
}
