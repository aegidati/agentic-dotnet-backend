using Application.Contracts;
using Application.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Api.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IHealthCheckService, HealthCheckService>();
        return services;
    }

    public static IServiceCollection AddInfrastructureServicesLayer(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        return Infrastructure.DependencyInjection.ServiceCollectionExtensions
            .AddInfrastructureServices(services, configuration);
    }
}
