using TurboKartingApp.Application.Dtos;

namespace TurboKartingApp.Contracts.Queries.GetRidesForClientUi;

public class GetRidesForClientUiResponse
{
    public PagedListDto<RideDto> RidesPaged { get; set; }
}