using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using GokartsApp.Application.Abstractions;
using GokartsApp.Application.Dtos;
using MediatR;
using Microsoft.Extensions.Logging;

namespace GokartsApp.Application.CQRS.Queries.GetGokartsForClientUi;

public class
    GetGokartsForClientUiQueryHandler : IRequestHandler<GetGokartsForClientUiQuery, GetGokartsForClientUiQueryResult>
{
    private readonly ILogger<GetGokartsForClientUiQueryHandler> _logger;
    private readonly IValidator<GetGokartsForClientUiQuery> _inputValidator;
    private readonly IGokartRepository _gokartRepository;
    private readonly IMapper _mapper;

    public GetGokartsForClientUiQueryHandler(
        ILogger<GetGokartsForClientUiQueryHandler> logger,
        IValidator<GetGokartsForClientUiQuery> inputValidator,
        IGokartRepository gokartRepository,
        IMapper mapper
    )
    {
        _logger = logger;
        _inputValidator = inputValidator;
        _gokartRepository = gokartRepository;
        _mapper = mapper;
    }

    public async Task<GetGokartsForClientUiQueryResult> Handle(
        GetGokartsForClientUiQuery getGokartsForClientUiQuery,
        CancellationToken cancellationToken
    )
    {
        // Validate the input.
        ValidationResult inputValidationResult = await _inputValidator
            .ValidateAsync(getGokartsForClientUiQuery, cancellationToken);

        if (!inputValidationResult.IsValid)
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: Input validation failed, data provided {@DataProvided}. {Errors}",
                nameof(GetGokartsForClientUiQueryHandler),
                nameof(Handle),
                getGokartsForClientUiQuery,
                inputValidationResult.Errors.FirstOrDefault()!.ErrorMessage
            );

            throw new ArgumentException($"{inputValidationResult.Errors.FirstOrDefault()}");
        }

        // Fetch the gokart data.
        PagedListDto<GokartDto> gokartsPaged = await _gokartRepository.GetGokartsPagedForClientUiAsync
            (getGokartsForClientUiQuery.Page, getGokartsForClientUiQuery.PageSize, cancellationToken);

        // Map to result.
        GetGokartsForClientUiQueryResult result = _mapper.Map<PagedListDto<GokartDto>, GetGokartsForClientUiQueryResult>
            (gokartsPaged);

        return result;
    }
}