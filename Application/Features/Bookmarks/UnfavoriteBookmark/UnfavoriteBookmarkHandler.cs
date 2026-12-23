using Application.Abstractions.Persistence;
using Application.Common.Exceptions;

namespace Application.Features.Bookmarks.UnfavoriteBookmark
{
    public class UnfavoriteBookmarkHandler(
        IBookmarkRepository bookmarkRepository,
        IUnitOfWork unitOfWork)
    {
        public async Task Handle(UnfavoriteBookmarkCommand command, CancellationToken ct = default)
        {
            var bookmark = await bookmarkRepository.GetByIdAsync(command.Id, ct)
               ?? throw new NotFoundException($"The Bookmark with id: {command.Id} was not found.");

            bookmark.Unfavorite();

            await unitOfWork.SaveChangesAsync(ct);
        }
    }
}
