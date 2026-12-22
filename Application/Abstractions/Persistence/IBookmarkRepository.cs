using Domain.Entities;

namespace Application.Abstractions.Persistence
{
    public interface IBookmarkRepository
    {
        Task AddAsync(Bookmark bookmark, CancellationToken ct = default);

        Task<Bookmark?> GetByIdAsync(Guid id, CancellationToken ct = default);

        Task<bool> ExistsByUrlAsync(Guid collectionId, string normalizedUrl, Guid? excludeBookmarkId = null, CancellationToken ct = default);

        Task DeleteAsync(Bookmark bookmark, CancellationToken ct = default);
    }
}
