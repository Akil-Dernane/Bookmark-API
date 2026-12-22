using Application.Common.Models;
using Application.Features.Collections.GetCollection;
namespace Application.Abstractions.Queries
{
    public interface ICollectionQueries
    {
        Task<CollectionDto?> GetByIdAsync(Guid id, CancellationToken ct = default);

        Task<PagedResult<CollectionDto>> GetAllAsync(int pageNumber, int pageSize, CancellationToken ct = default);

        Task<bool> ExistsByIdAsync(Guid id, CancellationToken ct = default);
    }
}
