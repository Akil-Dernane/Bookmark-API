using Application.Abstractions.Persistence;
using Application.Abstractions.Time;
using Application.Common.Exceptions;
using Domain.Entities;

namespace Application.Features.Collections.CreateCollection
{
    public class CreateCollectionHandler(
        IClock clock,
        CreateCollectionValidator validator,
        ICollectionRepository collectionRepository,
        IUnitOfWork unitOfWork
        )
    {
        public async Task<Guid> Handle(CreateCollectionCommand command, CancellationToken ct = default)
        {

            if (!validator.Validate(command.Name)) 
                throw new ValidationException("The collection name is required and must not exceed 100 characters");

            var normalizedName = command.Name.Trim();
            if (await collectionRepository.ExistsByNameAsync(normalizedName, ct: ct))
                throw new ConflictException("A collection with this name already exists.");

            var collection = new Collection(normalizedName, clock.UtcNow, command.Description);

            await collectionRepository.AddAsync(collection, ct);

            await unitOfWork.SaveChangesAsync(ct);

            return collection.Id;
        }
    }
}
