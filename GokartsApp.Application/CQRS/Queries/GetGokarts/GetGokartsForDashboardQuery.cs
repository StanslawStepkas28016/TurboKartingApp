using MediatR;

namespace GokartsApp.Application.CQRS.Queries.GetGokarts;

public class GetGokartsForDashboardQuery : IRequest<GetGokartsForDashboardQueryResult>
{
    public required int Page { get; set; }
    public required int PageSize { get; set; }
    public required bool SortByIsRiding { get; set; }
    public string? SearchTerm { get; set; }
}