
using Application.Abstractions.Persistence;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class CollectionRepository(BookmarkDbContext dbContext) : ICollectionRepository
    {
        public async Task AddAsync(Collection collection, CancellationToken ct = default)
        {
            await dbContext.Collections.AddAsync(collection, ct);
        }

        public async Task<bool> ExistsByNameAsync(string name, CancellationToken ct = default)
        {
            return await dbContext.Collections.AnyAsync(
                c => EF.Property<string>(c, "NormalizedName") == name.ToLower(),
                ct);
        }
    }
}
