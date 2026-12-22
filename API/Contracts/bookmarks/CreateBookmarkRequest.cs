using Domain.Constants;
using System.ComponentModel.DataAnnotations;

namespace API.Contracts.bookmarks
{
    public class CreateBookmarkRequest
    {
        [Required, MinLength(1), MaxLength(BookmarkConstraints.MaxTitleLength)]
        public string? Title { get; init; }

        [Required, MinLength(1), MaxLength(BookmarkConstraints.MaxUrlLength)]
        public string? Url { get; init; }

        [MaxLength(BookmarkConstraints.MaxNoteLength)]
        public string? Note { get; init; }
    }
}
