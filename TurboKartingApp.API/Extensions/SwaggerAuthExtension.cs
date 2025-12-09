using Microsoft.OpenApi.Models;

namespace TurboKartingApp.Extensions;

public static class SwaggerAuthExtension
{
    public static IServiceCollection AddSwaggerAuth(
        this IServiceCollection services
    )
    {
        services.AddSwaggerGen
        (c =>
            {
                c.AddSecurityDefinition
                (
                    "Bearer",
                    new OpenApiSecurityScheme
                    {
                        Name = "Authorization",
                        Type = SecuritySchemeType.ApiKey,
                        Scheme = "Bearer",
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header
                    }
                );
                c.AddSecurityRequirement
                (
                    new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = "Bearer"
                                }
                            },
                            new string[] { }
                        }
                    }
                );
            }
        );

        return services;
    }
}