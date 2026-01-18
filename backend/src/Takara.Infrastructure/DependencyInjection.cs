using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Takara.Application.Interfaces;
using Takara.Infrastructure.Data;
using Takara.Infrastructure.Services;

namespace Takara.Infrastructure;

/// <summary>
/// Extension pour configurer les services de l'Infrastructure.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Configuration PostgreSQL
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                configuration.GetConnectionString("DefaultConnection"),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));
        
        // Services
        services.AddHttpContextAccessor();
        services.AddScoped<ITenantService, TenantService>();
        
        return services;
    }
}
