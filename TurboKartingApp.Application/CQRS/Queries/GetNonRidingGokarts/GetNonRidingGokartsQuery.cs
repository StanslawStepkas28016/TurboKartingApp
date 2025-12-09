using MediatR;

namespace TurboKartingApp.Application.CQRS.Queries.GetNonRidingGokarts;

public class GetNonRidingGokartsQuery : IRequest<GetNonRidingGokartsQueryResult>
{
}