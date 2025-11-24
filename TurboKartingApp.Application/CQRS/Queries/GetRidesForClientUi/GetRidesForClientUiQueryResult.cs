using TurboKartingApp.Application.Dtos;

namespace TurboKartingApp.Application.CQRS.Queries.GetRidesForClientUi;

public class GetRidesForClientUiQueryResult
{
    public PagedListDto<RideDto> RidesPaged { get; set; }
}