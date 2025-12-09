using FluentValidation;
using TurboKartingApp.Domain.Entities;
using TurboKartingApp.Domain.Enums;

namespace TurboKartingApp.Application.CQRS.Commands.AddRide;

public class AddRideCommandValidator : AbstractValidator<AddRideCommand>
{
    public AddRideCommandValidator()
    {
        RuleFor(c => c.IdGokart)
            .NotEmpty()
            .WithMessage("IdGokart must be provided.");

        RuleFor(c => c.RideTime)
            // Adding "2" just for showcase purposes.
            .Must(val => val is (int)RideTimes.HalfHour or (int)RideTimes.OneHour or 2)
            .WithMessage($"Ride time must be {(int)RideTimes.HalfHour} or {(int)RideTimes.OneHour} mins.");

        RuleFor(c => c.HorsePowerPerRide)
            .Must(val => val is >= Gokart.MinHorsePower and <= Gokart.MaxHorsePower)
            .WithMessage($"Horse power per ride must be between {Gokart.MinHorsePower} and {Gokart.MaxHorsePower}.");

        RuleFor(c => c.EmployeeNote)
            .NotEmpty()
            .WithMessage("Employee note must be provided.");
    }
}