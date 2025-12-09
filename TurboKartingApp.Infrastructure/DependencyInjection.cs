using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using TurboKartingApp.Application.Abstractions;
using TurboKartingApp.Infrastructure.Persistence.Contexts;
using TurboKartingApp.Infrastructure.Persistence.Repositories;
using TurboKartingApp.Infrastructure.UoW;

namespace TurboKartingApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureLayer(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        // Add database.
        services.AddDbContext<TurboKartingAppDbContext>
        (opt =>
            opt.UseNpgsql(configuration.GetConnectionString("TurboKartingAppDb"))
        );

        // Add repositories.
        services.AddScoped<IGokartRepository, GokartRepository>();
        services.AddScoped<IRideRepository, RideRepository>();

        // Add UoW.
        services.AddScoped<IUnitOfWork>
        (sp =>
            new UnitOfWork
                (sp.GetRequiredService<ILogger<UnitOfWork>>(), sp.GetRequiredService<TurboKartingAppDbContext>())
        );

        return services;
    }
}