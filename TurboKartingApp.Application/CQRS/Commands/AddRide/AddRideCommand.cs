using MediatR;

namespace TurboKartingApp.Application.CQRS.Commands.AddRide;

public class AddRideCommand : IRequest<AddRideCommandResult>
{
    public required Guid IdGokart { get; set; }
    public required int RideTime { get; set; }
    public required int HorsePowerPerRide { get; set; }
    public required string EmployeeNote { get; set; }
}