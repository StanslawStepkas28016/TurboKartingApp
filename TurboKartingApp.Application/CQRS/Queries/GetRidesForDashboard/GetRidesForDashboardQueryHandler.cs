using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.Extensions.Logging;
using TurboKartingApp.Application.Abstractions;
using TurboKartingApp.Application.Dtos;

namespace TurboKartingApp.Application.CQRS.Queries.GetRidesForDashboard;

public class
    GetRidesForDashboardQueryHandler : IRequestHandler<GetRidesForDashboardQuery,
    GetRidesForDashboardQueryResult>
{
    private readonly ILogger<GetRidesForDashboardQueryHandler> _logger;
    private readonly IValidator<GetRidesForDashboardQuery> _inputValidator;
    private readonly IRideRepository _rideRepository;
    private readonly IGokartRepository _gokartRepository;
    private readonly IMapper _mapper;

    public GetRidesForDashboardQueryHandler(
        ILogger<GetRidesForDashboardQueryHandler> logger,
        IValidator<GetRidesForDashboardQuery> inputValidator,
        IRideRepository rideRepository,
        IGokartRepository gokartRepository,
        IMapper mapper
    )
    {
        _logger = logger;
        _inputValidator = inputValidator;
        _rideRepository = rideRepository;
        _gokartRepository = gokartRepository;
        _mapper = mapper;
    }

    public async Task<GetRidesForDashboardQueryResult> Handle(
        GetRidesForDashboardQuery getRidesForDashboardQuery,
        CancellationToken cancellationToken
    )
    {
        // Validate the input.
        ValidationResult inputValidationResult = await _inputValidator.ValidateAsync
            (getRidesForDashboardQuery, cancellationToken);

        if (!inputValidationResult.IsValid)
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: Input validation failed, data provided {@DataProvided}. {Errors}",
                nameof(GetRidesForDashboardQuery),
                nameof(Handle),
                getRidesForDashboardQuery,
                inputValidationResult.Errors.FirstOrDefault()!.ErrorMessage
            );

            throw new ArgumentException($"{inputValidationResult.Errors.FirstOrDefault()}");
        }

        // Ensure all ride statuses are set and correct to before fetching information.
        await _rideRepository.ExecuteSetStatusesForAllInProgressRidesAsync(cancellationToken);

        // Fetch information about rides.
        PagedListDto<RideDto> ridesPaged = await _rideRepository.GetRidesPagedForDashboardAsync
        (
            getRidesForDashboardQuery.Page,
            getRidesForDashboardQuery.PageSize,
            getRidesForDashboardQuery.SearchTerm,
            getRidesForDashboardQuery.RideStatusNameFilterTerm,
            cancellationToken
        );

        // Map to result.
        GetRidesForDashboardQueryResult result =
            _mapper.Map<PagedListDto<RideDto>, GetRidesForDashboardQueryResult>(ridesPaged);

        return result;
    }
}