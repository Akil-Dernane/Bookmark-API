using Application.Abstractions.Queries;
using Application.Features.Bookmarks.DTOs;
using Application.Common.Exceptions;

namespace Application.Features.Bookmarks.GetBookmarkById
{
    public class GetBookmarkByIdHandler(IBookmarkQueries bookmarkQueries)
    {
        public async Task<BookmarkDto> Handle(GetBookmarkByIdQuery query, CancellationToken ct = default)
        {
            return await bookmarkQueries.GetByIdAsync(query.Id, ct)
                ?? throw new NotFoundException($"The Bookmark with id: {query.Id} was not found.");
        }
    }
}
