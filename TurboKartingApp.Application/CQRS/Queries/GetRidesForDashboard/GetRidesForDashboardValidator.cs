using FluentValidation;

namespace TurboKartingApp.Application.CQRS.Queries.GetRidesForDashboard;

public class GetRidesForDashboardValidator : AbstractValidator<GetRidesForDashboardQuery>
{
    public GetRidesForDashboardValidator()
    {
        RuleFor(q => q.Page)
            .Must(val => val > 0)
            .WithMessage("Page must be more than 0.");

        RuleFor(q => q.PageSize)
            .Must(val => val > 0)
            .WithMessage("Page size must be more than 0.");
    }
}