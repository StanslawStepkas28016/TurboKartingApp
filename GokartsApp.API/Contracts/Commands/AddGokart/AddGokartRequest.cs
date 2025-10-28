namespace GokartsApp.Contracts.Commands.AddGokart;

public class AddGokartRequest
{
    public required int Number { get; set; }
    public required int HorsePower { get; set; }
    public required int RideTime { get; set; }
    public required string AdditionalNote { get; set; }
}