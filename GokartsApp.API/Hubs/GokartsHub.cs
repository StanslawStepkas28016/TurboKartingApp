using Microsoft.AspNetCore.SignalR;

namespace GokartsApp.Hubs;

public class GokartsHub : Hub
{
    private readonly ILogger<GokartsHub> _logger;

    public GokartsHub(
        ILogger<GokartsHub> logger
    )
    {
        _logger = logger;
    }
}