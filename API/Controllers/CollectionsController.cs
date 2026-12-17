using Application.Features.Collections.CreateCollection;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/collections")]
    public class CollectionsController(CreateCollectionHandler collectionHandler) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateCollection(CreateCollectionCommand command, CancellationToken ct = default)
        {
            Guid collectionId = await collectionHandler.Handle(command, ct);

            return Created($"/api/collections/{collectionId}", collectionId);
        }
    }
}
