using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.Extensions.Logging;
using TurboKartingApp.Application.Abstractions;
using TurboKartingApp.Application.Dtos;

namespace TurboKartingApp.Application.CQRS.Queries.GetNonRidingGokarts;

public class
    GetNonRidingGokartsQueryHandler : IRequestHandler<GetNonRidingGokartsQuery,
    GetNonRidingGokartsQueryResult>
{
    private readonly ILogger<GetNonRidingGokartsQueryHandler> _logger;
    private readonly IValidator<GetNonRidingGokartsQuery> _inputValidator;
    private readonly IRideRepository _rideRepository;
    private readonly IMapper _mapper;

    public GetNonRidingGokartsQueryHandler(
        ILogger<GetNonRidingGokartsQueryHandler> logger,
        IValidator<GetNonRidingGokartsQuery> inputValidator,
        IRideRepository rideRepository,
        IMapper mapper
    )
    {
        _logger = logger;
        _inputValidator = inputValidator;
        _rideRepository = rideRepository;
        _mapper = mapper;
    }

    public async Task<GetNonRidingGokartsQueryResult> Handle(
        GetNonRidingGokartsQuery getNonRidingGokartsQuery,
        CancellationToken cancellationToken
    )
    {
        // Validate the input.
        ValidationResult inputValidationResult = await _inputValidator.ValidateAsync
            (getNonRidingGokartsQuery, cancellationToken);

        if (!inputValidationResult.IsValid)
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: Input validation failed, data provided {@DataProvided}. {Errors}",
                nameof(GetNonRidingGokartsQueryHandler),
                nameof(Handle),
                getNonRidingGokartsQuery,
                inputValidationResult.Errors.FirstOrDefault()!.ErrorMessage
            );

            throw new ArgumentException($"{inputValidationResult.Errors.FirstOrDefault()}");
        }

        // Ensure all ride statuses are set and correct to before fetching information.
        await _rideRepository.ExecuteSetStatusesForAllInProgressRidesAsync(cancellationToken);

        // Fetch the data.
        List<GokartDto> nonRidingGokarts = await _rideRepository.GetNonRidingGokartsAsync(cancellationToken);

        // Map to result.
        GetNonRidingGokartsQueryResult result = _mapper.Map<List<GokartDto>, GetNonRidingGokartsQueryResult>
            (nonRidingGokarts);

        return result;
    }
}