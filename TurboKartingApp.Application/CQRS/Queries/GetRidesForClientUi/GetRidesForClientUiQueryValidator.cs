using FluentValidation;

namespace TurboKartingApp.Application.CQRS.Queries.GetRidesForClientUi;

public class GetRidesForClientUiQueryValidator : AbstractValidator<GetRidesForClientUiQuery>
{
    public GetRidesForClientUiQueryValidator()
    {
        RuleFor(q => q.Page)
            .Must(q => q > 0)
            .WithMessage("Page must be more than 0");
        
        RuleFor(q => q.PageSize)
            .Must(q => q > 0)
            .WithMessage("PageSize must be more than 0");
    }
}