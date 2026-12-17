using Domain.Entities;

namespace Application.Abstractions.Persistence
{
    public interface ICollectionRepository
    {
        Task AddAsync(Collection collection, CancellationToken ct = default);

        Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default);
    }
}
