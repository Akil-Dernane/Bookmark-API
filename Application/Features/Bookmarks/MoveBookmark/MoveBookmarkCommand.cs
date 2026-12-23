namespace Application.Features.Bookmarks.MoveBookmark
{
    public record MoveBookmarkCommand(
        Guid Id,
        Guid TargetCollectionId);
}
