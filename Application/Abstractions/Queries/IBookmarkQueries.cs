using Application.Features.Bookmarks.DTOs;

namespace Application.Abstractions.Queries
{
    public interface IBookmarkQueries
    {
        Task<BookmarkDto?> GetByIdAsync(Guid id, CancellationToken ct = default);

        Task<int> CountByCollectionIdAsync(Guid collectionId, CancellationToken ct = default);
    }
}
