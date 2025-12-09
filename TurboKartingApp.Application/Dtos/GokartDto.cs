namespace TurboKartingApp.Application.Dtos;

public class GokartDto
{
    public required Guid IdGokart { get; set; }
    public required int Number { get; set; }
    public required int HorsePower { get; set; }
    public required string GokartStatusName { get; set; }
    public required string MechanicalNote { get; set; }
    public bool IsEligibleForChangingData { get; set; }
}