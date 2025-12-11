using TurboKartingApp.Application.Dtos;

namespace TurboKartingApp.Contracts.Queries.GetGokartsForDashboard;

public class GetGokartsForDashboardResponse
{
    public PagedListDto<GokartDto> GokartsPaged { get; set; }
}