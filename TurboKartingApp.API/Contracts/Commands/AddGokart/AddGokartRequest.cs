namespace TurboKartingApp.Contracts.Commands.AddGokart;

public class AddGokartRequest
{
    public required int Number { get; set; }
    public required int HorsePower { get; set; }
    public required string MechanicalNote { get; set; }
}