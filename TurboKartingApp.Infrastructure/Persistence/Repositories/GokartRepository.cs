using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using TurboKartingApp.Application.Abstractions;
using TurboKartingApp.Application.Dtos;
using TurboKartingApp.Domain.Entities;
using TurboKartingApp.Domain.Enums;
using TurboKartingApp.Infrastructure.Extensions;
using TurboKartingApp.Infrastructure.Persistence.Contexts;

namespace TurboKartingApp.Infrastructure.Persistence.Repositories;

public class GokartRepository : IGokartRepository
{
    private readonly TurboKartingAppDbContext _turboKartingAppDbContext;

    public GokartRepository(
        TurboKartingAppDbContext turboKartingAppDbContext
    )
    {
        _turboKartingAppDbContext = turboKartingAppDbContext;
    }

    public async Task<bool> DoesGokartExistByNumberAsync(
        int number,
        CancellationToken cancellationToken
    )
    {
        return await _turboKartingAppDbContext
            .Gokarts
            .AnyAsync(g => g.Number == number, cancellationToken);
    }

    public async Task<GokartStatus?> GetGokartStatusByNameAsync(
        string name,
        CancellationToken cancellationToken
    )
    {
        return await _turboKartingAppDbContext
            .GokartStatuses
            .FirstOrDefaultAsync(gs => gs.Name.Equals(name), cancellationToken);
    }

    public async Task<Gokart> AddGokartAsync(
        Gokart gokart,
        CancellationToken cancellationToken
    )
    {
        EntityEntry<Gokart> entityEntry = await _turboKartingAppDbContext
            .Gokarts
            .AddAsync(gokart, cancellationToken);

        return entityEntry.Entity;
    }

    public async Task<PagedListDto<GokartDto>> GetGokartsPagedForDashboardAsync(
        int page,
        int pageSize,
        string? gokartStatusNameFilterTerm,
        string? searchTerm,
        CancellationToken cancellationToken
    )
    {
        IQueryable<GokartDto> gokartsQueryable;

        if (!string.IsNullOrEmpty(searchTerm))
        {
            gokartsQueryable = _turboKartingAppDbContext
                .Gokarts
                .Where
                (g => EF
                    .Functions.ToTsVector("english", g.MechanicalNote)
                    .Matches(searchTerm.ToLowerInvariant())
                )
                .Select
                (g => new GokartDto
                    {
                        IdGokart = g.IdGokart,
                        Number = g.Number,
                        HorsePower = g.HorsePower,
                        GokartStatusName = g.GokartStatus.Name,
                        MechanicalNote = g.MechanicalNote
                    }
                )
                .AsQueryable();
        }
        else
        {
            gokartsQueryable = _turboKartingAppDbContext
                .Gokarts
                .Select
                (g => new GokartDto
                    {
                        IdGokart = g.IdGokart,
                        Number = g.Number,
                        HorsePower = g.HorsePower,
                        GokartStatusName = g.GokartStatus.Name,
                        MechanicalNote = g.MechanicalNote
                    }
                )
                .AsQueryable();
        }

        if (!string.IsNullOrWhiteSpace(gokartStatusNameFilterTerm))
        {
            gokartsQueryable = gokartsQueryable
                .OrderByDescending(g => g.GokartStatusName == gokartStatusNameFilterTerm)
                .ThenBy(g => g.Number);
        }
        else
        {
            gokartsQueryable = gokartsQueryable
                .OrderByDescending(g => g.GokartStatusName == GokartStatusNames.Available)
                .ThenBy(g => g.Number);
        }

        return await PagedListDtoExtension.ToPagedListAsync(gokartsQueryable, page, pageSize, cancellationToken);
    }

    public async Task<bool> DoesGokartExistByIdGokartAsync(
        Guid idGokart,
        CancellationToken cancellationToken
    )
    {
        return await _turboKartingAppDbContext
            .Gokarts
            .AnyAsync(g => g.IdGokart == idGokart, cancellationToken);
    }

    public async Task<Gokart?> GetGokartByIdGokartAsync(
        Guid idGokart,
        CancellationToken cancellationToken
    )
    {
        return await _turboKartingAppDbContext
            .Gokarts
            .Include(g => g.GokartStatus)
            .FirstOrDefaultAsync(g => g.IdGokart == idGokart, cancellationToken);
    }
}