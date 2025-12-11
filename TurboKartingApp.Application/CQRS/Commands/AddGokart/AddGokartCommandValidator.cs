using FluentValidation;
using TurboKartingApp.Domain.Entities;

namespace TurboKartingApp.Application.CQRS.Commands.AddGokart;

public class AddGokartCommandValidator : AbstractValidator<AddGokartCommand>
{
    public AddGokartCommandValidator()
    {
        RuleFor(c => c.Number)
            .NotEmpty()
            .WithMessage("Number must be provided.");

        RuleFor(c => c.HorsePower)
            .NotEmpty()
            .Must(val => val is <= Gokart.MaxHorsePower and > 0)
            .WithMessage($"Horsepower must be between 1 and {Gokart.MaxHorsePower}.");

        RuleFor(c => c.MechanicalNote)
            .NotEmpty()
            .WithMessage("Mechanical note must be provided.");
    }
}