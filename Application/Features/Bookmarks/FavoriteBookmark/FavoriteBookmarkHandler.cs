
using Application.Abstractions.Persistence;
using Application.Common.Exceptions;

namespace Application.Features.Bookmarks.FavoriteBookmark
{
    public class FavoriteBookmarkHandler(
        IBookmarkRepository bookmarkRepository,
        IUnitOfWork unitOfWork)
    {
        public async Task Handle(FavoriteBookmarkCommand command, CancellationToken ct = default)
        {

            var bookmark = await bookmarkRepository.GetByIdAsync(command.Id, ct)
                ?? throw new NotFoundException($"The Bookmark with id: {command.Id} was not found.");

            bookmark.Favorite();

            await unitOfWork.SaveChangesAsync(ct);
        }
    }
}
