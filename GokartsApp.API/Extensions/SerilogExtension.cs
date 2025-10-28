using Serilog;

namespace GokartsApp.Extensions;

public static class SerilogExtension
{
    public static void AddSerilogLogging(
        this IHostBuilder hostBuilder
    )
    {
        hostBuilder.UseSerilog
        ((
                context,
                configuration
            ) =>
            {
                configuration.ReadFrom.Configuration(context.Configuration);
            }
        );
    }
}