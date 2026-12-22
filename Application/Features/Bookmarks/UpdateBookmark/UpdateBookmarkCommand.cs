
namespace Application.Features.Bookmarks.UpdateBookmark
{
    public record UpdateBookmarkCommand(
        Guid Id,
        string Title,
        string Url,
        string? Note);
}
