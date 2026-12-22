using Application.Abstractions.Queries;
using Application.Common.Models;
using Application.Features.Bookmarks.DTOs;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Queries
{
    public sealed class BookmarkQueries(BookmarkDbContext dbContext) : IBookmarkQueries
    {
        public async Task<int> CountByCollectionIdAsync(Guid collectionId, CancellationToken ct = default)
        {
            return await dbContext.Bookmarks.CountAsync(b => b.CollectionId == collectionId, ct);
        }

        public async Task<PagedResult<BookmarkDto>> GetAllAsync(
            int pageNumber, 
            int pageSize, 
            Guid? collectionId = null, 
            bool favoritesOnly = false, 
            string? searchTerm = null, 
            CancellationToken ct = default)
        {
            IQueryable<Bookmark> query = dbContext.Bookmarks
                .AsNoTracking();

            if(collectionId != null)
                query = query.Where(b => b.CollectionId == collectionId);

            if (favoritesOnly)
                query = query.Where(b => b.IsFavorite);


             searchTerm = searchTerm?.Trim();
            if (searchTerm != null && !string.IsNullOrWhiteSpace(searchTerm))
                query = query.Where(b => b.Title.Contains(searchTerm) || (b.Note != null && b.Note.Contains(searchTerm)));


            var totalCount = await query.CountAsync(ct);

            query = query.OrderBy(b => b.CreatedAt).ThenBy(b => b.Id);

            var skip = (int)Math.Min(((long)pageNumber - 1) * pageSize , int.MaxValue);

            query = query.Skip(skip).Take(pageSize);

            var result = await query
                .Select(b => new BookmarkDto(b.Id, b.Title, b.Url, b.Note, b.IsFavorite, b.CollectionId, b.CreatedAt))
                .ToListAsync(ct);

            return new PagedResult<BookmarkDto>(result, totalCount, pageNumber, pageSize);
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
