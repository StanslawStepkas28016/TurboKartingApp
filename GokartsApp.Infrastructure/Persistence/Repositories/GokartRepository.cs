using GokartsApp.Application.Abstractions;
using GokartsApp.Application.Dtos;
using GokartsApp.Domain.Entities;
using GokartsApp.Infrastructure.Extensions;
using GokartsApp.Infrastructure.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace GokartsApp.Infrastructure.Persistence.Repositories;

public class GokartRepository : IGokartRepository
{
    private readonly GokartsDbContext _gokartsDbContext;

    public GokartRepository(
        GokartsDbContext gokartsDbContext
    )
    {
        _gokartsDbContext = gokartsDbContext;
    }

    public async Task<bool> IsGokartNumberAlreadyTakenAsync(
        int number,
        CancellationToken cancellationToken
    )
    {
        return await _gokartsDbContext
            .Gokarts
            .AnyAsync(g => g.Number == number, cancellationToken);
    }

    public async Task<Gokart> AddGokartAsync(
        Gokart gokart,
        CancellationToken cancellationToken
    )
    {
        EntityEntry<Gokart> entityEntry = await _gokartsDbContext
            .Gokarts
            .AddAsync(gokart, cancellationToken);

        return entityEntry.Entity;
    }

    public async Task<PagedListDto<GokartDto>> GetGokartsPagedAsync(
        int page,
        int pageSize,
        bool sortByIsRiding,
        string? searchTerm,
        CancellationToken cancellationToken
    )
    {
        IQueryable<GokartDto> gokartsQueryable;

        if (!string.IsNullOrEmpty(searchTerm))
        {
            gokartsQueryable = _gokartsDbContext
                .Gokarts
                .Where
                (g => EF
                    .Functions.ToTsVector("english", g.AdditionalNote)
                    .Matches(searchTerm.ToLowerInvariant())
                )
                .Select
                (g => new GokartDto
                    {
                        IdGokart = g.IdGokart,
                        Number = g.Number,
                        HorsePower = g.HorsePower,
                        RideTime = g.RideTime,
                        RideStartTime = g.RideStartTime,
                        IsRiding = g.IsRiding,
                        AdditionalNote = g.AdditionalNote
                    }
                )
                .AsQueryable();
        }
        else
        {
            gokartsQueryable = _gokartsDbContext
                .Gokarts
                .Select
                (g => new GokartDto
                    {
                        IdGokart = g.IdGokart,
                        Number = g.Number,
                        HorsePower = g.HorsePower,
                        RideTime = g.RideTime,
                        RideStartTime = g.RideStartTime,
                        IsRiding = g.IsRiding,
                        AdditionalNote = g.AdditionalNote
                    }
                )
                .AsQueryable();
        }

        // Adjust sorting.
        if (sortByIsRiding)
        {
            gokartsQueryable = gokartsQueryable
                .OrderByDescending(g => g.IsRiding);
        }
        else
        {
            gokartsQueryable = gokartsQueryable
                .OrderBy(g => g.IsRiding);
        }

        return await PagedListDtoExtension.ToPagedListAsync(gokartsQueryable, page, pageSize, cancellationToken);
    }

    public async Task<bool> DoesGokartExistByIdGokartAsync(
        Guid idGokart,
        CancellationToken cancellationToken
    )
    {
        return await _gokartsDbContext
            .Gokarts
            .AnyAsync(g => g.IdGokart == idGokart, cancellationToken);
    }

    public async Task ExecuteDeleteGokartAsync(
        Guid idGokart,
        CancellationToken cancellationToken
    )
    {
        await _gokartsDbContext
            .Gokarts
            .Where(g => g.IdGokart == idGokart)
            .ExecuteDeleteAsync(cancellationToken);
    }

    public async Task<Gokart?> GetGokartByIdGokartAsync(
        Guid idGokart,
        CancellationToken cancellationToken
    )
    {
        return await _gokartsDbContext
            .Gokarts
            .FirstOrDefaultAsync(g => g.IdGokart == idGokart, cancellationToken);
    }

    public async Task<bool> IsGokartOnTrackAsync(
        int number,
        CancellationToken cancellationToken
    )
    {
        return await _gokartsDbContext
            .Gokarts
            .AnyAsync(g => g.Number == number && g.IsRiding, cancellationToken);
    }

    public async Task<List<int>> GetAvailableGokartNumbersList(
        CancellationToken cancellationToken
    )
    {
        return await _gokartsDbContext
            .Gokarts
            .Where(g => !g.IsRiding)
            .Select(g => g.Number)
            .ToListAsync(cancellationToken);
    }
}