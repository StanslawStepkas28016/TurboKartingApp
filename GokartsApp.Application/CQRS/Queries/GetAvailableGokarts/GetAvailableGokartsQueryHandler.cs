using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using GokartsApp.Application.Abstractions;
using MediatR;
using Microsoft.Extensions.Logging;

namespace GokartsApp.Application.CQRS.Queries.GetAvailableGokarts;

public class GetAvailableGokartsQueryHandler : IRequestHandler<GetAvailableGokartsQuery, GetAvailableGokartsQueryResult>
{
    private readonly ILogger<GetAvailableGokartsQueryHandler> _logger;
    private readonly IValidator<GetAvailableGokartsQuery> _inputValidator;
    private readonly IGokartRepository _gokartRepository;
    private readonly IMapper _mapper;

    public GetAvailableGokartsQueryHandler(
        ILogger<GetAvailableGokartsQueryHandler> logger,
        IValidator<GetAvailableGokartsQuery> inputValidator,
        IGokartRepository gokartRepository,
        IMapper mapper
    )
    {
        _logger = logger;
        _inputValidator = inputValidator;
        _gokartRepository = gokartRepository;
        _mapper = mapper;
    }

    public async Task<GetAvailableGokartsQueryResult> Handle(
        GetAvailableGokartsQuery getAvailableGokartsQuery,
        CancellationToken cancellationToken
    )
    {
        // Validate the input.
        ValidationResult inputValidationResult = await _inputValidator.ValidateAsync
            (getAvailableGokartsQuery, cancellationToken);

        if (!inputValidationResult.IsValid)
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: Input validation failed, data provided {@DataProvided}. {Errors}",
                nameof(GetAvailableGokartsQueryHandler),
                nameof(Handle),
                getAvailableGokartsQuery,
                inputValidationResult.Errors.FirstOrDefault()!.ErrorMessage
            );

            throw new ArgumentException($"{inputValidationResult.Errors.FirstOrDefault()}");
        }

        // Fetch the data.
        List<int> gokartNumbersList = await _gokartRepository
            .GetAvailableGokartNumbersList(cancellationToken);

        // Map to result.
        GetAvailableGokartsQueryResult result = _mapper.Map<List<int>, GetAvailableGokartsQueryResult>
            (gokartNumbersList);

        return result;
    }
}