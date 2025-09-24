
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;
using Souq.Domain.Entites;
using Souq.Infrastructure;
using Souq.Infrastructure.Presistance;

namespace Souq.Api;

public static class ConfigureServices
{
    public static IServiceCollection AddApiDependencies(this IServiceCollection services , IConfiguration configuration)
    {
        
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        services.AddIdentity<ApplicationUser, IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddDefaultTokenProviders();

        return services;
    }
}
