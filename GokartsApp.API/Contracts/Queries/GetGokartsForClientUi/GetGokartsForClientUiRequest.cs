namespace GokartsApp.Contracts.Queries.GetGokartsForClientUi;

public class GetGokartsForClientUiRequest
{
    public required int Page { get; set; }
    public required int PageSize { get; set; }
}