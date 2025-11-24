namespace GokartsApp.Contracts.Queries.GetGokartsForDashboard;

public class GetGokartsForDashboardRequest
{
    public required int Page { get; set; }
    public required int PageSize { get; set; }
    public required bool SortByIsRiding { get; set; }
    public string? SearchTerm { get; set; }
}