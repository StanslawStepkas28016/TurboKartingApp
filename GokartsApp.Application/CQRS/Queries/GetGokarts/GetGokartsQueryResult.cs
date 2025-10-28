using GokartsApp.Application.Dtos;

namespace GokartsApp.Application.CQRS.Queries.GetGokarts;

public class GetGokartsQueryResult
{
    public PagedListDto<GokartDto> GokartsPaged { get; set; }
}