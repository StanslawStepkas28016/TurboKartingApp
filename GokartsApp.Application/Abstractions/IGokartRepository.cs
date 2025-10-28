using GokartsApp.Application.Dtos;
using GokartsApp.Domain.Entities;

namespace GokartsApp.Application.Abstractions;

public interface IGokartRepository
{
    Task<Gokart> AddGokartAsync(
        Gokart gokart,
        CancellationToken cancellationToken
    );

    Task<PagedListDto<GokartDto>> GetGokartsPagedAsync(
        int page,
        int pageSize,
        bool sortByIsRiding,
        string? searchTerm,
        CancellationToken cancellationToken
    );

    Task<bool> IsGokartNumberAlreadyTakenAsync(
        int number,
        CancellationToken cancellationToken
    );

    Task<bool> DoesGokartExistByIdGokartAsync(
        Guid idGokart,
        CancellationToken cancellationToken
    );

    Task ExecuteDeleteGokartAsync(
        Guid idGokart,
        CancellationToken cancellationToken
    );

    Task<Gokart?> GetGokartByIdGokartAsync(
        Guid idGokart,
        CancellationToken cancellationToken
    );

    Task<bool> IsGokartOnTrackAsync(
        int number,
        CancellationToken cancellationToken
    );

    Task<List<int>> GetAvailableGokartNumbersList(
        CancellationToken cancellationToken
    );
}