using System.Text;
using TurboKartingApp.Config.Settings;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Serilog;

namespace TurboKartingApp.Extensions;

public static class AuthExtension
{
    public static IServiceCollection AddSymmetricAuth(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        services.Configure<JwtSettings>(configuration.GetSection(nameof(JwtSettings)));

        // Add symmetric authentication schema.
        services
            .AddAuthentication
            (options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                }
            )
            .AddJwtBearer
            (options =>
                {
                    JwtSettings jwtSettings = services
                        .BuildServiceProvider()
                        .GetRequiredService<IOptions<JwtSettings>>()
                        .Value;

                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtSettings.Issuer,
                        ValidateAudience = true,
                        ValidAudience = jwtSettings.Audience,
                        IssuerSigningKey =
                            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Secret))
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnAuthenticationFailed = context =>
                        {
                            Log.Information("Token provided, {Token}", context.Request.Headers["Authorization"]);

                            return Task.CompletedTask;
                        }
                    };
                }
            );

        return services;
    }
}