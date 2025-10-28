using GokartsApp.Application.Dtos;

namespace GokartsApp.Contracts.Queries.GetGokarts;

public class GetGokartsResponse
{
    public PagedListDto<GokartDto> GokartsPaged { get; set; }
}