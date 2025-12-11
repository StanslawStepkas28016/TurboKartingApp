using TurboKartingApp.Application.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace TurboKartingApp.Infrastructure.UoW;

public class UnitOfWork : IUnitOfWork
{
    private readonly ILogger<UnitOfWork> _logger;
    private readonly DbContext _dbContext;

    public UnitOfWork(
        ILogger<UnitOfWork> logger,
        DbContext dbContext
    )
    {
        _logger = logger;
        _dbContext = dbContext;
    }

    public async Task SaveChangesAsync(
        CancellationToken cancellationToken
    )
    {
        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        catch (Exception exception)
        {
            _logger.LogError
            (
                "Error from Class {ClassName}, Method {MethodName}: Transactional error has occured with the following details. {@exception}",
                nameof(UnitOfWork),
                nameof(SaveChangesAsync),
                exception
            );

            throw new Exception("A database error has occurred.");
        }
    }
}