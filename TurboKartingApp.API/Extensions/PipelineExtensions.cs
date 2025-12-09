using TurboKartingApp.Middlewares;
using Serilog;

namespace TurboKartingApp.Extensions;

public static class PipelineExtensions
{
    public static IApplicationBuilder ConfigurePipeline(
        this IApplicationBuilder app,
        IWebHostEnvironment environment
    )
    {
        // Use custom middlewares.
        app.UseMiddleware<ExceptionMiddleware>();

        // Use swagger for development.
        if (environment.IsDevelopment() || environment.IsProduction())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        // Use exception middleware.
        app.UseMiddleware<ExceptionMiddleware>();

        // Use request logging middleware.
        app.UseSerilogRequestLogging();

        // Use redirections from HTTP to HTTPS.
        app.UseHttpsRedirection();

        // User routing an CORS.
        app.UseRouting();
        app.UseCors();

        // Use authentication and authorization.
        app.UseAuthentication();
        app.UseAuthorization();

        return app;
    }
}