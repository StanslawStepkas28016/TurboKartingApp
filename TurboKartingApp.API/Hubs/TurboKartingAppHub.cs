using Microsoft.AspNetCore.SignalR;

namespace TurboKartingApp.Hubs;

public class TurboKartingAppHub : Hub
{
    private readonly ILogger<TurboKartingAppHub> _logger;

    public TurboKartingAppHub(
        ILogger<TurboKartingAppHub> logger
    )
    {
        _logger = logger;
    }
}