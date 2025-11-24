using AutoMapper;
using GokartsApp.Application.CQRS.Commands.AddGokart;
using GokartsApp.Application.CQRS.Commands.DeleteGokart;
using GokartsApp.Application.CQRS.Queries.GetAvailableGokarts;
using GokartsApp.Application.CQRS.Queries.GetGokarts;
using GokartsApp.Application.CQRS.Queries.GetGokartsForClientUi;
using GokartsApp.Contracts.Commands.AddGokart;
using GokartsApp.Contracts.Commands.DeleteGokart;
using GokartsApp.Contracts.Queries.GetAvailableGokartNumbers;
using GokartsApp.Contracts.Queries.GetGokartsForClientUi;
using GokartsApp.Contracts.Queries.GetGokartsForDashboard;
using GokartsApp.Hubs;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace GokartsApp.Controllers;

[ApiController]
[Route("api/gokarts")]
public class GokartsController : ControllerBase
{
    private readonly ILogger<GokartsController> _logger;
    private readonly IMapper _mapper;
    private readonly ISender _sender;
    private readonly IHubContext<GokartsHub> _hubContext;

    public GokartsController(
        ILogger<GokartsController> logger,
        IMapper mapper,
        ISender sender,
        IHubContext<GokartsHub> hubContext
    )
    {
        _logger = logger;
        _mapper = mapper;
        _sender = sender;
        _hubContext = hubContext;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> AddGokart(
        [FromBody] AddGokartRequest addGokartRequest,
        CancellationToken cancellationToken
    )
    {
        // Map to command.
        AddGokartCommand command = _mapper.Map<AddGokartRequest, AddGokartCommand>(addGokartRequest);

        // Send to mediator.
        AddGokartCommandResult result = await _sender.Send(command, cancellationToken);

        // Map result to response.
        AddGokartResponse response = _mapper.Map<AddGokartCommandResult, AddGokartResponse>(result);

        // Send message to clients.
        await _hubContext
            .Clients
            .All
            .SendAsync("ReceiveGokartAdded", "Gokart has been added.", cancellationToken);

        return Ok(response);
    }

    [HttpGet("client-ui")]
    public async Task<IActionResult> GetGokartsForClientUi(
        [FromQuery] GetGokartsForClientUiRequest getGokartsForUiRequest,
        CancellationToken cancellationToken
    )
    {
        // Map to query.
        GetGokartsForClientUiQuery query = _mapper.Map<GetGokartsForClientUiRequest, GetGokartsForClientUiQuery>
            (getGokartsForUiRequest);

        // Send to mediator.
        GetGokartsForClientUiQueryResult result = await _sender.Send(query, cancellationToken);

        // Map to response.
        GetGokartsForClientUiResponse response =
            _mapper.Map<GetGokartsForClientUiQueryResult, GetGokartsForClientUiResponse>(result);

        return Ok(response.GokartsPaged);
    }

    [HttpGet("dashboard")]
    public async Task<IActionResult> GetGokartsForDashboard(
        [FromQuery] GetGokartsForDashboardRequest getGokartsForDashboardRequest,
        CancellationToken cancellationToken
    )
    {
        // Map to query.
        GetGokartsForDashboardQuery forDashboardQuery =
            _mapper.Map<GetGokartsForDashboardRequest, GetGokartsForDashboardQuery>
                (getGokartsForDashboardRequest);

        // Send to mediator.
        GetGokartsForDashboardQueryResult result = await _sender.Send(forDashboardQuery, cancellationToken);

        // Map to response.
        GetGokartsForDashboardResponse forDashboardResponse =
            _mapper.Map<GetGokartsForDashboardQueryResult, GetGokartsForDashboardResponse>(result);

        return Ok(forDashboardResponse.GokartsPaged);
    }

    [Authorize]
    [HttpGet("available")]
    public async Task<IActionResult> GetAvailableGokartNumbers(
        [FromQuery] GetAvailableGokartNumbersRequest getAvailableGokartNumbersRequest,
        CancellationToken cancellationToken
    )
    {
        // Map to query (empty for now).
        GetAvailableGokartNumbersQuery query =
            _mapper.Map<GetAvailableGokartNumbersRequest, GetAvailableGokartNumbersQuery>
                (getAvailableGokartNumbersRequest);

        // Send to mediator.
        GetAvailableGokartNumbersQueryResult result = await _sender.Send(query, cancellationToken);

        // Map to response.
        GetAvailableGokartNumbersResponse response =
            _mapper.Map<GetAvailableGokartNumbersQueryResult, GetAvailableGokartNumbersResponse>
                (result);

        return Ok(response);
    }

    [Authorize]
    [HttpDelete("{idGokart:guid}")]
    public async Task<IActionResult> DeleteGokart(
        [FromRoute] Guid idGokart,
        CancellationToken cancellationToken
    )
    {
        // Map to a command.
        DeleteGokartCommand command = _mapper.Map<Guid, DeleteGokartCommand>(idGokart);

        // Send to mediator.
        DeleteGokartCommandResult result = await _sender.Send(command, cancellationToken);

        // Map to response.
        DeleteGokartResponse response = _mapper.Map<DeleteGokartCommandResult, DeleteGokartResponse>(result);

        // Send message to clients.
        await _hubContext
            .Clients
            .All
            .SendAsync("ReceiveGokartDeleted", "Gokart has been deleted.", cancellationToken);
        
        return Ok(response);
    }

    [Authorize]
    [HttpGet("weather-api-key")]
    public async Task<IActionResult> GetApiKeyForWeather(
        CancellationToken cancellationToken
    )
    {
        return Ok();
    }
}