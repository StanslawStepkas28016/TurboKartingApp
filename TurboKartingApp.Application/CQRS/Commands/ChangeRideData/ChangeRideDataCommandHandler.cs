using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.Extensions.Logging;
using TurboKartingApp.Application.Abstractions;
using TurboKartingApp.Domain.Entities;
using TurboKartingApp.Domain.Enums;

namespace TurboKartingApp.Application.CQRS.Commands.ChangeRideData;

public class ChangeRideDataCommandHandler : IRequestHandler<ChangeRideDataCommand, ChangeRideDataCommandResult>
{
    private readonly ILogger<ChangeRideDataCommandHandler> _logger;
    private readonly IValidator<ChangeRideDataCommand> _inputValidator;
    private readonly IRideRepository _rideRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ChangeRideDataCommandHandler(
        ILogger<ChangeRideDataCommandHandler> logger,
        IValidator<ChangeRideDataCommand> inputValidator,
        IRideRepository rideRepository,
        IUnitOfWork unitOfWork
    )
    {
        _logger = logger;
        _inputValidator = inputValidator;
        _rideRepository = rideRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ChangeRideDataCommandResult> Handle(
        ChangeRideDataCommand changeRideDataCommand,
        CancellationToken cancellationToken
    )
    {
        // Validate the input.
        ValidationResult inputValidationResult = await _inputValidator.ValidateAsync
            (changeRideDataCommand, cancellationToken);

        if (!inputValidationResult.IsValid)
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: Input validation failed, data provided {@DataProvided}. {Errors}",
                nameof(ChangeRideDataCommandHandler),
                nameof(Handle),
                changeRideDataCommand,
                inputValidationResult.Errors.FirstOrDefault()!.ErrorMessage
            );

            throw new ArgumentException($"{inputValidationResult.Errors.FirstOrDefault()}");
        }

        // Fetch ride entity.
        Ride? ride = await _rideRepository.GetRideByIdRideAsync(changeRideDataCommand.IdRide, cancellationToken);

        // Check if ride exists.
        if (ride is null)
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: User provided IdRide: {IdRide}, which does not point to any ride.",
                nameof(ChangeRideDataCommandHandler),
                nameof(Handle),
                changeRideDataCommand.IdRide
            );

            throw new Exception("Ride not found.");
        }

        // Perform partial updates.
        if (!string.IsNullOrWhiteSpace(changeRideDataCommand.EmployeeNoteToSet))
        {
            ride.SetEmployeeNote(changeRideDataCommand.EmployeeNoteToSet);
        }

        if (!string.IsNullOrWhiteSpace(changeRideDataCommand.StatusToSet))
        {
            // Fetch status entity.
            RideStatus? rideStatus = await _rideRepository.GetRideStatusByNameAsync
                (changeRideDataCommand.StatusToSet, cancellationToken);

            if (rideStatus is null)
            {
                _logger.LogError
                (
                    "Error from Class {ClassName}, Method {MethodName}: User provided a Status Name: {Name}, which does not point to any RideStatus.",
                    nameof(ChangeRideDataCommandHandler),
                    nameof(Handle),
                    changeRideDataCommand.StatusToSet
                );

                throw new Exception("Ride status not found.");
            }

            // Perform business logic validation, may change in the future.
            if (changeRideDataCommand.StatusToSet is not RideStatusNames.Finished)
            {
                _logger.LogError
                (
                    "Error from Class {ClassName}, Method {MethodName}: User provided a Status Name: {Name}, which is invalid for the current status: {CurrentStatus}",
                    nameof(ChangeRideDataCommandHandler),
                    nameof(Handle),
                    changeRideDataCommand.StatusToSet,
                    ride.RideStatus.Name
                );

                throw new Exception("You can only finish, an unfinished ride.");
            }

            ride.SetStatus(rideStatus.IdRideStatus);
        }

        // Save all changes.
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new ChangeRideDataCommandResult { Message = "Ride data changed successfully." };
    }
}