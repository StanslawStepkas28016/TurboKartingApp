using GokartsApp.Application.Abstractions;
using GokartsApp.Infrastructure.Persistence.Contexts;
using GokartsApp.Infrastructure.Persistence.Repositories;
using GokartsApp.Infrastructure.UoW;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace GokartsApp.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureLayer(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        // Add database.
        services.AddDbContext<GokartsDbContext>
        (opt =>
            opt.UseNpgsql(configuration.GetConnectionString("GokartsDb"))
        );

        // Add repositories.
        services.AddScoped<IGokartRepository, GokartRepository>();

        // Add UoW.
        services.AddScoped<IUnitOfWork>
        (sp =>
            new UnitOfWork
                (sp.GetRequiredService<ILogger<UnitOfWork>>(), sp.GetRequiredService<GokartsDbContext>())
        );

        return services;
    }
}