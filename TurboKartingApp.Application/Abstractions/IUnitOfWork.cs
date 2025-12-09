namespace TurboKartingApp.Application.Abstractions;

public interface IUnitOfWork
{
    Task SaveChangesAsync(
        CancellationToken cancellationToken
    );
}