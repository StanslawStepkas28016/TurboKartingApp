using MediatR;

namespace GokartsApp.Application.CQRS.Queries.GetAvailableGokarts;

public class GetAvailableGokartNumbersQuery : IRequest<GetAvailableGokartNumbersQueryResult>
{
}