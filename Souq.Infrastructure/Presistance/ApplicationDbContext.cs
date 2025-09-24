namespace Souq.Infrastructure.Presistance;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options) , IApplicationDbContext
{
    public DbSet<Product> products { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Brand> Brands { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderItem> OrderItems { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        var foreignkeys = builder.Model.GetEntityTypes()
              .SelectMany(t => t.GetForeignKeys())
               .Where(f => f.DeleteBehavior == DeleteBehavior.Cascade && !f.IsOwnership);
        foreach (var foreignKey in foreignkeys)
        {
            foreignKey.DeleteBehavior = DeleteBehavior.Restrict;
        }

        builder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
