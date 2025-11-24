namespace TurboKartingApp.Contracts.Queries.GetRidesForClientUi;

public class GetRidesForClientUiRequest
{
    public required int Page { get; set; }
    public required int PageSize { get; set; }
}