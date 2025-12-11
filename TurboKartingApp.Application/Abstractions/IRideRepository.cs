using TurboKartingApp.Application.Dtos;
using TurboKartingApp.Domain.Entities;

namespace TurboKartingApp.Application.Abstractions;

public interface IRideRepository
{
    Task<bool> IsGokartRidingByIdGokartAsync(
        Guid idGokart,
        CancellationToken cancellationToken
    );

    Task<RideStatus?> GetRideStatusByNameAsync(
        string name,
        CancellationToken cancellationToken
    );

    Task<Ride> AddRideAsync(
        Ride ride,
        CancellationToken cancellationToken
    );

    Task ExecuteSetStatusesForAllInProgressRidesAsync(
        CancellationToken cancellationToken
    );

    Task<PagedListDto<RideDto>> GetRidesPagedForDashboardAsync(
        int page,
        int pageSize,
        string? searchTerm,
        string? rideStatusNameFilterTerm,
        CancellationToken cancellationToken
    );

    Task<Ride?> GetRideByIdRideAsync(
        Guid idRide,
        CancellationToken cancellationToken
    );

    Task<List<GokartDto>> GetNonRidingGokartsAsync(
        CancellationToken cancellationToken
    );

    Task<PagedListDto<RideDto>> GetInProgressRidesPagedForClientUiAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken
    );
}