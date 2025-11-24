using GokartsApp.Application.Dtos;

namespace GokartsApp.Contracts.Queries.GetGokartsForClientUi;

public class GetGokartsForClientUiResponse
{
    public PagedListDto<GokartDto> GokartsPaged { get; set; }
}