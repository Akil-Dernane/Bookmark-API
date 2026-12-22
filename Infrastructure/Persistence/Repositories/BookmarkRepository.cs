using Application.Abstractions.Persistence;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class BookmarkRepository(BookmarkDbContext dbContext) 
        : IBookmarkRepository
    {
        public async Task AddAsync(Bookmark bookmark, CancellationToken ct = default)
        {
            await dbContext.Bookmarks.AddAsync(bookmark, ct);
        }

        public Task DeleteAsync(Bookmark bookmark, CancellationToken ct = default)
        {
            dbContext.Bookmarks.Remove(bookmark);
            return Task.CompletedTask;
        }

        public async Task<bool> ExistsByUrlAsync(Guid collectionId, string normalizedUrl, Guid? excludeBookmarkId = null, CancellationToken ct = default)
        {
            return await dbContext.Bookmarks.AnyAsync(
                b => b.CollectionId == collectionId &&
                    b.NormalizedUrl == normalizedUrl &&
                    (excludeBookmarkId == null || b.Id != excludeBookmarkId),
                ct);
        }

        public async Task<Bookmark?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await dbContext.Bookmarks.FirstOrDefaultAsync(b => b.Id == id, ct);
        }
    }
}
