namespace TurboKartingApp.Contracts.Commands.AddRide;

public class AddRideRequest
{
    public required int RideTime { get; set; }
    public required int HorsePowerPerRide { get; set; }
    public required string EmployeeNote { get; set; }
}