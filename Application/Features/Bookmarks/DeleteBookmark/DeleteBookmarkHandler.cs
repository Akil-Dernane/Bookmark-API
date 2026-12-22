
using Application.Abstractions.Persistence;
using Application.Common.Exceptions;

namespace Application.Features.Bookmarks.DeleteBookmark
{
    public class DeleteBookmarkHandler(IBookmarkRepository bookmarkRepository, IUnitOfWork unitOfWork)
    {
        public async Task Handle(DeleteBookmarkCommand command, CancellationToken ct = default)
        {
            var bookmark = await bookmarkRepository.GetByIdAsync(command.Id, ct)
                ?? throw new NotFoundException($"The Bookmark with id: {command.Id} was not found.");

            await bookmarkRepository.DeleteAsync(bookmark, ct);

            await unitOfWork.SaveChangesAsync(ct);
        }
    }
}
