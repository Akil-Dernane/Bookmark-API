using Domain.Entities;

namespace Application.Abstractions.Persistence
{
    public interface ICollectionRepository
    {
        Task AddAsync(Collection collection, CancellationToken ct = default);
        Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default, Guid? excludeCollectionId = null);
        Task<Collection?> GetByIdAsync(Guid id, CancellationToken ct = default);
        Task DeleteAsync(Collection collection, CancellationToken ct = default);
        //Task<bool> HasBookmarksAsync(Guid collectionId, CancellationToken ct = default);
    }
}
