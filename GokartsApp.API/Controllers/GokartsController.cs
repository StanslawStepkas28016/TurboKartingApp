using AutoMapper;
using GokartsApp.Application.CQRS.Commands.AddGokart;
using GokartsApp.Application.CQRS.Commands.DeleteGokart;
using GokartsApp.Application.CQRS.Queries.GetAvailableGokarts;
using GokartsApp.Application.CQRS.Queries.GetGokarts;
using GokartsApp.Contracts.Commands.AddGokart;
using GokartsApp.Contracts.Commands.DeleteGokart;
using GokartsApp.Contracts.Queries.GetAvailableGokarts;
using GokartsApp.Contracts.Queries.GetGokarts;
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

        return Ok(response);
    }

    [HttpGet]
    public async Task<IActionResult> GetGokarts(
        [FromQuery] GetGokartsRequest getGokartsRequest,
        CancellationToken cancellationToken
    )
    {
        // Map to query.
        GetGokartsQuery query = _mapper.Map<GetGokartsRequest, GetGokartsQuery>(getGokartsRequest);

        // Send to mediator.
        GetGokartsQueryResult result = await _sender.Send(query, cancellationToken);

        // Map to response.
        GetGokartsResponse response = _mapper.Map<GetGokartsQueryResult, GetGokartsResponse>(result);

        return Ok(response.GokartsPaged);
    }

    [Authorize]
    [HttpGet("available")]
    public async Task<IActionResult> GetAvailableGokarts(
        [FromQuery] GetAvailableGokartsRequest getAvailableGokartsRequest,
        CancellationToken cancellationToken
    )
    {
        // Map to query (empty for now).
        GetAvailableGokartsQuery query = _mapper.Map<GetAvailableGokartsRequest, GetAvailableGokartsQuery>
            (getAvailableGokartsRequest);

        // Send to mediator.
        GetAvailableGokartsQueryResult result = await _sender.Send(query, cancellationToken);

        // Map to response.
        GetAvailableGokartsResponse response = _mapper.Map<GetAvailableGokartsQueryResult, GetAvailableGokartsResponse>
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