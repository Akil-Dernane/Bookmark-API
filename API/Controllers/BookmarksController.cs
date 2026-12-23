using API.Contracts.bookmarks;
using Application.Common.Models;
using Application.Features.Bookmarks.DeleteBookmark;
using Application.Features.Bookmarks.DTOs;
using Application.Features.Bookmarks.FavoriteBookmark;
using Application.Features.Bookmarks.GetBookmarkById;
using Application.Features.Bookmarks.ListBookmarks;
using Application.Features.Bookmarks.MoveBookmark;
using Application.Features.Bookmarks.UnfavoriteBookmark;
using Application.Features.Bookmarks.UpdateBookmark;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/bookmarks")]
    public class BookmarksController(
        GetBookmarkByIdHandler getBookmarkByIdHandler,
        UpdateBookmarkHandler updateBookmarkHandler,
        DeleteBookmarkHandler deleteBookmarkHandler,
        ListBookmarksHandler listBookmarksHandler,
        FavoriteBookmarkHandler favoriteBookmarkHandler,
        UnfavoriteBookmarkHandler unfavoriteBookmarkHandler,
        MoveBookmarkHandler moveBookmarkHandler)
        : ControllerBase
    {
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<BookmarkDto>> GetById(Guid id, CancellationToken ct = default)
        {
            return await getBookmarkByIdHandler.Handle(new GetBookmarkByIdQuery(id), ct);
        }

        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateBookmark(Guid id, UpdateBookmarkRequest request, CancellationToken ct = default)
        {
            await updateBookmarkHandler.Handle(new UpdateBookmarkCommand(id, request.Title!, request.Url!, request.Note), ct);

            return NoContent();
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteBookmark(Guid id, CancellationToken ct = default)
        {
            await deleteBookmarkHandler.Handle(new DeleteBookmarkCommand(id), ct);

            return NoContent();
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<BookmarkDto>>> GetAll(
            [FromQuery] ListBookmarksRequest request,
            CancellationToken ct = default)
        {
            var query = new ListBookmarksQuery(
                request.PageNumber,
                request.PageSize,
                request.CollectionId,
                request.FavoritesOnly,
                request.SearchTerm);

            var result = await listBookmarksHandler.Handle(query, ct);

            return Ok(result);
        }

        [HttpPost("{id:guid}/favorite")]
        public async Task<IActionResult> Favorite(Guid id, CancellationToken ct)
        {
            await favoriteBookmarkHandler.Handle(new FavoriteBookmarkCommand(id), ct);

            return NoContent();
        }

        [HttpDelete("{id:guid}/favorite")]
        public async Task<IActionResult> Unfavorite(Guid id, CancellationToken ct)
        {
            await unfavoriteBookmarkHandler.Handle(new UnfavoriteBookmarkCommand(id), ct);

            return NoContent();
        }

        [HttpPost("{id:guid}/move")]
        public async Task<IActionResult> Move(
            Guid id,
            [FromBody] MoveBookmarkRequest request,
            CancellationToken ct)
        {
            await moveBookmarkHandler.Handle(
                new MoveBookmarkCommand(id, request.TargetCollectionId), ct);

            return NoContent();
        }

    }
}
