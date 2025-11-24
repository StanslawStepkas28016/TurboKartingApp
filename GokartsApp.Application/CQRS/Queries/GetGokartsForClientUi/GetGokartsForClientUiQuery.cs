using MediatR;

namespace GokartsApp.Application.CQRS.Queries.GetGokartsForClientUi;

public class GetGokartsForClientUiQuery : IRequest<GetGokartsForClientUiQueryResult>
{
    public required int Page { get; set; }
    public required int PageSize { get; set; }
}