using MediatR;

namespace TurboKartingApp.Application.CQRS.Commands.ChangeRideData;

public class ChangeRideDataCommand : IRequest<ChangeRideDataCommandResult>
{
    public Guid IdRide { get; set; }
    public string? StatusToSet { get; set; }
    public string? EmployeeNoteToSet { get; set; }
}