using Application.Abstractions.Persistence;
using Application.Abstractions.Queries;
using Application.Common.Exceptions;
using Application.Features.Bookmarks;
using Microsoft.Extensions.Options;

namespace Application.Features.Collections.MergeCollections
{
    public class MergeCollectionsHandler(
        ICollectionRepository collectionRepository,
        ICollectionQueries collectionQueries,
        IBookmarkRepository bookmarkRepository,
        IBookmarkQueries bookmarkQueries,
        IUnitOfWork unitOfWork,
        IOptions<BookmarkOptions> bookmarkOptions)
    {
        public async Task<int> Handle(MergeCollectionsCommand command, CancellationToken ct = default)
        {
            if (command.TargetCollectionId == command.SourceCollectionId)
                throw new ConflictException("A collection cannot be merged into itself.");

            if (!await collectionQueries.ExistsByIdAsync(command.TargetCollectionId, ct)) 
                throw new NotFoundException($"The target collection with id: {command.TargetCollectionId} was not found.");

            var sourceCollection = await collectionRepository.GetByIdAsync(command.SourceCollectionId, ct)
                ?? throw new NotFoundException($"The source collection with id: {command.SourceCollectionId} was not found.");

            var sourceBookmarks = await bookmarkRepository.GetByCollectionIdAsync(command.SourceCollectionId, ct);

            var sourceCount = sourceBookmarks.Count;

            var targetCount = await bookmarkQueries.CountByCollectionIdAsync(command.TargetCollectionId, ct);

            if (sourceCount + targetCount > bookmarkOptions.Value.MaxPerCollection)
                throw new ConflictException("The target collection would exceed its bookmark limit after the merge.");

            if (await bookmarkRepository.HasAnyUrlAsync(command.TargetCollectionId, sourceBookmarks.Select(b => b.NormalizedUrl), ct))
            {
                throw new ConflictException(
                    "A bookmark with the same URL already exists in the target collection.");
            }

            foreach (var bookmark in sourceBookmarks)
            {
                bookmark.MoveTo(command.TargetCollectionId);
            }

            await collectionRepository.DeleteAsync(sourceCollection, ct);

            await unitOfWork.SaveChangesAsync(ct);

            return sourceCount;
        }
    }
}
