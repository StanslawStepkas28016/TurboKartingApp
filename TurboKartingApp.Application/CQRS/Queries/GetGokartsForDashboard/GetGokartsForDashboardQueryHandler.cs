using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.Extensions.Logging;
using TurboKartingApp.Application.Abstractions;
using TurboKartingApp.Application.Dtos;

namespace TurboKartingApp.Application.CQRS.Queries.GetGokartsForDashboard;

public class
    GetGokartsForDashboardQueryHandler : IRequestHandler<GetGokartsForDashboardQuery, GetGokartsForDashboardQueryResult>
{
    private readonly ILogger<GetGokartsForDashboardQueryHandler> _logger;
    private readonly IValidator<GetGokartsForDashboardQuery> _inputValidator;
    private readonly IGokartRepository _gokartRepository;
    private readonly IRideRepository _rideRepository;
    private readonly IMapper _mapper;

    public GetGokartsForDashboardQueryHandler(
        ILogger<GetGokartsForDashboardQueryHandler> logger,
        IValidator<GetGokartsForDashboardQuery> inputValidator,
        IGokartRepository gokartRepository,
        IRideRepository rideRepository,
        IMapper mapper
    )
    {
        _logger = logger;
        _inputValidator = inputValidator;
        _gokartRepository = gokartRepository;
        _rideRepository = rideRepository;
        _mapper = mapper;
    }

    public async Task<GetGokartsForDashboardQueryResult> Handle(
        GetGokartsForDashboardQuery getGokartsForDashboardQuery,
        CancellationToken cancellationToken
    )
    {
        // Validate the input.
        ValidationResult inputValidationResult = await _inputValidator
            .ValidateAsync(getGokartsForDashboardQuery, cancellationToken);

        if (!inputValidationResult.IsValid)
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: Input validation failed, data provided {@DataProvided}. {Errors}",
                nameof(GetGokartsForDashboardQueryHandler),
                nameof(Handle),
                getGokartsForDashboardQuery,
                inputValidationResult.Errors.FirstOrDefault()!.ErrorMessage
            );

            throw new ArgumentException($"{inputValidationResult.Errors.FirstOrDefault()}");
        }

        // Get paged data.
        PagedListDto<GokartDto> gokartsPaged = await _gokartRepository.GetGokartsPagedForDashboardAsync
        (
            getGokartsForDashboardQuery.Page,
            getGokartsForDashboardQuery.PageSize,
            getGokartsForDashboardQuery.GokartStatusNameFilterTerm,
            getGokartsForDashboardQuery.SearchTerm,
            cancellationToken
        );

        // Set flags for all gokarts.
        foreach (GokartDto item in gokartsPaged.Items)
        {
            item.IsEligibleForChangingData = !await _rideRepository.IsGokartRidingByIdGokartAsync
                (item.IdGokart, cancellationToken);
        }

        // Map to result.
        GetGokartsForDashboardQueryResult result =
            _mapper.Map<PagedListDto<GokartDto>, GetGokartsForDashboardQueryResult>(gokartsPaged);

        return result;
    }
}