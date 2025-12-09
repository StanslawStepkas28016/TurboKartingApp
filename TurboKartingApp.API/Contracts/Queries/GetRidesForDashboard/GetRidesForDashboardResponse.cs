using TurboKartingApp.Application.Dtos;

namespace TurboKartingApp.Contracts.Queries.GetRidesForDashboard;

public class GetRidesForDashboardResponse
{
    public required PagedListDto<RideDto> RidesPaged { get; set; }
}