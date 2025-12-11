using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.Extensions.Logging;
using TurboKartingApp.Application.Abstractions;
using TurboKartingApp.Domain.Entities;
using TurboKartingApp.Domain.Enums;

namespace TurboKartingApp.Application.CQRS.Commands.AddGokart;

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

        // Check if the gokart number is unique (does not already exist).
        if (await _gokartRepository.DoesGokartExistByNumberAsync(addGokartCommand.Number, cancellationToken))
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: User provided a gokart number {Number} which points to a gokart that already exists.",
                nameof(AddGokartCommandHandler),
                nameof(Handle),
                addGokartCommand.Number
            );

            throw new Exception("Gokart with specified number already exists, pass different one.");
        }

        // Fetch an appropriate GokartStatus.
        GokartStatus gokartStatus = (await _gokartRepository.GetGokartStatusByNameAsync
            (GokartStatusNames.Available, cancellationToken))!;

        // Create a Gokart entity.
        Gokart gokart = Gokart.Create
        (
            addGokartCommand.Number,
            addGokartCommand.HorsePower,
            addGokartCommand.MechanicalNote,
            gokartStatus.IdGokartStatus
        );

        // Add to database.
        await _gokartRepository.AddGokartAsync(gokart, cancellationToken);

        // Persist all changes.
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AddGokartCommandResult { Message = "Gokart successfully added." };
    }
}