using FluentValidation;

namespace TurboKartingApp.Application.CQRS.Queries.GetGokartsForDashboard;

public class GetGokartsForDashboardQueryValidator : AbstractValidator<GetGokartsForDashboardQuery>
{
    public GetGokartsForDashboardQueryValidator()
    {
        RuleFor(q => q.Page)
            .Must(val => val >= 1)
            .WithMessage("Page must be at least 1.");

        RuleFor(q => q.PageSize)
            .Must(val => val >= 1)
            .WithMessage("PageSize must be at least 1.");
    }
}