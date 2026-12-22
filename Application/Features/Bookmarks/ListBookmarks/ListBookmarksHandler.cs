using Application.Abstractions.Queries;
using Application.Common.Models;
using Application.Features.Bookmarks.DTOs;

namespace Application.Features.Bookmarks.ListBookmarks
{
    public class ListBookmarksHandler(IBookmarkQueries bookmarkQueries)
    {
        public async Task<PagedResult<BookmarkDto>> Handle(ListBookmarksQuery query, CancellationToken ct = default)
        {
            return await bookmarkQueries.GetAllAsync(
                 query.PageNumber,
                 query.PageSize,
                 query.CollectionId,
                 query.FavoritesOnly,
                 query.SearchTerm,
                 ct);
        }
    }
}
