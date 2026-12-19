using Application.Abstractions.Queries;
using Application.Common.Exceptions;

namespace Application.Features.Collections.GetCollection
{
    public class GetCollectionHandler(ICollectionQueries collectionQueries)
    {
        public async Task<CollectionDto> Handle(GetCollectionQuery query, CancellationToken ct = default)
        {
            return await collectionQueries.GetByIdAsync(query.Id,ct) 
                ?? throw new NotFoundException($"Collection with Id: {query.Id} was not found");
        }
    }
}
