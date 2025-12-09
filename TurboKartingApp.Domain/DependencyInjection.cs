using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace TurboKartingApp.Domain;

public static class DependencyInjection
{
    public static IServiceCollection AddDomainLayer(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        return services;
    }
}