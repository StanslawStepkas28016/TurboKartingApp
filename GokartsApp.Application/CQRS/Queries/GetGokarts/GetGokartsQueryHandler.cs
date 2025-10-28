using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using GokartsApp.Application.Abstractions;
using GokartsApp.Application.Dtos;
using MediatR;
using Microsoft.Extensions.Logging;

namespace GokartsApp.Application.CQRS.Queries.GetGokarts;

public class GetGokartsQueryHandler : IRequestHandler<GetGokartsQuery, GetGokartsQueryResult>
{
    private readonly ILogger<GetGokartsQueryHandler> _logger;
    private readonly IValidator<GetGokartsQuery> _inputValidator;
    private readonly IGokartRepository _gokartRepository;
    private readonly IMapper _mapper;

    public GetGokartsQueryHandler(
        ILogger<GetGokartsQueryHandler> logger,
        IValidator<GetGokartsQuery> inputValidator,
        IGokartRepository gokartRepository,
        IMapper mapper
    )
    {
        _logger = logger;
        _inputValidator = inputValidator;
        _gokartRepository = gokartRepository;
        _mapper = mapper;
    }

    public async Task<GetGokartsQueryResult> Handle(
        GetGokartsQuery getGokartsQuery,
        CancellationToken cancellationToken
    )
    {
        // Validate the input.
        ValidationResult inputValidationResult = await _inputValidator
            .ValidateAsync(getGokartsQuery, cancellationToken);

        if (!inputValidationResult.IsValid)
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: Input validation failed, data provided {@DataProvided}. {Errors}",
                nameof(GetGokartsQueryHandler),
                nameof(Handle),
                getGokartsQuery,
                inputValidationResult.Errors.FirstOrDefault()!.ErrorMessage
            );

            throw new ArgumentException($"{inputValidationResult.Errors.FirstOrDefault()}");
        }

        // Get paged data.
        PagedListDto<GokartDto> gokartsPaged = await _gokartRepository.GetGokartsPagedAsync
        (
            getGokartsQuery.Page,
            getGokartsQuery.PageSize,
            getGokartsQuery.SortByIsRiding,
            getGokartsQuery.SearchTerm,
            cancellationToken
        );

        // Map to result.
        GetGokartsQueryResult result = _mapper.Map<PagedListDto<GokartDto>, GetGokartsQueryResult>(gokartsPaged);

        return result;
    }
}