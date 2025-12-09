using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.Extensions.Logging;
using TurboKartingApp.Application.Abstractions;
using TurboKartingApp.Domain.Entities;

namespace TurboKartingApp.Application.CQRS.Commands.ChangeGokartData;

public class ChangeGokartDataCommandHandler : IRequestHandler<ChangeGokartDataCommand, ChangeGokartDataCommandResult>
{
    private readonly ILogger<ChangeGokartDataCommandHandler> _logger;
    private readonly IValidator<ChangeGokartDataCommand> _inputValidator;
    private readonly IGokartRepository _gokartRepository;
    private readonly IRideRepository _rideRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ChangeGokartDataCommandHandler(
        ILogger<ChangeGokartDataCommandHandler> logger,
        IValidator<ChangeGokartDataCommand> inputValidator,
        IGokartRepository gokartRepository,
        IRideRepository rideRepository,
        IUnitOfWork unitOfWork
    )
    {
        _logger = logger;
        _inputValidator = inputValidator;
        _gokartRepository = gokartRepository;
        _rideRepository = rideRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ChangeGokartDataCommandResult> Handle(
        ChangeGokartDataCommand changeGokartDataCommand,
        CancellationToken cancellationToken
    )
    {
        // Validate the input.
        ValidationResult inputValidationResult = await _inputValidator.ValidateAsync
            (changeGokartDataCommand, cancellationToken);

        if (!inputValidationResult.IsValid)
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: Input validation failed, data provided {@DataProvided}. {Errors}",
                nameof(ChangeGokartDataCommandHandler),
                nameof(Handle),
                changeGokartDataCommand,
                inputValidationResult.Errors.FirstOrDefault()!.ErrorMessage
            );

            throw new ArgumentException($"{inputValidationResult.Errors.FirstOrDefault()}");
        }

        // Fetch gokart data.
        Gokart? gokart = await _gokartRepository
            .GetGokartByIdGokartAsync(changeGokartDataCommand.IdGokart, cancellationToken);

        // Check if gokart exits.
        if (gokart is null)
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: User provided IdGokart: {IdGokart}, which does not point to any gokart.",
                nameof(ChangeGokartDataCommandHandler),
                nameof(Handle),
                changeGokartDataCommand.IdGokart
            );

            throw new Exception("Gokart not found.");
        }

        // Update mechincal note.
        if (!string.IsNullOrWhiteSpace(changeGokartDataCommand.MechanicalNoteToSet))
        {
            gokart.SetMechanicalNote(changeGokartDataCommand.MechanicalNoteToSet);
        }

        // Update horsepower.
        if (gokart.HorsePower != changeGokartDataCommand.HorsePowerToSet)
        {
            gokart.SetHorsePower(changeGokartDataCommand.HorsePowerToSet);
        }

        // Update gokart status.
        // Check if gokart status name is valid and fetch the entity.
        if (!string.IsNullOrWhiteSpace(changeGokartDataCommand.StatusToSet))
        {
            GokartStatus? gokartStatus = await _gokartRepository.GetGokartStatusByNameAsync
                (changeGokartDataCommand.StatusToSet, cancellationToken);

            if (gokartStatus is null)
            {
                _logger.LogError
                (
                    "Error from Class {ClassName}, Method {MethodName}: User provided StatusToSet: {Status}, which does not point to any status.",
                    nameof(ChangeGokartDataCommandHandler),
                    nameof(Handle),
                    changeGokartDataCommand.StatusToSet
                );

                throw new Exception("Gokart status name does not exist.");
            }

            // Check if gokart is currently in a ride.
            if (await _rideRepository.IsGokartRidingByIdGokartAsync(gokart.IdGokart, cancellationToken))
            {
                _logger.LogError
                (
                    "Error from Class {ClassName}, Method {MethodName}: User provided IdGokart: {IdGokart}, which points to gokart that is currently in a ride, and thus its status can't be changed..",
                    nameof(ChangeGokartDataCommandHandler),
                    nameof(Handle),
                    changeGokartDataCommand.IdGokart
                );

                throw new Exception("In order to modify a gokart's status, you must first finish its ride.");
            }

            gokart.SetStatus(gokartStatus.IdGokartStatus);
        }

        // Persist all changes.
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ChangeGokartDataCommandResult { Message = "Gokart data changed successfully." };
    }
}