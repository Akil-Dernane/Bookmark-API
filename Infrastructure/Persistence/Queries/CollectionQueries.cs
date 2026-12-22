using Application.Abstractions.Queries;
using Application.Common.Models;
using Application.Features.Collections.GetCollection;
using Microsoft.EntityFrameworkCore;
using Domain.Entities;

namespace Infrastructure.Persistence.Queries
{
    public class CollectionQueries(BookmarkDbContext dbContext) 
        : ICollectionQueries
    {
        public async Task<bool> ExistsByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await dbContext.Collections.AnyAsync(c => c.Id == id);
        }

        public async Task<PagedResult<CollectionDto>> GetAllAsync(int pageNumber, int pageSize, CancellationToken ct = default)
        {
            IQueryable<Collection> query = dbContext.Collections
                .AsNoTracking()
                .OrderBy(c => c.CreatedAt).ThenBy(c => c.Id);
            
            var totalCount = await query.CountAsync(ct);

            var skip = (int)Math.Min(((long)pageNumber - 1) * pageSize, int.MaxValue);

            query = query.Skip(skip).Take(pageSize);

            var results = await query
                .Select(c => new CollectionDto(c.Id, c.Name, c.Description, c.CreatedAt))
                .ToListAsync(ct);

            return new PagedResult<CollectionDto>(results,totalCount,pageNumber, pageSize);
        }

        public async Task<CollectionDto?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return await dbContext.Collections
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CollectionDto(c.Id, c.Name, c.Description, c.CreatedAt))
                .FirstOrDefaultAsync(ct);
        }
    }
}
