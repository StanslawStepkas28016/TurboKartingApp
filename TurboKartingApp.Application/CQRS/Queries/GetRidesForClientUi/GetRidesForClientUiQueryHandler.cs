using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.Extensions.Logging;
using TurboKartingApp.Application.Abstractions;
using TurboKartingApp.Application.Dtos;

namespace TurboKartingApp.Application.CQRS.Queries.GetRidesForClientUi;

public class
    GetRidesForClientUiQueryHandler : IRequestHandler<GetRidesForClientUiQuery,
    GetRidesForClientUiQueryResult>
{
    private readonly ILogger<GetRidesForClientUiQueryHandler> _logger;
    private readonly IValidator<GetRidesForClientUiQuery> _inputValidator;
    private readonly IRideRepository _rideRepository;
    private readonly IMapper _mapper;

    public GetRidesForClientUiQueryHandler(
        ILogger<GetRidesForClientUiQueryHandler> logger,
        IValidator<GetRidesForClientUiQuery> inputValidator,
        IRideRepository rideRepository,
        IMapper mapper
    )
    {
        _logger = logger;
        _inputValidator = inputValidator;
        _rideRepository = rideRepository;
        _mapper = mapper;
    }

    public async Task<GetRidesForClientUiQueryResult> Handle(
        GetRidesForClientUiQuery getRidesForClientUiQuery,
        CancellationToken cancellationToken
    )
    {
        // Validate the input.
        ValidationResult inputValidationResult = await _inputValidator
            .ValidateAsync(getRidesForClientUiQuery, cancellationToken);

        if (!inputValidationResult.IsValid)
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: Input validation failed, data provided {@DataProvided}. {Errors}",
                nameof(GetRidesForClientUiQueryHandler),
                nameof(Handle),
                getRidesForClientUiQuery,
                inputValidationResult.Errors.FirstOrDefault()!.ErrorMessage
            );

            throw new ArgumentException($"{inputValidationResult.Errors.FirstOrDefault()}");
        }

        // Ensure all ride statuses are set and correct to before fetching information.
        await _rideRepository.ExecuteSetStatusesForAllInProgressRidesAsync(cancellationToken);

        // Fetch the gokart data.
        PagedListDto<RideDto> ridesPaged = await _rideRepository.GetInProgressRidesPagedForClientUiAsync
            (getRidesForClientUiQuery.Page, getRidesForClientUiQuery.PageSize, cancellationToken);

        // Map to result.
        GetRidesForClientUiQueryResult result =
            _mapper.Map<PagedListDto<RideDto>, GetRidesForClientUiQueryResult>
                (ridesPaged);

        return result;
    }
}