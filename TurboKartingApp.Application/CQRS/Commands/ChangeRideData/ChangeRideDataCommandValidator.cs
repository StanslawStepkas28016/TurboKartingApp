using FluentValidation;

namespace TurboKartingApp.Application.CQRS.Commands.ChangeRideData;

public class ChangeRideDataCommandValidator : AbstractValidator<ChangeRideDataCommand>
{
    public ChangeRideDataCommandValidator()
    {
        RuleFor(c => c.IdRide)
            .NotEmpty()
            .WithMessage("IdRide must be provided.");
    }
}