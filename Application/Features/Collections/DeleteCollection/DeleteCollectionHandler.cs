

using Application.Abstractions.Persistence;
using Application.Common.Exceptions;

namespace Application.Features.Collections.DeleteCollection
{
    public class DeleteCollectionHandler(
        ICollectionRepository collectionRepository, 
        IUnitOfWork unitOfWork)
    {
        public async Task Handle(DeleteCollectionCommand command, CancellationToken ct)
        {
            var currentCollection = await collectionRepository.GetByIdAsync(command.Id, ct)
                ?? throw new NotFoundException($"Collection with Id: {command.Id} was not found");

            //if (await collectionRepository.HasBookmarksAsync(currentCollection.Id, ct))
            //    throw new ConflictException("The collection contains bookmarks");

            await collectionRepository.DeleteAsync(currentCollection, ct);

            await unitOfWork.SaveChangesAsync(ct);
        }
    }
}
