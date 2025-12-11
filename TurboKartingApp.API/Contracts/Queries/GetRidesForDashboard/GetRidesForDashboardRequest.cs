namespace TurboKartingApp.Contracts.Queries.GetRidesForDashboard;

public class GetRidesForDashboardRequest
{
    public required int Page { get; set; }
    public required int PageSize { get; set; }
    public string? RideStatusNameFilterTerm { get; set; }
    public string? SearchTerm { get; set; }
}