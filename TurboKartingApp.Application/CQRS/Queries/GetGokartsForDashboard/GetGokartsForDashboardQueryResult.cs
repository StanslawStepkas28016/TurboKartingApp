using TurboKartingApp.Application.Dtos;

namespace TurboKartingApp.Application.CQRS.Queries.GetGokartsForDashboard;

public class GetGokartsForDashboardQueryResult
{
    public PagedListDto<GokartDto> GokartsPaged { get; set; }
}