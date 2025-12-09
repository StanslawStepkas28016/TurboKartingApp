namespace TurboKartingApp.Application.Dtos;

public class RideStatusModifierDto
{
    public required Guid IdRide { get; set; }
    public required string CalculatedRideStatus { get; set; }
}