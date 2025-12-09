using System.Reflection;
using FluentValidation;
using TurboKartingApp.Application.Config.Settings;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace TurboKartingApp.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplicationLayer(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        // Add FluentValidation.
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Add AutoMapper.
        services.Configure<LuckyPennySoftwareSettings>(configuration.GetSection(nameof(LuckyPennySoftwareSettings)));
        services.AddAutoMapper
        (
            (
                provider,
                cfg
            ) =>
            {
                cfg.LicenseKey = provider
                    .GetRequiredService<IOptions<LuckyPennySoftwareSettings>>()
                    .Value
                    .LicenseKey;
            },
            AppDomain.CurrentDomain.GetAssemblies()
        );

        // Add MediatR.
        services.AddMediatR
        (cfg =>
            {
                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());

                cfg.LicenseKey = services
                    .BuildServiceProvider()
                    .GetRequiredService<IOptions<LuckyPennySoftwareSettings>>()
                    .Value
                    .LicenseKey;
            }
        );

        return services;
    }
}