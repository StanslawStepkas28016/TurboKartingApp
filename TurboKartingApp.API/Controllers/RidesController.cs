using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using TurboKartingApp.Application.CQRS.Commands.AddRide;
using TurboKartingApp.Application.CQRS.Commands.ChangeRideData;
using TurboKartingApp.Application.CQRS.Queries.GetNonRidingGokarts;
using TurboKartingApp.Application.CQRS.Queries.GetRidesForClientUi;
using TurboKartingApp.Application.CQRS.Queries.GetRidesForDashboard;
using TurboKartingApp.Contracts.Commands.AddRide;
using TurboKartingApp.Contracts.Commands.ChangeRideData;
using TurboKartingApp.Contracts.Queries.GetNonRidingGokarts;
using TurboKartingApp.Contracts.Queries.GetRidesForClientUi;
using TurboKartingApp.Contracts.Queries.GetRidesForDashboard;
using TurboKartingApp.Hubs;

namespace TurboKartingApp.Controllers;

[ApiController]
[Route("api/rides")]
public class RidesController : ControllerBase
{
    private readonly ILogger<RidesController> _logger;
    private readonly IMapper _mapper;
    private readonly ISender _sender;
    private readonly IHubContext<TurboKartingAppHub> _hubContext;

    public RidesController(
        ILogger<RidesController> logger,
        IMapper mapper,
        ISender sender,
        IHubContext<TurboKartingAppHub> hubContext
    )
    {
        _logger = logger;
        _mapper = mapper;
        _sender = sender;
        _hubContext = hubContext;
    }

    [Authorize]
    [HttpPost("{idGokart:guid}")]
    public async Task<IActionResult> AddRide(
        [FromRoute] Guid idGokart,
        [FromBody] AddRideRequest addRideRequest,
        CancellationToken cancellationToken
    )
    {
        // Map to command.
        AddRideCommand command = _mapper.Map<AddRideRequest, AddRideCommand>
        (
            addRideRequest,
            opt => opt.AfterMap
            ((
                    _,
                    dest
                ) => dest.IdGokart = idGokart
            )
        );

        // Send to mediator.
        AddRideCommandResult result = await _sender.Send(command, cancellationToken);

        // Map to response.
        AddRideResponse response = _mapper.Map<AddRideCommandResult, AddRideResponse>(result);

        // Send message to clients.
        await _hubContext
            .Clients
            .All
            .SendAsync("ReceiveRideAdded", "Gokart ride has been added.", cancellationToken);

        return Ok(response);
    }

    [Authorize]
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetRidesForDashboard(
        [FromQuery] GetRidesForDashboardRequest getRidesForDashboardRequest,
        CancellationToken cancellationToken
    )
    {
        // Map to query.
        GetRidesForDashboardQuery query =
            _mapper.Map<GetRidesForDashboardRequest, GetRidesForDashboardQuery>
                (getRidesForDashboardRequest);

        // Send to mediator.
        GetRidesForDashboardQueryResult result = await _sender.Send(query, cancellationToken);

        // Map to response.
        GetRidesForDashboardResponse response =
            _mapper.Map<GetRidesForDashboardQueryResult, GetRidesForDashboardResponse>(result);

        return Ok(response.RidesPaged);
    }

    [Authorize]
    [HttpPost("data/{idRide:guid}")]
    public async Task<IActionResult> ChangeRideData(
        [FromRoute] Guid idRide,
        [FromBody] ChangeRideDataRequest changeRideDataRequest,
        CancellationToken cancellationToken
    )
    {
        // Map to command.
        ChangeRideDataCommand command = _mapper.Map<ChangeRideDataRequest, ChangeRideDataCommand>
        (
            changeRideDataRequest,
            opt => opt.AfterMap
            ((
                    _,
                    dest
                ) => dest.IdRide = idRide
            )
        );

        // Send to mediator.
        ChangeRideDataCommandResult result = await _sender.Send(command, cancellationToken);

        // Map to response.
        ChangeRideDataResponse response = _mapper.Map<ChangeRideDataCommandResult, ChangeRideDataResponse>(result);

        // Send message to clients.
        await _hubContext
            .Clients
            .All
            .SendAsync("ReceiveRideModified", "Gokart ride has been modified or removed.", cancellationToken);

        return Ok(response);
    }

    [Authorize]
    [HttpGet("non-riding")]
    public async Task<IActionResult> GetNonRidingGokarts(
        [FromQuery] GetNonRidingGokartsRequest getNonRidingGokartsRequest,
        CancellationToken cancellationToken
    )
    {
        // Map to query (empty for now).
        GetNonRidingGokartsQuery query =
            _mapper.Map<GetNonRidingGokartsRequest, GetNonRidingGokartsQuery>
                (getNonRidingGokartsRequest);

        // Send to mediator.
        GetNonRidingGokartsQueryResult result = await _sender.Send(query, cancellationToken);

        // Map to response.
        GetNonRidingGokartsResponse response =
            _mapper.Map<GetNonRidingGokartsQueryResult, GetNonRidingGokartsResponse>
                (result);

        return Ok(response);
    }

    [HttpGet("client-ui")]
    public async Task<IActionResult> GetRidesForClientUi(
        [FromQuery] GetRidesForClientUiRequest getRidesForClientUiRequest,
        CancellationToken cancellationToken
    )
    {
        // Map to query.
        GetRidesForClientUiQuery query =
            _mapper.Map<GetRidesForClientUiRequest, GetRidesForClientUiQuery>
                (getRidesForClientUiRequest);

        // Send to mediator.
        GetRidesForClientUiQueryResult result = await _sender.Send(query, cancellationToken);

        // Map to response.
        GetRidesForClientUiResponse response =
            _mapper.Map<GetRidesForClientUiQueryResult, GetRidesForClientUiResponse>(result);

        return Ok(response.RidesPaged);
    }
}