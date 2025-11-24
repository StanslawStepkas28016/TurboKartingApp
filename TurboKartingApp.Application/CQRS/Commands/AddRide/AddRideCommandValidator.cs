using FluentValidation;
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
            .Must(val => val is (int)RideTimes.HalfHour or (int)RideTimes.OneHour)
            .WithMessage($"Ride time must be {(int)RideTimes.HalfHour} or {(int)RideTimes.OneHour} mins.");

        RuleFor(c => c.EmployeeNote)
            .NotEmpty()
            .WithMessage("Employee note must be provided.");
    }
}