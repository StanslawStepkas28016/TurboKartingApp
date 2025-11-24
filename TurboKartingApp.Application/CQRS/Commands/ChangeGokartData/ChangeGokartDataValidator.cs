using FluentValidation;

namespace TurboKartingApp.Application.CQRS.Commands.ChangeGokartData;

public class ChangeGokartDataValidator : AbstractValidator<ChangeGokartDataCommand>
{
    public ChangeGokartDataValidator()
    {
        RuleFor(c => c.IdGokart)
            .NotEmpty()
            .WithMessage("IdGokart must be provided.");
    }
}