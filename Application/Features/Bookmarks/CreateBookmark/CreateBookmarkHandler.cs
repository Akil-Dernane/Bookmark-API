using Application.Abstractions.Persistence;
using Application.Abstractions.Queries;
using Application.Abstractions.Time;
using Application.Common.Exceptions;
using Domain.Entities;
using Domain.Services;
using Microsoft.Extensions.Options;

namespace Application.Features.Bookmarks.CreateBookmark
{
    public class CreateBookmarkHandler(
        IBookmarkRepository bookmarkRepository,
        IBookmarkQueries bookmarkQueries,
        ICollectionQueries collectionQueries,
        IUnitOfWork unitOfWork, 
        IClock clock,
        IOptions<BookmarkOptions> bookmarkOptions)
    {
        public async Task<Guid> Handle(CreateBookmarkCommand command, CancellationToken ct = default)
        {
            if(!await collectionQueries.ExistsByIdAsync(command.CollectionId, ct)) 
                throw new NotFoundException($"The collection with id: {command.CollectionId} was not found.");

            var bookmarkCount = await bookmarkQueries.CountByCollectionIdAsync(command.CollectionId, ct);
            if (bookmarkCount >= bookmarkOptions.Value.MaxPerCollection)
                throw new ConflictException("The collection has reached its bookmark limit.");

            var normalizedUrl = UrlNormalizer.Normalize(command.Url);

            if (await bookmarkRepository.ExistsByUrlAsync(command.CollectionId, normalizedUrl, ct: ct))
                throw new ConflictException("Url already exist inside this collection.");

            var bookmark = new Bookmark(command.Title, command.Url, command.Note, clock.UtcNow, command.CollectionId);

            await bookmarkRepository.AddAsync(bookmark, ct);

            await unitOfWork.SaveChangesAsync(ct);

            return bookmark.Id;
        }
    }
}
