using MediatR;

namespace TurboKartingApp.Application.CQRS.Queries.GetGokartsForDashboard;

public class GetGokartsForDashboardQuery : IRequest<GetGokartsForDashboardQueryResult>
{
    public required int Page { get; set; }
    public required int PageSize { get; set; }
    public string? GokartStatusNameFilterTerm { get; set; }
    public string? SearchTerm { get; set; }
}