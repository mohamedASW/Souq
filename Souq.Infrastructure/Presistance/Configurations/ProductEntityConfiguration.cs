using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Souq.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Souq.Infrastructure.Presistance.Configurations;
internal class ProductEntityConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.OwnsMany(p => p.ProductImages)
            .ToTable("ProductImages")
            .WithOwner()
            .HasForeignKey("ProductId");
        builder.OwnsMany(p => p.Tags)
            .ToTable("ProductTags")
            .WithOwner()
            .HasForeignKey("ProductId");
    }
}
