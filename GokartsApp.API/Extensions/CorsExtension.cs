using GokartsApp.Config.Settings;
using Microsoft.Extensions.Options;

namespace GokartsApp.Extensions;

public static class CorsExtension
{
    public static IServiceCollection AddCorsPolicy(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.Configure<FrontendSettings>(configuration.GetSection(nameof(FrontendSettings)));

        services.AddCors
        (options =>
            {
                options.AddDefaultPolicy
                (policyBuilder =>
                    {
                        FrontendSettings frontendSettings = services
                            .BuildServiceProvider()
                            .GetRequiredService<IOptions<FrontendSettings>>()
                            .Value;

                        policyBuilder
                            .WithOrigins(frontendSettings.Urls)
                            .AllowAnyHeader()
                            .AllowCredentials();
                    }
                );
            }
        );

        return services;
    }
}