using AutoMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using TurboKartingApp.Application.CQRS.Commands.AddGokart;
using TurboKartingApp.Application.CQRS.Commands.ChangeGokartData;
using TurboKartingApp.Application.CQRS.Queries.GetGokartsForDashboard;
using TurboKartingApp.Contracts.Commands.AddGokart;
using TurboKartingApp.Contracts.Commands.ChangeGokartData;
using TurboKartingApp.Contracts.Queries.GetGokartsForDashboard;
using TurboKartingApp.Hubs;

namespace TurboKartingApp.Controllers;

[ApiController]
[Route("api/gokarts")]
public class GokartsController : ControllerBase
{
    private readonly ILogger<GokartsController> _logger;
    private readonly IMapper _mapper;
    private readonly ISender _sender;
    private readonly IHubContext<TurboKartingAppHub> _hubContext;

    public GokartsController(
        ILogger<GokartsController> logger,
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

    [Authorize]
    [HttpGet("dashboard")]
    public async Task<IActionResult> GetGokartsForDashboard(
        [FromQuery] GetGokartsForDashboardRequest getGokartsForDashboardRequest,
        CancellationToken cancellationToken
    )
    {
        // Map to query.
        GetGokartsForDashboardQuery query =
            _mapper.Map<GetGokartsForDashboardRequest, GetGokartsForDashboardQuery>
                (getGokartsForDashboardRequest);

        // Send to mediator.
        GetGokartsForDashboardQueryResult result = await _sender.Send(query, cancellationToken);

        // Map to response.
        GetGokartsForDashboardResponse forDashboardResponse =
            _mapper.Map<GetGokartsForDashboardQueryResult, GetGokartsForDashboardResponse>(result);

        return Ok(forDashboardResponse.GokartsPaged);
    }

    [Authorize]
    [HttpPost("data/{idGokart:guid}")]
    public async Task<IActionResult> ChangeGokartData(
        [FromRoute] Guid idGokart,
        [FromBody] ChangeGokartDataRequest changeGokartDataRequest,
        CancellationToken cancellationToken
    )
    {
        // Map to command.
        ChangeGokartDataCommand command = _mapper.Map<ChangeGokartDataRequest, ChangeGokartDataCommand>
        (
            changeGokartDataRequest,
            opt => opt.AfterMap
            ((
                    _,
                    dest
                ) => dest.IdGokart = idGokart
            )
        );

        // Send to mediator.
        ChangeGokartDataCommandResult result = await _sender.Send(command, cancellationToken);

        // Map to response.
        ChangeGokartDataResponse response = _mapper.Map<ChangeGokartDataCommandResult, ChangeGokartDataResponse>
            (result);

        return Ok(response);
    }
}