
using Application.Abstractions.Persistence;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace Infrastructure.Persistence.Repositories
{
    public class CollectionRepository(BookmarkDbContext dbContext) : ICollectionRepository
    {
        public async Task AddAsync(Collection collection, CancellationToken ct = default)
        {
            await dbContext.Collections.AddAsync(collection, ct);
        }

        public Task DeleteAsync(Collection collection, CancellationToken ct = default)
        {
            dbContext.Collections.Remove(collection);
            return Task.CompletedTask;
        }

        public async Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default, Guid? excludeCollectionId = null)
        {
            var query = dbContext.Collections.AsQueryable();

            if (excludeCollectionId.HasValue)
                query = query.Where(c => c.Id != excludeCollectionId.Value);

            return await query.AnyAsync(
                c => EF.Property<string>(c, "NormalizedName") == name.Trim().ToLower(),
                ct);
        }

        public async Task<Collection?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await dbContext.Collections.FirstOrDefaultAsync(c => c.Id == id, ct);
        }

        public async Task<bool> HasBookmarksAsync(Guid collectionId, CancellationToken ct = default)
        {
            return await dbContext.Bookmarks.AnyAsync(b => b.CollectionId == collectionId, ct);
        }
    }
}
