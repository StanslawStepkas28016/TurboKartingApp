using TurboKartingApp.Application.Dtos;

namespace TurboKartingApp.Application.CQRS.Queries.GetRidesForDashboard;

public class GetRidesForDashboardQueryResult
{
    public required PagedListDto<RideDto> RidesPaged { get; set; }
}