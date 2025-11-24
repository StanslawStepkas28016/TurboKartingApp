using FluentValidation;
using GokartsApp.Domain.Entities;
using GokartsApp.Domain.Enums;

namespace GokartsApp.Application.CQRS.Commands.AddGokart;

public class AddGokartCommandValidator : AbstractValidator<AddGokartCommand>
{
    public AddGokartCommandValidator()
    {
        RuleFor(exp => exp.Number)
            .NotEmpty()
            .WithMessage("Number must be provided.");

        RuleFor(exp => exp.HorsePower)
            .NotEmpty()
            .Must(val => val is <= Gokart.MaxHorsePower and > 0)
            .WithMessage($"Horsepower must be between 1 and {Gokart.MaxHorsePower}.");

        RuleFor(exp => exp.RideTime)
            .IsInEnum()
            .WithMessage($"Gokart time must be {(int)RideTimes.HalfHour} or {(int)RideTimes.OneHour} mins.");

        RuleFor(exp => exp.AdditionalNote)
            .NotEmpty()
            .WithMessage("Additional note must be provided. Specify \"None.\", if you don't want to add anything.");
    }
}