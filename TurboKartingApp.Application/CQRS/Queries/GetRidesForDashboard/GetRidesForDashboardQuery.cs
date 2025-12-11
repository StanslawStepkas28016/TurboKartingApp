using MediatR;

namespace TurboKartingApp.Application.CQRS.Queries.GetRidesForDashboard;

public class GetRidesForDashboardQuery : IRequest<GetRidesForDashboardQueryResult>
{
    public required int Page { get; set; }
    public required int PageSize { get; set; }
    public string? RideStatusNameFilterTerm { get; set; }
    public string? SearchTerm { get; set; }
}