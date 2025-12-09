using TurboKartingApp.Domain.Enums;

namespace TurboKartingApp.Application.Dtos;

public class RideDto
{
    public required Guid IdRide { get; set; }
    public required Guid IdGokart { get; set; }
    public required int Number { get; set; }
    public required int HorsePowerPerRide { get; set; }
    public required RideTimes RideTime { get; set; }
    public required DateTime RideStartTime { get; set; }
    public required string CalculatedRideStatus { get; set; }
    public required string EmployeeNote { get; set; }
}