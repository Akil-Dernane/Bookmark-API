using System.ComponentModel.DataAnnotations;

namespace API.Contracts.bookmarks
{
    public class ListBookmarksRequest
    {
        [Range(1, int.MaxValue)]
        public int PageNumber { get; set; } = 1;

        [Range(1, int.MaxValue)]
        public int PageSize { get; set; } = 20;

        public Guid? CollectionId { get; set; }

        public bool FavoritesOnly { get; set; } = false;

        public string? SearchTerm { get; set; }
    }
}
