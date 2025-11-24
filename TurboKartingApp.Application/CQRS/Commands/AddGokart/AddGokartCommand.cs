using MediatR;

namespace TurboKartingApp.Application.CQRS.Commands.AddGokart;

public class AddGokartCommand : IRequest<AddGokartCommandResult>
{
    public required int Number { get; set; }
    public required int HorsePower { get; set; }
    public required string MechanicalNote { get; set; }
}