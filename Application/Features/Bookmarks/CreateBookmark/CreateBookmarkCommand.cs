namespace Application.Features.Bookmarks.CreateBookmark;

public record CreateBookmarkCommand(
    Guid CollectionId,
    string Title,
    string Url,
    string? Note);