using GokartsApp.Application.Dtos;

namespace GokartsApp.Contracts.Queries.GetGokartsForDashboard;

public class GetGokartsForDashboardResponse
{
    public PagedListDto<GokartDto> GokartsPaged { get; set; }
}