

using Application.Abstractions.Queries;
using Application.Common.Exceptions;
using Application.Common.Models;
using Application.Features.Collections.GetCollection;

namespace Application.Features.Collections.ListCollections
{
    public class ListCollectionsHandler(ICollectionQueries collectionQueries)
    {
        public async Task<PagedResult<CollectionDto>> Handle(ListCollectionsQuery query, CancellationToken ct = default)
        {
            int page = query.PageNumber;
            if (page < 1) throw new ValidationException("PageNumber must be greater than 0");

            int size = query.PageSize;
            if (size < 1) throw new ValidationException("PageSize must be greater than 0");

            return await collectionQueries.GetAllAsync(page, size, ct);
        }
    }
}
