using System.ComponentModel.DataAnnotations;

namespace Application.Features.Bookmarks;

public sealed class BookmarkOptions
{
    public const string SectionName = "BookmarkSettings";

    [Range(1, int.MaxValue)]
    public int MaxPerCollection { get; set; } = 100;
}