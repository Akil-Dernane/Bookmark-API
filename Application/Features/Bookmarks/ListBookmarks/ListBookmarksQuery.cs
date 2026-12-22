namespace Application.Features.Bookmarks.ListBookmarks
{
    public record ListBookmarksQuery(
        int PageNumber = 1,
        int PageSize = 20,
        Guid? CollectionId = null,
        bool FavoritesOnly = false,
        string? SearchTerm = null);
}