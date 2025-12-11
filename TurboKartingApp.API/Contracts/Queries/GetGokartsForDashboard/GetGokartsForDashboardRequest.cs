namespace TurboKartingApp.Contracts.Queries.GetGokartsForDashboard;

public class GetGokartsForDashboardRequest
{
    public required int Page { get; set; }
    public required int PageSize { get; set; }
    public string? GokartStatusNameFilterTerm { get; set; }
    public string? SearchTerm { get; set; }
}