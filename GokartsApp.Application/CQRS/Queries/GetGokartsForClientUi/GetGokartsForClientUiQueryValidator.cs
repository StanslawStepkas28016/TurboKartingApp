using FluentValidation;

namespace GokartsApp.Application.CQRS.Queries.GetGokartsForClientUi;

public class GetGokartsForClientUiQueryValidator : AbstractValidator<GetGokartsForClientUiQuery>
{
    public GetGokartsForClientUiQueryValidator()
    {
        RuleFor(q => q.Page)
            .Must(q => q > 0)
            .WithMessage("Page must be more than 0");
        
        RuleFor(q => q.PageSize)
            .Must(q => q > 0)
            .WithMessage("PageSize must be more than 0");
    }
}