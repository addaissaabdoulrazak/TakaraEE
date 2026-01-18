using Microsoft.Extensions.DependencyInjection;
using Takara.Application.Interfaces;
using Takara.Application.Services;

namespace Takara.Application;

/// <summary>
/// Extension pour configurer les services de l'Application.
/// </summary>
public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Services métier
        services.AddScoped<IGradeCalculationService, GradeCalculationService>();
        
        return services;
    }
}
