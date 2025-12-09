using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using TurboKartingApp.Application.Abstractions;
using TurboKartingApp.Application.Dtos;
using TurboKartingApp.Domain.Entities;
using TurboKartingApp.Domain.Enums;
using TurboKartingApp.Infrastructure.Extensions;
using TurboKartingApp.Infrastructure.Persistence.Contexts;

namespace TurboKartingApp.Infrastructure.Persistence.Repositories;

public class RideRepository : IRideRepository
{
    private readonly TurboKartingAppDbContext _turboKartingAppDbContext;

    public RideRepository(
        TurboKartingAppDbContext turboKartingAppDbContext
    )
    {
        _turboKartingAppDbContext = turboKartingAppDbContext;
    }

    public async Task<bool> IsGokartRidingByIdGokartAsync(
        Guid idGokart,
        CancellationToken cancellationToken
    )
    {
        return await _turboKartingAppDbContext
            .Rides
            .Where
            (r =>
                r.IdGokart == idGokart &&
                r.RideStartTime.AddMinutes((int)r.RideTime) > DateTime.UtcNow &&
                r.RideStatus.Name != RideStatusNames.Finished
            )
            .AnyAsync(cancellationToken);
    }

    public async Task<RideStatus?> GetRideStatusByNameAsync(
        string name,
        CancellationToken cancellationToken
    )
    {
        return await _turboKartingAppDbContext
            .RideStatuses
            .FirstOrDefaultAsync(rs => rs.Name == name, cancellationToken);
    }

    public async Task<Ride> AddRideAsync(
        Ride ride,
        CancellationToken cancellationToken
    )
    {
        EntityEntry<Ride> entityEntry = await _turboKartingAppDbContext
            .Rides
            .AddAsync(ride, cancellationToken);

        return entityEntry.Entity;
    }

    public async Task ExecuteSetStatusesForAllInProgressRidesAsync(
        CancellationToken cancellationToken
    )
    {
        // Fetch all in progress rides. 
        List<Ride> inProgressRides = await _turboKartingAppDbContext
            .Rides
            .Include(r => r.RideStatus)
            .Where(r => r.RideStatus.Name == RideStatusNames.InProgress)
            .ToListAsync(cancellationToken);

        // Fetch the waiting for finish ride status.
        RideStatus waitingForFinishRideStatus = (await GetRideStatusByNameAsync
            (RideStatusNames.WaitingForFinish, cancellationToken))!;

        // Set appropriate status for rides.
        foreach (Ride ride in inProgressRides)
        {
            if (ride.RideStartTime.AddMinutes((int)ride.RideTime) < DateTime.UtcNow)
            {
                ride.SetStatus(waitingForFinishRideStatus.IdRideStatus);
            }
        }

        await _turboKartingAppDbContext
            .SaveChangesAsync(cancellationToken);
    }

    public async Task<PagedListDto<RideDto>> GetRidesPagedForDashboardAsync(
        int page,
        int pageSize,
        string? searchTerm,
        string? rideStatusNameFilterTerm,
        CancellationToken cancellationToken
    )
    {
        IQueryable<RideDto> ridesQueryable;

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            ridesQueryable = _turboKartingAppDbContext
                .Rides
                .Where
                (r => EF
                    .Functions.ToTsVector(r.EmployeeNote)
                    .Matches(searchTerm)
                )
                .Include(r => r.Gokart)
                .Select
                (r => new RideDto
                    {
                        IdRide = r.IdRide,
                        IdGokart = r.IdGokart,
                        Number = r.Gokart.Number,
                        HorsePowerPerRide = r.HorsePowerPerRide,
                        EmployeeNote = r.EmployeeNote,
                        RideStartTime = r.RideStartTime,
                        RideTime = r.RideTime,
                        CalculatedRideStatus = r.RideStatus.Name
                    }
                )
                .AsQueryable();
        }
        else
        {
            ridesQueryable = _turboKartingAppDbContext
                .Rides
                .Include(r => r.Gokart)
                .Select
                (r => new RideDto
                    {
                        IdRide = r.IdRide,
                        IdGokart = r.IdGokart,
                        Number = r.Gokart.Number,
                        HorsePowerPerRide = r.HorsePowerPerRide,
                        EmployeeNote = r.EmployeeNote,
                        RideStartTime = r.RideStartTime,
                        RideTime = r.RideTime,
                        CalculatedRideStatus = r.RideStatus.Name
                    }
                )
                .AsQueryable();
        }

        // Add sorting.
        if (!string.IsNullOrWhiteSpace(rideStatusNameFilterTerm))
        {
            ridesQueryable = ridesQueryable
                .OrderByDescending(r => r.CalculatedRideStatus == rideStatusNameFilterTerm)
                .ThenByDescending(r => r.RideStartTime);
        }
        else
        {
            ridesQueryable = ridesQueryable
                .OrderByDescending(r => r.CalculatedRideStatus == RideStatusNames.InProgress)
                .ThenByDescending(r => r.RideStartTime);
        }

        return await PagedListDtoExtension.ToPagedListAsync(ridesQueryable, page, pageSize, cancellationToken);
    }

    public async Task<Ride?> GetRideByIdRideAsync(
        Guid idRide,
        CancellationToken cancellationToken
    )
    {
        return await _turboKartingAppDbContext
            .Rides
            .Include(r => r.RideStatus)
            .FirstOrDefaultAsync(r => r.IdRide == idRide, cancellationToken);
    }

    public async Task<List<GokartDto>> GetNonRidingGokartsAsync(
        CancellationToken cancellationToken
    )
    {
        return await _turboKartingAppDbContext
            .Gokarts
            .Where
            (g =>
                g.GokartStatus.Name == GokartStatusNames.Available &&
                g.Rides.All(r => r.RideStatus.Name == RideStatusNames.Finished)
            )
            .Select
            (r => new GokartDto
                {
                    IdGokart = r.IdGokart,
                    Number = r.Number,
                    HorsePower = r.HorsePower,
                    GokartStatusName = r.GokartStatus.Name,
                    MechanicalNote = r.MechanicalNote
                }
            )
            .GroupBy(g => g.Number)
            .Select(group => group.First())
            .ToListAsync(cancellationToken);
    }

    public async Task<PagedListDto<RideDto>> GetInProgressRidesPagedForClientUiAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken
    )
    {
        IQueryable<RideDto> inProgressRidesQueryable = _turboKartingAppDbContext
            .Rides
            .Include(r => r.Gokart)
            .Where(r => r.RideStatus.Name == RideStatusNames.InProgress)
            .Select
            (r => new RideDto
                {
                    IdRide = r.IdRide,
                    IdGokart = r.IdGokart,
                    Number = r.Gokart.Number,
                    HorsePowerPerRide = r.HorsePowerPerRide,
                    EmployeeNote = r.EmployeeNote,
                    RideStartTime = r.RideStartTime,
                    RideTime = r.RideTime,
                    CalculatedRideStatus = r.RideStatus.Name
                }
            )
            .AsQueryable();

        return await PagedListDtoExtension.ToPagedListAsync
            (inProgressRidesQueryable, page, pageSize, cancellationToken);
    }
}