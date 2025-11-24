using FluentValidation;

namespace GokartsApp.Application.CQRS.Queries.GetGokarts;

public class GetGokartsForDashboardQueryValidator : AbstractValidator<GetGokartsForDashboardQuery>
{
    public GetGokartsForDashboardQueryValidator()
    {
        RuleFor(q => q.Page)
            .Must(q => q >= 1)
            .WithMessage("Page must be at least 1.");

        RuleFor(q => q.PageSize)
            .Must(q => q >= 1)
            .WithMessage("PageSize must be at least 1.");
    }
}