namespace TurboKartingApp.Contracts.Commands.ChangeGokartData;

public class ChangeGokartDataRequest
{
    public int? HorsePowerToSet { get; set; }
    public string? StatusToSet { get; set; }
    public string? MechanicalNoteToSet { get; set; }
}