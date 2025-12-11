using AutoMapper;
using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Microsoft.Extensions.Logging;
using TurboKartingApp.Application.Abstractions;
using TurboKartingApp.Domain.Entities;
using TurboKartingApp.Domain.Enums;

namespace TurboKartingApp.Application.CQRS.Commands.AddRide;

public class AddRideCommandHandler : IRequestHandler<AddRideCommand, AddRideCommandResult>
{
    private readonly ILogger<AddRideCommandHandler> _logger;
    private readonly IValidator<AddRideCommand> _inputValidator;
    private readonly IGokartRepository _gokartRepository;
    private readonly IRideRepository _rideRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public AddRideCommandHandler(
        ILogger<AddRideCommandHandler> logger,
        IValidator<AddRideCommand> inputValidator,
        IGokartRepository gokartRepository,
        IRideRepository rideRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper
    )
    {
        _logger = logger;
        _inputValidator = inputValidator;
        _gokartRepository = gokartRepository;
        _rideRepository = rideRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<AddRideCommandResult> Handle(
        AddRideCommand addRideCommand,
        CancellationToken cancellationToken
    )
    {
        // Validate the input.
        ValidationResult inputValidationResult = await _inputValidator.ValidateAsync
            (addRideCommand, cancellationToken);

        if (!inputValidationResult.IsValid)
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: Input validation failed, data provided {@DataProvided}. {Errors}",
                nameof(AddRideCommandHandler),
                nameof(Handle),
                addRideCommand,
                inputValidationResult.Errors.FirstOrDefault()!.ErrorMessage
            );

            throw new ArgumentException($"{inputValidationResult.Errors.FirstOrDefault()}");
        }

        // Check if the gokart exists.
        Gokart? gokart = await _gokartRepository.GetGokartByIdGokartAsync
            (addRideCommand.IdGokart, cancellationToken);

        if (gokart is null)
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: User provided IdGokart {IdGokart} which does not point to any existing gokart.",
                nameof(AddRideCommandHandler),
                nameof(Handle),
                addRideCommand.IdGokart
            );

            throw new Exception("Gokart does not exist.");
        }

        // Ensure gokart's status is valid.
        if (gokart.GokartStatus.Name == GokartStatusNames.AtService)
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: User provided IdGokart {IdGokart} which points to gokart that is currently \"{AtService}\" and can't be assigned to a ride.",
                nameof(AddRideCommandHandler),
                nameof(Handle),
                addRideCommand.IdGokart,
                GokartStatusNames.AtService
            );

            throw new Exception($"Specified gokart is currently \"{GokartStatusNames.AtService}\".");
        }

        // Ensure gokart is not currently riding.
        if (await _rideRepository.IsGokartRidingByIdGokartAsync(addRideCommand.IdGokart, cancellationToken))
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: User provided IdGokart {IdGokart} which is already in a ride.",
                nameof(AddRideCommandHandler),
                nameof(Handle),
                addRideCommand.IdGokart
            );

            throw new Exception("Specified gokart is currently in a ride.");
        }

        // Get a default status.
        RideStatus rideStatus = (await _rideRepository
            .GetRideStatusByNameAsync(RideStatusNames.InProgress, cancellationToken))!;

        // Create a ride.
        Ride ride = Ride.Create
        (
            (RideTimes)addRideCommand.RideTime,
            addRideCommand.HorsePowerPerRide,
            addRideCommand.EmployeeNote,
            gokart.IdGokart,
            rideStatus.IdRideStatus
        );

        // Add to database.
        await _rideRepository.AddRideAsync(ride, cancellationToken);

        // Persist all data.
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new AddRideCommandResult { Message = "Ride added successfully." };
    }
}