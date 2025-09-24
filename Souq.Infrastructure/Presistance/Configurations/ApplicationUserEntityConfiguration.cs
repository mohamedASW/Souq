using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Souq.Infrastructure.Presistance.Configurations;

internal class ApplicationUserEntityConfiguration : IEntityTypeConfiguration<ApplicationUser>
{
    public void Configure(EntityTypeBuilder<ApplicationUser> builder)
    {
        builder.OwnsOne(p => p.Address);
        builder.Property(p => p.FullName).HasMaxLength(300);
    }
}
