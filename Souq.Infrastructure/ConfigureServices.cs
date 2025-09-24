using Souq.Application.Interfaces.IRepositories;
using Souq.Infrastructure.Repositories;

namespace Souq.Infrastructure;
public static class ConfigureServices
{
    public static IServiceCollection AddInfrastrcutureServices(this IServiceCollection services, IConfiguration configuration)
    {

        var connectionstr = configuration.GetConnectionString("Default") ??
           throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlServer(connectionstr, builder => builder.MigrationsAssembly(typeof(ApplicationDbContext).Assembly)
            ));
        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());
        services.AddScoped(typeof(IRepositoryBase<>), typeof(RepositoryBase<>));
        return services;

    }
}
