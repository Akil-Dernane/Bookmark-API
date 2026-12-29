
using Application.Abstractions.Persistence;
using Application.Common.Exceptions;

namespace Application.Features.Collections.UpdateCollection
{
    public class UpdateCollectionHandler(
        ICollectionRepository collectionRepository, 
        IUnitOfWork unitOfWork)
    {
        public async Task Handle(UpdateCollectionCommand command, CancellationToken ct = default)
        {
            var currentCollection = await collectionRepository.GetByIdAsync(command.Id, ct) 
                ?? throw new NotFoundException($"Collection with Id: {command.Id} was not found");

            if (await collectionRepository.ExistsByNameAsync(command.Name, currentCollection.Id, ct: ct))
                throw new ConflictException("A collection with this name already exists.");

            currentCollection.Update(command.Name, command.Description);

            await unitOfWork.SaveChangesAsync(ct);
        }
    }
}
