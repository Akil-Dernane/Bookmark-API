namespace Application.Features.Bookmarks.DTOs;

public record BookmarkDto(
    Guid Id,
    string Title,
    string Url,
    string? Note,
    bool IsFavorite,
    Guid CollectionId,
    DateTime CreatedAt);