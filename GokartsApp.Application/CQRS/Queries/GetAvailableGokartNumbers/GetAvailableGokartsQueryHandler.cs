using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using GokartsApp.Application.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace GokartsApp.Application.CQRS.Queries.GetAvailableGokarts;

public class GetAvailableGokartsQueryHandler : IRequestHandler<GetAvailableGokartNumbersQuery, GetAvailableGokartNumbersQueryResult>
{
    private readonly ILogger<GetAvailableGokartsQueryHandler> _logger;
    private readonly IValidator<GetAvailableGokartNumbersQuery> _inputValidator;
    private readonly IGokartRepository _gokartRepository;
    private readonly IMapper _mapper;

    public GetAvailableGokartsQueryHandler(
        ILogger<GetAvailableGokartsQueryHandler> logger,
        IValidator<GetAvailableGokartNumbersQuery> inputValidator,
        IGokartRepository gokartRepository,
        IMapper mapper
    )
    {
        _logger = logger;
        _inputValidator = inputValidator;
        _gokartRepository = gokartRepository;
        _mapper = mapper;
    }

    public async Task<GetAvailableGokartNumbersQueryResult> Handle(
        GetAvailableGokartNumbersQuery getAvailableGokartNumbersQuery,
        CancellationToken cancellationToken
    )
    {
        // Validate the input.
        ValidationResult inputValidationResult = await _inputValidator.ValidateAsync
            (getAvailableGokartNumbersQuery, cancellationToken);

        if (!inputValidationResult.IsValid)
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: Input validation failed, data provided {@DataProvided}. {Errors}",
                nameof(GetAvailableGokartsQueryHandler),
                nameof(Handle),
                getAvailableGokartNumbersQuery,
                inputValidationResult.Errors.FirstOrDefault()!.ErrorMessage
            );

            throw new ArgumentException($"{inputValidationResult.Errors.FirstOrDefault()}");
        }

        // Fetch the data.
        List<int> gokartNumbersList = await _gokartRepository
            .GetAvailableGokartNumbersList(cancellationToken);

        // Map to result.
        GetAvailableGokartNumbersQueryResult result = _mapper.Map<List<int>, GetAvailableGokartNumbersQueryResult>
            (gokartNumbersList);

        return result;
    }
}