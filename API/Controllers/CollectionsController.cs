using Application.Common.Models;
using Application.Features.Collections.CreateCollection;
using Application.Features.Collections.GetCollection;
using Application.Features.Collections.ListCollections;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/collections")]
    public class CollectionsController(
        CreateCollectionHandler createCollectionHandler,
        GetCollectionHandler getCollectionHandler,
        ListCollectionsHandler listCollectionsHandler) 
        : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateCollection(CreateCollectionCommand command, CancellationToken ct = default)
        {
            Guid collectionId = await createCollectionHandler.Handle(command, ct);

            return Created($"/api/collections/{collectionId}", collectionId);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<CollectionDto>> GetCollectionById(Guid id, CancellationToken ct)
        {
            return await getCollectionHandler.Handle(new GetCollectionQuery(id), ct);
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<CollectionDto>>> ListCollection(
            int pageNumber = 1, 
            int pageSize = 10, 
            CancellationToken ct = default)
        {
            return await listCollectionsHandler.Handle(new ListCollectionsQuery(pageNumber, pageSize), ct);
        }
    }
}
