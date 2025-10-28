using FluentValidation;

namespace GokartsApp.Application.CQRS.Commands.DeleteGokart;

public class DeleteGokartCommandValidator : AbstractValidator<DeleteGokartCommand>
{
    public DeleteGokartCommandValidator()
    {
        RuleFor(exp => exp.IdGokart)
            .NotEmpty()
            .WithMessage("IdGokart must be provided.");
    }
}