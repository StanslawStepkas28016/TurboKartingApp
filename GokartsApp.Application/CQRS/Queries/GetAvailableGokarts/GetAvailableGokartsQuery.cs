using MediatR;

namespace GokartsApp.Application.CQRS.Queries.GetAvailableGokarts;

public class GetAvailableGokartsQuery : IRequest<GetAvailableGokartsQueryResult>
{
}