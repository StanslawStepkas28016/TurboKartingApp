using TurboKartingApp.Application.Dtos;

namespace TurboKartingApp.Application.CQRS.Queries.GetNonRidingGokarts;

public class GetNonRidingGokartsQueryResult
{
    public required List<GokartDto> NonRidingGokarts { get; set; }
}