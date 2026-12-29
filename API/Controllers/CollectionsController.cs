using API.Contracts.bookmarks;
using API.Contracts.Collections;
using Application.Common.Models;
using Application.Features.Bookmarks.CreateBookmark;
using Application.Features.Collections.CreateCollection;
using Application.Features.Collections.DeleteCollection;
using Application.Features.Collections.GetCollection;
using Application.Features.Collections.ListCollections;
using Application.Features.Collections.MergeCollections;
using Application.Features.Collections.UpdateCollection;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/collections")]
    public class CollectionsController(
        CreateCollectionHandler createCollectionHandler,
        GetCollectionHandler getCollectionHandler,
        ListCollectionsHandler listCollectionsHandler,
        UpdateCollectionHandler updateCollectionHandler,
        DeleteCollectionHandler deleteCollectionHandler,
        CreateBookmarkHandler createBookmarkHandler,
        MergeCollectionsHandler mergeCollectionsHandler)
        : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateCollection(CreateCollectionRequest request, CancellationToken ct = default)
        {
            Guid collectionId = await createCollectionHandler.Handle(new CreateCollectionCommand(request.Name, request.Description), ct);

            return CreatedAtAction(
                nameof(GetCollectionById),
                new { id = collectionId },
                new { id = collectionId });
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

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateCollection(
            Guid id,
            [FromBody] UpdateCollectionRequest request,
            CancellationToken ct = default)
        {
            await updateCollectionHandler.Handle(
                new UpdateCollectionCommand(id, request.Name, request.Description),
                ct);
            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteCollection(
            Guid id,
            CancellationToken ct = default)
        {
            await deleteCollectionHandler.Handle(
                new DeleteCollectionCommand(id), ct);

            return NoContent();
        }

        [HttpPost("{collectionId:guid}/bookmarks")]
        public async Task<ActionResult<Guid>> CreateBookmark(Guid collectionId, CreateBookmarkRequest request, CancellationToken ct = default)
        {
            var bookmarkId = await createBookmarkHandler
                .Handle(new CreateBookmarkCommand(collectionId, request.Title!, request.Url!, request.Note), ct);

            return CreatedAtAction(
                nameof(BookmarksController.GetById),
                "Bookmarks",
                new { id = bookmarkId },
                new { id = bookmarkId });
        }

        [HttpPost("{targetId:guid}/merge/{sourceId:guid}")]
        public async Task<IActionResult> Merge(Guid targetId, Guid sourceId, CancellationToken ct)
        {
            var command = new MergeCollectionsCommand(targetId, sourceId);

            var movedCount = await mergeCollectionsHandler.Handle(command, ct);

            return Ok(movedCount);
        }
    }
}
