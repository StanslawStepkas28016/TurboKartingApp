using TurboKartingApp.Application.Dtos;
using TurboKartingApp.Domain.Entities;

namespace TurboKartingApp.Application.Abstractions;

public interface IGokartRepository
{
    Task<bool> DoesGokartExistByNumberAsync(
        int number,
        CancellationToken cancellationToken
    );

    Task<GokartStatus?> GetGokartStatusByNameAsync(
        string name,
        CancellationToken cancellationToken
    );

    Task<Gokart> AddGokartAsync(
        Gokart gokart,
        CancellationToken cancellationToken
    );

    Task<PagedListDto<GokartDto>> GetGokartsPagedForDashboardAsync(
        int page,
        int pageSize,
        string? gokartStatusNameFilterTerm,
        string? searchTerm,
        CancellationToken cancellationToken
    );

    Task<Gokart?> GetGokartByIdGokartAsync(
        Guid idGokart,
        CancellationToken cancellationToken
    );
}