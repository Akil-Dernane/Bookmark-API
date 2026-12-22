using Application.Abstractions.Queries;
using Application.Features.Bookmarks.DTOs;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Queries
{
    public sealed class BookmarkQueries(BookmarkDbContext dbContext) : IBookmarkQueries
    {
        public async Task<int> CountByCollectionIdAsync(Guid collectionId, CancellationToken ct = default)
        {
            return await dbContext.Bookmarks.CountAsync(b => b.CollectionId == collectionId, ct);
        }

        public async Task<BookmarkDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await dbContext.Bookmarks
                .AsNoTracking()
                .Where(b => b.Id == id)
                .Select(b => new BookmarkDto(b.Id, b.Title, b.Url, b.Note, b.IsFavorite, b.CollectionId, b.CreatedAt))
                .FirstOrDefaultAsync(ct);
        }
    }
}
