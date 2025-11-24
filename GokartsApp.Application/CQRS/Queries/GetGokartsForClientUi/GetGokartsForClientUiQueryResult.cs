using GokartsApp.Application.Dtos;

namespace GokartsApp.Application.CQRS.Queries.GetGokartsForClientUi;

public class GetGokartsForClientUiQueryResult
{
    public PagedListDto<GokartDto> GokartsPaged { get; set; }
}