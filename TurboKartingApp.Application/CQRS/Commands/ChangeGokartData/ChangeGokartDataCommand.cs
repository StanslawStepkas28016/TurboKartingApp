using MediatR;

namespace TurboKartingApp.Application.CQRS.Commands.ChangeGokartData;

public class ChangeGokartDataCommand : IRequest<ChangeGokartDataCommandResult>
{
    public Guid IdGokart { get; set; }
    public int HorsePowerToSet { get; set; }
    public string? StatusToSet { get; set; }
    public string? MechanicalNoteToSet { get; set; }
}