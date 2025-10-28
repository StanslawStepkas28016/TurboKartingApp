using MediatR;

namespace GokartsApp.Application.CQRS.Commands.DeleteGokart;

public class DeleteGokartCommand : IRequest<DeleteGokartCommandResult>
{
    public Guid IdGokart { get; set; }
}