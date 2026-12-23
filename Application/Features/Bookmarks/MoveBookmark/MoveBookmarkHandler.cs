using Application.Abstractions.Persistence;
using Application.Abstractions.Queries;
using Application.Common.Exceptions;
using Microsoft.Extensions.Options;

namespace Application.Features.Bookmarks.MoveBookmark
{
    public class MoveBookmarkHandler(
        IBookmarkRepository bookmarkRepository,
        IBookmarkQueries bookmarkQueries,
        ICollectionQueries collectionQueries,
        IUnitOfWork unitOfWork,
        IOptions<BookmarkOptions> bookmarkOptions)
    {
        public async Task Handle(MoveBookmarkCommand command, CancellationToken ct = default)
        {
            var bookmark = await bookmarkRepository.GetByIdAsync(command.Id, ct)
                ?? throw new NotFoundException(
                    $"The bookmark with id: {command.Id} was not found.");

            if (!await collectionQueries.ExistsByIdAsync(command.TargetCollectionId, ct))
                throw new NotFoundException(
                    $"The collection with id: {command.TargetCollectionId} was not found.");

            if (bookmark.CollectionId == command.TargetCollectionId)
                throw new ConflictException(
                    "The bookmark already belongs to the target collection.");

            if (await bookmarkQueries.CountByCollectionIdAsync(command.TargetCollectionId, ct)
                >= bookmarkOptions.Value.MaxPerCollection)
                throw new ConflictException(
                    "The target collection has reached its bookmark limit.");

            if (await bookmarkRepository.ExistsByUrlAsync(
                command.TargetCollectionId,
                bookmark.NormalizedUrl,
                ct: ct))
                throw new ConflictException(
                    "A bookmark with the same URL already exists in the target collection.");

            bookmark.MoveTo(command.TargetCollectionId);

            await unitOfWork.SaveChangesAsync(ct);
        }
    }
}
