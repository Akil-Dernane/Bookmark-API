using Application.Abstractions.Persistence;
using Application.Common.Exceptions;
using Domain.Services;

namespace Application.Features.Bookmarks.UpdateBookmark
{
    public class UpdateBookmarkHandler(
        IBookmarkRepository bookmarkRepository,
        IUnitOfWork unitOfWork)
    {
        public async Task Handle(UpdateBookmarkCommand command, CancellationToken ct = default)
        {
            var currentBookmark = await bookmarkRepository.GetByIdAsync(command.Id, ct)
                ?? throw new NotFoundException($"The Bookmark with id: {command.Id} was not found.");

            var normalizedUrl =  UrlNormalizer.Normalize(command.Url);

            if(await bookmarkRepository.ExistsByUrlAsync(currentBookmark.CollectionId, normalizedUrl,currentBookmark.Id, ct: ct))
                throw new ConflictException("Url already exist inside this collection.");

            currentBookmark.Update(command.Title, command.Url, command.Note);

            await unitOfWork.SaveChangesAsync(ct);
        }
    }
}
