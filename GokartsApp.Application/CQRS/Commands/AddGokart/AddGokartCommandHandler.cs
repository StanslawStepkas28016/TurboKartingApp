using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using GokartsApp.Application.Abstractions;
using GokartsApp.Domain.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace GokartsApp.Application.CQRS.Commands.AddGokart;

public class AddGokartCommandHandler : IRequestHandler<AddGokartCommand, AddGokartCommandResult>
{
    private readonly ILogger<AddGokartCommandHandler> _logger;
    private readonly IValidator<AddGokartCommand> _inputValidator;
    private readonly IGokartRepository _gokartRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AddGokartCommandHandler(
        ILogger<AddGokartCommandHandler> logger,
        IValidator<AddGokartCommand> inputValidator,
        IGokartRepository gokartRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper
    )
    {
        _logger = logger;
        _inputValidator = inputValidator;
        _gokartRepository = gokartRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<AddGokartCommandResult> Handle(
        AddGokartCommand addGokartCommand,
        CancellationToken cancellationToken
    )
    {
        // Validate the input.
        ValidationResult inputValidationResult = await _inputValidator.ValidateAsync
            (addGokartCommand, cancellationToken);

        if (!inputValidationResult.IsValid)
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: Input validation failed, data provided {@DataProvided}. {Errors}",
                nameof(AddGokartCommandHandler),
                nameof(Handle),
                addGokartCommand,
                inputValidationResult.Errors.FirstOrDefault()!.ErrorMessage
            );

            throw new ArgumentException($"{inputValidationResult.Errors.FirstOrDefault()}");
        }

        if (await _gokartRepository.IsGokartOnTrackAsync(addGokartCommand.Number, cancellationToken))
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: User provided a gokart number {Number} which points to a gokart that is already on the track.",
                nameof(AddGokartCommandHandler),
                nameof(Handle),
                addGokartCommand.Number
            );

            throw new Exception("Gokart is already on track.");
        }

        // Create a Gokart entity.
        Gokart gokart = Gokart.Create
        (
            addGokartCommand.Number,
            addGokartCommand.HorsePower,
            addGokartCommand.RideTime,
            addGokartCommand.AdditionalNote
        );

        // Add to database.
        await _gokartRepository.AddGokartAsync(gokart, cancellationToken);

        // Persist all changes.
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AddGokartCommandResult { Message = "Gokart successfully added." };
    }
}