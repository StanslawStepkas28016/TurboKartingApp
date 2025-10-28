using GokartsApp.Domain.Enums;
using MediatR;

namespace GokartsApp.Application.CQRS.Commands.AddGokart;

public class AddGokartCommand : IRequest<AddGokartCommandResult>
{
    public required int Number { get; set; }
    public required int HorsePower { get; set; }
    public required RideTimes RideTime { get; set; }
    public required string AdditionalNote { get; set; }
}