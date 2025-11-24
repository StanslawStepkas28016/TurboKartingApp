using GokartsApp.Application.Dtos;

namespace GokartsApp.Application.CQRS.Queries.GetGokarts;

public class GetGokartsForDashboardQueryResult
{
    public PagedListDto<GokartDto> GokartsPaged { get; set; }
}