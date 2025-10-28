namespace GokartsApp.Contracts.Queries.GetGokarts;

public class GetGokartsRequest
{
    public required int Page { get; set; }
    public required int PageSize { get; set; }
    public required bool SortByIsRiding { get; set; }
    public string? SearchTerm { get; set; }
}