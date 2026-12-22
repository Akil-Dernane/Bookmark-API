namespace Application.Features.Bookmarks;

public sealed class BookmarkOptions
{
    public const string SectionName = "BookmarkSettings";

    public int MaxPerCollection { get; set; } = 100;
}