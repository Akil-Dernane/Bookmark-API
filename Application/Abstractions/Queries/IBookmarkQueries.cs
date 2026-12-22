using Application.Common.Models;
using Application.Features.Bookmarks.DTOs;

namespace Application.Abstractions.Queries
{
    public interface IBookmarkQueries
    {
        Task<BookmarkDto?> GetByIdAsync(Guid id, CancellationToken ct = default);

        Task<int> CountByCollectionIdAsync(Guid collectionId, CancellationToken ct = default);

        Task<PagedResult<BookmarkDto>> GetAllAsync(
            int pageNumber,
            int pageSize,
            Guid? collectionId = null,
            bool favoritesOnly = false,
            string? searchTerm = null,
            CancellationToken ct = default);
    }
}
