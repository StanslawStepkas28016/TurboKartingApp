using TurboKartingApp.Application.Dtos;

namespace TurboKartingApp.Contracts.Queries.GetNonRidingGokarts;

public class GetNonRidingGokartsResponse
{
    public required List<GokartDto> NonRidingGokarts { get; set; }
}