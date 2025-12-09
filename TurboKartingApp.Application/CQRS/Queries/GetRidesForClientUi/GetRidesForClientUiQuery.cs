using MediatR;

namespace TurboKartingApp.Application.CQRS.Queries.GetRidesForClientUi;

public class GetRidesForClientUiQuery : IRequest<GetRidesForClientUiQueryResult>
{
    public required int Page { get; set; }
    public required int PageSize { get; set; }
}